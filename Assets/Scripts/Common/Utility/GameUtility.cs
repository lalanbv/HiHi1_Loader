using UnityEngine;
using System.IO;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System.Globalization;
using TMPro;
using UnityEngine.UI;
using System.Text.RegularExpressions;
using System.Text;
using System.Security.Cryptography;

public static class GameUtilityExtendFunc
{
    public static void Reset(this Transform trans, bool isWorld = false)
    {
        if (isWorld)
        {
            trans.position = Vector3.zero;
            trans.rotation = Quaternion.identity;
        }
        else
        {
            trans.localPosition = Vector3.zero;
            trans.localRotation = Quaternion.identity;
        }

        trans.localScale = Vector3.one;
    }
}

/// <summary>
/// added by wsh @ 2017.12.25
/// 功能：通用静态方法
/// </summary>
public class GameUtility
{
    static long TicksInOneSecond = 10000000; // 每秒的纳秒数  

    public static double MathTickDValue(long nt1, long nt2)
    {
        return Mathf.Abs(nt1 - nt2) / (double)TicksInOneSecond;
    }

    public static float MathTickFValue(long nt1, long nt2)
    {
        return Mathf.Abs(nt1 - nt2) / (float)TicksInOneSecond;
    }

    //--------------------------------------------------------

    private static StringBuilder m_strLogTemp = new StringBuilder();

    public static void LogList(List<long> list)
    {
        LogList(list, ref m_strLogTemp);
        Debug.Log(m_strLogTemp);
        m_strLogTemp.Clear();
    }

    public static void LogList(List<string> list)
    {
        LogList(list, ref m_strLogTemp);
        Debug.Log(m_strLogTemp);
        m_strLogTemp.Clear();
    }

    public static void LogList(List<long> list, ref StringBuilder strBuilder)
    {
        if (list != null && list.Count > 0)
        {
            int nCount = list.Count;
            for (int i = 0; i < nCount; i++)
            {
                strBuilder.Append(list[i]);
                strBuilder.Append(" , ");
            }
        }
    }

    public static void LogList(List<string> list, ref StringBuilder strBuilder)
    {
        if (list != null && list.Count > 0)
        {
            int nCount = list.Count;
            for (int i = 0; i < nCount; i++)
            {
                strBuilder.Append(list[i]);
                strBuilder.Append(" , ");
            }
        }
    }

    public static Vector2 SetAndResizeTMPTextWithImage(TMP_Text txt, Image pic, string strData, float nFixedWidth)
    {
        txt.text = strData;
        var rcTrans = pic.rectTransform;
        var size = rcTrans.sizeDelta;
        size.x = txt.preferredWidth + nFixedWidth;
        rcTrans.sizeDelta = size;

        return size;
    }

    public static void CreateFolderByFilePath(string strFullPath)
    {
        strFullPath = strFullPath.Replace("\\", "/");
        int nLastIndex = strFullPath.LastIndexOf('/');
        string strFolder = strFullPath.Substring(0, nLastIndex);
        if (!Directory.Exists(strFolder))
        {
            Directory.CreateDirectory(strFolder);
        }
    }


    ////private static List<string> m_listEmoji = new List<string>();
    //public static string CutString(string strWord, int nLen)
    //{
    //    return strWord;
    //    if (nLen > 0)
    //    {
    //        //m_listEmoji.Clear();

    //        //int nri = 0;
    //        //while (true)
    //        //{
    //        //    int nEmojiBegin = strWord.IndexOf("<sprite name");
    //        //    if (nEmojiBegin == -1)
    //        //    {
    //        //        break;
    //        //    }
    //        //    if (nEmojiBegin != -1)
    //        //    {
    //        //        int nEmojiEnd = strWord.IndexOf("\">", nEmojiBegin);
    //        //        if (nEmojiEnd == -1)
    //        //        {
    //        //            break;
    //        //        }
    //        //        nEmojiEnd += 2;

    //        //        string strKeyWord = strWord.Substring(nEmojiBegin, nEmojiEnd - nEmojiBegin);
    //        //        m_listEmoji.Add(strKeyWord);

    //        //        strWord = strWord.Insert(nEmojiBegin, "[*" + nri + "*]");
    //        //    }
    //        //}


