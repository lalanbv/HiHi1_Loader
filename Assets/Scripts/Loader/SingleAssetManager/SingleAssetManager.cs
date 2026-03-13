using System;
using System.Collections.Generic;
using UnityEngine;

public class SingleAssetManager : MonoBehaviour
{
    private class AssetPack
    {
        private string m_strName = null;
        private GameObject m_objPrefab = null;
        private Transform m_transRoot = null;

        public bool HasLoadFinish { get; private set; } = false;
        private bool m_hasLoadSuc = false;
        private ulong m_nGUID = 1;
        private ComponentPool<Transform> m_pool = null;

        private Dictionary<ulong, Transform> m_dicUsing = new Dictionary<ulong, Transform>();

        public System.Action<string> CallLoadFinish = null;
        private System.Action<string, System.Action<string>> m_callLoadAsset = null;
        private System.Action<string, System.Action<string>> m_callUnLoadAsset = null;
        private System.Func<string, GameObject> m_callGetAsset = null;

        public AssetPack(string strName, Transform transRoot,
            System.Action<string, System.Action<string>> callLoadAsset,
            System.Action<string, System.Action<string>> callUnLoadAsset,
            System.Func<string, GameObject> callGetAsset)
        {
            m_strName = strName;
            m_transRoot = transRoot;

            m_callLoadAsset = callLoadAsset;
            m_callUnLoadAsset = callUnLoadAsset;
            m_callGetAsset = callGetAsset;

            m_callLoadAsset?.Invoke(m_strName, OnLoadFinish);
        }

        private void OnLoadFinish(string str)
        {
            m_objPrefab = m_callGetAsset?.Invoke(m_strName);
            if (m_objPrefab != null)
            {
                m_hasLoadSuc = true;
                m_pool = new ComponentPool<Transform>(m_objPrefab.transform, m_transRoot, m_transRoot, false);
            }
            HasLoadFinish = true;
            CallLoadFinish?.Invoke(m_strName);
            Debug.Log($"End Preload strName : {m_strName} -- Time : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
        }

        public void CreateOne(out ulong nGUID, out Transform trans)
        {
            nGUID = 0;
            trans = null;
            if (!m_hasLoadSuc)
            {
                Debug.LogError("SingleAssetManager EffectPack Play, not load finish : " + m_strName);
                return;
            }

            nGUID = m_nGUID++;
            trans = m_pool.GetOne();
            m_dicUsing.Add(nGUID, trans);
        }

        public void Free(ulong nGUID)
        {
            if (m_dicUsing.TryGetValue(nGUID, out var trans))
            {
                trans.gameObject.SetActive(false);
                m_dicUsing.Remove(nGUID);
                m_pool.FreeOne(trans);
            }
            else
            {
                Debug.LogError("SingleAssetManager EffectPack Free, can not find : " + m_strName + " , " + nGUID);
            }
        }

        public void Release()
        {
            if (m_pool != null)
            {
                m_pool.FreeAll(true);
                m_pool = null;
            }
            m_callUnLoadAsset?.Invoke(m_strName, OnLoadFinish);
            m_hasLoadSuc = false;
        }
    }

    private Dictionary<string, AssetPack> m_dicPacks = new Dictionary<string, AssetPack>();

    public void Preload(string strName, System.Action<string> callLoadFinish)
    {
        Debug.Log($"Begin Preload strName : {strName} -- Time : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
        AssetPack pack = null;
        if (!m_dicPacks.TryGetValue(strName,out pack))
        {
            pack = new AssetPack(strName, this.transform,
                CallLoadAsset, CallUnLoadAsset, GetAsset);
            m_dicPacks.Add(strName, pack);
        }
        if (pack.HasLoadFinish)
        {
            callLoadFinish?.Invoke(strName);
            Debug.Log($"End Preload strName : {strName} -- Time : {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
        }
        else
        {
            pack.CallLoadFinish += callLoadFinish;
        }
    }

    public void ReleaseAll()
    {
        if (m_dicPacks.Count > 0)
        {
            foreach (var kvp in m_dicPacks)
            {
                kvp.Value.Release();
            }
            m_dicPacks.Clear();
        }
    }

    public void CreateOne(string strName, out ulong nGUID, out Transform trans)
    {
        nGUID = 0;
        trans = null;

        if (m_dicPacks.TryGetValue(strName, out var pack))
        {
            pack.CreateOne(out nGUID, out trans);
        }
        else
        {
            Debug.LogError("SingleAssetManager Free, can not find : " + strName);
        }
    }

    public void FreeOne(string strName, ulong nGUID)
    {
        if (m_dicPacks.TryGetValue(strName, out var pack))
        {
            pack.Free(nGUID);
        }
        else
        {
            Debug.LogError("SingleAssetManager Free, can not find : " + strName);
        }
    }

    //---------------------
    protected virtual void CallLoadAsset(string strName, System.Action<string> callLoadFinish)
    {
    }

    protected virtual void CallUnLoadAsset(string strName, System.Action<string> callLoadFinish)
    {
    }

    protected virtual GameObject GetAsset(string strName)
    {
        return null;
    }
}
