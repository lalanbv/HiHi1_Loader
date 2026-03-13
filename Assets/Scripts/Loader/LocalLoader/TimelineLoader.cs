// using UnityEngine;
//
// namespace Fox.Loader
// {
//     public class TimelineLoader : Singleton<TimelineLoader>
//     {
//         private AssetLoaderProxy proxy = new AssetLoaderProxy("timeline", false);
//
//         public void Load(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
//         {
//             proxy.Load(strAsset, false, onFinish, onProgress);
//         }
//
//         public GameObject GetAsset(string strAsset)
//         {
//             return proxy.GetAsset<GameObject>(strAsset);
//         }
//
//         public void Unload(string strAsset, System.Action<string> onFinish, System.Action<float> onProgress = null)
//         {
//             proxy.Unload(strAsset, onFinish, onProgress);
//         }
//     }
// }