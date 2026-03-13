using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Cryptographer : Singleton<Cryptographer>
{
    private byte[] m_keys = null;
    private int m_nKeyLen = 0;

    public void Init(string password)
    {
        m_keys = Encoding.ASCII.GetBytes(password);
        m_nKeyLen = m_keys.Length;
    }


    private byte[] m_flag = new byte[] { (byte)7, (byte)7, (byte)8, (byte)2 };
    /// <summary>
    /// 解谜
    /// </summary>
    public void Decrypt(ref byte[] data)
    {
        int nLen = data.Length - m_flag.Length;
        System.Array.Resize(ref data, nLen);
        System.Array.Reverse(data, 0, nLen);

        for (int i = 0; i < data.Length; i++)
        {
            data[i] = (byte)(m_keys[i % m_nKeyLen] ^ data[i]);
        }
    }

#if UNITY_EDITOR

    /// <summary>
    /// 加密
    /// </summary>
    public void Encrypt(ref byte[] data)
    {
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = (byte)(data[i] ^ m_keys[i % m_nKeyLen]);
        }

        List<byte> list = new List<byte>(data);
        list.Reverse();
        list.AddRange(m_flag);

        data = list.ToArray();
    }

    public void EncryptFile(string strFile)
    {
        try
        {
            byte[] bytes = System.IO.File.ReadAllBytes(strFile);
            int nLen = bytes.Length - m_flag.Length;
            bool hasEncrypt = true;
            for (int i = nLen, j = 0; j < m_flag.Length; i++, j++)
            {
                if (bytes[i] != m_flag[j])
                {
                    hasEncrypt = false;
                    break;
                }
            }
            if (hasEncrypt)
            {
                return;
            }

            Encrypt(ref bytes);
            System.IO.File.WriteAllBytes(strFile, bytes);
        }
        catch (System.Exception e)
        {
            Debug.LogError(strFile + "   " + e.Message);
        }
    }

#endif
}