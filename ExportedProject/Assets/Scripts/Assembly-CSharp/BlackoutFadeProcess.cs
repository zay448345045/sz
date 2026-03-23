using System.Diagnostics;
using MAI2System;
using Manager;
using Process;
using UnityEngine;

public class BlackoutFadeProcess : ProcessBase
{
	public class ConstructorArguments
	{
		public bool _isReleaseCustomMaterial = true;

		public int _restartPleaseWaitID = -1;

		public float _startWaitTime;
	}

	protected enum FadeState
	{
		StartWait = 0,
		DoFadeOut = 1,
		FadeOutWait = 2,
		FadeOut = 3,
		DoFadeIn = 4,
		FadeIn = 5
	}

	protected enum CanvasTarget
	{
		Main = 0,
		Sub = 1,
		End = 2
	}

	private ConstructorArguments _arguments = new ConstructorArguments();

	private int _counter;

	protected GameObject[] fadeObject = new GameObject[2];

	protected GameObject[,] canvasObject = new GameObject[2, 2];

	protected Animator[,] animator = new Animator[2, 2];

	protected ProcessBase fromProcess;

	protected ProcessBase toProcess;

	protected FadeState state;

	protected bool isFading;

	protected bool isAddProcess;

	protected readonly Stopwatch _stopwatch = new Stopwatch();

	public BlackoutFadeProcess(ProcessDataContainer dataContainer, ProcessBase from)
		: base(dataContainer, ProcessType.FadeProcess)
	{
		fromProcess = from;
		toProcess = null;
	}

	public BlackoutFadeProcess(ProcessDataContainer dataContainer, ProcessBase from, ProcessBase to)
		: base(dataContainer, ProcessType.FadeProcess)
	{
		fromProcess = from;
		toProcess = to;
	}

	public BlackoutFadeProcess(ProcessDataContainer dataContainer, ProcessBase from, ProcessBase to, ConstructorArguments arguments)
		: base(dataContainer, ProcessType.FadeProcess)
	{
		fromProcess = from;
		toProcess = to;
		_arguments = arguments;
	}

	public override void OnAddProcess()
	{
	}

	public override void OnStart()
	{
		GameObject prefs = Resources.Load<GameObject>("Process/Fade/FadeProcess");
		fadeObject[0] = CreateInstanceAndSetParent(prefs, container.LeftMonitor);
		fadeObject[1] = CreateInstanceAndSetParent(prefs, container.RightMonitor);
		GameObject specialEffectPrefab = AssetManager.Instance().GetSpecialEffectPrefab("ChangeScreen_Blackout");
		GameObject prefs2 = specialEffectPrefab;
		for (int i = 0; i < 2; i++)
		{
			canvasObject[i, 0] = CreateInstanceAndSetParent(specialEffectPrefab, fadeObject[i].transform.Find("Canvas/Main"));
			canvasObject[i, 1] = CreateInstanceAndSetParent(prefs2, fadeObject[i].transform.Find("Canvas/Sub"));
			for (int j = 0; j < 2; j++)
			{
				animator[i, j] = canvasObject[i, j].GetComponent<Animator>();
			}
		}
		isFading = true;
		_stopwatch.Start();
	}

	public override void OnUpdate()
	{
	}

	public virtual void ProcessingProcess()
	{
		if (!isAddProcess)
		{
			if (fromProcess != null)
			{
				container.processManager.ReleaseProcess(fromProcess);
			}
			if (_arguments._isReleaseCustomMaterial)
			{
				CustomMaterial.RemoveAll();
			}
			SystemConfig.unloadUnusedAndGC();
			if (toProcess != null)
			{
				container.processManager.AddProcess(toProcess, 20);
			}
			isAddProcess = true;
		}
	}

	public override void OnLateUpdate()
	{
		if (!isFading)
		{
			return;
		}
		AnimatorStateInfo currentAnimatorStateInfo = animator[1, 0].GetCurrentAnimatorStateInfo(0);
		switch (state)
		{
		case FadeState.StartWait:
			if ((float)_stopwatch.ElapsedMilliseconds >= _arguments._startWaitTime)
			{
				state = FadeState.DoFadeOut;
			}
			break;
		case FadeState.DoFadeOut:
			if (3 < _counter)
			{
				for (int i = 0; i < 2; i++)
				{
					for (int j = 0; j < 2; j++)
					{
						animator[i, j].Play("In");
					}
				}
				_counter = 0;
				state = FadeState.FadeOutWait;
			}
			else
			{
				_counter++;
			}
			break;
		case FadeState.FadeOutWait:
			if (currentAnimatorStateInfo.IsName("In"))
			{
				state = FadeState.FadeOut;
			}
			break;
		case FadeState.FadeOut:
			if (currentAnimatorStateInfo.IsName("In"))
			{
				break;
			}
			if (_arguments._restartPleaseWaitID >= 0)
			{
				switch (_arguments._restartPleaseWaitID)
				{
				case 0:
					container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20005));
					break;
				case 1:
					container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20006));
					break;
				}
				_arguments._restartPleaseWaitID = -1;
			}
			ProcessingProcess();
			isFading = false;
			break;
		case FadeState.DoFadeIn:
			if (3 < _counter)
			{
				for (int k = 0; k < 2; k++)
				{
					for (int l = 0; l < 2; l++)
					{
						if (animator[k, l] != null)
						{
							animator[k, l].Play("Out");
						}
					}
				}
				_counter = 0;
				state = FadeState.FadeIn;
			}
			else
			{
				_counter++;
			}
			break;
		case FadeState.FadeIn:
			if (currentAnimatorStateInfo.IsName("Out") && currentAnimatorStateInfo.normalizedTime >= 1f)
			{
				ProcessingProcess();
				container.processManager.ReleaseProcess(this);
				isFading = false;
			}
			break;
		}
	}

	public virtual void StartFadeIn()
	{
		state = FadeState.DoFadeIn;
		isFading = true;
		_counter = 0;
	}

	public override void OnRelease()
	{
		for (int i = 0; i < 2; i++)
		{
			if (fadeObject[i] != null)
			{
				Object.Destroy(fadeObject[i]);
			}
		}
	}
}
