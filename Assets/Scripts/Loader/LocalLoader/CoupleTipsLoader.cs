using UnityEngine;
using UnityEngine.Video;

namespace Fox.Loader
{
    public class CoupleTipsLoader : Singleton<CoupleTipsLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("coupletips", false);

        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Load(strAsset, false, onFinish, onProgress);
        }

        public Texture2D GetAsset(string strAsset)
        {
            return proxy.GetAsset<Texture2D>(strAsset);
        }

        public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Unload(strAsset, onFinish, onProgress);
        }
    }
}
