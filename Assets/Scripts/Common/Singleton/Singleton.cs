using System;
using UnityEngine;

public abstract class Singleton<T> where T : class, new()
{
    private static T m_instance;

    public static T Instance
    {
        get
        {
            if (m_instance == null)
            {
                m_instance = Activator.CreateInstance<T>();
            }

            return m_instance;
        }
    }

    public static void Release()
    {
        if (m_instance != null)
        {
            m_instance = (T)((object)null);
        }
    }
}