    //        var arrChars = strWord.ToCharArray();
    //        int nCount = arrChars.Length;
    //        float nWordCount = 0;
    //        int nIndex = 0;
    //        for (; nIndex < nCount; nIndex++)
    //        {
    //            int nValue = arrChars[nIndex];
    //            if ((nValue >= 48 && nValue <= 57) || (nValue >= 97 && nValue <= 122))
    //            {
    //                nWordCount += 0.5f;
    //            }
    //            else
    //            {
    //                nWordCount += 1;
    //            }
    //            if (nWordCount > nLen)
    //            {
    //                break;
    //            }
    //        }

    //        if (nWordCount > nLen)
    //        {
    //            strWord = strWord.Substring(0, nIndex);
    //            strWord += "...";
    //        }
    //    }
    //    return strWord;
    //}


    /// <summary>
    /// 判断手指是否点击UI，用于UI遮挡
    /// </summary>
    public static bool IsPointerOverGameObject()
    {
#if UNITY_EDITOR
        return EventSystem.current.IsPointerOverGameObject();
#elif UNITY_ANDROID || UNITY_IOS
        return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
#else
        return EventSystem.current.IsPointerOverGameObject();
#endif
    }

    private static long YI = 100000000;
    private static long QW = 10000000;
    private static long BW = 1000000;
    private static long SW = 100000;

    public static string FormatNumWithUnit(long nValue)
    {
        bool isOver = nValue >= YI;
        if (isOver)
        {
            // 计算亿位数字  
            long billion = nValue / YI;
            // 计算千万位数字  
            long hundred_million = (nValue % YI) / QW;
            // 计算百万位数字  
            long million = (nValue % QW) / BW;
            // 计算十万位数字  
            long hundred_thousand = (nValue % BW) / SW;
            return billion + "." + hundred_million.ToString() + million.ToString() + hundred_thousand.ToString() + "亿";
        }

        isOver = nValue > 10000;
        if (isOver)
        {
            // 计算万位数字  
            long ten_thousand = nValue / 10000;
            // 计算千位数字  
            long thousand = (nValue % 10000) / 1000;
            return ten_thousand + "." + thousand + "万";
        }

        return nValue.ToString();
    }

    public static string FormatNumWith3D(long nValue)
    {
        string result = nValue.ToString();
        int nLen = result.Length;
        int nRef = 0;
        for (int i = nLen - 1; i > 0; i--)
        {
            nRef++;
            if (nRef == 3)
            {
                result = result.Insert(i, ",");
                nRef = 0;
            }
        }

        return result;
    }

    public static string FormatTimeCountDown(float nTimeCount)
    {
        int nMin = (int)(nTimeCount / 60.0f);
        int nSex = (int)(nTimeCount - nMin * 60);
        return nMin.ToString("00") + ":" + nSex.ToString("00");
    }


    public static bool EqualsSimpleString(string str1, string str2)
    {
        //if (str1.Length != str2.Length)
        //{
        //    return false;
        //}
        string strc1 = Regex.Replace(str1, @"[^a-zA-Z0-9\u4e00-\u9fa5\s]", "");
        string strc2 = Regex.Replace(str2, @"[^a-zA-Z0-9\u4e00-\u9fa5\s]", "");

        strc1 = TransEnterCode(strc1);
        strc2 = TransEnterCode(strc2);

        strc1 = strc1.Replace(" ", "");
        strc2 = strc2.Replace(" ", "");

        return strc1.Equals(strc2);
    }

    public static string TransUTF82Unicode(string strInput)
    {
        try
        {
            int nSaveRef = 0;
            int nRef = 0;
            for (int i = 0; i < strInput.Length; i++)
            {
                UnicodeCategory uc = char.GetUnicodeCategory(strInput[i]);
                //Debug.Log(uc + "  - " + i);
                if (uc == UnicodeCategory.Surrogate)
                {
                    int ch = char.ConvertToUtf32(strInput, i);
                    string strKeyWord = ch.ToString("X6").ToLower();
                    nSaveRef = 0;
                    while (true)
                    {
                        if (strKeyWord[0] == '0')
                        {
                            strKeyWord = strKeyWord.Remove(0, 1);
                        }
                        else
                        {
                            break;
                        }

                        nSaveRef++;
                        if (nSaveRef > 20)
                        {
                            Debug.LogError("out times");
                            break;
                        }
                    }

                    strInput = strInput.Remove(i, 2);
                    //string strWord = "♢ <sprite name=\"" + strKeyWord + "\">";
                    string strWord = "♢";
                    if (nRef > 1)
                    {
                        strWord = "-" + strWord;
                    }

                    strInput = strInput.Insert(i, strWord);
                    i--;

                    nRef++;
                }
                else
                {
                    nRef = 0;
                }
            }
        }
        catch
        {
        }

        strInput = strInput.Replace(".", "");
        return TransEnterCode(strInput);
    }

