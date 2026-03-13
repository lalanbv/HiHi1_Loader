using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

public static class StringUtility
{
    public static bool BoolTryParseBy0A1(string str)
    {
        if (string.IsNullOrEmpty(str))
        {
            return false;
        }

        return !str.Equals("0");
    }

    public static long? LongTryParse(string str)
    {
        return long.TryParse(str, out long n) ? n : null;
    }

    public static float? FloatTryParse(string str)
    {
        return float.TryParse(str, out float n) ? n : null;
    }

    public static string GetGiftName(int m_nPresentID)
    {
#if platform_douyin
        switch (m_nPresentID)
        {
            case 2:
                return "仙女棒";
            case 3:
                return "能力药丸";
            case 4:
                return "甜甜圈";
            case 5:
                return "爱的爆炸";
            case 6:
                return "派对话筒";
            case 7:
                return "神秘空投";
            case 8:
                return "能量电池";
            case 9:
                return "魔法镜";
            default:
                return m_nPresentID.ToString();
        }
#elif platform_kuaishou
            switch (m_nPresentID)
                {
                    case 2:
                        return "助威火炬";
                    case 3:
                        return "火花";
                    case 4:
                        return "助威火箭";
                    case 5:
                        return "冲鸭";
                    case 6:
                        return "浪漫满屏";
                    case 7:
                        return "魔法相机";
                    case 8:
                        return "雪糕刺客";
                    case 9:
                        return "一叶知秋";
                    default:
                        return m_nPresentID.ToString();
                }
#else
        return null;
#endif
    }

    /// <summary>
    /// 处理搜索输入文本：去空格 + 英文转小写，并生成字符集
    /// 使用 out 参数返回结果，无返回值，无 LINQ，最小分配
    /// </summary>
    /// <param name="input">原始输入字符串</param>
    /// <param name="processedString">输出：处理后的字符串（无空格、英文小写）</param>
    /// <param name="charSet">输出：处理后字符串的字符集合</param>
    public static void ProcessSearchInput(string input, out string processedString, out HashSet<char> charSet)
    {
        processedString = input; // 默认值
        charSet = new HashSet<char>();

        if (string.IsNullOrEmpty(input))
        {
            return;
        }

        // 快速判断是否需要处理
        bool needProcess = false;
        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];
            if (c == ' ' || (c >= 'A' && c <= 'Z'))
            {
                needProcess = true;
                break;
            }
        }

        if (needProcess)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder(input.Length);
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (c == ' ') continue;
                if (c >= 'A' && c <= 'Z')
                {
                    sb.Append((char)(c + 32));
                }
                else
                {
                    sb.Append(c);
                }
            }

            processedString = sb.ToString();
        }
        else
        {
            processedString = input;
        }

        // 构建字符集
        for (int i = 0; i < processedString.Length; i++)
        {
            charSet.Add(processedString[i]);
        }
    }

    /// <summary>
    /// 获取桌面路径
    /// </summary>
    /// <returns>桌面路径</returns>
    public static string GetDesktopPath()
    {
        // 获取跨平台桌面路径
        return Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
    }

    #region 清理文件名

    public static string GetCleanFileName(string input)
    {
        input = GameUtility.TransUTF82Unicode(input);
        if (string.IsNullOrEmpty(input))
        {
            return "DefaultName"; // 如果输入为空，返回默认名称
        }

        // 定义非法字符（适用于 Windows、macOS 和 Linux）
        char[] invalidChars = Path.GetInvalidFileNameChars();

        // 移除非法字符
        foreach (char c in invalidChars)
        {
            input = input.Replace(c.ToString(), "");
        }

        // 移除表情符号（Unicode 表情范围）
        string emojiPattern = @"[\uD83C-\uDBFF\uDC00-\uDFFF]+";
        // 匹配 Unicode 表情符号的正则表达式
        input = Regex.Replace(input, emojiPattern, "");

        // 替换空格为下划线
        input = input.Replace(" ", "");

        // 去掉开头和结尾的点号或空格
        input = input.Trim('.', ' ');

        // 确保名称不为空
        if (string.IsNullOrEmpty(input))
        {
            input = "DefaultName";
        }

        return input;
    }

    // /// <summary>
    // /// 清理文件名，移除表情符号、空格和其他非法字符
    // /// </summary>
    // private string CleanFileName(string input)
    // {
    //     input = GameUtility.TransUTF82Unicode(input);
    //     if (string.IsNullOrEmpty(input))
    //     {
    //         return "DefaultName"; // 如果输入为空，返回默认名称
    //     }
    //
    //     // 定义非法字符（适用于 Windows、macOS 和 Linux）
    //     char[] invalidChars = Path.GetInvalidFileNameChars();
    //
    //     // 移除非法字符
    //     foreach (char c in invalidChars)
    //     {
    //         input = input.Replace(c.ToString(), "");
    //     }
    //
    //     // 移除表情符号（Unicode 表情范围）
    //     input = RemoveEmoji(input);
    //
    //     // 替换空格为下划线
    //     input = input.Replace(" ", "");
    //
    //     // 去掉开头和结尾的点号或空格
    //     input = input.Trim('.', ' ');
    //
    //     // 确保名称不为空
    //     if (string.IsNullOrEmpty(input))
    //     {
    //         input = "DefaultName";
    //     }
    //
    //     return input;
    // }
    //
    // /// <summary>
    // /// 移除表情符号（通过正则表达式）
    // /// </summary>
    // private string RemoveEmoji(string input)
    // {
    //     // 匹配 Unicode 表情符号的正则表达式
    //     string emojiPattern = @"[\uD83C-\uDBFF\uDC00-\uDFFF]+";
    //     return Regex.Replace(input, emojiPattern, "");
    // }

    #endregion
}