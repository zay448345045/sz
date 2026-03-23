using UnityEngine;

public class SpecialEffectObjBase : MonoBehaviour
{
	private int _monitorIndex;

	private bool _isEnd;

	private bool _isActive;

	public int MonitorIndex
	{
		get
		{
			return _monitorIndex;
		}
	}

	public bool IsEnd
	{
		get
		{
			return _isEnd;
		}
	}

	public bool IsActive
	{
		get
		{
			return _isActive;
		}
	}

	public virtual void Initialize()
	{
	}

	public virtual void SetMonitorIndex(int monitorIndex)
	{
		_monitorIndex = monitorIndex;
	}

	public virtual void SetActive(bool isActive)
	{
		_isActive = isActive;
	}

	public virtual void DeleteEffect()
	{
	}

	public virtual void SetIsEnd(bool isEnd)
	{
		_isEnd = isEnd;
	}
}
