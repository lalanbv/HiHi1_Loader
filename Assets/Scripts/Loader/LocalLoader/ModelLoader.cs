using UnityEngine;

namespace Fox.Loader
{
    /// <summary>
    /// 加载器 服饰模型.
    /// </summary>
    public class ModelLoader : Singleton<ModelLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("model", false);

        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            //Debug.Log("load " + strAsset + "  " + onFinish.GetHashCode());
            proxy.Load(strAsset, true, onFinish, onProgress);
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
