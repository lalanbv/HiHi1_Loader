/*
 * create by fox.黄文叶
 * time : 2021 08 19
 * des: 本地配置读写工具类
 */
/*
 * create by fox.黄文叶
 * time : 2021 08 19
 * des: 单个版本的 文件信息集合
 *		文件结构:
 *				d>ui			:文件夹开始
 *					yyy.u		:位于ui文件夹内的yyy文件
 *					d>common	:文件夹开始
 *						xxx.u	:位于ui/common 文件夹内的xxx文件
 *					<>			:文件夹结束
 *				<>				:ui文件夹结束
 */
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class UpdaterLogic : Singleton<UpdaterLogic>
{
    private Dictionary<string, VFile> m_dicLocal = new Dictionary<string, VFile>();
    private VFolder m_folderLocal = new VFolder("", null);

    private IEnumerator ItorLoadLocal()
    {
        IEnumerator itor = UpdaterUtil.ReadInPackText(UpdaterUtil.INPATH_ASSET_LIST);
        yield return itor;
        string strData = (string)itor.Current;
        UpdaterUtil.LoadConfig(strData, null, ref m_dicLocal, ref m_folderLocal);    // 解析流程
    }
}
