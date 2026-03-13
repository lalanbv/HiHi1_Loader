using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// 加载器核心逻辑;
/// 1.使用BuildPipeline.BuildAssetBundles编译AB包.
/// 2.加载AssetBundleManifest获取依赖信息.
/// 3.使用引用计数模式.
/// 4.卸载使用Unload(true), 设计本身降维到惰性加载, 缓存策略在上层逻辑自行处理.
/// 5.一个ab包,只包含一个主要资源对外加载. 其他包内的依赖资源不暴露. （资源拆的越散,加载io越分散,加载速度越慢,但是加载时io卡顿越少）
/// 6.扩展方面：（AssetLoader=树根） （AssetLoaderProxy=树干） （其他具体实现Loader=树叶 向上树形分支概念）。 资源按目录做类型区分。
/// </summary>
namespace Fox.Loader
{
    public class AssetLoader : MonoSingleton<AssetLoader>
    {
        public string GetLoadPath(string strLocalPath, bool isModel)
        {
            strLocalPath = UpdaterUtil.PathCombineURLType(isModel ? "m" : "res", strLocalPath);
            return UpdaterUtil.PathCombineURLType(UpdaterLogic.Instance.CheckIsExtendAsset(strLocalPath) ? UpdaterUtil.EXTEND_FILE_RES_FOLDER : Application.streamingAssetsPath, strLocalPath);
        }

        void Awake()
        {
            Cryptographer.Instance.Init("778x2");
        }

        /// <summary>
        /// 当前下载阶段
        /// </summary>
        private enum LoadState
        {
            None,

            Init,
            LoadStart,
            LoadFinish,

            WaitDispose,
            Dispose,
        }

        /// <summary>
        /// 单个资源处理 节点
        /// </summary>
        private class Node
        {
            /// <summary>
            /// 构造
            /// </summary>
            /// <param name="strName">完整下载路径</param>
            /// <param name="eType">指定资源类型</param>
            /// <param name="strURL">下载路径</param>
            public Node(string strLocalPath, bool isModel, bool isBinary, bool isDecrypt)
            {
                m_strLocalPath = strLocalPath;
                m_isModel = isModel;
                m_isBinary = isBinary;
                m_isDecrypt = isDecrypt;

                m_strURL = AssetLoader.Instance.GetLoadPath(strLocalPath, m_isModel);
                //Debug.LogError(m_strURL);
                eLoadState = LoadState.Init;
            }

            private bool m_isDecrypt = false;
            private bool m_isBinary = false;
            private bool m_isModel = false;

            /// <summary>
            /// 这个资源的计数
            /// </summary>
            public int Ref { get; set; }

            /// <summary>
            /// 当前下载阶段
            /// </summary>
            public LoadState eLoadState { get; set; } = LoadState.None;

            /// <summary>
            /// 资源下载完成的callback, 参数是string只是为了通知上层，这个资源完成。有可能外部多个资源下载，使用同一个delegate，直接返回Object不合适，用string作为key更容易做对应。
            /// </summary>
            public System.Action<string> CallBackFinish = null;

            /// <summary>
            /// 下载进度
            /// </summary>
            public System.Action<float> CallBackProgress = null;

            /// <summary>
            /// 完整下载路径。也作为这个资源的key用
            /// </summary>
            private string m_strURL = null;

            public string StrURL => m_strURL;
            private string m_strLocalPath = null;

            private AssetBundle m_AssetBundle = null;


            //---------------------------------------------------
            // 一个AB包可能包含复合数量的资源. 这套设计里,一个ab包只包含一个主资源。用的时候再拿

            #region 获取具体资源

            private byte[] m_assetBytes = null;

            public byte[] AssetBytes
            {
                get
                {
                    return m_assetBytes;
                }
            }

            private AssetBundleManifest m_assetAssetBundleManifest = null;

            public AssetBundleManifest AssetAssetBundleManifest
            {
                get
                {
                    if (m_assetAssetBundleManifest == null)
                    {
                        m_assetAssetBundleManifest = m_AssetBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
                    }

                    return m_assetAssetBundleManifest;
                }
            }

            public T GetAsset<T>(string strName) where T : UnityEngine.Object
            {
                if (m_AssetBundle == null)
                {
                    Debug.LogError("AssetLoader GetAsset, AB can not be null. " + m_strLocalPath + " : " + strName);
                    return null;
                }

                return m_AssetBundle.LoadAsset<T>(strName);
            }

            #endregion

            //---------------------------------------------------


            /// <summary>
            /// 开始下载
            /// </summary>
            public void StartLoad()
            {
                eLoadState = LoadState.LoadStart;
                AssetLoader.Instance.StartCoroutine(ItorDownLoad());
            }

            /// <summary>
            /// 标记继续下载。可能在自动卸载步骤时候,又被加载重新拉回正常队列
            /// </summary>
            public void GoOnLoad()
            {
                eLoadState = LoadState.LoadStart;
            }

