
using UnityEngine;
using UnityEngine.Networking;

public class TextureLoadAssetNode : ILoadAssetNode
{
    public Texture2D m_tex2D = null;

    public override void OnPrepareLoad(UnityWebRequest req)
    {
        req.downloadHandler = new DownloadHandlerTexture();
    }

    public override void OnDownLoadFinish(UnityWebRequest req)
    {
        if (!string.IsNullOrEmpty(req.error))
        {
            return;
        }
        m_tex2D = DownloadHandlerTexture.GetContent(req);
    }

    public override void Release()
    {
        if (m_tex2D != null)
        {
            GameObject.Destroy(m_tex2D);
            m_tex2D = null;
        }
    }
}
