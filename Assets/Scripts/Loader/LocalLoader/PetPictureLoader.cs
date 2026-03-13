using UnityEngine;

namespace Fox.Loader
{
    /// <summary>
    /// 加载器 服饰模型.
    /// </summary>
    public class PetPictureLoader : Singleton<PetPictureLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("petimg", false);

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
