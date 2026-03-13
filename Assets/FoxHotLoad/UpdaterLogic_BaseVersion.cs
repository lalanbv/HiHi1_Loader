using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public partial class UpdaterLogic : Singleton<UpdaterLogic>
{
    /// <summary>
    /// 同步内外包版本号。 如果是更新的情况，删除下载记录
    /// </summary>
    private IEnumerator EqualsVersion()
    {
        bool hasError = false;

        string strInVersion = (string)Application.version;
        Debug.Log("Update : In Version : " + strInVersion);

        // 外部 版本号
        string strOutVersion = null;
        string strOutPackPath = Path.Combine(Application.persistentDataPath, "version");
        try
        {
            if (File.Exists(strOutPackPath))
            {
                strOutVersion = File.ReadAllText(strOutPackPath, System.Text.Encoding.UTF8);
                Debug.Log("Update : Out Version : " + strOutVersion);
            }
        }
        catch (System.Exception e)
        {
            hasError = true;
            Debug.LogError("UpdaterLogic EqualsVersion 1, Exception : " + e.Message);
        }
        if (hasError)
        {
            yield return UpdaterPipelineError.ReadVersion;
            yield break;
        }

        //如果版本号相同,不需要重新制作 本地版控
        if (strInVersion != strOutVersion)
        {
            try
            {
                //删除历史记录文件夹;
                string strPath = UpdaterUtil.NET_LIST_FOLDER;
                if (Directory.Exists(strPath))
                {
                    Directory.Delete(strPath, true);
                }
                strPath = UpdaterUtil.EXTEND_FILE_RES_FOLDER;
                if (Directory.Exists(strPath))
                {
                    Directory.Delete(strPath, true);
                }
                strPath = UpdaterUtil.EXTEND_FILE_VER_FOLDER;
                if (Directory.Exists(strPath))
                {
                    Directory.Delete(strPath, true);
                }
                strPath = UpdaterUtil.EXTEND_ASSET_LIST;
                if (File.Exists(strPath))
                {
                    File.Delete(strPath);
                }

                Debug.Log("Update : Clear History");
            }
            catch (System.Exception e)
            {
                Debug.LogError("UpdaterLogic EqualsVersion 2, Exception : " + e.Message);
                hasError = true;
            }
            if (hasError)
            {
                yield return UpdaterPipelineError.DeleteHistoryFiles;
                yield break;
            }

            try
            {
                // 覆盖版本号， 下次打开时候，不会重复这段逻辑
                if (File.Exists(strOutPackPath))
                {
                    File.Delete(strOutPackPath);
                }
                File.WriteAllText(strOutPackPath, strInVersion, System.Text.Encoding.UTF8);
                Debug.Log("Update : Write Version : " + strInVersion);
            }
            catch (System.Exception e)
            {
                Debug.LogError("UpdaterLogic EqualsVersion 3, Exception : " + e.Message);
                hasError = true;
            }
            if (hasError)
            {
                yield return UpdaterPipelineError.WriteVersion;
                yield break;
            }
        }
        yield return UpdaterPipelineError.Suc;
    }
}