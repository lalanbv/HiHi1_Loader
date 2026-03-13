using Fox.Loader;
using System;
using UnityEngine;

public class PetEmotionsSingleAssetManager : SingleAssetManager
{
    public static PetEmotionsSingleAssetManager Instance = null;
    private void Awake()
    {
        Instance = this;
    }

    protected override void CallLoadAsset(string strName, Action<string> callLoadFinish)
    {
        PetEmolLoader.Instance.Load(strName, callLoadFinish);
    }

    protected override void CallUnLoadAsset(string strName, Action<string> callLoadFinish)
    {
        PetEmolLoader.Instance.Unload(strName, callLoadFinish);
    }

    protected override GameObject GetAsset(string strName)
    {
        return PetEmolLoader.Instance.GetAsset(strName);
    }
}
