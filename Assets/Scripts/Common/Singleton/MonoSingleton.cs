using UnityEngine;

public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
	private static T mInstance = null;

	public static T Instance
    {
        get
        {
			if (mInstance == null)
            {
            	mInstance = GameObject.FindObjectOfType(typeof(T)) as T;
                if (mInstance == null)
                {
                    GameObject go = new GameObject("_" + typeof(T).Name);
                    mInstance = go.AddComponent<T>();
                    GameObject.DontDestroyOnLoad(go);
                    //GameObject parent = GameObject.Find("Boot");
                    //if (parent == null)
                    //{
                    //    parent = new GameObject("Boot");
                    //    GameObject.DontDestroyOnLoad(parent);
                    //}
                    //if (parent != null)
                    //{
                    //    go.transform.parent = parent.transform;
                    //}
                }
            }

            return mInstance;
        }
    }


    private void Awake()
    {
        if (mInstance == null)
        {
            mInstance = this as T;
        }

        //DontDestroyOnLoad(gameObject);
    }
 

    public void DestroySelf()
    {
        Dispose();
        MonoSingleton<T>.mInstance = null;
        UnityEngine.Object.Destroy(gameObject);
    }

    public virtual void Dispose()
    {

    }

}