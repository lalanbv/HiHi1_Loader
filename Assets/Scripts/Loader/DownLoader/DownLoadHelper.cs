using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class DownLoadHelper : MonoSingleton<DownLoadHelper>
{
    void Awake()
    {
        // 组装一个文件保存路径,如果没有指定保存路径,会使用这个路径
        DOWNLOAD_CACHE_FOLDER = Path.Combine(Application.persistentDataPath, "download");
        if (!Directory.Exists(DOWNLOAD_CACHE_FOLDER))
        {
            Directory.CreateDirectory(DOWNLOAD_CACHE_FOLDER);
        }
    }

    /// <summary>
    /// 本地保存路径
    /// </summary>
    public static string DOWNLOAD_CACHE_FOLDER = null;

    /// <summary>
    /// 下载的资源类型
    /// </summary>
    public enum LoadAssetType
    {
        None,
        Texture2D,
        AssetBundle,
        String,
    }

    public enum DownLoadFlag
    {
        WithOutSave,    // 不要保存资源,纯粹下载到内存
        CacheFirst,          // 检查Cache, 存在就优先加载Cache的
        Save,           // 忽略缓存,下载并且保存到本地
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
        /// <param name="eType">指定资源类型</param>
        /// <param name="strDownloadURL">完整下载路径</param>
        /// <param name="strLocalLoadPath">本地加载路径</param>
        /// <param name="isLoadFromCache">如果本地存在,优先使用本地加载</param>
        /// <param name="isDownloadOverwrite">如果下载,是否覆盖本地</param>
        public void CreateNode(LoadAssetType eType, string strDownloadURL, 
            DownLoadFlag flag, string strLocalLoadPath)
        {
            m_strDownloadURL = strDownloadURL;
            m_eDownLoadFlag = flag;
            m_eLoadType = eType;

            if (string.IsNullOrEmpty(strLocalLoadPath))
            {
                m_strLocalLoadPath = Path.Combine(DOWNLOAD_CACHE_FOLDER, GameUtility.MathMD5(strDownloadURL));
            }
            else
            {
                m_strLocalLoadPath = strLocalLoadPath;
            }

            // 创建下载资源的解析类
            switch (m_eLoadType)
            {
                case LoadAssetType.None:
                    break;
                case LoadAssetType.Texture2D:
                    m_resultAsset = new TextureLoadAssetNode();
                    break;
                case LoadAssetType.AssetBundle:
                    m_resultAsset = new ABAssetNode();
                    break;
                case LoadAssetType.String:
                    m_resultAsset = new StringLoadAssetNode();
                    break;
                default:
                    break;
            }
            eLoadState = LoadState.Init;
        }

        public int Ref { get; set; }    // 这个资源的计数
        public System.Action<string, bool> CallBackFinish = null;// 资源下载完成的callback, 参数是string只是为了通知上层，这个资源完成。有可能外部多个资源下载，使用同一个delegate，直接返回Object不合适，用string作为key更容易做对应。
        private LoadAssetType m_eLoadType = LoadAssetType.None; // 当前这个节点的资源类型

        private string m_strDownloadURL = null;     // 完整下载路径。也作为这个资源的key用
        private string m_strLocalLoadPath = null;   // 是不是需要检查本地文件缓存
        private DownLoadFlag m_eDownLoadFlag = DownLoadFlag.WithOutSave;

        public LoadState eLoadState { get; set; } = LoadState.None; // 当前下载阶段
        public bool IsSuc { get; private set; } = false;

        /// <summary>
        /// 解析用类
        /// </summary>
        private ILoadAssetNode m_resultAsset = null;

        public string GetText()
        {
            if (m_eLoadType != LoadAssetType.String)
            {
                Debug.LogError("asset type not same as load param, : " + m_strDownloadURL);
                return null;
            }
            StringLoadAssetNode tNode = m_resultAsset as StringLoadAssetNode;
            if (tNode == null)
            {
                Debug.LogError("asset node can not be null, : " + m_strDownloadURL);
                return null;
            }
            return tNode.m_strAsset;
        }

        public Texture2D GetTexture()
        {
            if (m_eLoadType != LoadAssetType.Texture2D)
            {
                Debug.LogError("asset type not same as load param, : " + m_strDownloadURL);
                return null;
            }
            TextureLoadAssetNode tNode = m_resultAsset as TextureLoadAssetNode;
            if (tNode == null)
            {
                Debug.LogError("asset node can not be null, : " + m_strDownloadURL);
                return null;
            }
            return tNode.m_tex2D;
        }

        /// <summary>
        /// 开始下载
        /// </summary>
        public void StartLoad()
        {
            eLoadState = LoadState.LoadStart;
            DownLoadHelper.Instance.StartCoroutine(ItorDownLoad());
        }

        /// <summary>
        /// 标记继续下载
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
            // 下载逻辑
            UnityWebRequest uwr = null;

            bool isLoadFromCache = m_eDownLoadFlag == DownLoadFlag.CacheFirst && File.Exists(m_strLocalLoadPath);
            if(isLoadFromCache)
            {
                uwr = UnityWebRequest.Get(m_strLocalLoadPath);
            }
            else
            { 
                uwr = UnityWebRequest.Get(m_strDownloadURL);
            }

            // 例如Texture下载前 需要指定类型，由资源处理类override
            m_resultAsset.OnPrepareLoad(uwr);

            UnityWebRequestAsyncOperation async = uwr.SendWebRequest();
            while (!async.isDone)
            {
                yield return null;
            }

            //下载完成
            if (!string.IsNullOrEmpty(uwr.error))
            {
                Debug.LogError("DownLoadHelper ItorDownLoading, error : " + uwr.error + "  " + uwr.url);
                IsSuc = false;
            }
            else
            {
                // 提取到具体资源到内存。
                m_resultAsset.OnDownLoadFinish(uwr);
                IsSuc = true;

                if (m_eDownLoadFlag == DownLoadFlag.Save || m_eDownLoadFlag == DownLoadFlag.CacheFirst && !isLoadFromCache)
                {
                    try
                    {
                        // 如果存在文件,先删掉,以防卡住写入。   TODO 这边是有风险的,如果玩家文件夹位置没有写入权限。
                        if (File.Exists(m_strLocalLoadPath))
                        {
                            File.Delete(m_strLocalLoadPath);
                        }
                        GameUtility.CreateFolderByFilePath(m_strLocalLoadPath);
                        File.WriteAllBytes(m_strLocalLoadPath, uwr.downloadHandler.data);
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError("DownLoadHelper ItorDownLoad, " + m_strLocalLoadPath + " , " + e.Message);
                        IsSuc = false;
                    }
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
                CallBackFinish?.Invoke(m_strDownloadURL, IsSuc);
                CallBackFinish = null;
            }
            uwr.Dispose();
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        /// <param name="isImmediately">是否立即卸载</param>
        public void Release()
        {
            //下载的资源类型，例如Texture2D需要GameObject.Destory来删除内存
            m_resultAsset.Release();
            m_resultAsset = null;

            eLoadState = LoadState.Dispose;

            //还原
            CallBackFinish = null;
        }
    }

    /// <summary>
    /// 下载中的节点
    /// </summary>
    private Dictionary<string, Node> m_dicNodes = new Dictionary<string, Node>();
    /// <summary>
    /// 标记释放，等待释放中的节点
    /// </summary>
    private Dictionary<string, Node> m_dicWaitRelease = new Dictionary<string, Node>();

    public Texture2D GetTexture(string strURL)
    {
        if (m_dicNodes.TryGetValue(strURL, out Node node))
        {
            return node.GetTexture();
        }
        return null;
    }

    public string GetText(string strURL)
    {
        if (m_dicNodes.TryGetValue(strURL, out Node node))
        {
            return node.GetText();
        }
        return null;
    }

    /// <summary>
    /// 下载一个文件
    /// </summary>
    /// <param name="strURL">完整下载路径</param>
    /// <param name="type">下载的文件类型</param>
    /// <param name="onFinish">下载完成delegate</param>
    /// <param name="isLoadCache">是否Check并且优先加载缓存目录</param>
    public void Load(string strDownloadURL, LoadAssetType type, System.Action<string, bool> onFinish,
        DownLoadFlag flag, string strLocalLoadPath = null)
    {
        Node node;

        bool hasGoOn = false;
        if (m_dicWaitRelease.TryGetValue(strDownloadURL, out node))  // 等待卸载队列中,是不是存在这个资源;
        {
            //成功获取在释放列表中 获取到节点
            m_dicWaitRelease.Remove(strDownloadURL);
            node.GoOnLoad();
            m_dicNodes.Add(strDownloadURL, node);
        }
        if (!hasGoOn)
        {
            bool isNew = m_dicNodes.TryGetValue(strDownloadURL, out node);   // 第二次进入,在记录中,可以获取到
            if (!isNew) // 没找到信息
            {
                node = new Node();
                node.CreateNode(type, strDownloadURL, flag, strLocalLoadPath);
                //开始下载
                node.StartLoad();

                m_dicNodes.Add(strDownloadURL, node);
            }
        }

        // 一次外部调用,计数 + 1
        node.Ref++;
        if (node.eLoadState == LoadState.LoadFinish)
        {
            // 已经下载完成直接callback
            onFinish?.Invoke(strDownloadURL, node.IsSuc);
        }
        else
        {
            // 未下载完成, delegate + 1
            node.CallBackFinish += onFinish;
        }
    }

    /// <summary>
    /// 释放一个下载节点
    /// </summary>
    /// <param name="strURL">完整下载路径</param>
    /// <param name="onFinish">下载完成delegate</param>
    /// <param name="onProgress">下载进度delegate</param>
    /// <param name="isImmediately">是否立即卸载</param>
    public void Unload(string strURL, System.Action<string, bool> onFinish)
    {
        if (m_dicNodes.ContainsKey(strURL))
        {
            Node node = m_dicNodes[strURL];
            node.Ref--;
            if (onFinish != null)
            {
                node.CallBackFinish -= onFinish;
            }
            if (node.Ref <= 0)
            {
                var cacheState = node.eLoadState;
                m_dicNodes.Remove(strURL);
                if (cacheState == LoadState.LoadFinish)
                {
                    node.Release();
                }
                else
                {
                    node.eLoadState = LoadState.WaitDispose;
                    m_dicWaitRelease.Add(strURL, node);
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