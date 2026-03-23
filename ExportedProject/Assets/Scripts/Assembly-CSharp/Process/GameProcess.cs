using System;
using System.Collections.Generic;
using System.Diagnostics;
using DB;
using IO;
using MAI2.Util;
using MAI2System;
using Manager;
using Manager.MaiStudio;
using Manager.Party.Party;
using Manager.UserDatas;
using Mecha;
using Monitor;
using PartyLink;
using UnityEngine;
using UnityEngine.Scripting;

namespace Process
{
	public class GameProcess : ProcessBase
	{
		private class DebugFeature
		{
			public bool _debugPause;

			public double _debugTimer;

			public bool _debugSlow;

			public int _debugSlowCounter;

			public readonly int[] _debugRepeatTimer;

			private GameProcess parent;

			public void SetSkip(bool isPause, float time)
			{
				NotesManager.StartPlay((int)time);
				NotesManager.Pause(_debugPause);
			}

			public void SetPause(bool isPause)
			{
				NotesManager.Pause(isPause);
			}

			public DebugFeature(GameProcess parent)
			{
				this.parent = parent;
			}

			public void DebugTimeSkip(int addMsec)
			{
				parent._gameMovie.Pause(0, true);
				SetPause(true);
				if (addMsec >= 0)
				{
					_debugTimer += addMsec;
				}
				else
				{
					_debugTimer = ((_debugTimer + (double)addMsec >= 0.0) ? (_debugTimer + (double)addMsec) : 0.0);
				}
				parent._gameMovie.SetSeekFrame(0, _debugTimer);
				SoundManager.SeekMusic((int)_debugTimer);
				GameMonitor[] monitors = parent._monitors;
				for (int i = 0; i < monitors.Length; i++)
				{
					monitors[i].Seek((int)_debugTimer);
				}
				int num = 91;
				SetSkip(_debugPause, (int)_debugTimer + num);
				if (!_debugPause)
				{
					SoundManager.PauseMusic(false);
					parent._gameMovie.Pause(0, false);
					SetPause(false);
				}
				else
				{
					parent._gameMovie.Pause(0, true);
				}
				parent.UpdateNotes();
			}
		}

		private enum GameSequence
		{
			Init = 0,
			Sync = 1,
			Start = 2,
			StartWait = 3,
			Play = 4,
			PlayEnd = 5,
			Result = 6,
			ResultEnd = 7,
			FinalWait = 8,
			Release = 9
		}

		private enum MovieType
		{
			Music = 0,
			Max = 1
		}

		private GameSequence _sequence;

		private GameMonitor[] _monitors;

		private MessageGamePlayData[] _playDatas;

		private MessageGamePlayData[] _prevPlayData;

		private Message[] _message;

		private bool _startMusic;

		private const int GamePlayWaitTime = 1000;

		public const int SoundPlayWaitTime = 91;

		private const int GameEndWaitTime = 6000;

		private const int GameTrackSkipWaitTime = 2250;

		private long WaitLastShotTiming = 3500L;

		private readonly Stopwatch _startWait = new Stopwatch();

		private readonly Stopwatch _endWait = new Stopwatch();

		private readonly Stopwatch _trackSkipWait = new Stopwatch();

		private MovieController _gameMovie;

		private PhotoManager _photoManager = new PhotoManager();

		private ClientPlayInfo _clientInfo = new ClientPlayInfo();

		private int _clientSendCount;

		private int[] _lastCombo = new int[2];

		private int[] _lastMiss = new int[2];

		private int[] _skipPhase = new int[2] { -1, -1 };

		private int[] _retryPhase = new int[2] { -1, -1 };

		private bool _isPauseGame;

		private bool _isStartGame;

		private int _gcCount;

		private DebugFeature debugFeature;

