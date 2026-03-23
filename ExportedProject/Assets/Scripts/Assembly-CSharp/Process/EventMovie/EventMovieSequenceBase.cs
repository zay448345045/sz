using System.Diagnostics;
using DB;
using MAI2.Util;
using Manager;
using Monitor.EventMovie;

namespace Process.EventMovie
{
	public class EventMovieSequenceBase
	{
		protected enum ProcessState : byte
		{
			Init = 0,
			StartWait = 1,
			Start = 2,
			ActionInMovie = 3,
			EndWait = 4,
			End = 5,
			PopupWindowWait = 6,
			PopupWindowIn = 7,
			PopupWindow = 8,
			PopupWindowOut = 9,
			Release = 10,
			Released = 11
		}

		public class SequenceInitializeArguments
		{
			public ProcessDataContainer _container;

			public EventMovieProcess _process;

			public EventMovieMonitor[] _monitors;

			public MovieController _gameMovie;

			public EventMovieProcess.ConstructorArguments _constructorArguments;
		}

		protected EventMovieProcess _process;

		protected EventMovieMonitor[] _monitors;

		protected ProcessDataContainer _container;

		protected ProcessState _state;

		protected MovieController _gameMovie;

		protected readonly Stopwatch _stopwatch = new Stopwatch();

		protected InputManager.TouchPanelArea[][] _pauseActionCommand;

		protected int[] _pauseActionCurrentStep;

		protected readonly Stopwatch _pauseActionStopwatch = new Stopwatch();

		protected EventMovieProcess.ConstructorArguments _constructorArguments;

		protected bool[] _isPlaying;

		protected void ChangeState(ProcessState processState)
		{
			_state = processState;
		}

		public virtual void Initialize(SequenceInitializeArguments initializeArguments)
		{
			_container = initializeArguments._container;
			_process = initializeArguments._process;
			_monitors = initializeArguments._monitors;
			_gameMovie = initializeArguments._gameMovie;
			_constructorArguments = initializeArguments._constructorArguments;
			_state = ProcessState.Init;
			_stopwatch.Stop();
			_stopwatch.Reset();
			_pauseActionStopwatch.Stop();
			_pauseActionStopwatch.Reset();
			_isPlaying = new bool[2];
			switch (_constructorArguments._playMonitorType)
			{
			case EventMovieProcess.PlayMonitorType.None:
				_isPlaying[0] = false;
				_isPlaying[1] = false;
				break;
			case EventMovieProcess.PlayMonitorType.Left:
				_isPlaying[0] = true;
				_isPlaying[1] = false;
				break;
			case EventMovieProcess.PlayMonitorType.Right:
				_isPlaying[0] = false;
				_isPlaying[1] = true;
				break;
			case EventMovieProcess.PlayMonitorType.Both:
				_isPlaying[0] = true;
				_isPlaying[1] = true;
				break;
			}
		}

		public virtual void Update()
		{
			switch (_state)
			{
			case ProcessState.Init:
				UpdateProcessState_Init();
				break;
			case ProcessState.StartWait:
				UpdateProcessState_StartWait();
				break;
			case ProcessState.Start:
				UpdateProcessState_Start();
				break;
			case ProcessState.ActionInMovie:
				UpdateProcessState_ActionInMovie();
				break;
			case ProcessState.EndWait:
				UpdateProcessState_EndWait();
				break;
			case ProcessState.End:
				UpdateProcessState_End();
				break;
			case ProcessState.PopupWindowWait:
				UpdateProcessState_PopupWindowWait();
				break;
			case ProcessState.PopupWindowIn:
				UpdateProcessState_PopupWindowIn();
				break;
			case ProcessState.PopupWindow:
				UpdateProcessState_PopupWindow();
				break;
			case ProcessState.PopupWindowOut:
				UpdateProcessState_PopWindowOut();
				break;
			case ProcessState.Release:
				UpdateProcessState_Release();
				break;
			case ProcessState.Released:
				UpdateProcessState_Released();
				break;
			}
		}

