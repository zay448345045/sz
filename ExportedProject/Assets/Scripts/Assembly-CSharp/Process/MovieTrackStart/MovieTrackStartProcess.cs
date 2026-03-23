using System.Diagnostics;
using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.Party.Party;
using Monitor.MovieTrackStart;
using UnityEngine;

namespace Process.MovieTrackStart
{
	public class MovieTrackStartProcess : ProcessBase
	{
		private enum ProcessState : byte
		{
			Init = 0,
			StartWait = 1,
			Start = 2,
			End = 3,
			Release = 4,
			Released = 5
		}

		private enum MovieType
		{
			Music = 0,
			Max = 1
		}

		private MovieTrackStartMonitor[] _monitors;

		private ProcessState _state;

		private MovieController _gameMovie;

		private readonly Stopwatch _startWait = new Stopwatch();

		private const int StartWaitTime = 1000;

		public MovieTrackStartProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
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
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/MovieTrackStart/MovieTrackStartProcess");
			_monitors = new MovieTrackStartMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<MovieTrackStartMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<MovieTrackStartMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].Initialize(i, true);
			}
			_gameMovie = Object.Instantiate(CommonPrefab.GetMovieCtrlObject());
			_gameMovie.CreateMoviePlayer(1);
			for (int j = 0; j < _monitors.Length; j++)
			{
				_monitors[j].SetMovieMaterial(_gameMovie.GetMaterial(0));
			}
			_gameMovie.SetSpecialMovieFile(0, Singleton<SpecialRomManager>.Instance.GetMovieFileName(SpecialRomManager.MovieType.Left));
			for (int k = 0; k < _monitors.Length; k++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(k).IsEntry)
				{
					int num = GameManager.SelectMusicID[k];
					int num2 = GameManager.SelectDifficultyID[k];
					MusicData music = Singleton<DataManager>.Instance.GetMusic(num);
					int musicLevelID = (((uint)num2 > 4u) ? Singleton<DataManager>.Instance.GetMusic(num).notesData[0] : Singleton<DataManager>.Instance.GetMusic(num).notesData[num2]).musicLevelID;
					MessageMusicData messageMusicData = new MessageMusicData(container.assetManager.GetJacketTexture2D(music.jacketFile), music.name.str, music.utageKanjiName, music.utagePlayStyle, music.GetID(), num2, musicLevelID, GameManager.GetScoreKind(num), Singleton<DataManager>.Instance.IsLong(music.longMusic));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20002, k, messageMusicData));
				}
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50016, k));
			}
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30001));
			if (IsPartyPlay())
			{
				Party.Get().BeginPlay();
			}
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case ProcessState.Init:
				if (SoundManager.IsMusicPrepare() && _gameMovie.IsMoviePrepare(0))
				{
					container.processManager.NotificationFadeIn();
					_startWait.Reset();
					_startWait.Start();
					for (int i = 0; i < _monitors.Length; i++)
					{
						_monitors[i].SetMovieSize(_gameMovie.GetMovieHeight(0), _gameMovie.GetMovieWidth(0));
					}
					_state = ProcessState.StartWait;
				}
				break;
			case ProcessState.StartWait:
				if (_startWait.ElapsedMilliseconds > 1000)
				{
					_gameMovie.Play(0);
					SoundManager.StartMusic();
					_state = ProcessState.Start;
				}
				break;
			case ProcessState.Start:
				if (SoundManager.IsEndMusic() && _gameMovie.IsEnd(0))
				{
					_state = ProcessState.End;
				}
				break;
			case ProcessState.End:
				if (IsPartyPlay())
				{
					if (Party.Get().IsAllBeginPlay())
					{
						_state = ProcessState.Release;
						_gameMovie.Stop(0);
						SoundManager.StopMusic();
					}
				}
				else
				{
					_state = ProcessState.Release;
					_gameMovie.Stop(0);
					SoundManager.StopMusic();
				}
				_state = ProcessState.Release;
				break;
			case ProcessState.Release:
				_state = ProcessState.Released;
				container.processManager.AddProcess(new FadeProcess(container, this, new GameProcess(container), FadeProcess.FadeType.Type3), 50);
				container.processManager.SetVisibleTimers(false);
				break;
			case ProcessState.Released:
				break;
			}
		}

		protected override void UpdateInput(int monitorId)
		{
		}

		public override void OnLateUpdate()
		{
		}

		private bool IsPartyPlay()
		{
			IManager manager = Party.Get();
			if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.MachineGroupID != MachineGroupID.OFF && manager != null && manager.IsJoinAndActive())
			{
				return true;
			}
			return false;
		}
	}
}
