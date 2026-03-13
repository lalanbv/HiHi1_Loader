using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ABAssetNode : ILoadAssetNode
{
    public AssetBundle m_AssetBundle = null;
    public override void OnPrepareLoad(UnityWebRequest req)
    {
        req.downloadHandler = new DownloadHandlerAssetBundle(req.url, 0);
    }

    public override void OnDownLoadFinish(UnityWebRequest req)
    {
        m_AssetBundle = DownloadHandlerAssetBundle.GetContent(req);
    }

    public override void Release()
    {
        if (m_AssetBundle != null)
        {
            m_AssetBundle.Unload(true);
            m_AssetBundle = null;
        }
    }
}
