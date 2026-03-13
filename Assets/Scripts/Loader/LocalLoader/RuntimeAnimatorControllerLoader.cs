using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fox.Loader
{
    /// <summary>
    /// 动画状态机 加载器
    /// </summary>
    public class RuntimeAnimatorControllerLoader : Singleton<RuntimeAnimatorControllerLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("animator", false);

        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Load(strAsset, false, onFinish, onProgress);
        }

        public RuntimeAnimatorController GetAsset(string strAsset)
        {
            return proxy.GetAsset<RuntimeAnimatorController>(strAsset);
        }

        public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Unload(strAsset, onFinish, onProgress);
        }
    }
}
