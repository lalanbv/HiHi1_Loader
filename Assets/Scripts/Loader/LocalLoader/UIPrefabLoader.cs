using UnityEngine;
using UnityEngine.Video;

namespace Fox.Loader
{
    /// <summary>
    /// 加载器 Prefab
    /// </summary>
    public class UIPrefabLoader : Singleton<UIPrefabLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("ui", false);

        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Load(strAsset, false, onFinish, onProgress);
        }

        public GameObject GetAsset(string strAsset)
        {
            return proxy.GetAsset<GameObject>(strAsset);
        }

        public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Unload(strAsset, onFinish, onProgress);
        }
    }
}