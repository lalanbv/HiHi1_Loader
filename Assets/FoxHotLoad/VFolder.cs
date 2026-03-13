///*
// * create by : fox.黄文叶
// * time : 2021 08 24
// * des: 文件夹区段,在配置中 d> <> 标记的区段内 为一个文件夹 含有层级关系,xml的括号关系, 管理 文件的添加删除
// *		包含 双向链表关系， 表现树形结构
// */

using System.Collections.Generic;
using System.IO;

/// <summary>
/// 一个文件夹
/// </summary>
public class VFolder
{
    public string StrName { get; private set; } = null; // 文件夹自己的名字

    public VFolder ParentFolder { get; private set; } = null;   // 父节点

    public Dictionary<string, VFile> DicFiles { get; private set; } = null;      // 自己含有 那些文件
    public Dictionary<string, VFolder> DicFolders { get; private set; } = null;  // 自己含有 那些文件夹

    public bool IsRoot
    {
        get
        {
            return string.IsNullOrEmpty(StrName);
        }
    }

    private string m_strFullPath = null;	// 完整路径
    public string FullPath	// 完整路径
    {
        get
        {
            if (string.IsNullOrEmpty(m_strFullPath))
            {
                m_strFullPath = ParentFolder == null ? StrName : UpdaterUtil.PathCombineURLType(ParentFolder.FullPath, StrName);
            }
            return m_strFullPath;
        }
    }

    public VFolder(string strName, VFolder parent)
    {
        StrName = strName;
        ParentFolder = parent;
    }

    public void AddChildFile(VFile file)
    {
        if (DicFiles == null)
        {
            DicFiles = new Dictionary<string, VFile>();
        }
        DicFiles.Add(file.StrName, file);
    }

    public VFile FindFile(string strName)
    {
        if (DicFiles == null)
        {
            return null;
        }
        if (DicFiles.TryGetValue(strName, out var result))
        {
            return result;
        }
        return null;
    }


    public void AddChildFolder(VFolder folder)
    {
        if (DicFolders == null)
        {
            DicFolders = new Dictionary<string, VFolder>();
        }
        DicFolders.Add(folder.StrName, folder);
    }

    public VFolder FindFolder(string strName)
    {
        if (DicFolders == null)
        {
            return null;
        }
        if (DicFolders.TryGetValue(strName, out var result))
        {
            return result;
        }
        return null;
    }
}