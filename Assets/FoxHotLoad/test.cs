using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test : MonoBehaviour
{
    // Start is called before the first frame update
    IEnumerator Start()
    {
        IEnumerator itor = itorTest();

        while (itor.MoveNext())
        {
            Debug.Log((int)itor.Current);
            yield return null;
        }

        Debug.Log("----------");
        Debug.Log((int)itor.Current);
    }

    IEnumerator itorTest()
    {
        int y = 0;
        y++;
        yield return y;
        y++;
        yield return y;
        y++;
        yield return y;
        y++;
        yield return y;

        if (y == 4)
        {
            yield break;
        }

        int xx = 0;
        xx++;
    }

    //VersionLocalPart vfh = new VersionLocalPart();

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            //StartCoroutine(UpdaterLogic.Instance.ItorPipeline());
        }
    }

    private void CallError(UpdaterPipelineError error)
    {
        Debug.LogError(error);
    }

    public void TestDownLoad()
    {

    }
}
