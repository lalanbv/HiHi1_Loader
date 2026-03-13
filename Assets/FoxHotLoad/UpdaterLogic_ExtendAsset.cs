using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public partial class UpdaterLogic : Singleton<UpdaterLogic>
{
    private Dictionary<string, VFile> m_dicExtend = new Dictionary<string, VFile>();
    private VFolder m_folderExtend = null;

    public bool CheckIsExtendAsset(string strAssetName)
    {
        //if (strAssetName.Contains("bone"))
        //{
        //    int xx = 0;
        //    xx++;
        //}
        return m_dicExtend.ContainsKey(strAssetName);
    }

    /// <summary>
    /// 加载附加
    /// </summary>
    private void LoadExtend()
    {
        m_dicExtend.Clear();
        m_folderExtend = new VFolder("", null);

        if (File.Exists(UpdaterUtil.EXTEND_ASSET_LIST))
        {
            string strData = File.ReadAllText(UpdaterUtil.EXTEND_ASSET_LIST, System.Text.Encoding.UTF8);
            UpdaterUtil.LoadConfig(strData, null, ref m_dicExtend, ref m_folderExtend);    // 解析流程
        }

        // 还没有合并进入 主存档的内容们. 防中断操作
        string[] arrFiles = Directory.GetFiles(UpdaterUtil.EXTEND_FILE_VER_FOLDER, "*.*", SearchOption.TopDirectoryOnly);
        if (arrFiles == null || arrFiles.Length == 0)
        {
            return;
        }

        List<string> list = new List<string>(arrFiles);
        list.Sort();
        for (int i = 0; i < arrFiles.Length; i++)
        {
            Dictionary<string, VFile> dicPiece = new Dictionary<string, VFile>();
            VFolder folderPiece = new VFolder("", null);
            UpdaterUtil.LoadConfig(File.ReadAllText(arrFiles[i], System.Text.Encoding.UTF8)
                , null, ref dicPiece, ref folderPiece);    // 解析流程

            UpdaterUtil.ConverVersion(m_folderExtend, m_dicExtend, dicPiece);
        }

        //组装完成之后就是完整客户端文本了,直接保存一下
        try
        {
            UpdaterUtil.Save(m_folderExtend, UpdaterUtil.EXTEND_ASSET_LIST);

            for (int i = 0; i < arrFiles.Length; i++)
            {
                File.Delete(arrFiles[i]);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("UpdaterLogic LoadIncrement, file error : " + e);
        }
    }
}