		public virtual void Release()
		{
		}

		protected virtual void UpdateProcessState_Init()
		{
			if (!SoundManager.IsMusicPrepare() || !_gameMovie.IsMoviePrepare(0))
			{
				return;
			}
			_container.processManager.NotificationFadeIn();
			for (int i = 0; i < 2; i++)
			{
				if (!_isPlaying[i])
				{
					_monitors[i].SetBlurActive(true);
					if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
					{
						_container.processManager.EnqueueMessage(i, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
					}
				}
			}
			_stopwatch.Restart();
			for (int j = 0; j < _monitors.Length; j++)
			{
				_monitors[j].SetMovieSize(_gameMovie.GetMovieHeight(0), _gameMovie.GetMovieWidth(0));
			}
			_state = ProcessState.StartWait;
		}

		protected virtual void UpdateProcessState_StartWait()
		{
			if (_stopwatch.ElapsedMilliseconds > 1000)
			{
				_gameMovie.Play(0);
				SoundManager.StartMusic();
				_stopwatch.Restart();
				_state = ProcessState.Start;
			}
		}

		protected virtual void UpdateProcessState_Start()
		{
			_state = ProcessState.EndWait;
		}

		protected virtual void UpdateProcessState_ActionInMovie()
		{
			_state = ProcessState.EndWait;
		}

		protected virtual void UpdateProcessState_EndWait()
		{
			if (_gameMovie.IsEnd(0))
			{
				_state = ProcessState.End;
			}
		}

		protected virtual void UpdateProcessState_End()
		{
			_gameMovie.Stop(0);
			SoundManager.StopMusic();
			if (_constructorArguments._windowParam != null)
			{
				_state = ProcessState.PopupWindowWait;
				_stopwatch.Restart();
			}
			else
			{
				_state = ProcessState.Release;
			}
		}

		protected virtual void UpdateProcessState_PopupWindowWait()
		{
			if (_stopwatch.ElapsedMilliseconds <= 500)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				if (_isPlaying[i])
				{
					_container.processManager.EnqueueMessage(i, WindowMessageID.DummyMessageAfterEventMovie, _constructorArguments._windowParam);
				}
			}
			_stopwatch.Restart();
			_state = ProcessState.PopupWindowIn;
		}

		protected virtual void UpdateProcessState_PopupWindowIn()
		{
			for (int i = 0; i < 2; i++)
			{
				if (_isPlaying[i])
				{
					_state = ProcessState.PopupWindow;
				}
			}
		}

		protected virtual void UpdateProcessState_PopupWindow()
		{
			bool flag = false;
			if (_stopwatch.ElapsedMilliseconds > 5000)
			{
				flag = true;
				_stopwatch.Stop();
				_state = ProcessState.PopupWindowOut;
			}
			if (flag)
			{
				_container.processManager.CloseWindow(0);
				_container.processManager.CloseWindow(1);
			}
		}

		protected virtual void UpdateProcessState_PopWindowOut()
		{
			bool flag = false;
			for (int i = 0; i < 2; i++)
			{
				if (_isPlaying[i] && !_container.processManager.IsOpening(i, _constructorArguments._windowParam.positionID))
				{
					flag = true;
				}
			}
			if (flag)
			{
				_state = ProcessState.Release;
			}
		}

		protected virtual void UpdateProcessState_Release()
		{
			_container.processManager.SetVisibleTimers(false);
			if (_constructorArguments._returnProcessType == EventMovieProcess.ReturnProcessType.RegionalSelectProcess)
			{
				_container.processManager.AddProcess(new FadeProcess(_container, _process, new RegionalSelectProcess(_container), FadeProcess.FadeType.Type3), 50);
			}
			_state = ProcessState.Released;
		}

		protected virtual void UpdateProcessState_Released()
		{
		}
	}
}
