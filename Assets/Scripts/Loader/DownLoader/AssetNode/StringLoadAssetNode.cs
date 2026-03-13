
using UnityEngine;
using UnityEngine.Networking;

public class StringLoadAssetNode : ILoadAssetNode
{
    public string m_strAsset = null;

    public override void OnDownLoadFinish(UnityWebRequest req)
    {
        if (string.IsNullOrEmpty(req.error))
        {
            m_strAsset = req.downloadHandler.text;
            if (!string.IsNullOrEmpty(m_strAsset) && (int)m_strAsset[0] == 65279)
            {
                m_strAsset = m_strAsset.Substring(1);
            }
        }
        else
        {
            m_strAsset = null;
        }
    }

    public override void Release()
    {
        m_strAsset = null;
    }
}
