/*
 * create by fox.黄文叶
 * time : 2021 09 29
 * des: MonoBehaviour对象池 only for GameObject对象
 * 
 *	MonoPool(T) 构造 需要指定 MonoBehaviour类型， 并且传入这个类型的prefab作为实例化的源
 *		
 *	GetOne	返回一个池内的对象，返回的对象是新实例化的，还是被回收的，取决的池内是否还有残留。
 *		GetOne(Transform)	父节点：如果传入了父节点，会优先使用传入的父节点，否则使用构造时的父节点参数。
 *
 *	FreeOne	回收一个对象，等待循环利用，如果被回收的对象不属于这个池，会报错。
 *
 *	FreeAll 回收所有对象
 *		FreeAll(true)	销毁所有对象，一般来说用不到才对。
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComponentPool<T> where T : Component
{
	private bool m_isAutoActive = false;			// 自动Active， 获取true，释放false

	// 注： 大量SetParent会导致性能降低
	private Transform m_transNewParent = null;		// 创建的时候 挂载到目标节点下作为子节点
	private Transform m_transFreeParent = null;		// 回收的时候 挂载到目标节点下作为子节点

	/// <summary>
	/// 构造初始化
	/// </summary>
	/// <param name="preObj">实例化对象Prefab</param>
	/// <param name="transNewParent">创建父节点</param>
	/// <param name="transFreeParent">销毁父节点</param>
	/// <param name="isAutoActive">自动Active</param>
	public ComponentPool(T preObj,
		Transform transNewParent = null,
		Transform transFreeParent = null,
		bool isAutoActive = false)
	{
		m_preObj = preObj;

		m_transNewParent = transNewParent;
		m_transFreeParent = transFreeParent;

		m_isAutoActive = isAutoActive;
	}

	private T m_preObj = null;
	private Queue<T> m_queueObjs = new Queue<T>();	// 池 被回收
	private List<T> m_listUsing = new List<T>();	// 池 使用中

	public List<T> ListData
	{
		get
		{
			return m_listUsing;
		}
	}


	public T GetOne()
	{
		return GetOne(null);
	}

	public T GetOne(Transform parent)
	{
		Transform transParent = parent;
		if (transParent == null)
		{
			transParent = m_transNewParent;
		}

		T result;
		if (m_queueObjs.Count > 0)
		{
			result = m_queueObjs.Dequeue();
			if (transParent != null && m_transFreeParent != null)
			{
				Transform trans = result.transform;
				trans.SetParent(transParent);
				trans.localPosition = Vector3.zero;
			}
		}
		else
		{
			if (transParent == null)
			{
				result = GameObject.Instantiate(m_preObj) as T;
			}
			else
			{
				result = GameObject.Instantiate(m_preObj, transParent, false) as T;
			}
		}

		if (m_isAutoActive)
		{
			result.gameObject.SetActive(true);
		}
		m_listUsing.Add(result);

		return result;
	}

	public void FreeOne(T obj)
	{
		if (m_listUsing.Contains(obj))
		{
			FreeLogicStep(obj);
			m_listUsing.Remove(obj);
		}
		else
		{
			Debug.LogError("MonoPool FreeOne, obj not belong this MonoPool?? " + obj.name);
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
			for (int i = 0; i < m_listUsing.Count; i++)
			{
				GameObject.Destroy(m_listUsing[i].gameObject);
			}
			foreach (var item in m_queueObjs)
			{
				GameObject.Destroy(item.gameObject);
			}
			m_queueObjs.Clear();
		}
		else
		{
			for (int i = 0; i < m_listUsing.Count; i++)
			{
				FreeLogicStep(m_listUsing[i]);
			}
		}
		m_listUsing.Clear();
	}

	private void FreeLogicStep(T obj)
	{
		if (m_isAutoActive)
		{
			obj.gameObject.SetActive(false);
		}
		if (m_transFreeParent != null)
		{
			if (obj.transform.parent != m_transFreeParent)
			{
				obj.transform.SetParent(m_transFreeParent);
			}
		}
		m_queueObjs.Enqueue(obj);
	}
}