            /// <summary>
            /// 实际下载。 这个协程理论上不应该StopCoroutine。开始下载之后就算停止,也等待下载完成之后,再释放连接。下载完成之后认为是瞬间代码，原子操作不会中断，不进行解析提取操作即可。
            /// </summary>
            /// <param name="isDownLoad">下载or加载</param>
            private IEnumerator ItorDownLoad()
            {
                //Debug.Log("load bundle " + m_strBundle);

                //加载依赖
                string[] arrDeps = AssetLoader.Instance.GetDirectDependencies(m_strLocalPath, m_isModel);
                if (arrDeps != null && arrDeps.Length > 0)
                {
                    int nCount = arrDeps.Length;
                    // int nRef = 0;
                    bool isWaitting = false;
                    for (int i = 0; i < nCount; i++)
                    {
                        isWaitting = true;
                        AssetLoader.Instance.Load(arrDeps[i], m_isModel, m_isBinary, (str) =>
                        {
                            isWaitting = false;
                        });
                    }

                    while (isWaitting)
                    {
                        yield return null;
                    }
                }

                //加载自己
                var uwr = UnityWebRequest.Get(m_strURL);
                uwr.downloadHandler = new DownloadHandlerBuffer();
                //if (m_isBinary)
                //{
                //    uwr.downloadHandler = new DownloadHandlerBuffer();
                //}
                //else
                //{
                //    uwr.downloadHandler = new DownloadHandlerAssetBundle(uwr.url, 0);
                //}

                UnityWebRequestAsyncOperation async = uwr.SendWebRequest();
                while (!async.isDone)
                {
                    CallBackProgress?.Invoke(async.progress);
                    yield return null;
                }

                CallBackProgress?.Invoke(1);

                //下载完成
                if (!string.IsNullOrEmpty(uwr.error))
                {
                    Debug.LogError("DownLoadHelper ItorDownLoading, error : " + uwr.error + "  " + uwr.url);
                }
                else
                {
                    if (m_isBinary)
                    {
                        m_assetBytes = uwr.downloadHandler.data;
                    }
                    else
                    {
                        byte[] bytes = uwr.downloadHandler.data;
                        if (m_isDecrypt)
                        {
                            Cryptographer.Instance.Decrypt(ref bytes);
                        }

                        // Debug.LogError(m_strURL);
                        m_AssetBundle = AssetBundle.LoadFromMemory(bytes);

                        //m_AssetBundle = DownloadHandlerAssetBundle.GetContent(uwr);
                    }
                }

                //当前节点没有被释放
                if (eLoadState == LoadState.WaitDispose)
                {
                    Release();
                }
                else
                {
                    // 标记下载完成for 外部ref + - or 外部delegate callback
                    eLoadState = LoadState.LoadFinish;
                    // call所有累积的delegate
                    CallBackFinish?.Invoke(m_strLocalPath);
                    // Debug.Log($"End Load strLocalPath : {m_strLocalPath} -- Time : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
                    CallBackFinish = null;
                }

                uwr.Dispose();
            }

            /// <summary>
            /// 释放资源
            /// </summary>
            public void Release()
            {
                //卸载依赖
                string[] arrDeps = AssetLoader.Instance.GetDirectDependencies(m_strLocalPath, m_isModel);
                if (arrDeps != null && arrDeps.Length > 0)
                {
                    int nCount = arrDeps.Length;
                    for (int i = 0; i < nCount; i++)
                    {
                        AssetLoader.Instance.Unload(arrDeps[i], null);
                    }
                }

                if (m_AssetBundle != null)
                {
                    m_AssetBundle.Unload(true);
                }

                eLoadState = LoadState.Dispose;
                //还原
                CallBackFinish = null;
                CallBackProgress = null;
            }
        }

        /// <summary>
        /// 下载中的节点
        /// </summary>
        private Dictionary<string, Node> m_dicNodes = new Dictionary<string, Node>();

        /// <summary>
        /// 标记释放，等待释放中的节点. 为了避免"unity内部加载中dispose导致闪退""在未完成时候,频繁加载释放"导致闪退.策略是加载完后,再卸载.
        /// </summary>
        private Dictionary<string, Node> m_dicWaitRelease = new Dictionary<string, Node>();

        //----------------------------------------------------------------

        #region 获取资源具体内容

        public AssetBundleManifest GetAssetBundleManifest(string strURL)
        {
            if (m_dicNodes.TryGetValue(strURL, out Node node))
            {
                return node.AssetAssetBundleManifest;
            }

            return null;
        }

        public byte[] GetBinary(string strName)
        {
            if (m_dicNodes.TryGetValue(strName, out Node node))
            {
                return node.AssetBytes;
            }

            return null;
        }

        public T GetAsset<T>(string strAsset, string assetName) where T : UnityEngine.Object
        {
            if (m_dicNodes.TryGetValue(strAsset, out Node node))
            {
                return node.GetAsset<T>(assetName);
            }

            return null;
        }

        #endregion

        //----------------------------------------------------------------

        #region Manifest相关

        private AssetBundleManifest m_Manifest_Main = null;
        private AssetBundleManifest m_Manifest_Model = null;

        //private AssetBundleManifest m_AssetBundleManifest = null;

