using Fox.Loader;
using UnityEngine;

namespace Fox.Loader
{
    /// <summary>
    /// 加载器 心情预制体
    /// </summary>
    public class PetEmolLoader : Singleton<PetEmolLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("petemotions", false);

        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            //Debug.Log("load " + strAsset + "  " + onFinish.GetHashCode());
            proxy.Load(strAsset, false, onFinish, onProgress);
        }

        public GameObject GetAsset(string strAsset)
        {
            return proxy.GetAsset<GameObject>(strAsset);
        }

        public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            //Debug.Log("unload " + strAsset + "  " + onFinish.GetHashCode());
            proxy.Unload(strAsset, onFinish, onProgress);
        }
    }
}