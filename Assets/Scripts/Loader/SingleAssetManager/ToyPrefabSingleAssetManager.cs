using Fox.Loader;
using System;
using UnityEngine;

public class ToyPrefabSingleAssetManager : SingleAssetManager
{
    public static ToyPrefabSingleAssetManager Instance = null;

    private void Awake()
    {
        Instance = this;
    }

    protected override void CallLoadAsset(string strName, Action<string> callLoadFinish)
    {
        ToyPrefabLoader.Instance.Load(strName, callLoadFinish);
    }

    protected override void CallUnLoadAsset(string strName, Action<string> callLoadFinish)
    {
        ToyPrefabLoader.Instance.Unload(strName, callLoadFinish);
    }

    protected override GameObject GetAsset(string strName)
    {
        return ToyPrefabLoader.Instance.GetAsset(strName);
    }
}