using System.Collections;
using UnityEngine;

public class GameMain : MonoBehaviour
{
    private static GameMain m_this = null;

    [SerializeField]
    public PlatformSettingScriptableObject m_PlatformSetting = null;

    public static GameMain Instance
    {
        get { return m_this; }
    }

    private void Awake()
    {
        m_this = this;
    }

    private IEnumerator Start()
    {
#if TikTokVPerformance
        // 接入 Tictock
        // 初始化
        TT.Reporter.PerformanceReporter.Init();
#endif

        // 关闭垂直同步
        QualitySettings.vSyncCount = 0;
        // 限制帧数 60
        Application.targetFrameRate = 60;
        yield return null;
    }
}