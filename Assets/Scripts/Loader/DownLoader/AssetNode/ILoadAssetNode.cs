
using UnityEngine.Networking;

public abstract class ILoadAssetNode
{
    public virtual void OnPrepareLoad(UnityWebRequest req)
    {
    }
    public virtual void OnDownLoadFinish(UnityWebRequest req)
    {
    }
    public abstract void Release();
}