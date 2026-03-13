using UnityEngine;

namespace Fox.Loader
{
    /// <summary>
    /// 加载器 AnimatorController
    /// </summary>
    public class AnimatorControllerLoader : Singleton<AnimationClipLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("controller", false);

        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            //Debug.Log("load ani " + strAsset);
            proxy.Load(strAsset, false, onFinish, onProgress);
        }

        public AnimationClip GetAsset(string strAsset)
        {
            return proxy.GetAsset<AnimationClip>(strAsset);
        }

        public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            //Debug.Log("unload ani " + strAsset);
            proxy.Unload(strAsset, onFinish, onProgress);
        }
    }
}
