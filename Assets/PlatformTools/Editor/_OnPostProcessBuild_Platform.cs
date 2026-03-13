// using System.Collections.Generic;
// using UnityEngine;
// using UnityEditor;
// using System.IO;
// using UnityEditor.Build;
// using UnityEditor.Build.Reporting;
//
// /// <summary>
// /// 编译后处理
// /// </summary>
// public class _OnPostProcessBuild_Platform : IPostprocessBuildWithReport
// {
//     public int callbackOrder => 999;
//
//     public void OnPostprocessBuild(BuildReport report)
//     {
//         string strPlatform = null;
// #if platform_douyin
//         strPlatform = "PlatformSetting_douyin.asset";
// #elif platform_kuaishou
//             strPlatform = "PlatformSetting_kuaishou.asset";
// #endif
//
//         if (string.IsNullOrEmpty(strPlatform))
//         {
//             Debug.LogError("Platform Error");
//             return;
//         }
//
//         string strSettingPath = Path.Combine(Application.dataPath, "PlatformTools", "Runtime", strPlatform);
//         strSettingPath = PathUtil.TransLocalPath(strSettingPath);
//
//         PlatformSettingScriptableObject setting = AssetDatabase.LoadAssetAtPath<PlatformSettingScriptableObject>(strSettingPath);
//
//         string strKeyFolder = PlayerSettings.productName;
//
//         BuildSummary bs = report.summary;
//         string strOutputPath = Path.GetDirectoryName(bs.outputPath);
//
//         Debug.Log(strOutputPath);
//
//         string strStreamAssetsPath = Path.Combine(strOutputPath, strKeyFolder + "_Data", "StreamingAssets");
//
//         List<string> listDifferent = new List<string>() { "platform_douyin", "platform_kuaishou" };
//         listDifferent.Remove(setting.DEFINE_SYMBOLS);
//
//         string[] arrStreamAssetsFolders = Directory.GetDirectories(strStreamAssetsPath, "*.*", SearchOption.AllDirectories);
//         for (int i = 0; i < arrStreamAssetsFolders.Length; i++)
//         {
//             string strFolder = arrStreamAssetsFolders[i];
//             for (int j = 0; j < listDifferent.Count; j++)
//             {
//                 if (strFolder.EndsWith(listDifferent[j]))
//                 {
//                     Directory.Delete(strFolder, true);
//                 }
//             }
//         }
//
//
//         Debug.Log("OnPostProcessBuild finish : " + strOutputPath);
//     }
// }