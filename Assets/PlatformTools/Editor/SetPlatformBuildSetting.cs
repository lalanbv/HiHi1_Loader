using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public class SetPlatformBuildSetting : EditorWindow
{
    [MenuItem("Build(New)/项目设置", false, 1)]
    public static void ShowWnd()
    {
        var wnd = EditorWindow.GetWindow<SetPlatformBuildSetting>();
        wnd.Init();
        wnd.Show();
    }

    private List<PlatformSettingScriptableObject> m_listPlatformSetting = new List<PlatformSettingScriptableObject>();

    public void Init()
    {
        string strPath = Path.Combine(Application.dataPath, "PlatformTools");
        string[] arrFiles = Directory.GetFiles(strPath, "*.asset", SearchOption.AllDirectories);
        for (int i = 0; i < arrFiles.Length; i++)
        {
            string strLocalPath = PathUtil.TransLocalPath(arrFiles[i]);

            var psso = AssetDatabase.LoadAssetAtPath<PlatformSettingScriptableObject>(strLocalPath);
            m_listPlatformSetting.Add(psso);
        }
    }

    private void OnGUI()
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("当前: (" + m_strProjectName + " : " + m_strDefineSymbols + ")");
        if (GUILayout.Button("refresh"))
        {
            RefreshCurrentSetting();
        }
        EditorGUILayout.EndHorizontal();

        for (int i = 0; i < m_listPlatformSetting.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("配置: " + m_listPlatformSetting[i].PROJECT_NAME);
            if (GUILayout.Button("Done"))
            {
                SetCurrentSetting(m_listPlatformSetting[i]);
            }
            EditorGUILayout.EndHorizontal();
        }
    }

    private string m_strDefineSymbols = null;
    private string m_strProjectName = null;

    private void RefreshCurrentSetting()
    {
        string[] arrDefines = null;
        PlayerSettings.GetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget.Standalone, out arrDefines);
        m_strDefineSymbols = arrDefines[0];

        m_strProjectName = PlayerSettings.productName;
    }

    private void SetCurrentSetting(PlatformSettingScriptableObject psso)
    {
        string[] arrDefines = new string[]
        {
            psso.DEFINE_SYMBOLS
        };
        PlayerSettings.productName = psso.PROJECT_NAME;
        PlayerSettings.SetScriptingDefineSymbols(UnityEditor.Build.NamedBuildTarget.Standalone, arrDefines);

        GameObject obj = GameObject.Find("_GameMain");
        GameMain main = obj.GetComponent<GameMain>();
        main.m_PlatformSetting = psso;
    }
}
