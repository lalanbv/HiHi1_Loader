using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fox.Loader
{
    public class AudioLoader : Singleton<AudioLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("sound", false);

        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Load(strAsset, false, onFinish, onProgress);
        }

        public AudioClip GetAsset(string strAsset)
        {
            return proxy.GetAsset<AudioClip>(strAsset);
        }

        public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Unload(strAsset, onFinish, onProgress);
        }
    }
}
