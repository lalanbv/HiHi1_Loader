using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fox.Loader
{
    /// <summary>
    /// 加载器 文本.
    /// </summary>
    public class BinaryLoader : Singleton<BinaryLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("config", true);

        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Load(strAsset, false, onFinish, onProgress);
        }

        public byte[] GetAsset(string strAsset)
        {
            return proxy.GetBinary(strAsset);
        }

        public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Unload(strAsset, onFinish, onProgress);
        }
    }
}
