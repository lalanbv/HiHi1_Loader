/*
 * create by : fox.黄文叶
 * time : 2021 08 19
 * des: for 版控相关代码的工具类
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

#if !ONLY_RUN_IN_UNITY
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Networking;
#endif

public enum UpdaterPipelineError : byte
{
    Suc = 0,

    NoConfigURL = 1,
    ReadVersion = 2,
    DeleteHistoryFiles = 3,
    WriteVersion = 4,
    DownLoadMainList = 5,
    NullMainList = 6,
    DownLoadSameOneFail = 7,
}

public class UpdaterUtil
{
    public static void Log(object message)
    {
#if UNITY_EDITOR
        Debug.Log(message);
#else
        Console.WriteLine(message);
#endif
    }

    public static void LogError(object message)
    {
#if UNITY_EDITOR
        Debug.LogError(message);
#else
        Console.WriteLine(message);
#endif
    }

    public static string PathCombineURLType(params string[] paths)
    {
        string strResult = Path.Combine(paths);
        return strResult.Replace('\\', '/');
    }

    public static string DOWNLOAD_LIST_URL { get; set; } = null;    // 版控list下载路径
    public static string DOWNLOAD_FILE_URL { get; set; } = null;     // CDN文件下载路径

    public static string BASE_VERSION_FILE_NAME { get; } = "base.v";
    public static string FILE_MAIN_LIST { get; } = "vlist.v";   // 主版控名字

    // 本地需要用到的文件夹
    public static string FOLDER_FILE_RES { get; } = "v_cache_f";
    public static string FOLDER_FILE_VER { get; } = "v_cache_v";
    public static string FOLDER_LIST_CACHE { get; } = "v_cache_l";



    public static string NET_LIST_FOLDER { get; private set; } = null;          // 单个版控下载路径    
    public static string EXTEND_FILE_RES_FOLDER { get; private set; } = null;   // 版本文件下载路径    
    public static string EXTEND_FILE_VER_FOLDER { get; private set; } = null;   // 本地版控文件夹
    public static string EXTEND_ASSET_LIST { get; private set; } = null;        // 外部文件主版控
    public static string INPATH_ASSET_LIST { get; private set; } = null;        // 包内文件主版控

#if !ONLY_RUN_IN_UNITY
    static UpdaterUtil()
    {
        string strInPackPath = Application.streamingAssetsPath;
        string strOutPackPath = Application.persistentDataPath;

        NET_LIST_FOLDER = Path.Combine(strOutPackPath, FOLDER_LIST_CACHE);
        EXTEND_FILE_RES_FOLDER = Path.Combine(strOutPackPath, FOLDER_FILE_RES);
        EXTEND_FILE_VER_FOLDER = Path.Combine(strOutPackPath, FOLDER_FILE_VER);
        EXTEND_ASSET_LIST = Path.Combine(strOutPackPath, BASE_VERSION_FILE_NAME);
        INPATH_ASSET_LIST = Path.Combine(strInPackPath, BASE_VERSION_FILE_NAME);
    }
#endif

    public static void Save(VFolder folder, string strFilePath)
    {
        StringBuilder strBuilder = new StringBuilder();
        PackageVersionText(folder, ref strBuilder);
        if (File.Exists(strFilePath))
        {
            File.Delete(strFilePath);
        }
        File.WriteAllText(strFilePath, strBuilder.ToString(), System.Text.Encoding.UTF8);
    }

    private static void PackageVersionText(VFolder folder, ref StringBuilder strBuilder)
    {
        if (folder.DicFiles != null)
        {
            foreach (var item in folder.DicFiles)
            {
                strBuilder.AppendLine(item.Value.FullStringForWrite);
            }
        }
        if (folder.DicFolders != null)
        {
            foreach (var item in folder.DicFolders)
            {
                strBuilder.AppendLine(UpdaterUtil.KEY_FOLDER_BEGIN + item.Value.StrName);
                PackageVersionText(item.Value, ref strBuilder);
                strBuilder.AppendLine(UpdaterUtil.KEY_FOLDER_END);
            }
        }
    }


    // 特殊字符
    public const string KEY_FOLDER_BEGIN = "d>";        // 文件夹	标记
    public const string KEY_FOLDER_END = "<>";     // 文件夹	标记

    public static void LoadConfig(string strData, string strDownloadFolder, ref Dictionary<string, VFile> dic, ref VFolder pFolder)
    {
        // 切分到行;
        string[] arrLines = strData.Split(new char[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < arrLines.Length; i++)
        {
            string strLine = arrLines[i];               // 兼容手动操作 的换行 可能会含有 \r

            string strKeyWord = strLine.Substring(0, 2);            // 标记位置

            switch (strKeyWord)
            {
                case KEY_FOLDER_BEGIN:
                    string strValue = strLine.Replace(strKeyWord, null);    // 内容位置
                    var newFolder = new VFolder(strValue, pFolder);
                    pFolder.AddChildFolder(newFolder);
                    pFolder = newFolder;	//xml解析 指针 栈移动概念
                    break;
                case KEY_FOLDER_END:
                    pFolder = pFolder.ParentFolder; //xml解析 指针 栈移动概念
                    break;
                default:
                    // 解析行数据
                    VFile assetOne = VFile.ParseData(strLine, pFolder, strDownloadFolder);
                    if (assetOne == null)
                    {
                        break;
                    }
                    pFolder.AddChildFile(assetOne);

                    string strDicKey = assetOne.FullPath;
                    if (dic.ContainsKey(strDicKey))
                    {
                        UpdaterUtil.Log("VersionFileHelper LoadConfig, SameKey : " + strDicKey);
                        dic[strDicKey] = assetOne;
                    }
                    else
                    {
                        dic.Add(strDicKey, assetOne);
                    }
                    break;
            }
        }
    }

    public static void ConverVersion(
        VFolder baseFolder,
        Dictionary<string, VFile> baseFiles,
        Dictionary<string, VFile> coverFiles)
    {
        foreach (var item in coverFiles)
        {
            string strKey = item.Key;
            if (baseFiles.ContainsKey(strKey)) // 存在相同路径的文件
            {
                baseFiles[strKey].UpdateData(item.Value);
            }
            else
            {
                CoverFileOne(baseFolder, item.Value);
                baseFiles.Add(strKey, item.Value);
            }
        }
    }

    /// <summary>
    /// 添加新文件到主版控
    /// </summary>
    public static void CoverFileOne(VFolder root, VFile file)
    {
        VFolder pFolder = null;	// 这是一根指针

        List<string> listFolders = new List<string>();
        pFolder = file.Folder;
        int nSafeRef = 0;
        while (!pFolder.IsRoot)
        {
            listFolders.Add(pFolder.StrName);
            pFolder = pFolder.ParentFolder;

            nSafeRef++;
            if (nSafeRef > 50)
            {
                UpdaterUtil.LogError("VFolder AddNewFile, error loop times " + file.StrName);
                break;
            }
        }

        pFolder = root;
        for (int i = listFolders.Count - 1; i >= 0; i--)
        {
            string strName = listFolders[i];
            var findOne = pFolder.FindFolder(strName);
            if (findOne == null)
            {
                findOne = new VFolder(strName, pFolder);
                pFolder.AddChildFolder(findOne);
            }
            pFolder = findOne;
        }
        pFolder.AddChildFile(file);
    }

    private static char[] COVER_SPLIT_KEYWORD = new char[] { '\\', '/' };

    public static void CoverFileOneByPath(VFolder root, VFile file)
    {
        VFolder pFolder = root; // 这是一根指针

        string[] arrSplits = file.FullPath.Split(COVER_SPLIT_KEYWORD);
        int nCount = arrSplits.Length - 1;
        if (nCount > 0)
        {
            for (int i = 0; i < nCount; i++)
            {
                string strName = arrSplits[i];
                var findOne = pFolder.FindFolder(strName);
                if (findOne == null)
                {
                    findOne = new VFolder(strName, pFolder);
                    pFolder.AddChildFolder(findOne);
                }
                pFolder = findOne;
            }
        }
        pFolder.AddChildFile(file);
    }

    //--------------------------
#if !ONLY_RUN_IN_UNITY

    public static IEnumerator CloneFile_InPackToOutPack(string strIn, string strOut)
    {
        UnityWebRequest uwr = UnityWebRequest.Get(strIn);
        UnityWebRequestAsyncOperation async = uwr.SendWebRequest();
        while (!async.isDone)
        {
            yield return null;
        }
        if (uwr.result == UnityWebRequest.Result.Success)
        {
            try
            {
                string strFolder = Path.GetDirectoryName(strOut);
                if (!Directory.Exists(strFolder))
                {
                    Directory.CreateDirectory(strFolder);
                }

                if (File.Exists(strOut))
                {
                    File.Delete(strOut);
                }
                File.WriteAllBytes(strOut, uwr.downloadHandler.data);

            }
            catch (System.Exception e)
            {
                Debug.LogError("UpdateUtil CloneI2O, Write File Error : " + strOut + ", " + e.Message);
            }
        }
        else
        {
            Debug.LogError("UpdateUtil CloneI2O, Get File Error : " + strIn);
        }
    }

    public static IEnumerator ReadInPackText(string strPath)
    {
        bool isWaitting = true;

        string strResult = null;
        DownLoadHelper.Instance.Load(strPath, DownLoadHelper.LoadAssetType.String, (str, isSuc) =>
        {
            strResult = DownLoadHelper.Instance.GetText(strPath);
            isWaitting = false;
        },
        DownLoadHelper.DownLoadFlag.WithOutSave);

        while (isWaitting)
        {
            yield return null;
        }

        yield return strResult;
    }
#endif
}
