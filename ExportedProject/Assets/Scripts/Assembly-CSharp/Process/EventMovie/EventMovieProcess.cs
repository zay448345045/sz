using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Monitor.EventMovie;
using UnityEngine;

namespace Process.EventMovie
{
	public class EventMovieProcess : ProcessBase
	{
		public class ConstructorArguments
		{
			public HiddenItemActionID _actionId;

			public string _movieFileName;

			public PlayMonitorType _playMonitorType;

			public ReturnProcessType _returnProcessType;

			public WindowParam _windowParam;

			public ConstructorArguments()
			{
				_actionId = HiddenItemActionID.None;
				_movieFileName = "";
				_playMonitorType = PlayMonitorType.None;
				_returnProcessType = ReturnProcessType.End;
				_windowParam = null;
			}
		}

		public enum MovieType
		{
			Music = 0,
			Max = 1
		}

		public enum PlayMonitorType
		{
			None = -1,
			Left = 0,
			Right = 1,
			Both = 2
		}

		public enum ReturnProcessType
		{
			RegionalSelectProcess = 0,
			End = 1
		}

		private EventMovieMonitor[] _monitors;

		private MovieController _gameMovie;

		private EventMovieSequenceBase _eventMovieComponent;

		private ConstructorArguments _constructorArguments;

		public EventMovieProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public EventMovieProcess(ProcessDataContainer dataContainer, ConstructorArguments arguments)
			: base(dataContainer)
		{
			_constructorArguments = arguments;
		}

		public override void OnAddProcess()
		{
		}

		public override void OnRelease()
		{
			if (_monitors != null)
			{
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (_monitors[i] != null)
					{
						Object.Destroy(_monitors[i].gameObject);
					}
				}
			}
			if (null != _gameMovie)
			{
				Object.Destroy(_gameMovie.gameObject);
			}
			_gameMovie = null;
			_eventMovieComponent.Release();
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/EventMovie/EventMovieProcess");
			_monitors = new EventMovieMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<EventMovieMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<EventMovieMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				_monitors[i].Initialize(i, true);
				if (userData.IsEntry)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30008, i, OptionAppealID.OFF));
				}
			}
			_gameMovie = Object.Instantiate(CommonPrefab.GetMovieCtrlObject());
			_gameMovie.CreateMoviePlayer(1);
			for (int j = 0; j < _monitors.Length; j++)
			{
				_monitors[j].SetMovieMaterial(_gameMovie.GetMaterial(0));
			}
			_gameMovie.SetSpecialMovieFile(0, _constructorArguments._movieFileName);
			SoundManager.MusicPrepareForFileName(Singleton<OptionDataManager>.Instance.GetSoundDataPath(_constructorArguments._movieFileName));
			if (_constructorArguments._actionId == HiddenItemActionID.PlayMovie_650001)
			{
				_eventMovieComponent = new EventMovieSequence_EventMovie650001();
			}
			else
			{
				_eventMovieComponent = new EventMovieSequenceBase();
			}
			if (_eventMovieComponent != null)
			{
				EventMovieSequenceBase.SequenceInitializeArguments sequenceInitializeArguments = new EventMovieSequenceBase.SequenceInitializeArguments();
				sequenceInitializeArguments._container = container;
				sequenceInitializeArguments._process = this;
				sequenceInitializeArguments._monitors = _monitors;
				sequenceInitializeArguments._gameMovie = _gameMovie;
				sequenceInitializeArguments._constructorArguments = _constructorArguments;
				_eventMovieComponent.Initialize(sequenceInitializeArguments);
			}
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			if (_eventMovieComponent != null)
			{
				_eventMovieComponent.Update();
			}
		}

		protected override void UpdateInput(int monitorId)
		{
		}

		public override void OnLateUpdate()
		{
		}
	}
}
