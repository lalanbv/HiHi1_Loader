using UnityEngine;

namespace Fox.Loader
{
    /// <summary>
    /// 加载器 骨骼. 这个加载器比较特殊,SkinnedMeshRender依赖于骨骼信息.避免每套服饰都打包进去一个骨骼.把骨骼做成动态加载的.
    /// </summary>
    public class ResBoneLoader : Singleton<ResBoneLoader>
    {
        private AssetLoaderProxy proxy = new AssetLoaderProxy("resbone", false);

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
