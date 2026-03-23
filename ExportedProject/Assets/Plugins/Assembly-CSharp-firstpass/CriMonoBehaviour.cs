using System;
using UnityEngine;

public abstract class CriMonoBehaviour : MonoBehaviour
{
	public Guid guid;

	public CriMonoBehaviour()
	{
		guid = Guid.NewGuid();
	}

	protected virtual void Awake()
	{
		CriMonoBehaviourManager.instance.Register(this);
	}

	protected virtual void OnDestroy()
	{
		CriMonoBehaviourManager.UnRegister(this);
	}

	public abstract void CriInternalUpdate();

	public abstract void CriInternalLateUpdate();
}
