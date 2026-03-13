using UnityEngine.Video;

namespace Fox.Loader
{
    public class SceneVideoLoader : Singleton<SceneVideoLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("scenevideo", false);

        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Load(strAsset, false, onFinish, onProgress);
        }

        public VideoClip GetAsset(string strAsset)
        {
            return proxy.GetAsset<VideoClip>(strAsset);
        }

        public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            proxy.Unload(strAsset, onFinish, onProgress);
        }
    }
}