    private static StringBuilder sb = new StringBuilder();

    public static string TransEnterCode(string strInput)
    {
        strInput = strInput.Replace('\r', ' ');
        strInput = strInput.Replace('\n', ' ');
        return strInput;
    }

    public static string HourTimeConvertStr(int hours, string strTitle = null, string strHead = null, string strText = null, string strEnd = null)
    {
        sb.Clear();
        if (strTitle != null)
        {
            sb.Append(strTitle);
        }

        if (strText != null)
        {
            sb.Append(strText);
        }

        if (strHead != null)
        {
            sb.Append(strHead);
        }

        if (hours >= 24)
        {
            int day = Mathf.Min(Mathf.FloorToInt(hours / 24), 90);
            int hour = hours % 24;
            sb.Append(day.ToString());
            sb.Append("天");
            if (hour > 0 && day != 90)
            {
                sb.Append(hour.ToString());
                sb.Append("小时");
            }
        }
        else
        {
            sb.Append(Mathf.Max(1, hours).ToString());
            sb.Append("小时");
        }

        if (strEnd != null)
        {
            sb.Append(strEnd);
        }

        return sb.ToString();
    }

    /// <summary>
    /// 将总秒数格式化为“XX天XX小时XX分钟XX秒”字符串形式，
    /// 支持控制各时间单位是否显示、是否显示零值、是否补零。
    /// </summary>
    /// <param name="totalSeconds">总秒数（建议 >= 0）</param>
    /// <param name="showZeroValues">是否显示值为0的时间单位（如“0天”）</param>
    /// <param name="padWithZero">是否对数值补零（如“05小时”）</param>
    /// <returns>格式化后的时间字符串</returns>
    public static string SecondsToTimeStr(
        long totalSeconds,
        bool showZeroValues = false,
        bool padWithZero = false)
    {
        sb.Clear();
        if (totalSeconds <= 0)
        {
            totalSeconds = 0;
        }

        // 计算各个时间单位
        long days = totalSeconds / 86400;
        long hours = (totalSeconds % 86400) / 3600;
        long minutes = (totalSeconds % 3600) / 60;
        long seconds = totalSeconds % 60;

        // 限制天数最大值
        days = Mathf.Min((int)days, 90);

        // 格式化辅助函数（本地函数）
        string FormatNumber(long value) => padWithZero ? value.ToString("D2") : value.ToString();

        // 天
        if (days > 0 || (showZeroValues && days == 0))
        {
            sb.Append(FormatNumber(days)).Append("天");
        }

        // 小时
        if (hours > 0 || (showZeroValues && hours == 0))
        {
            // 注意：如果启用了 showZeroValues，但前面已有输出（如“1天”），一般不需要显示“0小时”
            // 但为了灵活性，我们允许：只要启用了 showZeroValues 且 showHours，就显示零小时
            // 若你希望“只有前面没输出时才显示零”，可加 !anyAppended —— 这里按完全控制逻辑，去掉该限制
            sb.Append(FormatNumber(hours)).Append("小时");
        }

        // 分钟
        if (minutes > 0 || (showZeroValues && minutes == 0))
        {
            sb.Append(FormatNumber(minutes)).Append("分钟");
        }

        // 秒
        if (seconds > 0 || (showZeroValues && seconds == 0))
        {
            sb.Append(FormatNumber(seconds)).Append("秒");
        }

        return sb.ToString();
    }

    //-------------------------------------------
    private static MD5 m_MD5 = null;

    private static MD5 MD5Instance
    {
        get
        {
            if (m_MD5 == null)
            {
                m_MD5 = MD5.Create();
            }

            return m_MD5;
        }
    }

    public static string MathMD5(string str)
    {
        byte[] buffer = Encoding.UTF8.GetBytes(str);
        return MathMD5(buffer);
    }

    public static string MathMD5(byte[] buffer)
    {
        byte[] md5Bytes = MD5Instance.ComputeHash(buffer);
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < md5Bytes.Length; i++)
        {
            sb.Append(md5Bytes[i].ToString("x2")); //X2时，生成字母大写MD5
        }

        string strResult = sb.ToString();
        strResult = strResult.Replace("\\", "[*]");
        strResult = strResult.Replace("/", "[#]");
        return strResult;
    }
}