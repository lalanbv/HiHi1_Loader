using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class UpdaterLogic : Singleton<UpdaterLogic>
{
    public Dictionary<string, VFile> m_dicNet = null;
    private VFolder m_netFolder = null;

    /// <summary>
    /// 线上最新的文件信息下载
    /// </summary>
    /// <param name="arrSingleVersions">所有版本号版控（已经排序的）</param>
    /// <returns></returns>
    public IEnumerator ItorLoadNet()
    {
        //下载版控列表
        bool isWaitting = true;
        string strVersionListURL = Path.Combine(UpdaterUtil.DOWNLOAD_LIST_URL, UpdaterUtil.FILE_MAIN_LIST);

        bool isDownloadSuc = false;
        DownLoadHelper.Instance.Load(strVersionListURL, DownLoadHelper.LoadAssetType.String, (str, isSuc) =>
        {
            isDownloadSuc = isSuc;
            isWaitting = false;
        }, DownLoadHelper.DownLoadFlag.WithOutSave);
        while (isWaitting)
        {
            yield return null;
        }
        if (!isDownloadSuc)
        {
            Debug.Log("Update : Down MainList Fail");
            yield return UpdaterPipelineError.DownLoadMainList;
            yield break;
        }

        string strData = DownLoadHelper.Instance.GetText(strVersionListURL);
        if (string.IsNullOrEmpty(strData))
        {
            Debug.Log("Update : Null MainList");
            yield return UpdaterPipelineError.NullMainList;
            yield break;
        }

        string[] arrSplit = strData.Split(new char[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);

        // 下载所有配置文件
        int nRefCount = 0;
        List<UpdaterNetVersionPack> listNetVersions = new List<UpdaterNetVersionPack>();   // 所有远程版控的集合
        for (int i = 0; i < arrSplit.Length; i++)
        {
            string strOne = arrSplit[i];
            if (!string.IsNullOrEmpty(Path.GetExtension(strOne)))
            {
                Debug.Log("Update : Error Net Version One : " + strOne);
                continue;
            }
            Debug.Log("Update : DownLoad : " + strOne);
            var newOne = new UpdaterNetVersionPack(strOne, () =>
            {
                nRefCount++;
            });
            listNetVersions.Add(newOne);
        }
        int nWaitCount = listNetVersions.Count;

        Debug.Log("Update : Net File Count : " + nWaitCount);
        while (nRefCount != nWaitCount)
        {
            yield return null;
        }

        // 取得开始的配置文件，规则上是基础版本
        var baseVersion = listNetVersions[0];
        m_dicNet = baseVersion.m_dicLocal;
        m_netFolder = baseVersion.m_rootLocal;

        if (nWaitCount > 1)
        {
            // 下面这些版本 都是增量
            for (int i = 1; i < nWaitCount; i++)
            {
                UpdaterUtil.ConverVersion(m_netFolder, m_dicNet, listNetVersions[i].m_dicLocal);
            }
        }

        for (int i = 0; i < nWaitCount; i++)
        {
            listNetVersions[i].Release();
            listNetVersions[i] = null;
        }
        listNetVersions = null;

        yield return UpdaterPipelineError.Suc;
    }
}
