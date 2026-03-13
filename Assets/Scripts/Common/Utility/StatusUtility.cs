using UnityEngine;

public static class StatusUtility
{
    public static void ChangeScale(Transform tagTransform, Vector3 targetScale)
    {
        if (null == tagTransform)
        {
            return;
        }

        tagTransform.localScale = targetScale;
    }

    public static void ReleaseScale(Transform tagTransform, Vector3 targetScale)
    {
        if (null == tagTransform)
        {
            return;
        }

        tagTransform.localScale = targetScale;
    }
}