using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public partial class UpdaterLogic : Singleton<UpdaterLogic>
{
    public bool IsUsing = true;    // 热更功能是否开启

    public IEnumerator ItorPipeline(string strListURL, string strFileURL)
    {
        Debug.Log("Update : \n" + strListURL + "\n" + strFileURL);
        if (string.IsNullOrEmpty(strListURL) || string.IsNullOrEmpty(strFileURL))
        {
            yield return UpdaterPipelineError.NoConfigURL;
            yield break;
        }

        UpdaterUtil.DOWNLOAD_LIST_URL = strListURL;    // 版控list下载路径
        UpdaterUtil.DOWNLOAD_FILE_URL = strFileURL;     // CDN文件下载路径

        IEnumerator itor;

        // 对比版本号,看是不是要清除下载记录。
        Debug.Log("Update : Check Base Version");
        itor = EqualsVersion();
        yield return itor;
        UpdaterPipelineError result = (UpdaterPipelineError)itor.Current;
        if (result != UpdaterPipelineError.Suc)
        {
            yield return result;
            yield break;
        }

        // 预创建需要的文件夹
        if (!Directory.Exists(UpdaterUtil.NET_LIST_FOLDER))
        {
            Directory.CreateDirectory(UpdaterUtil.NET_LIST_FOLDER);
        }
        if (!Directory.Exists(UpdaterUtil.EXTEND_FILE_RES_FOLDER))
        {
            Directory.CreateDirectory(UpdaterUtil.EXTEND_FILE_RES_FOLDER);
        }
        if (!Directory.Exists(UpdaterUtil.EXTEND_FILE_VER_FOLDER))
        {
            Directory.CreateDirectory(UpdaterUtil.EXTEND_FILE_VER_FOLDER);
        }

        //下载每个版控, 增量下载
        Debug.Log("Update : Net List");
        itor = ItorLoadNet();
        yield return itor;
        result = (UpdaterPipelineError)itor.Current;
        if (result != UpdaterPipelineError.Suc)
        {
            yield return result;
            yield break;
        }

        //加载本地版控
        Debug.Log("Update : Load Local Files");
        yield return ItorLoadLocal();

        //加载附加内容(已经下载的资源)
        Debug.Log("Update : Load Extend Files");
        LoadExtend();

        UpdaterUtil.ConverVersion(m_folderLocal, m_dicLocal, m_dicExtend);
        Debug.Log("Update : Cover");

        List<VFile> listNeed = CollectNeedList(m_dicLocal, m_dicNet);
        Debug.Log("Update : Diff Count : " + listNeed.Count);

        // 下载流程-------------------------------------------------
        itor = ItorDownload(listNeed);
        yield return itor;
        bool hasDownLoadFail = (bool)itor.Current;
        if (hasDownLoadFail)
        {
            yield return UpdaterPipelineError.DownLoadSameOneFail;
        }

        //加载附加内容(已经下载的资源)
        Debug.Log("Update : ReMake Extend Files");
        LoadExtend();

        Debug.Log("Update : Pipeline Finish");
        yield return UpdaterPipelineError.Suc;
    }

    private List<VFile> CollectNeedList(Dictionary<string, VFile> dicClient, Dictionary<string, VFile> m_dicNet)
    {
        List<VFile> listResultNeed = new List<VFile>();

        var keysLocal = dicClient.Keys;
        var keysNet = m_dicNet.Keys;
        var keysContains = keysLocal.Intersect(keysNet);
        foreach (var key in keysContains)
        {
            var netOne = m_dicNet[key];
            if (!VFile.IsSame(dicClient[key], netOne))  // 如果检查出 2个文件的MD5不同, 说明是需要更新的内容
            {
                listResultNeed.Add(netOne);
            }
        }

        var keysNew = keysNet.Except(keysLocal);
        foreach (var key in keysNew)    // Net里存在 Local不存在，所以是新增
        {
            listResultNeed.Add(m_dicNet[key]);
        }

        return listResultNeed;
    }

    //-----------


    private IEnumerator ItorDownload(List<VFile> listNeed)
    {
        bool isWaitting = false;
        bool isDownLoadSuc = false;
        bool hasDownLoadFail = false;
        int nCount = listNeed.Count;
        for (int i = 0; i < nCount; i++)
        {
            VFile one = listNeed[i];
            string strLocalPath = one.FullPath;
            string strDownLoadURL = Path.Combine(UpdaterUtil.DOWNLOAD_FILE_URL, one.StrDownloadFolder, strLocalPath);
            string strLocalLoadPath = Path.Combine(UpdaterUtil.EXTEND_FILE_RES_FOLDER, strLocalPath);

            yield return null;
            isWaitting = true;

            isDownLoadSuc = false;
            DownLoadHelper.Instance.Load(strDownLoadURL, DownLoadHelper.LoadAssetType.String, (str, isSuc) =>
            {
                isDownLoadSuc = isSuc;
                isWaitting = false;
            },
            DownLoadHelper.DownLoadFlag.Save, strLocalLoadPath);
            while (isWaitting)
            {
                yield return null;
            }
            if (isDownLoadSuc)
            {
                // 如果下载成功,就Mark一个文本记录
                VFolder vFolder = new VFolder("", null);
                UpdaterUtil.CoverFileOneByPath(vFolder, one);

                string strFileName = GameUtility.MathMD5(strDownLoadURL) + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".v";
                string strLocal = Path.Combine(UpdaterUtil.EXTEND_FILE_VER_FOLDER, strFileName);
                UpdaterUtil.Save(vFolder, strLocal);
            }
            else
            {
                hasDownLoadFail = true;
            }
            DownLoadHelper.Instance.Unload(strDownLoadURL, null);
        }

        yield return hasDownLoadFail;
    }

}
