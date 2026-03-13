/*
 * create by fox.黄文叶
 * time : 2021 09 29
 * des: 常规池,自己本体不做创建操作,等待外部抛进来后,才缓存
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NormalComponentPool<T> where T : Component
{
    private Queue<T> m_queueObjs = new Queue<T>();  // 池 被回收
    private List<T> m_listUsing = new List<T>();    // 池 使用中

    public int nCacheCount
    {
        get
        {
            return m_queueObjs.Count;
        }
    }

    public List<T> ListData
    {
        get
        {
            return m_listUsing;
        }
    }

    public NormalComponentPool()
    {
    }

    public T GetOne()
    {
        T result = default(T);
        if (m_queueObjs.Count > 0)
        {
            result = m_queueObjs.Dequeue();
            m_listUsing.Add(result);
        }
        return result;
    }

    public void FreeOne(T obj)
    {
        if (m_listUsing.Contains(obj))
        {
            AddToQueue(obj);
            m_listUsing.Remove(obj);
        }
        else
        {
            Debug.LogError("NormalPool FreeOne, obj not belong this pool?? ");
        }
    }

    /// <summary>
    ///  回收所有
    /// </summary>
    /// <param name="isDestory">true=删除所有对象， false=只回收,不删除</param>
    public void FreeAll(bool isDestory = false)
    {
        if (isDestory)
        {
            m_queueObjs.Clear();
        }
        else
        {
            for (int i = 0; i < m_listUsing.Count; i++)
            {
                AddToQueue(m_listUsing[i]);
            }
        }
        m_listUsing.Clear();
    }

    public void AddToQueue(T obj)
    {
        m_queueObjs.Enqueue(obj);
    }
}