		public GameProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20050, true));
		}

		public override void OnStart()
		{
			SystemConfig.unloadUnusedAndGC();
			_gcCount = GC.CollectionCount(0);
			debugFeature = new DebugFeature(this);
			if (!GameManager.IsNoteCheckMode && !GameManager.IsMovieCheckMode)
			{
				GarbageCollector.GCMode = GarbageCollector.Mode.Disabled;
			}
			WebCamManager.ClearGamePhotoBuffer();
			GameObject prefs = Resources.Load<GameObject>("Process/Game/GameProcess");
			_monitors = new GameMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<GameMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<GameMonitor>()
			};
			_playDatas = new MessageGamePlayData[_monitors.Length];
			_prevPlayData = new MessageGamePlayData[_monitors.Length];
			_message = new Message[_monitors.Length];
			if (Singleton<GamePlayManager>.Instance.IsPauseGame())
			{
				Singleton<GamePlayManager>.Instance.SetPauseGame(false);
			}
			if (Singleton<GamePlayManager>.Instance.IsWaitStartGame())
			{
				Singleton<GamePlayManager>.Instance.SetWaitStartGame(false);
			}
			if (Singleton<GamePlayManager>.Instance.IsSkipGame())
			{
				Singleton<GamePlayManager>.Instance.SetSkipGame(false);
			}
			if (Singleton<GamePlayManager>.Instance.IsQuickRetry())
			{
				Singleton<GamePlayManager>.Instance.SetQuickRetryFrag(false);
			}
			else
			{
				Singleton<GamePlayManager>.Instance.AddPlayLog();
				for (int i = 0; i < _monitors.Length; i++)
				{
					GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(i, (int)(GameManager.MusicTrackNumber - 1));
					gameScore.RandomSelect = GameManager.RandomSelect;
					gameScore.IsLongMusic = GameManager.IsLongMusic;
				}
			}
			Singleton<SpecialEffectManager>.Instance.Initialize();
			Singleton<SpecialEffectManager>.Instance.SetIsInitializeSpecialEffect(false);
			Singleton<GamePlayManager>.Instance.Initialize(IsPartyPlay());
			for (int j = 0; j < _monitors.Length; j++)
			{
				bool isEntry = Singleton<UserDataManager>.Instance.GetUserData(j).IsEntry;
				_monitors[j].Initialize(j, isEntry);
				_playDatas[j] = new MessageGamePlayData(0u, 1u, 0u, 0, false);
				_prevPlayData[j] = new MessageGamePlayData(0u, 1u, 0u, 0, false);
				_message[j] = new Message(ProcessType.CommonProcess, 20003, j, _playDatas[j]);
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, j, false));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20020, j, false));
				SoundManager.StopBGM(j);
				if (isEntry)
				{
					UpdateSubbMonitorData(j);
					container.processManager.SendMessage(_message[j]);
				}
			}
			MusicData music = Singleton<DataManager>.Instance.GetMusic(GameManager.SelectMusicID[0]);
			SoundManager.MusicPrepare(music.cueName.id);
			_gameMovie = UnityEngine.Object.Instantiate(CommonPrefab.GetMovieCtrlObject());
			_gameMovie.CreateMoviePlayer(1);
			_gameMovie.SetMusicMovie(0, music.movieName.id);
			for (int k = 0; k < _monitors.Length; k++)
			{
				_monitors[k].SetMovieMaterial(_gameMovie.GetMaterial(0));
			}
			List<Jvs.LedPwmFadeParam> list = new List<Jvs.LedPwmFadeParam>();
			List<Color> list2 = new List<Color>
			{
				Color.red,
				new Color32(239, 129, 15, byte.MaxValue),
				Color.yellow,
				Color.green,
				Color.cyan,
				Color.blue,
				new Color32(167, 87, 168, byte.MaxValue)
			};
			for (int l = 0; l < list2.Count; l++)
			{
				list.Add(new Jvs.LedPwmFadeParam
				{
					StartFadeColor = list2[l],
					EndFadeColor = list2[(l + 1) % list2.Count],
					FadeTime = 1000L,
					NextIndex = (l + 1) % list2.Count
				});
			}
			List<long> photoTiming = new List<long>();
			SetPhotoTiming(ref photoTiming);
			_photoManager.Initialize(photoTiming);
			if (GameManager.IsPhotoAgree)
			{
				WebCamManager.PlayOnly();
			}
			if (IsPartyPlay())
			{
				_clientInfo.IpAddress = PartyLink.Util.MyIpAddress().ToNetworkByteOrderU32();
				_clientInfo.Count = 0;
				for (int m = 0; m < _monitors.Length; m++)
				{
					bool isEntry2 = Singleton<UserDataManager>.Instance.GetUserData(m).IsEntry;
					_clientInfo.IsValids[m] = isEntry2;
					_clientInfo.Achieves[m] = 0;
					_clientInfo.Combos[m] = 0;
					_clientInfo.MissNums[m] = 0;
					_clientInfo.Miss[m] = false;
					_clientInfo.GameOvers[m] = false;
					_clientInfo.FullCombos[m] = 0;
					_clientInfo.NowFullCombos[m] = 0;
					_lastCombo[m] = 0;
					_lastMiss[m] = 0;
				}
				_clientSendCount = 0;
			}
			MusicData music2 = Singleton<DataManager>.Instance.GetMusic(GameManager.SelectMusicID[0]);
			if (Singleton<DataManager>.Instance.IsLong(music2.longMusic))
			{
				GameManager.PlayedLongMusicNum++;
				GameManager.SetMaxTrack();
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20031));
				if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
				{
					for (int n = 0; n < _monitors.Length; n++)
					{
						MechaManager.Jvs.SetPwmOutput((byte)n, CommonScriptable.GetLedSetting().BillboardLastColor);
					}
				}
			}
			_isPauseGame = false;
			GameManager.IsSafeLife = false;
			GameManager.DebugAchievement = 0;
			GameManager.AutoPlay = GameManager.AutoPlayMode.None;
			if (GameManager.IsNoteCheckMode)
			{
				GameManager.AutoPlay = GameManager.AutoPlayMode.Critical;
			}
			GameManager.IsInGame = true;
		}

		public void UpdateNotes()
		{
			NotesManager.UpdateTimer();
			for (int i = 0; i < 4; i++)
			{
				NotesManager.Instance(i).updateNotes();
			}
		}

		public void SetPause(bool isPause)
		{
			NotesManager.Pause(isPause);
		}

		private bool SkipGameMode()
		{
			bool result = true;
			bool[] array = new bool[_monitors.Length];
			bool[] array2 = new bool[_monitors.Length];
			uint[] array3 = new uint[_monitors.Length];
			for (int i = 0; i < _monitors.Length; i++)
			{
				array[i] = Singleton<GamePlayManager>.Instance.GetGameScore(i).IsChallenge;
				array2[i] = Singleton<GamePlayManager>.Instance.GetGameScore(i).IsCourse;
				array3[i] = Singleton<GamePlayManager>.Instance.GetGameScore(i).Life;
			}
			for (int j = 0; j < _monitors.Length; j++)
			{
				if (!Singleton<UserDataManager>.Instance.GetUserData(j).IsEntry)
				{
					continue;
				}
				Singleton<GamePlayManager>.Instance.GetGameScore(j).IsChallenge = array[j];
				Singleton<GamePlayManager>.Instance.GetGameScore(j).IsCourse = array2[j];
				Singleton<GamePlayManager>.Instance.GetGameScore(j).SetLife(array3[j]);
				int num = GameManager.SelectMusicID[j];
				if (num > 0)
				{
					NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[num];
					if (array[j])
					{
						for (int k = 0; k < notesWrapper.ChallengeDetail.Length; k++)
						{
							if (notesWrapper.ChallengeDetail[k].isEnable && notesWrapper.ChallengeDetail[k].startLife > 0)
							{
								array3[j] = (uint)notesWrapper.ChallengeDetail[k].startLife;
								Singleton<GamePlayManager>.Instance.GetGameScore(j).SetLife(array3[j]);
								break;
							}
						}
					}
					else if (array2[j] && Singleton<CourseManager>.Instance.GetCourseData() != null && Singleton<CourseManager>.Instance.GetRestLife(j) > 0)
					{
						array3[j] = (uint)Singleton<CourseManager>.Instance.GetRestLife(j);
						Singleton<GamePlayManager>.Instance.GetGameScore(j).SetLife(array3[j]);
					}
				}
				int index = ((j == 0) ? 1 : 0);
				Singleton<GamePlayManager>.Instance.GetGameScore(j).FinishPlay(Singleton<GamePlayManager>.Instance.GetGameScore(index));
				uint num2 = 0u;
				if (array[j])
				{
					uint greatNum = Singleton<GamePlayManager>.Instance.GetGameScore(j).GreatNum;
					uint goodNum = Singleton<GamePlayManager>.Instance.GetGameScore(j).GoodNum;
					uint missNum = Singleton<GamePlayManager>.Instance.GetGameScore(j).MissNum;
					uint num3 = 1u;
					num2 = (greatNum + goodNum + missNum) * num3;
				}
				else if (array2[j])
				{
					CourseData courseData = Singleton<CourseManager>.Instance.GetCourseData();
					if (courseData != null)
					{
						uint perfectNum = Singleton<GamePlayManager>.Instance.GetGameScore(j).PerfectNum;
						uint greatNum2 = Singleton<GamePlayManager>.Instance.GetGameScore(j).GreatNum;
						uint goodNum2 = Singleton<GamePlayManager>.Instance.GetGameScore(j).GoodNum;
						uint missNum2 = Singleton<GamePlayManager>.Instance.GetGameScore(j).MissNum;
						uint num4 = perfectNum * (uint)courseData.perfectDamage;
						uint num5 = greatNum2 * (uint)courseData.greatDamage;
						uint num6 = goodNum2 * (uint)courseData.goodDamage;
						uint num7 = missNum2 * (uint)courseData.missDamage;
						num2 = num4 + num5 + num6 + num7;
					}
				}
				if (num2 != 0)
				{
					if (num2 > array3[j])
					{
						array3[j] = 0u;
					}
					else
					{
						array3[j] -= num2;
					}
				}
				Singleton<GamePlayManager>.Instance.GetGameScore(j).SetLife(array3[j]);
			}
			return result;
		}

		public override void OnUpdate()
		{
			Singleton<GamePlayManager>.Instance.PlayHeadUpdate();
			switch (_sequence)
			{
			case GameSequence.Init:
			{
				if (!SoundManager.IsMusicPrepare() || !_gameMovie.IsMoviePrepare(0) || !_monitors[0].IsReady() || !_monitors[1].IsReady())
				{
					break;
				}
				container.processManager.NotificationFadeIn();
				_sequence = GameSequence.Sync;
				_trackSkipWait.Reset();
				_trackSkipWait.Stop();
				for (int num13 = 0; num13 < _monitors.Length; num13++)
				{
					bool isEntry = Singleton<UserDataManager>.Instance.GetUserData(num13).IsEntry;
					_monitors[num13].SetMovieSize(_gameMovie.GetMovieHeight(0), _gameMovie.GetMovieWidth(0));
					if (isEntry)
					{
						bool flag4 = Singleton<UserDataManager>.Instance.GetUserData(num13).IsTrial() || Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay() == 1;
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20001, num13, isEntry, flag4));
						UpdateSubbMonitorData(num13);
						container.processManager.SendMessage(_message[num13]);
					}
				}
				if (IsPartyPlay())
				{
					Manager.Party.Party.Party.Get().Ready();
				}
				break;
			}
			case GameSequence.Sync:
				if (!IsPartyPlay())
				{
					_sequence = GameSequence.Start;
				}
				else if (Manager.Party.Party.Party.Get().IsPlay())
				{
					_sequence = GameSequence.Start;
				}
				if (GameSequence.Start == _sequence)
				{
					_startWait.Reset();
					_startWait.Start();
				}
				break;
			case GameSequence.Start:
				if (Singleton<GamePlayManager>.Instance.IsWaitStartGame())
				{
					if (Singleton<SpecialEffectManager>.Instance.GetEffectSequenceType() == SpecialEffectManager.EffectSequenceType.ExTrack)
					{
						Singleton<SpecialEffectManager>.Instance.IsFinishedKaleidxSpecialEffect();
					}
					break;
				}
				if (!_isStartGame)
				{
					_startWait.Reset();
					_startWait.Start();
					_isStartGame = true;
				}
				if (_startWait.ElapsedMilliseconds > 1000)
				{
					_sequence = GameSequence.StartWait;
					NotesManager.StartPlay(0f);
					MusicData music = Singleton<DataManager>.Instance.GetMusic(GameManager.SelectMusicID[0]);
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, music.bpm));
					GameMonitor[] monitors3 = _monitors;
					for (int num14 = 0; num14 < monitors3.Length; num14++)
					{
						monitors3[num14].PlayStart();
					}
					_startWait.Reset();
					_startWait.Start();
				}
				break;
			case GameSequence.StartWait:
				UpdateNotes();
				if (_startWait.ElapsedMilliseconds > 91)
				{
					_sequence = GameSequence.Play;
					_gameMovie.Play(0);
					SoundManager.StartMusic();
					_startMusic = true;
				}
				break;
			case GameSequence.Play:
			{
				UpdateNotes();
				if (IsPartyPlay())
				{
					foreach (MemberPlayInfo item in Manager.Party.Party.Party.Get().GetPartyPlayInfo().GetJoinMembersWithoutMe())
					{
						for (int i = 0; i < 2; i++)
						{
							int index = i + 2;
							int chain = 0;
							int num = 0;
							ChainHistory[] chainHistory = Manager.Party.Party.Party.Get().GetPartyPlayInfo().ChainHistory;
							for (int j = 0; j < chainHistory.Length; j++)
							{
								if (chainHistory[j].PacketNo != 0)
								{
									chain = chainHistory[j].Chain;
									if (num < chainHistory[j].Chain)
									{
										num = chainHistory[j].Chain;
									}
								}
							}
							Singleton<GamePlayManager>.Instance.GetGameScore(index).OverridePartyScore(item.Achieves[i], item.Rankings[i], chain, num, item.FullCombos[i], item.NowFullCombos[i], item.GameOvers[i]);
						}
					}
				}
				for (int k = 0; k < _monitors.Length; k++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(k).IsEntry)
					{
						UpdateSubbMonitorData(k);
						if (_playDatas[k] != _prevPlayData[k])
						{
							container.processManager.SendMessage(_message[k]);
						}
						_prevPlayData[k].SetData(_playDatas[k]);
					}
				}
				GameMonitor[] monitors;
				if (GameManager.IsCourseMode)
				{
					bool flag = true;
					for (int l = 0; l < _monitors.Length; l++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(l).IsEntry && Singleton<GamePlayManager>.Instance.GetGameScore(l).Life != 0)
						{
							flag = false;
						}
					}
					if (flag)
					{
						monitors = _monitors;
						for (int m = 0; m < monitors.Length; m++)
						{
							monitors[m].SetForceShutter();
						}
					}
				}
				bool flag2 = true;
				monitors = _monitors;
				for (int n = 0; n < monitors.Length; n++)
				{
					if (!monitors[n].IsAllJudged())
					{
						flag2 = false;
					}
				}
				if (!flag2)
				{
					flag2 = IsTrackSkip();
				}
				if (!flag2)
				{
					flag2 = Singleton<GamePlayManager>.Instance.IsQuickRetry();
				}
				if (IsPartyPlay())
				{
					int num2 = Mathf.FloorToInt(NotesManager.GetCurrentMsec()) / PartyLink.Party.c_clientSendInfoIntervalMSec;
					if (_clientSendCount < num2)
					{
						UpdateClientPlayInfo((uint)num2);
						Manager.Party.Party.Party.Get().SendClientPlayInfo(_clientInfo);
						_clientSendCount = num2;
					}
				}
				if (flag2)
				{
					if (IsPartyPlay())
					{
						int dataCount = Mathf.FloorToInt(NotesManager.GetCurrentMsec()) / PartyLink.Party.c_clientSendInfoIntervalMSec;
						UpdateClientPlayInfo((uint)dataCount);
						Manager.Party.Party.Party.Get().SendClientPlayInfo(_clientInfo);
						Manager.Party.Party.Party.Get().FinishPlay();
					}
					_sequence = GameSequence.PlayEnd;
				}
				break;
			}
			case GameSequence.PlayEnd:
			{
				UpdateNotes();
				if (!IsPartyPlay())
				{
					for (int num3 = 0; num3 < _monitors.Length; num3++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(num3).IsEntry)
						{
							if (Singleton<GamePlayManager>.Instance.GetGameScore(num3).SessionInfo.isUtageCoop && Singleton<UserDataManager>.Instance.IsDoubleUser())
							{
								int index2 = ((num3 == 0) ? 1 : 0);
								Singleton<GamePlayManager>.Instance.GetGameScore(num3).CalcUpdateUtageSpecial(Singleton<GamePlayManager>.Instance.GetGameScore(index2));
							}
							else
							{
								Singleton<GamePlayManager>.Instance.GetGameScore(num3).CalcUpdate();
							}
						}
					}
					for (int num4 = 0; num4 < _monitors.Length; num4++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(num4).IsEntry)
						{
							Singleton<GamePlayManager>.Instance.SetSyncResult(num4);
						}
					}
					_sequence = GameSequence.Result;
				}
				else
				{
					foreach (MemberPlayInfo item2 in Manager.Party.Party.Party.Get().GetPartyPlayInfo().GetJoinMembersWithoutMe())
					{
						for (int num5 = 0; num5 < 2; num5++)
						{
							int index3 = num5 + 2;
							int chain2 = 0;
							int num6 = 0;
							ChainHistory[] chainHistory2 = Manager.Party.Party.Party.Get().GetPartyPlayInfo().ChainHistory;
							for (int num7 = 0; num7 < chainHistory2.Length; num7++)
							{
								if (chainHistory2[num7].PacketNo != 0)
								{
									chain2 = chainHistory2[num7].Chain;
									if (num6 < chainHistory2[num7].Chain)
									{
										num6 = chainHistory2[num7].Chain;
									}
								}
							}
							Singleton<GamePlayManager>.Instance.GetGameScore(index3).OverridePartyScore(item2.Achieves[num5], item2.Rankings[num5], chain2, num6, item2.FullCombos[num5], item2.NowFullCombos[num5], item2.GameOvers[num5]);
						}
					}
					if (Manager.Party.Party.Party.Get().IsNews())
					{
						for (int num8 = 0; num8 < _monitors.Length; num8++)
						{
							if (Singleton<UserDataManager>.Instance.GetUserData(num8).IsEntry)
							{
								if (Singleton<GamePlayManager>.Instance.GetGameScore(num8).SessionInfo.isUtageCoop && Singleton<UserDataManager>.Instance.IsDoubleUser())
								{
									int index4 = ((num8 == 0) ? 1 : 0);
									Singleton<GamePlayManager>.Instance.GetGameScore(num8).CalcUpdateUtageSpecial(Singleton<GamePlayManager>.Instance.GetGameScore(index4));
								}
								else
								{
									Singleton<GamePlayManager>.Instance.GetGameScore(num8).CalcUpdate();
								}
							}
						}
						for (int num9 = 0; num9 < _monitors.Length; num9++)
						{
							if (Singleton<UserDataManager>.Instance.GetUserData(num9).IsEntry)
							{
								Singleton<GamePlayManager>.Instance.SetSyncResult(num9);
							}
						}
						_sequence = GameSequence.Result;
					}
				}
				for (int num10 = 0; num10 < _monitors.Length; num10++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(num10).IsEntry)
					{
						UpdateSubbMonitorData(num10);
						if (_playDatas[num10] != _prevPlayData[num10])
						{
							container.processManager.SendMessage(_message[num10]);
						}
						_prevPlayData[num10].SetData(_playDatas[num10]);
					}
				}
				if (GameSequence.Result != _sequence)
				{
					break;
				}
				_endWait.Reset();
				_endWait.Start();
				bool flag3 = false;
				GameMonitor[] monitors2 = _monitors;
				GameMonitor[] array = monitors2;
				foreach (GameMonitor gameMonitor in array)
				{
					flag3 |= gameMonitor.PlayResult();
				}
				if (GameManager.IsPhotoAgree && !IsTrackSkip() && !Singleton<GamePlayManager>.Instance.IsQuickRetry())
				{
					PhotoTiming value = _photoManager._pictureTimingList[0];
					value.TakeTime = GetNowNoteTime() + WaitLastShotTiming;
					_photoManager._pictureTimingList[0] = value;
					WebCamManager.Play();
					monitors2 = _monitors;
					for (int num12 = 0; num12 < monitors2.Length; num12++)
					{
						monitors2[num12].PlayPhoto();
					}
				}
				break;
			}
			case GameSequence.Result:
				UpdateNotes();
				if (_monitors[0].IsPlayEnd() && _monitors[1].IsPlayEnd())
				{
					if (!IsPartyPlay())
					{
						_sequence = GameSequence.ResultEnd;
						break;
					}
					_sequence = GameSequence.ResultEnd;
					Manager.Party.Party.Party.Get().FinishNews(true, 0u, true, 0u);
				}
				break;
			case GameSequence.ResultEnd:
				UpdateNotes();
				if (!IsPartyPlay())
				{
					_sequence = GameSequence.FinalWait;
				}
				else if (Manager.Party.Party.Party.Get().IsResult())
				{
					_sequence = GameSequence.FinalWait;
				}
				break;
			case GameSequence.FinalWait:
				UpdateNotes();
				break;
			}
			bool flag5 = false;
			if (((_startMusic && SoundManager.IsEndMusic() && _monitors[0].IsPlayEnd() && _monitors[1].IsPlayEnd() && _sequence != GameSequence.Release && _endWait.ElapsedMilliseconds > 6000) || IsTrackSkipWaitEnd() || Singleton<GamePlayManager>.Instance.IsQuickRetry()) && _sequence == GameSequence.FinalWait)
			{
				SetRelease();
				flag5 = true;
			}
			if (_sequence >= GameSequence.Play && _sequence < GameSequence.Release && !GameManager.IsNoteCheckMode)
			{
				if (Singleton<GamePlayManager>.Instance.IsPauseGame() && !_isPauseGame)
				{
					_isPauseGame = true;
					SoundManager.PauseMusic(_isPauseGame);
					_gameMovie.Pause(0, _isPauseGame);
					SetPause(_isPauseGame);
				}
				else if (_isPauseGame && !Singleton<GamePlayManager>.Instance.IsPauseGame())
				{
					_isPauseGame = false;
					SoundManager.PauseMusic(_isPauseGame);
					_gameMovie.Pause(0, _isPauseGame);
					SetPause(_isPauseGame);
				}
				if (Singleton<SpecialEffectManager>.Instance.GetEffectSequenceType() == SpecialEffectManager.EffectSequenceType.KaleidxLoseEvent)
				{
					if (Singleton<SpecialEffectManager>.Instance.IsFinishedKaleidxSpecialEffect() || Singleton<GamePlayManager>.Instance.IsSkipGame())
					{
						Singleton<GamePlayManager>.Instance._isLoseEventClear = true;
						SetRelease();
					}
				}
				else if (Singleton<SpecialEffectManager>.Instance.GetEffectSequenceType() == SpecialEffectManager.EffectSequenceType.KaleidxLastBoss && _isPauseGame)
				{
					Singleton<SpecialEffectManager>.Instance.IsFinishedKaleidxSpecialEffect();
				}
			}
			if (flag5)
			{
				bool[] array2 = new bool[_monitors.Length];
				uint[] array3 = new uint[_monitors.Length];
				for (int num15 = 0; num15 < _monitors.Length; num15++)
				{
					array2[num15] = Singleton<GamePlayManager>.Instance.GetGameScore(num15).IsChallenge;
					array3[num15] = Singleton<GamePlayManager>.Instance.GetGameScore(num15).Life;
				}
				for (int num16 = 0; num16 < _monitors.Length; num16++)
				{
					if (!Singleton<UserDataManager>.Instance.GetUserData(num16).IsEntry)
					{
						continue;
					}
					Singleton<GamePlayManager>.Instance.GetGameScore(num16).IsChallenge = array2[num16];
					Singleton<GamePlayManager>.Instance.GetGameScore(num16).SetLife(array3[num16]);
					int num17 = GameManager.SelectMusicID[num16];
					if (num17 > 0)
					{
						NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[num17];
						for (int num18 = 0; num18 < notesWrapper.ChallengeDetail.Length; num18++)
						{
							if (notesWrapper.ChallengeDetail[num18].isEnable && notesWrapper.ChallengeDetail[num18].startLife > 0)
							{
								array3[num16] = (uint)notesWrapper.ChallengeDetail[num18].startLife;
								break;
							}
						}
					}
					else
					{
						array3[num16] = 0u;
						Singleton<GamePlayManager>.Instance.GetGameScore(num16).SetLife(array3[num16]);
					}
					uint criticalNum = Singleton<GamePlayManager>.Instance.GetGameScore(num16).CriticalNum;
					uint perfectNum = Singleton<GamePlayManager>.Instance.GetGameScore(num16).PerfectNum;
					uint greatNum = Singleton<GamePlayManager>.Instance.GetGameScore(num16).GreatNum;
					uint goodNum = Singleton<GamePlayManager>.Instance.GetGameScore(num16).GoodNum;
					uint missNum = Singleton<GamePlayManager>.Instance.GetGameScore(num16).MissNum;
					uint num19 = 1u;
					uint num20 = (greatNum + goodNum + missNum) * num19;
					uint num21 = criticalNum + perfectNum + greatNum + goodNum + missNum;
					if (num20 != 0)
					{
						if (num20 > array3[num16])
						{
							array3[num16] = 0u;
						}
						else
						{
							array3[num16] -= num20;
						}
					}
					if (array3[num16] != 0 && num21 == 0)
					{
						array3[num16] = 0u;
						Singleton<GamePlayManager>.Instance.GetGameScore(num16).SetLife(array3[num16]);
					}
				}
			}
			if (_sequence >= GameSequence.Play && _sequence < GameSequence.Release && !GameManager.IsNoteCheckMode)
			{
				bool flag6 = false;
				if (DebugInput.GetKeyDown(KeyCode.Space))
				{
					flag6 = true;
				}
				else if (DebugInput.GetKeyDown(KeyCode.T) || DebugInput.GetKeyDown(KeyCode.Y) || DebugInput.GetKeyDown(KeyCode.U) || DebugInput.GetKeyDown(KeyCode.I))
				{
					flag6 = true;
					GameMonitor[] monitors4 = _monitors;
					for (int num22 = 0; num22 < monitors4.Length; num22++)
					{
						monitors4[num22].Seek(0);
					}
					debugFeature.SetSkip(debugFeature._debugPause, 0f);
					Singleton<GamePlayManager>.Instance.Initialize(IsPartyPlay());
					uint num23 = 0u;
					for (int num24 = 0; num24 < _monitors.Length; num24++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(num24).IsEntry)
						{
							float num25 = 0f;
							if (DebugInput.GetKey(KeyCode.LeftShift) || DebugInput.GetKey(KeyCode.RightShift))
							{
								num25 = -1f;
							}
							if (DebugInput.GetKey(KeyCode.LeftControl) || DebugInput.GetKey(KeyCode.RightControl))
							{
								num25 = 1f;
							}
							if (DebugInput.GetKeyDown(KeyCode.T))
							{
								_monitors[num24].ForceAchivement((int)(50f + num25), 0);
							}
							if (DebugInput.GetKeyDown(KeyCode.Y))
							{
								_monitors[num24].ForceAchivement((int)(80f + num25), 0);
							}
							if (DebugInput.GetKeyDown(KeyCode.U))
							{
								_monitors[num24].ForceAchivement((int)(97f + num25), 0);
							}
							if (DebugInput.GetKeyDown(KeyCode.I))
							{
								_monitors[num24].ForceAchivement((int)(100f + num25), 0);
							}
							num23 += Singleton<GamePlayManager>.Instance.GetGameScore(num24).MaxCombo;
						}
					}
					GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(2);
					if (gameScore.IsEnable && !gameScore.IsHuman())
					{
						for (int num26 = 0; num26 < 2; num26++)
						{
							if (Singleton<UserDataManager>.Instance.GetUserData(num26).IsEntry && GameManager.SelectGhostID[num26] != GhostManager.GhostTarget.End)
							{
								UserGhost ghostToEnum = Singleton<GhostManager>.Instance.GetGhostToEnum(GameManager.SelectGhostID[num26]);
								gameScore.SetForceAchivement_Battle((float)GameManager.ConvAchiveIntToDecimal(ghostToEnum.Achievement));
								break;
							}
						}
					}
					for (int num27 = 0; num27 < _monitors.Length; num27++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(num27).IsEntry)
						{
							Singleton<GamePlayManager>.Instance.GetGameScore(num27).SetChain(num23);
						}
					}
				}
				if (flag6)
				{
					for (int num28 = 0; num28 < _monitors.Length; num28++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(num28).IsEntry)
						{
							UpdateSubbMonitorData(num28);
							container.processManager.SendMessage(_message[num28]);
							Singleton<GamePlayManager>.Instance.SetSyncResult(num28);
						}
					}
					SetRelease();
				}
			}
			if (_sequence == GameSequence.Play)
			{
				if (!debugFeature._debugPause)
				{
					debugFeature._debugTimer += GameManager.GetGameMSecAddD();
				}
				if (DebugInput.GetKeyDown(KeyCode.Home))
				{
					GameManager.AutoPlay = (GameManager.AutoPlayMode)((int)(GameManager.AutoPlay + 1) % Enum.GetNames(typeof(GameManager.AutoPlayMode)).Length);
				}
				else if (DebugInput.GetKeyDown(KeyCode.Return))
				{
					if (_sequence == GameSequence.Play)
					{
						debugFeature._debugPause = !debugFeature._debugPause;
						if (debugFeature._debugPause)
						{
							SoundManager.PauseMusic(debugFeature._debugPause);
							_gameMovie.Pause(0, debugFeature._debugPause);
							debugFeature.SetPause(debugFeature._debugPause);
						}
						else
						{
							debugFeature.DebugTimeSkip(0);
						}
					}
				}
				else if (DebugInput.GetKeyDown(KeyCode.LeftArrow) || DebugInput.GetKeyDown(KeyCode.RightArrow))
				{
					int num29 = 0;
					if (DebugInput.GetKeyDown(KeyCode.LeftArrow))
					{
						num29 = -1000;
					}
					if (DebugInput.GetKeyDown(KeyCode.RightArrow))
					{
						num29 = 1000;
					}
					int addMsec = ((!DebugInput.GetKey(KeyCode.LeftShift) && !DebugInput.GetKey(KeyCode.RightShift)) ? ((!DebugInput.GetKey(KeyCode.LeftControl) && !DebugInput.GetKey(KeyCode.RightControl)) ? num29 : (num29 * 10)) : (num29 * 5));
					Singleton<GamePlayManager>.Instance.Initialize(IsPartyPlay());
					debugFeature.DebugTimeSkip(addMsec);
				}
				else if (DebugInput.GetKeyDown(KeyCode.Insert))
				{
					Singleton<GamePlayManager>.Instance.Initialize(IsPartyPlay());
					debugFeature.DebugTimeSkip(-2147483647);
				}
				else if (DebugInput.GetKeyDown(KeyCode.PageUp))
				{
					debugFeature._debugRepeatTimer[0] = (int)debugFeature._debugTimer;
				}
				else if (DebugInput.GetKeyDown(KeyCode.PageDown))
				{
					if (debugFeature._debugRepeatTimer[0] < (int)debugFeature._debugTimer)
					{
						debugFeature._debugRepeatTimer[1] = (int)debugFeature._debugTimer;
					}
				}
				else if (DebugInput.GetKeyDown(KeyCode.End))
				{
					debugFeature._debugRepeatTimer[0] = -1;
					debugFeature._debugRepeatTimer[1] = -1;
				}
				else if (DebugInput.GetKeyDown(KeyCode.Delete))
				{
					debugFeature._debugSlow = !debugFeature._debugSlow;
					if (debugFeature._debugSlow)
					{
						debugFeature._debugSlowCounter = 0;
					}
					else
					{
						debugFeature._debugPause = true;
						SoundManager.PauseMusic(debugFeature._debugPause);
						_gameMovie.Pause(0, debugFeature._debugPause);
						debugFeature.SetPause(debugFeature._debugPause);
					}
				}
				else if (debugFeature._debugPause)
				{
					if (DebugInput.GetKey(KeyCode.UpArrow))
					{
						debugFeature.DebugTimeSkip(-16);
					}
					else if (DebugInput.GetKey(KeyCode.DownArrow))
					{
						debugFeature.DebugTimeSkip(16);
					}
				}
			}
			for (int num30 = 0; num30 < _monitors.Length; num30++)
			{
				if (Singleton<GamePlayManager>.Instance.GetGameScore(num30).IsTrackSkip || Singleton<GamePlayManager>.Instance.IsQuickRetry())
				{
					for (int num31 = 0; num31 < 35; num31++)
					{
						InputManager.SetUsedThisFrame(num30, (InputManager.TouchPanelArea)num31);
					}
				}
				_monitors[num30].ViewUpdate();
				if (!Singleton<UserDataManager>.Instance.GetUserData(num30).IsEntry)
				{
					continue;
				}
				if (_skipPhase[num30] != _monitors[num30].GetPushPhase())
				{
					_skipPhase[num30] = _monitors[num30].GetPushPhase();
					switch (_skipPhase[num30])
					{
					case -1:
						container.processManager.ForcedCloseWindow(num30);
						break;
					case 0:
						container.processManager.EnqueueMessage(num30, WindowMessageID.TrackSkip3Second, WindowPositionID.Middle);
						break;
					case 1:
						container.processManager.EnqueueMessage(num30, WindowMessageID.TrackSkip2Second, WindowPositionID.Middle);
						break;
					case 2:
						container.processManager.EnqueueMessage(num30, WindowMessageID.TrackSkip1Second, WindowPositionID.Middle);
						break;
					case 3:
						container.processManager.CloseWindow(num30);
						break;
					}
				}
				if (_retryPhase[num30] != _monitors[num30].GetPushPhaseRetry())
				{
					_retryPhase[num30] = _monitors[num30].GetPushPhaseRetry();
					switch (_retryPhase[num30])
					{
					case -2:
						container.processManager.EnqueueMessage(num30, WindowMessageID.QuickRetryNG, WindowPositionID.Middle);
						break;
					case -1:
						container.processManager.ForcedCloseWindow(num30);
						break;
					case 0:
						container.processManager.EnqueueMessage(num30, WindowMessageID.QuickRetry2Second, WindowPositionID.Middle);
						break;
					case 1:
						container.processManager.EnqueueMessage(num30, WindowMessageID.QuickRetry1Second, WindowPositionID.Middle);
						break;
					case 2:
						container.processManager.CloseWindow(num30);
						break;
					}
				}
			}
			_photoManager.Update(GetNowNoteTime());
			Singleton<GamePlayManager>.Instance.PlayLastUpdate();
		}

		private void SetRelease()
		{
			GameManager.IsInGame = false;
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
				{
					MechaManager.LedIf[i].ButtonLedReset();
					MechaManager.LedIf[i].SetColorMultiFet(Bd15070_4IF.BodyBrightInGame);
				}
			}
			if (Singleton<GamePlayManager>.Instance.IsQuickRetry())
			{
				container.processManager.AddProcess(new FadeProcess(container, this, new RetryWaitProcess(container), FadeProcess.FadeType.Type3), 50);
			}
			else
			{
				container.processManager.AddProcess(new FadeProcess(container, this, new ResultProcess(container), FadeProcess.FadeType.Type3), 50);
			}
			SoundManager.StopMusic();
			_sequence = GameSequence.Release;
			_gameMovie.Stop(0);
			NotesManager.StopPlay();
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20050, false));
			GameMonitor[] monitors = _monitors;
			for (int j = 0; j < monitors.Length; j++)
			{
				monitors[j].PlayStop();
			}
			if (IsPartyPlay())
			{
				Manager.Party.Party.Party.Get().Wait();
			}
			for (int k = 0; k < _monitors.Length; k++)
			{
				int index = ((k == 0) ? 1 : 0);
				Singleton<GamePlayManager>.Instance.GetGameScore(k).FinishPlay(Singleton<GamePlayManager>.Instance.GetGameScore(index));
			}
			if (Singleton<GamePlayManager>.Instance.IsGhostFlag())
			{
				Singleton<GamePlayManager>.Instance.GetGhostScore().FinishPlayGhost();
			}
			for (int l = 0; l < _monitors.Length; l++)
			{
				Singleton<CourseManager>.Instance.SetLifeCalc(l, Singleton<GamePlayManager>.Instance.GetGameScore(l));
			}
			for (int m = 0; m < 6; m++)
			{
				Singleton<SpecialEffectManager>.Instance.DeleteEffectObject((SpecialEffectManager.EffectType)m);
			}
		}

		public override void OnLateUpdate()
		{
		}

		public override void OnRelease()
		{
			if (Singleton<SystemConfig>.Instance.config.IsMovieSupervision)
			{
				Singleton<GamePlayManager>.Instance.ClaerLog();
			}
			if (GameManager.IsPhotoAgree)
			{
				WebCamManager.Pause();
				WebCamManager.OutputPhotoData();
			}
			if (_monitors != null)
			{
				for (int i = 0; i < _monitors.Length; i++)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20001, i, false, false));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, i, true));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50003, i, 0));
				}
			}
			MovieController gameMovie = _gameMovie;
			UnityEngine.Object.Destroy(((object)gameMovie != null) ? gameMovie.gameObject : null);
			_gameMovie = null;
			if (_monitors != null)
			{
				for (int j = 0; j < _monitors.Length; j++)
				{
					if (_monitors[j] != null)
					{
						UnityEngine.Object.Destroy(_monitors[j].gameObject);
					}
				}
			}
			GC.CollectionCount(0);
			int gcCount = _gcCount;
			if (!GameManager.IsNoteCheckMode && !GameManager.IsMovieCheckMode)
			{
				GarbageCollector.GCMode = GarbageCollector.Mode.Enabled;
			}
			GC.Collect();
		}

		private void ForceGC()
		{
			if (!GameManager.IsNoteCheckMode && !GameManager.IsMovieCheckMode)
			{
				int num = GC.CollectionCount(0);
				int gcCount = _gcCount;
				GarbageCollector.GCMode = GarbageCollector.Mode.Enabled;
				GC.Collect();
				num = GC.CollectionCount(0);
				_gcCount = num;
				GarbageCollector.GCMode = GarbageCollector.Mode.Disabled;
			}
		}

		private long GetNowNoteTime()
		{
			long result = 0L;
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
				{
					float currentMsec = NotesManager.GetCurrentMsec();
					if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && currentMsec > 0f)
					{
						result = (long)currentMsec;
					}
				}
			}
			return result;
		}

		private void SetPhotoTiming(ref List<long> photoTiming)
		{
			photoTiming = new List<long> { 0L };
			photoTiming[0] = long.MaxValue;
		}

		private bool IsTrackSkip()
		{
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && !Singleton<GamePlayManager>.Instance.GetGameScore(i).IsTrackSkip)
				{
					return false;
				}
			}
			if (IsPartyPlay())
			{
				foreach (MemberPlayInfo item in Manager.Party.Party.Party.Get().GetPartyPlayInfo().GetJoinMembersWithoutMe())
				{
					MemberPlayInfo memberPlayInfo = item;
					for (int j = 0; j < 2; j++)
					{
						int num = j + 2;
						if (Singleton<UserDataManager>.Instance.GetUserData(num).IsEntry && !Singleton<GamePlayManager>.Instance.GetGameScore(num).IsTrackSkip)
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		private bool IsTrackSkipWaitEnd()
		{
			if (!IsTrackSkip())
			{
				return false;
			}
			if (!_trackSkipWait.IsRunning)
			{
				_trackSkipWait.Restart();
				_trackSkipWait.Start();
			}
			if (_trackSkipWait.ElapsedMilliseconds > 2250)
			{
				return true;
			}
			return false;
		}

		private void UpdateSubbMonitorData(int i)
		{
			bool flag = Singleton<GamePlayManager>.Instance.GetGameScore(i).UserOption.SubmonitorAchive == OptionSubmonAchiveID.AchiveMinus || GameManager.IsEventMode;
			_playDatas[i].SetData((!flag) ? Singleton<GamePlayManager>.Instance.GetAchivement(i) : Singleton<GamePlayManager>.Instance.GetDecTheoryAchivement(i), Singleton<GamePlayManager>.Instance.GetVsRank(i), Singleton<GamePlayManager>.Instance.GetMaxChainCount(i), GameManager.IsEventMode ? ((int)(Singleton<GamePlayManager>.Instance.GetVsAchieve(i) * 10000m)) : 0, Singleton<GamePlayManager>.Instance.GetGameScore(i).SessionInfo.isUtageCoop);
		}

		private bool IsPartyPlay()
		{
			IManager manager = Manager.Party.Party.Party.Get();
			if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.MachineGroupID != MachineGroupID.OFF && manager != null && manager.IsJoinAndActive())
			{
				return true;
			}
			return false;
		}

		private void UpdateClientPlayInfo(uint dataCount)
		{
			_clientInfo.Count = (int)dataCount;
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
				{
					GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(i);
					_clientInfo.Achieves[i] = (int)Singleton<GamePlayManager>.Instance.GetAchivement(i);
					if (_lastMiss[i] == (int)gameScore.MissNum)
					{
						_clientInfo.Miss[i] = false;
						_clientInfo.Combos[i] = (int)Singleton<GamePlayManager>.Instance.GetCombo(i) - _lastCombo[i];
					}
					else
					{
						_clientInfo.Miss[i] = true;
						_clientInfo.Combos[i] = (int)Singleton<GamePlayManager>.Instance.GetCombo(i);
					}
					_lastCombo[i] = (int)Singleton<GamePlayManager>.Instance.GetCombo(i);
					_lastMiss[i] = (int)gameScore.MissNum;
					_clientInfo.MissNums[i] = (int)gameScore.MissNum;
					_clientInfo.FullCombos[i] = (int)Singleton<GamePlayManager>.Instance.GetComboType(i);
					_clientInfo.NowFullCombos[i] = (int)Singleton<GamePlayManager>.Instance.GetNowComboType(i);
					_clientInfo.GameOvers[i] = gameScore.IsTrackSkip;
				}
			}
		}
	}
}