        public void LoadManifestMain(System.Action<bool> onFinish)
        {
            string strAsset = "res"; // 叫做res是因为编译目标路径的文件夹名字是res,编译后的Manifest就是res
            Load("res", false, false, (str) =>
            {
                m_Manifest_Main = GetAssetBundleManifest(strAsset);
                onFinish(m_Manifest_Main != null);
            }, null, false);
        }

        public void LoadManifestModel(System.Action<bool> onFinish)
        {
            string strAsset = "m"; // 叫做res是因为编译目标路径的文件夹名字是res,编译后的Manifest就是res
            Load("m", true, false, (str) =>
            {
                m_Manifest_Model = GetAssetBundleManifest(strAsset);
                onFinish(m_Manifest_Model != null);
            }, null, false);
        }

        public string[] GetDirectDependencies(string strABName, bool isModel)
        {
            var manifest = isModel ? m_Manifest_Model : m_Manifest_Main;
            if (manifest == null)
            {
                return null;
            }

            return manifest.GetDirectDependencies(strABName);
        }

        #endregion

        //--------------------------------------------------------------------

        /// <summary>
        /// 下载一个文件
        /// </summary>
        /// <param name="strLocalPath">资源名</param>
        /// <param name="strABName">资源面板下面的ABName(子路径)</param>
        /// <param name="onFinish">下载完成delegate</param>
        /// <param name="onProgress">下载进度delegate</param>
        public void Load(string strLocalPath, bool isModel, bool isBinary, System.Action<string> onFinish, System.Action<float> onProgress = null, bool isDecrypt = true)
        {
            // Debug.Log($"Begin Load strLocalPath : {strLocalPath} -- Time : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
            Node node;

            bool hasGoOn = false;
            if (m_dicWaitRelease.TryGetValue(strLocalPath, out node)) // 等待卸载队列中,是不是存在这个资源;
            {
                if (node.eLoadState == LoadState.Dispose)
                {
                    m_dicWaitRelease.Remove(strLocalPath);
                }
                else
                {
                    //成功获取在释放列表中 获取到节点
                    m_dicWaitRelease.Remove(strLocalPath);
                    node.GoOnLoad();
                    m_dicNodes.Add(strLocalPath, node);

                    hasGoOn = true;
                }
            }

            if (!hasGoOn)
            {
                bool isNew = m_dicNodes.TryGetValue(strLocalPath, out node); // 第二次进入,在记录中,可以获取到
                if (!isNew) // 没找到信息
                {
                    node = new Node(strLocalPath, isModel, isBinary, isDecrypt);
                    //开始下载
                    node.StartLoad();
                    m_dicNodes.Add(strLocalPath, node);
                }
            }

            // 一次外部调用,计数 + 1
            node.Ref++;

            // HotSpotStatisticsManager.Instance.AddNode(strLocalPath, true, node.StrURL);

            if (node.eLoadState == LoadState.LoadFinish)
            {
                // 下载进度
                onProgress?.Invoke(1);
                // 已经下载完成直接callback
                onFinish?.Invoke(strLocalPath);
                // Debug.Log($"End Load strLocalPath : {strLocalPath} -- Time : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
            }
            else
            {
                // 下载进度
                node.CallBackProgress += onProgress;
                // 未下载完成, delegate + 1
                node.CallBackFinish += onFinish;
            }
        }

        /// <summary>
        /// 释放一个下载节点
        /// </summary>
        /// <param name="strName">完整下载路径</param>
        /// <param name="onFinish">下载完成delegate</param>
        /// <param name="onProgress">下载进度delegate</param>
        public void Unload(string strName, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            if (null == strName)
            {
                Debug.LogError("error !!!! AssetLoader ----> Unload ----> strName is null !!!!");
                return;
            }

            if (m_dicNodes.ContainsKey(strName))
            {
                Node node = m_dicNodes[strName];

                node.Ref--;
                // HotSpotStatisticsManager.Instance.AddNode(strName, false, node.StrURL);

                if (onFinish != null)
                {
                    node.CallBackFinish -= onFinish;
                }

                if (onProgress != null)
                {
                    node.CallBackProgress -= onProgress;
                }

                if (node.Ref <= 0)
                {
                    var cacheState = node.eLoadState;
                    m_dicNodes.Remove(strName);
                    if (cacheState == LoadState.LoadFinish)
                    {
                        node.Release();
                    }
                    else
                    {
                        node.eLoadState = LoadState.WaitDispose;
                        m_dicWaitRelease.Add(strName, node);
                    }
                }
            }
        }

        private List<string> m_listRelease = new List<string>();

        void Update()
        {
            if (m_dicWaitRelease.Count > 0)
            {
                foreach (var item in m_dicWaitRelease)
                {
                    if (item.Value.eLoadState == LoadState.Dispose)
                    {
                        m_listRelease.Add(item.Key);
                    }
                }

                for (int i = 0; i < m_listRelease.Count; i++)
                {
                    m_dicWaitRelease.Remove(m_listRelease[i]);
                }

                m_listRelease.Clear();
            }
        }
    }
}