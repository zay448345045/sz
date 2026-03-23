using System;
using UnityEngine;

public class CriAtomServer : CriMonoBehaviour
{
	private static CriAtomServer _instance;

	public Action<bool> onApplicationPausePreProcess;

	public Action<bool> onApplicationPausePostProcess;

	public static CriAtomServer instance
	{
		get
		{
			CreateInstance();
			return _instance;
		}
	}

	public static void CreateInstance()
	{
		if (_instance == null)
		{
			CriWare.managerObject.AddComponent<CriAtomServer>();
		}
	}

	public static void DestroyInstance()
	{
		if (_instance != null)
		{
			UnityEngine.Object.Destroy(_instance);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if (_instance == null)
		{
			_instance = this;
		}
		else
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		if (_instance == this)
		{
			_instance = null;
		}
	}

	public override void CriInternalUpdate()
	{
	}

	public override void CriInternalLateUpdate()
	{
	}

	private void OnApplicationPause(bool appPause)
	{
		ProcessApplicationPause(appPause);
	}

	private void ProcessApplicationPause(bool appPause)
	{
		if (onApplicationPausePreProcess != null)
		{
			onApplicationPausePreProcess(appPause);
		}
		CriAtomPlugin.Pause(appPause);
		if (onApplicationPausePostProcess != null)
		{
			onApplicationPausePostProcess(appPause);
		}
	}
}
