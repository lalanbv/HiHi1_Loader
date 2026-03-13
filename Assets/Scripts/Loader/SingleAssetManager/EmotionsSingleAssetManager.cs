using Fox.Loader;
using System;
using UnityEngine;

public class EmotionsSingleAssetManager : SingleAssetManager
{
    public static EmotionsSingleAssetManager Instance = null;
    private void Awake()
    {
        Instance = this;
    }

    protected override void CallLoadAsset(string strName, Action<string> callLoadFinish)
    {
        EmolLoader.Instance.Load(strName, callLoadFinish);
    }

    protected override void CallUnLoadAsset(string strName, Action<string> callLoadFinish)
    {
        EmolLoader.Instance.Unload(strName, callLoadFinish);
    }

    protected override GameObject GetAsset(string strName)
    {
        return EmolLoader.Instance.GetAsset(strName);
    }
}
