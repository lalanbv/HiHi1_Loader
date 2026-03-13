/*
 * create by : fox.黄文叶
 * time : 2021 08 19
 * des: 文本内容基础信息
 *		子路径文件名，hash，长度，动态加载字段
 */

using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

/// <summary>
/// 一个文件
/// </summary>
public class VFile
{
    public string StrName { get; private set; } = null;         // name只用于文件夹管理 和 组装path， key是全路径的	
    public string StrHash { get; private set; } = null;         // MD5编码
    public int nSize { get; private set; } = 0;             // 文件尺寸

    public string StrDownloadFolder { get; private set; } = null;   // 下载时,CDN版本子目录

    public VFolder Folder = null;		// 所在文件夹;

    private string m_strFullPath = null;    // 完整行内容
    private string m_strFullStringForWrite = null;

    public string FullPath
    {
        get
        {
            if (string.IsNullOrEmpty(m_strFullPath))
            {
                m_strFullPath = UpdaterUtil.PathCombineURLType(Folder.FullPath, StrName);
            }
            return m_strFullPath;
        }
    }

    /// <summary>
    /// 更新数据
    /// </summary>
    /// <param name="file">另一个file</param>
    public void UpdateData(VFile file)
    {
        StrHash = file.StrHash;
        nSize = file.nSize;
        StrDownloadFolder = file.StrDownloadFolder;
    }

    public static bool IsSame(VFile f1, VFile f2)
    {
        return f1.StrHash.Equals(f2.StrHash) && f1.nSize == f2.nSize;
    }

    /// <summary>
    /// 解析 行内容 
    /// </summary>
    public static VFile ParseData(string strData, VFolder folder, string strDownloadFolder)
    {
        string[] arrSplit = strData.Split(',');
        if (arrSplit.Length != 3)
        {
            UpdaterUtil.LogError("VFile ParseData, error line length : " + strData);
            return null;
        }

        VFile result = new VFile();
        result.StrName = arrSplit[0];
        result.StrHash = arrSplit[1];
        try
        {
            result.nSize = int.Parse(arrSplit[2]);
        }
        catch (System.Exception e)
        {
            UpdaterUtil.LogError("VFile ParseData, parse size error : " + strData + " " + e.Message);
        }

        result.Folder = folder;

        if (!string.IsNullOrEmpty(strDownloadFolder))
        {
            result.StrDownloadFolder = strDownloadFolder;
        }

        return result;
    }

    public static VFile CreateData(string strName, string strHash, int nSize, VFolder folder)
    {
        VFile result = new VFile();
        result.StrName = strName;
        result.StrHash = strHash;
        result.nSize = nSize;
        result.Folder = folder;
        return result;
    }

    /// <summary>
    /// 拼装完整行内容
    /// </summary>
    public string FullStringForWrite
    {
        get
        {
            if (string.IsNullOrEmpty(m_strFullStringForWrite))
            {
                StringBuilder strBuilder = new StringBuilder();

                strBuilder.Append(StrName);
                strBuilder.Append(",");
                strBuilder.Append(StrHash);
                strBuilder.Append(",");
                strBuilder.Append(nSize.ToString());

                m_strFullStringForWrite = strBuilder.ToString();
            }
            return m_strFullStringForWrite;
        }
    }

}
