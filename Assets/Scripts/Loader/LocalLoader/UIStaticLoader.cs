using UnityEngine;

namespace Fox.Loader
{
    public class UIStaticLoader : Singleton<UIStaticLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("uistatic", false);

        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Load(strAsset, false, onFinish, onProgress);
        }

        public Sprite GetAsset(string strAsset)
        {
            return proxy.GetAsset<Sprite>(strAsset);
        }

        public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Unload(strAsset, onFinish, onProgress);
        }
    }
}