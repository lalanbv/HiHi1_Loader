using UnityEngine;

namespace Fox.Loader
{
    public class ToyPrefabLoader : Singleton<ToyPrefabLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("toy/prefab", false);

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