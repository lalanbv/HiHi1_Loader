using Fox.Loader;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class PlarformAssetListHelper
{
    private static List<string> m_listAssets = new List<string>();

    public static IEnumerator Load()
    {
        string strKeyName = "pal.png";

        bool isWaitting = true;

        BinaryLoader.Instance.Load(strKeyName, (str) =>
        {
            byte[] bytes = BinaryLoader.Instance.GetAsset(strKeyName);
            string strData = Encoding.UTF8.GetString(bytes);

            var arr = strData.Split("\n", System.StringSplitOptions.RemoveEmptyEntries);
            m_listAssets.AddRange(arr);

            isWaitting = false;
        });
        while (isWaitting)
        {
            yield return null;
        }
        BinaryLoader.Instance.Unload(strKeyName, null);
    }

    public static bool IsPlarformAsset(string strName)
    {
        return m_listAssets.Contains(strName);
    }
}
