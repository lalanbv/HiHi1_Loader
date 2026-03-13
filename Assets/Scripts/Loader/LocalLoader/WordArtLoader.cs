using UnityEngine;

namespace Fox.Loader
{
    public class WordArtLoader : Singleton<WordArtLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("wordart", false);

        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Load(strAsset, false, onFinish, onProgress);
        }

        public Texture GetAsset(string strAsset)
        {
            return proxy.GetAsset<Texture>(strAsset);
        }

        public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Unload(strAsset, onFinish, onProgress);
        }
    }
}