using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEditor;

public class PathUtil
{
    private static string m_strTempFolderFull = null;

    public static string StrTempFolderFull
    {
        get
        {
            if (m_strTempFolderFull == null)
            {
                m_strTempFolderFull = TransFullPath(StrTempFolder);
            }

            return m_strTempFolderFull;
        }
    }

    private static string m_strTempFolder = null;

    public static string StrTempFolder
    {
        get
        {
            if (m_strTempFolder == null)
            {
                m_strTempFolder = Path.Combine("Assets", "temp~");
            }

            return m_strTempFolder;
        }
    }

    private static string m_strAnimatorPath = null;

    public static string StrAnimatorPath
    {
        get
        {
            if (string.IsNullOrEmpty(m_strAnimatorPath))
            {
                m_strAnimatorPath = Path.Combine("Assets", "AssetsPackage", "Controller");
            }

            return m_strAnimatorPath;
        }
    }


    private static string m_strAnimationClipPath = null;

    public static string StrAnimationClipPath
    {
        get
        {
            if (string.IsNullOrEmpty(m_strAnimationClipPath))
            {
                m_strAnimationClipPath = Path.Combine("Assets", "AssetsPackage", "Animation");
            }

            return m_strAnimationClipPath;
        }
    }

    private static string m_strBonePath = null;

    public static string StrBonePath
    {
        get
        {
            if (string.IsNullOrEmpty(m_strBonePath))
            {
                m_strBonePath = Path.Combine("Assets", "AssetsPackage", "Prefab", "Player");
            }

            return m_strBonePath;
        }
    }


    private static string m_strMeshPath = null;

    public static string StrMeshPath
    {
        get
        {
            if (string.IsNullOrEmpty(m_strMeshPath))
            {
                m_strMeshPath = Path.Combine("Assets", "AssetsPackage", "mesh");
            }

            return m_strMeshPath;
        }
    }

    private static string m_strMatPath = null;

    public static string StrMatPath
    {
        get
        {
            if (string.IsNullOrEmpty(m_strMatPath))
            {
                m_strMatPath = Path.Combine("Assets", "AssetsPackage", "material");
            }

            return m_strMatPath;
        }
    }

    private static string m_strModelPath = null;

    public static string StrModelPath
    {
        get
        {
            if (string.IsNullOrEmpty(m_strModelPath))
            {
                m_strModelPath = Path.Combine("Assets", "AssetsPackage", "model");
            }

            return m_strModelPath;
        }
    }


    public static void CreateDirectoryByFilePath(string strFilePath)
    {
        string strFolder = Path.GetDirectoryName(strFilePath);
        if (!Directory.Exists(strFolder))
        {
            Directory.CreateDirectory(strFolder);
        }
    }

    public static string NormalizePath(string str)
    {
        return str.Replace("\\", "/");
    }

    public static string TransLocalPath(string strFullPath)
    {
        strFullPath = strFullPath.Replace(Application.dataPath, "Assets");
        strFullPath = strFullPath.Replace("\\", "/");
        return strFullPath;
    }

    public static string TransFullPath(string strLocalPath)
    {
        strLocalPath = strLocalPath.Replace("\\", "/");
        if (strLocalPath.StartsWith("Assets"))
        {
            strLocalPath = Application.dataPath + strLocalPath.Remove(0, 6);
            return strLocalPath;
        }
        else
        {
            Debug.LogError("PathUtil TransFullPath, Path not local path : " + strLocalPath);
            return strLocalPath;
        }
    }


    //收集所有可用的材质的 名字2路径
    public static Dictionary<string, string> CollectMaterials()
    {
        string strPath = PathUtil.TransFullPath(PathUtil.StrMatPath);
        string[] arrFiles = Directory.GetFiles(strPath, "*.mat", SearchOption.AllDirectories);
        Dictionary<string, string> result = new Dictionary<string, string>();
        for (int i = 0; i < arrFiles.Length; i++)
        {
            string strName = Path.GetFileNameWithoutExtension(arrFiles[i]);
            string strLocalPath = PathUtil.TransLocalPath(arrFiles[i]);
            result.Add(strName, strLocalPath);
        }

        return result;
    }

    public static Dictionary<string, string> CollectMeshs()
    {
        string strPath = PathUtil.TransFullPath(PathUtil.StrMeshPath);
        string[] arrFiles = Directory.GetFiles(strPath, "*.asset", SearchOption.AllDirectories);
        Dictionary<string, string> result = new Dictionary<string, string>();
        for (int i = 0; i < arrFiles.Length; i++)
        {
            string strName = Path.GetFileNameWithoutExtension(arrFiles[i]);
            string strLocalPath = PathUtil.TransLocalPath(arrFiles[i]);
            result.Add(strName, strLocalPath);
        }

        return result;
    }

    public static Dictionary<string, string> GetFiles(string strPath, string strFilter, bool isLocalPath = true)
    {
        Dictionary<string, string> result = new Dictionary<string, string>();

        string[] arrFiles = Directory.GetFiles(strPath, strFilter, SearchOption.AllDirectories);
        for (int i = 0; i < arrFiles.Length; i++)
        {
            string strOne = arrFiles[i];
            string strName = Path.GetFileNameWithoutExtension(strOne);

            result.Add(strName, isLocalPath ? PathUtil.TransLocalPath(strOne) : strOne);
        }

        return result;
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="strDefault">Assets 开头的Local路径</param>
    /// <returns></returns>
    public static string OpenFilePanel(string strTitle, string strDefault, string strExtension = "*.*")
    {
        string strFullPath = Application.dataPath;
        if (!string.IsNullOrEmpty(strDefault))
        {
            strDefault = Path.GetDirectoryName(strDefault);
            strFullPath = TransFullPath(strDefault);
        }

        strFullPath = EditorUtility.OpenFilePanel(strTitle, strFullPath, strExtension);
        return TransLocalPath(strFullPath);
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="strDefault">Assets 开头的Local路径</param>
    /// <returns></returns>
    public static string OpenFolderPanel(string strTitle, string strDefault)
    {
        string strFullPath = Application.dataPath;
        if (!string.IsNullOrEmpty(strDefault))
        {
            strFullPath = TransFullPath(strDefault);
        }

        strFullPath = EditorUtility.OpenFolderPanel(strTitle, strFullPath, "");
        return TransLocalPath(strFullPath);
    }
}