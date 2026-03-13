using System.Text;
using UnityEngine;

// PROJECT_DY_DMAU
// PROJECT_KS_DMAU

public class PlarformCommandLineArgsParseHelper
{
    public string StrToken = "test_1";
    public bool IsFullscreen = false;
    public int ScreenWidth = 1080;
    public int ScreenHight = 1920;
    public bool IsCloudGame = false;
    public bool IsMobile = false;

    private string[] m_arrArgs = null;

    public void Parse()
    {
        m_arrArgs = System.Environment.GetCommandLineArgs();
        if (m_arrArgs != null && m_arrArgs.Length > 0)
        {
            LogParams();
#if !UNITY_EDITOR
            ParseArgs();
#endif
        }
    }

#if platform_douyin
    private void ParseArgs()
    {
        int nCount = m_arrArgs.Length;
        for (int i = 0; i < nCount; i++)
        {
            string strArg1 = m_arrArgs[i];
            if (strArg1.StartsWith("-token"))
            {
                StrToken = strArg1.Remove(0, ("-token").Length + 1);
            }
            else if (strArg1.StartsWith("-screen-fullscreen"))
            {
                IsFullscreen = m_arrArgs[i + 1] == "1";
            }
            else if (strArg1.StartsWith("-screen-width"))
            {
                int.TryParse(m_arrArgs[i + 1], out ScreenWidth);
            }
            else if (strArg1.StartsWith("-screen-height"))
            {
                int.TryParse(m_arrArgs[i + 1], out ScreenHight);
            }
            else if (strArg1.StartsWith("-cloud-game"))
            {
                IsCloudGame = m_arrArgs[i + 1] == "1";
            }
            else if (strArg1.StartsWith("-mobile"))
            {
                IsMobile = m_arrArgs[i + 1] == "1";
            }
        }
    }

#elif platform_kuaishou
    private void ParseArgs()
    {
        int nCount = m_arrArgs.Length - 1;
        for (int i = 0; i < nCount; i++)
        {
            string strArg1 = m_arrArgs[i];
            string strArg2 = m_arrArgs[i + 1];

            if (strArg1.Equals("-c"))
            {
                StrToken = strArg2;
            }
            else if (strArg1.Equals("-pos"))
            {
                var rect = strArg2.Split(",");
                int.TryParse(rect[2], out ScreenWidth);
                int.TryParse(rect[3], out ScreenHight);
            }
        }
    }
#else
    private void ParseArgs()
    {
    }
#endif

    StringBuilder strBuilder = new StringBuilder();

    private void LogParams()
    {
        strBuilder.Clear();

        strBuilder.Append("GetCommandLineArgs : ");
        for (int i = 0; i < m_arrArgs.Length; i++)
        {
            strBuilder.Append(m_arrArgs[i]);
            strBuilder.Append("  ");
        }

        Debug.Log(strBuilder.ToString());
        strBuilder.Clear();
    }

    public void LogDetail()
    {
        strBuilder.Clear();
        strBuilder.AppendLine("----------------------Parse CommandLineArgs--------------");
        strBuilder.Append("StrToken ");
        strBuilder.Append(StrToken);
        strBuilder.AppendLine();

        strBuilder.Append("IsFullscreen ");
        strBuilder.Append(IsFullscreen);
        strBuilder.AppendLine();

        strBuilder.Append("ScreenWidth ");
        strBuilder.Append(ScreenWidth);
        strBuilder.AppendLine();

        strBuilder.Append("ScreenHight ");
        strBuilder.Append(ScreenHight);
        strBuilder.AppendLine();

        strBuilder.Append("IsCloudGame ");
        strBuilder.Append(IsCloudGame);
        strBuilder.AppendLine();

        strBuilder.Append("IsMobile ");
        strBuilder.Append(IsMobile);
        strBuilder.AppendLine();

        Debug.Log(strBuilder.ToString());
        strBuilder.Clear();
    }
}