using System.Collections.Generic;
using UnityEngine;

namespace Fox.Loader
{
    /// <summary>
    /// 加载器中转代理
    /// 1.加载路径组装
    /// 2.区分ADB加载orAB加载
    /// 3.上层调用,理论上只是区分路径. 不做其他逻辑
    /// </summary>
    public class AssetLoaderProxy
    {
        /// <summary>
        /// 路径前缀
        /// </summary>
        private string m_strPrefix = null;

        private bool m_isBinary = false;

        /// <summary>
        /// 缓存资源的ABName. 字符串组装有GC,没有必要每次调用都组装一次资源名, 对外名toABName 下一次重复加载避免字符串组装.
        /// </summary>
        private Dictionary<string, string> m_dicCacheABNames = new Dictionary<string, string>();

        /// <summary>
        /// 构造. // 这是一个普通类
        /// </summary>
        /// <param name="strPrefix">前缀</param>
        /// <param name="strSuffix">后缀</param>
        public AssetLoaderProxy(string strPrefix, bool isBinary)
        {
            m_strPrefix = strPrefix;
            m_isBinary = isBinary;
        }

        /// <summary>
        /// 组装ABName
        /// </summary>
        /// <param name="strName">资源名(无前缀 无后缀)</param>
        public string GetURL(string strName)
        {
            string strResult = null;
            if (null == strName)
            {
                
                Debug.LogError("error !!!! AssetLoaderProxy ----> GetURL ----> strName is null !!!!");
                return strResult;
            }

            if (!m_dicCacheABNames.TryGetValue(strName, out strResult))
            {
                if (m_strPrefix != null)
                {
                    strResult += m_strPrefix + "/";
                }
                if (PlarformAssetListHelper.IsPlarformAsset(strName))
                {
                    strResult += GameMain.Instance.m_PlatformSetting.DEFINE_SYMBOLS + "/";
                    // strResult += "Platform平台宏命令" + "/";
                }
                strResult += strName;

                if (!m_isBinary)
                {
                    strResult += ".ab";
                }

                m_dicCacheABNames.Add(strName, strResult);
            }

            return strResult;
        }

        public void Load(string strName, bool isModel, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            string strLocalPath = GetURL(strName);
            AssetLoader.Instance.Load(strLocalPath, isModel, m_isBinary, onFinish, onProgress);
        }

        public T GetAsset<T>(string strAsset) where T : UnityEngine.Object
        {
            string strKeyName = GetURL(strAsset);
            return AssetLoader.Instance.GetAsset<T>(strKeyName, strAsset);
        }

        /// <summary>
        /// 获取加载完成的资源
        /// </summary>
        /// <param name="strName">资源名(无前缀 无后缀)</param>
        public byte[] GetBinary(string strName)
        {
            string strKeyName = GetURL(strName);
            return AssetLoader.Instance.GetBinary(strKeyName);
        }


        /// <summary>
        /// 卸载资源
        /// </summary>
        /// <param name="strName">资源名(无前缀 无后缀)</param>
        /// <param name="onFinish">加载完成回调</param>
        /// <param name="onProgress">加载进度</param>
        public void Unload(string strName, System.Action<string> onFinish, System.Action<float> onProgress = null)
        {
            string strKeyName = GetURL(strName);
            AssetLoader.Instance.Unload(strKeyName, onFinish, onProgress);
        }
    }
}