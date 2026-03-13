using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Fox.Loader
{
    /// <summary>
    /// 加载器 特效.
    /// </summary>
    public class EffectLoader : Singleton<EffectLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("effect", false);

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
