using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Monitor.AdvertiseCommercial;
using UnityEngine;

namespace Process.AdvertiseCommercial
{
	public class AdvertiseCommercialProcess : ProcessBase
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

		private AdvertiseCommercialMonitor[] _monitors;

		private ProcessState _state;

		private static int _infoPlayCount;

		private MovieController _gameMovie;

		private bool _isGotoEntry;

		private bool _isMusicEnable;

		private readonly Stopwatch _startWait = new Stopwatch();

		private readonly Stopwatch _prepareTimeoutWait = new Stopwatch();

		private readonly Stopwatch _totalTimeoutWait = new Stopwatch();

		private const int StartWaitTime = 1000;

		private const int PrepareTimeoutTime = 3000;

		private const int TotalTimeoutTime = 300000;

		private readonly List<InformationData> _infoList = new List<InformationData>();

		public AdvertiseCommercialProcess(ProcessDataContainer dataContainer)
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
			GameObject prefs = Resources.Load<GameObject>("Process/AdvertiseCommercial/AdvertiseCommercialProcess");
			_monitors = new AdvertiseCommercialMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<AdvertiseCommercialMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<AdvertiseCommercialMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].Initialize(i, true);
			}
			_isGotoEntry = false;
			_isMusicEnable = false;
			foreach (KeyValuePair<int, InformationData> item in from x in Singleton<DataManager>.Instance.GetInformations().Where(delegate(KeyValuePair<int, InformationData> x)
				{
					KeyValuePair<int, InformationData> keyValuePair = x;
					return keyValuePair.Value.infoKind == InformationKind.Movie;
				})
				select (x))
			{
				if (!item.Value.disable && Singleton<EventManager>.Instance.IsOpenEvent(item.Value.eventName.id))
				{
					_infoList.Add(item.Value);
				}
			}
			if (_infoList.Count > 0)
			{
				int index = _infoPlayCount % _infoList.Count;
				string path = _infoList[index].fileName.path;
				string filePath = path.Replace(".dat", "") ?? "";
				float num2 = (float)SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.AdvVol.GetVolume() / 100f;
				_gameMovie = Object.Instantiate(CommonPrefab.GetMovieCtrlObject());
				_gameMovie.CreateMoviePlayer(1);
				for (int num = 0; num < _monitors.Length; num++)
				{
					_monitors[num].SetMovieMaterial(_gameMovie.GetMaterial(0));
				}
				if (_gameMovie.SetCommercialMovieFile(0, path))
				{
					_prepareTimeoutWait.Reset();
					_prepareTimeoutWait.Start();
					_isMusicEnable = SoundManager.MusicPrepareForFileName(filePath);
				}
				else
				{
					_state = ProcessState.Release;
				}
				_infoPlayCount = (_infoPlayCount + 1) % _infoList.Count;
				_totalTimeoutWait.Reset();
				_totalTimeoutWait.Start();
			}
			else
			{
				_infoPlayCount = 0;
				_state = ProcessState.Release;
			}
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			CheckGotoEntry();
			CheckTotalTimeOut();
			switch (_state)
			{
			case ProcessState.Init:
				if (IsMusicPrepare() && _gameMovie.IsMoviePrepare(0))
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
				else if (_prepareTimeoutWait.ElapsedMilliseconds > 3000)
				{
					_state = ProcessState.End;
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
				if (_isGotoEntry)
				{
					_state = ProcessState.End;
				}
				else if (IsEndMusic() && _gameMovie.IsEnd(0))
				{
					_state = ProcessState.End;
				}
				break;
			case ProcessState.End:
				if (_isMusicEnable)
				{
					SoundManager.StopMusic();
				}
				_gameMovie.Stop(0);
				_state = ProcessState.Release;
				break;
			case ProcessState.Release:
				_state = ProcessState.Released;
				if (_isGotoEntry)
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new EntryProcess(container)), 50);
					break;
				}
				if (_infoList.Count != 0)
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new AdvertiseProcess(container)), 50);
					break;
				}
				container.processManager.AddProcess(new AdvertiseProcess(container), 50);
				container.processManager.ReleaseProcess(this);
				break;
			case ProcessState.Released:
				break;
			}
		}

		private void CheckGotoEntry()
		{
			if (AdvertiseProcess.IsGotoEntry())
			{
				_isGotoEntry = true;
			}
		}

		private void CheckTotalTimeOut()
		{
			if (_totalTimeoutWait.ElapsedMilliseconds > 300000 && (int)_state < 3)
			{
				_state = ProcessState.End;
			}
		}

		protected override void UpdateInput(int monitorId)
		{
		}

		public override void OnLateUpdate()
		{
		}

		private bool IsMusicPrepare()
		{
			if (_isMusicEnable)
			{
				return SoundManager.IsMusicPrepare();
			}
			return true;
		}

		private bool IsEndMusic()
		{
			if (_isMusicEnable)
			{
				return SoundManager.IsEndMusic();
			}
			return true;
		}
	}
}
