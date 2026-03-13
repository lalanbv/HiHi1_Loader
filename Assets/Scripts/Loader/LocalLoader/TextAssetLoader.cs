
//namespace Fox.Loader
//{
//    /// <summary>
//    /// 加载器 文本.
//    /// </summary>
//    public class ConfigLoader : Singleton<ConfigLoader>
//    {
//        private AssetLoaderProxy proxy = new AssetLoaderProxy("config", false);

//        public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
//        {
//            proxy.Load(strAsset, false, onFinish, onProgress);
//        }

//        public string GetAsset(string strAsset)
//        {
//            return proxy.GetAsset<string>(strAsset);
//        }

//        public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
//        {
//            proxy.Unload(strAsset, onFinish, onProgress);
//        }
//    }
//}
