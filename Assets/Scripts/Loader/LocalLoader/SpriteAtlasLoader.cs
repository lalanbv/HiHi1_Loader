using UnityEngine;

namespace Fox.Loader
{
    /// <summary>
    /// 加载器 服饰模型.
    /// </summary>
    public class SpriteAtlasLoader : Singleton<SpriteAtlasLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("atlas", false);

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
