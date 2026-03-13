using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;


[CreateAssetMenu(fileName = "PlatformSetting", menuName = "ScriptableObject/PlatformSetting")]
public class PlatformSettingScriptableObject : ScriptableObject
{
    [Header("工程名字")]
    [SerializeField]
    public string PROJECT_NAME = null;

    [Header("宏命令")]
    [SerializeField]
    public string DEFINE_SYMBOLS = null;

    [Space]
    [Header("Log系统的url")]
    [SerializeField]
    public string LOGSYS_URL = null;

    [Space]
    [Header("打点系统的url")]
    [SerializeField]
    public string POINTSYS_URL = null;

    [Space]
    [Header("版控文件url")]
    [SerializeField]
    public string CONFIG_URL = null;

    [Header("版控文件名")]
    [SerializeField]
    public string CONFIG_VERSION = null;

    [Space]
    [Header("右下角显示版本号")]
    [SerializeField]
    public string VERSION_CODE = null;

    [Space]
    [Header("对应的礼物ICON")]
    [SerializeField]
    public SpriteAtlas PLATFORM_ATLAS = null;
}