
using System.Collections.Generic;
using System.IO;

/// <summary>
/// 单个网络版控的 下载块
/// </summary>
public class UpdaterNetVersionPack
{
    private string m_strName = null;            // 单个远程版控名字
    private string m_strDownLoadURL = null;     // 单个远程版控下载路径
    private string m_strLocalCachePath = null;  // 单个远程版控保存路径

    private System.Action m_onFinish = null;    // 下载完成时间,外部需要计算所有版控下载完成

    // 解析完的信息
    public Dictionary<string, VFile> m_dicLocal = null;
    public VFolder m_rootLocal = null;

    /// <summary>
    /// 构造即开始下载
    /// </summary>
    /// <param name="strName">单个远程版控名字</param>
    /// <param name="onFinish">下载完成事件</param>
    public UpdaterNetVersionPack(string strName, System.Action onFinish)
    {
        m_dicLocal = new Dictionary<string, VFile>();
        m_rootLocal = new VFolder("", null);
        
        m_onFinish = onFinish;
        m_strName = strName;
        m_strDownLoadURL = Path.Combine(UpdaterUtil.DOWNLOAD_LIST_URL, strName);
        m_strLocalCachePath = Path.Combine(UpdaterUtil.NET_LIST_FOLDER, m_strName);
        DownLoadHelper.Instance.Load(m_strDownLoadURL, DownLoadHelper.LoadAssetType.String, OnLoadFinish, DownLoadHelper.DownLoadFlag.CacheFirst, m_strLocalCachePath);
    }

    /// <summary>
    /// 释放下载的这个资源
    /// </summary>
    public void Release()
    {
        m_onFinish = null;
        DownLoadHelper.Instance.Unload(m_strDownLoadURL, OnLoadFinish);
    }

    private void OnLoadFinish(string str, bool isSuc)
    {
        string strData = DownLoadHelper.Instance.GetText(m_strDownLoadURL);

        UpdaterUtil.LoadConfig(strData, m_strName, ref m_dicLocal, ref m_rootLocal);

        m_onFinish?.Invoke();
    }
}