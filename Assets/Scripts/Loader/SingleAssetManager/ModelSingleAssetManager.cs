using Fox.Loader;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ModelSingleAssetManager : SingleAssetManager
{
    public static ModelSingleAssetManager Instance = null;
    private void Awake()
    {
        Instance = this;
    }

    protected override void CallLoadAsset(string strName, Action<string> callLoadFinish)
    {
        ModelLoader.Instance.Load(strName, callLoadFinish);
    }

    protected override void CallUnLoadAsset(string strName, Action<string> callLoadFinish)
    {
        ModelLoader.Instance.Unload(strName, callLoadFinish);
    }

    protected override GameObject GetAsset(string strName)
    {
        return ModelLoader.Instance.GetAsset(strName);
    }
}
