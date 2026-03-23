using System;
using AMDaemon;
using DB;
using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_Partner_000001;
using Manager;
using Mecha;
using Monitor;
using Net;
using Net.Packet.Helper;
using Net.Packet.Mai2;
using Net.VO.Mai2;
using UnityEngine;
using Util;

namespace Process
{
	public class ContinueProcess : ProcessBase
	{
		public enum ContinueSequence
		{
			Init = 0,
			Wait = 1,
			Disp = 2,
			DispEnd = 3,
			Continue = 4,
			DownloadWait = 5,
			Error = 6,
			Release = 7
		}

		private ContinueSequence _state;

		private ContinueMonitor[] _monitors;

		private bool[] _isContinueReady;

		private float _timeCounter;

		private bool _isResetBillboardLED;

		public ContinueProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			GameManager.IsCoinAcceptable = true;
			GameObject prefs = Resources.Load<GameObject>("Process/Continue/ContinueProcess");
			_monitors = new ContinueMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<ContinueMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<ContinueMonitor>()
			};
			_isContinueReady = new bool[_monitors.Length];
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].Initialize(i, Singleton<UserDataManager>.Instance.GetUserData(i).IsActiveUser);
				GameManager.IsSelectContinue[i] = false;
				_isContinueReady[i] = false;
			}
			container.processManager.NotificationFadeIn();
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case ContinueSequence.Init:
				_state = ContinueSequence.Wait;
				break;
			case ContinueSequence.Wait:
			{
				_timeCounter += Time.deltaTime;
				if (!(_timeCounter >= 1f))
				{
					break;
				}
				_timeCounter = 0f;
				_state = ContinueSequence.Disp;
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(i).IsActiveUser)
					{
						_monitors[i].WaitStart();
						SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000164, i);
					}
				}
				Action both = delegate
				{
					for (int j = 0; j < _monitors.Length; j++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(j).IsActiveUser && !_monitors[j].IsSelected())
						{
							_monitors[j].SelectNotContinue();
							GameManager.IsSelectContinue[j] = false;
							container.processManager.SetVisibleTimers(false);
						}
					}
				};
				container.processManager.PrepareTimer(5, 0, false, both);
				break;
			}
			case ContinueSequence.Disp:
			{
				if ((!Singleton<UserDataManager>.Instance.GetUserData(0L).IsActiveUser || !_monitors[0].IsSelected()) && (!Singleton<UserDataManager>.Instance.GetUserData(1L).IsActiveUser || !_monitors[1].IsSelected()))
				{
					break;
				}
				_state = ContinueSequence.DispEnd;
				_timeCounter = 0f;
				if (GameManager.IsSelectContinue[0] || GameManager.IsSelectContinue[1])
				{
					container.processManager.SetVisibleTimers(false);
					for (int num2 = 0; num2 < _monitors.Length; num2++)
					{
						SoundManager.StopBGM(num2);
						if (Singleton<UserDataManager>.Instance.GetUserData(num2).IsActiveUser)
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_CONTINUE, num2);
							_monitors[num2].PlayContinue();
						}
					}
					break;
				}
				for (int num3 = 0; num3 < _monitors.Length; num3++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(num3).IsActiveUser)
					{
						_monitors[num3].PlayNotContinue();
					}
				}
				break;
			}
			case ContinueSequence.DispEnd:
				_timeCounter += Time.deltaTime;
				if (!(_timeCounter >= 3f))
				{
					break;
				}
				_timeCounter = 0f;
				if (GameManager.IsSelectContinue[0] || GameManager.IsSelectContinue[1])
				{
					_state = ContinueSequence.Continue;
					BackupBookkeep.EntryState[] array = new BackupBookkeep.EntryState[_monitors.Length];
					bool[] array2 = new bool[_monitors.Length];
					for (int num = 0; num < _monitors.Length; num++)
					{
						UserData userData = Singleton<UserDataManager>.Instance.GetUserData(num);
						array[num].entry = false;
						array2[num] = false;
						if (Singleton<UserDataManager>.Instance.GetUserData(num).IsActiveUser)
						{
							array[num].entry = true;
							array[num].type = (UserID.IsGuest(Singleton<UserDataManager>.Instance.GetUserData(num).Detail.UserID) ? BackupBookkeep.LoginType.Guest : BackupBookkeep.LoginType.Aime);
							array2[num] = Singleton<UserDataManager>.Instance.GetUserData(num).UserType == UserData.UserIDType.New;
							if (!userData.IsGuest())
							{
								SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.SendAimeLog(userData.AimeId, AimeLogStatus.Leave);
							}
						}
					}
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.bookkeep.endPlayTime(array, array2);
					ResetEntry();
					container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20000));
				}
				else
				{
					_state = ContinueSequence.Release;
					NextGameOverProcess();
					GameManager.UsedTicketID[0] = 0;
					GameManager.UsedTicketID[1] = 0;
					GameManager.SelectedModeID = 0;
					bool flag = Singleton<OperationManager>.Instance.IsAimeLoginDisable();
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.EnableRead(!flag);
				}
				container.processManager.SetVisibleTimers(false);
				break;
			case ContinueSequence.Continue:
				if (_isContinueReady[0] && _isContinueReady[1])
				{
					container.processManager.AddProcess(new UserDataDLProcess(container), 50);
					_state = ContinueSequence.DownloadWait;
				}
				break;
			case ContinueSequence.DownloadWait:
				if ((bool)container.processManager.SendMessage(new Message(ProcessType.NetworkProcess, 300)))
				{
					_state = ContinueSequence.Error;
					container.processManager.EnqueueMessage(0, WindowMessageID.NetworkError);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_ENTRY_AIME_ERROR, 0);
					container.processManager.EnqueueMessage(1, WindowMessageID.NetworkError);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_ENTRY_AIME_ERROR, 1);
				}
				if ((bool)container.processManager.SendMessage(new Message(ProcessType.NetworkProcess, 200)))
				{
					NextContinueProcess();
					_state = ContinueSequence.Release;
					_isResetBillboardLED = true;
				}
				break;
			case ContinueSequence.Error:
				_timeCounter += Time.deltaTime;
				if (3f < _timeCounter)
				{
					_timeCounter = 0f;
					container.processManager.ForcedCloseWindow(0);
					container.processManager.ForcedCloseWindow(1);
					NextGameOverProcess();
					_state = ContinueSequence.Release;
				}
				break;
			case ContinueSequence.Release:
				return;
			}
			ContinueMonitor[] monitors = _monitors;
			for (int num4 = 0; num4 < monitors.Length; num4++)
			{
				monitors[num4].ViewUpdate();
			}
		}

		protected override void UpdateInput(int monitorId)
		{
			switch (_state)
			{
			case ContinueSequence.Disp:
				DetailInputOnDisp(monitorId);
				break;
			case ContinueSequence.Init:
			case ContinueSequence.Wait:
			case ContinueSequence.DispEnd:
			case ContinueSequence.Continue:
			case ContinueSequence.DownloadWait:
			case ContinueSequence.Error:
			case ContinueSequence.Release:
				break;
			}
		}

		private void DetailInputOnDisp(int monitorId)
		{
			if (_monitors[monitorId].IsSelected() || !Singleton<UserDataManager>.Instance.GetUserData(monitorId).IsActiveUser)
			{
				return;
			}
			if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
			{
				for (int i = 0; i < _monitors.Length; i++)
				{
					_monitors[i].SelectContinue();
					GameManager.IsSelectContinue[i] = true;
				}
				container.processManager.ForceTimeUp();
			}
			else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
			{
				for (int j = 0; j < _monitors.Length; j++)
				{
					_monitors[j].SelectNotContinue();
					GameManager.IsSelectContinue[j] = false;
				}
				container.processManager.ForceTimeUp();
			}
		}

		public override void OnLateUpdate()
		{
		}

		public override void OnRelease()
		{
			if (_monitors == null)
			{
				return;
			}
			if (_isResetBillboardLED)
			{
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (_monitors[i] != null)
					{
						if (Singleton<FestaManager>.Instance.isOpenFesta && !Singleton<FestaManager>.Instance.isDraw)
						{
							MechaManager.Jvs.SetPwmOutput((byte)i, Singleton<FestaManager>.Instance.jackingFestaColor);
						}
						else
						{
							MechaManager.Jvs.SetPwmOutput((byte)i, CommonScriptable.GetLedSetting().BillboardMainColor);
						}
					}
				}
			}
			for (int j = 0; j < _monitors.Length; j++)
			{
				if (_monitors[j] != null)
				{
					UnityEngine.Object.Destroy(_monitors[j].gameObject);
				}
			}
		}

		private void ResetEntry()
		{
			SoundManager.ResetMasterVolume();
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.ClearPaydCost();
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30000));
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50000));
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50002, CommonMonitor.SkyDaylight.MorningNow));
			WebCamManager.ClearnUpFolder();
			SoundManager.PlayBGM(Singleton<FestaManager>.Instance.GetEntryBgmEnum(), 2);
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.SetCoinCostInit();
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (Singleton<MapMaster>.Instance.TicketID != null)
				{
					GameManager.UsedTicketID[i] = Singleton<MapMaster>.Instance.TicketID[i];
				}
			}
			bool[] array = new bool[2]
			{
				GameManager.IsSelectContinue[0],
				GameManager.IsSelectContinue[1]
			};
			bool[] array2 = new bool[2]
			{
				GameManager.ShowedUtageInformation[0],
				GameManager.ShowedUtageInformation[1]
			};
			GameManager.Initialize();
			GameManager.IsSelectContinue[0] = array[0];
			GameManager.IsSelectContinue[1] = array[1];
			Singleton<SpecialEffectManager>.Instance.Initialize();
			for (int j = 0; j < 2; j++)
			{
				if (GameManager.IsSelectContinue[j])
				{
					GameManager.ShowedUtageInformation[j] = array2[j];
				}
			}
			Singleton<NetDataManager>.Instance.Initialize();
			Singleton<GhostManager>.Instance.ResetGhostServerData();
			Singleton<CourseManager>.Instance.Initialize();
			Singleton<TicketManager>.Instance.Initialize();
			GameManager.IsCourseMode = false;
			GameManager.ClearSpecial();
			Bd15070_4IF[] ledIf = MechaManager.LedIf;
			foreach (Bd15070_4IF obj in ledIf)
			{
				obj.ButtonLedReset();
				obj.SetColorMultiFet(Bd15070_4IF.BodyBrightOutGame);
			}
			Singleton<OperationManager>.Instance.AutomaticDownload = false;
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.EnableRead(false);
			TimeManager.MarkGameStartTime();
			Singleton<EventManager>.Instance.UpdateEvent();
			Singleton<FestaManager>.Instance.Initalize();
			Singleton<ScoreRankingManager>.Instance.UpdateData();
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30001));
			ContinueMonitor[] monitors = _monitors;
			foreach (ContinueMonitor continueMonitor in monitors)
			{
				int monitorIndex = continueMonitor.MonitorIndex;
				if (Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).IsActiveUser)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).IsGuest())
					{
						if (Singleton<OperationManager>.Instance.NetIconStatus != OperationManager.NetStatus.Offline)
						{
							PacketHelper.StartPacket(new PacketCreateToken((ulong)monitorIndex, Singleton<OperationManager>.Instance.GetAuthData(), delegate(CreateTokenResponseVO vo)
							{
								Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).Initialize();
								Singleton<UserDataManager>.Instance.SetDefault(monitorIndex);
								Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).SetEntry(true);
								Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).SetActiveUser(true);
								Singleton<OperationManager>.Instance.SetAccessToken(monitorIndex, vo.Bearer);
								_isContinueReady[monitorIndex] = true;
							}, delegate
							{
								_state = ContinueSequence.Error;
								container.processManager.EnqueueMessage(monitorIndex, WindowMessageID.NetworkError);
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_ENTRY_AIME_ERROR, monitorIndex);
								_isContinueReady[monitorIndex] = true;
							}));
						}
					}
					else
					{
						ReLogin(monitorIndex);
					}
				}
				else
				{
					_isContinueReady[monitorIndex] = true;
				}
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50003, continueMonitor.MonitorIndex, 1));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 45002));
			}
		}

		private void ReLogin(int id)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(id);
			ulong userID = userData.Detail.UserID;
			string userName = userData.Detail.UserName;
			string accessCode = userData.Detail.AccessCode;
			string offlineID = userData.OfflineId;
			string dailyBonusDate = userData.Detail.DailyBonusDate;
			int netMember = userData.IsNetMember;
			UserData.UserIDType userType = userData.UserType;
			OptionHeadphonevolumeID headPhoneVol = userData.Option.HeadPhoneVolume;
			if (userType == UserData.UserIDType.New || userType == UserData.UserIDType.InheritFromFiNALE)
			{
				userType = UserData.UserIDType.Exist;
			}
			PacketHelper.StartPacket(new PacketUserLogin(userID, userData.Detail.AccessCode, Singleton<OperationManager>.Instance.GetAuthData(), delegate(UserLoginResponseVO vo)
			{
				if (vo.returnCode == 1)
				{
					UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(id);
					userData2.Initialize();
					userData2.SetEntry(true);
					userData2.SetActiveUser(true);
					if (!UserID.IsGuest(userID))
					{
						userData2.Detail.UserID = userID;
						userData2.Detail.UserName = userName;
						userData2.Detail.AccessCode = accessCode;
						userData2.Detail.DailyBonusDate = dailyBonusDate;
						userData2.OfflineId = offlineID;
						userData2.IsNetMember = netMember;
						userData2.UserType = userType;
						userData2.Option.HeadPhoneVolume = headPhoneVol;
					}
					Singleton<NetDataManager>.Instance.SetLoginVO(id, vo);
					Singleton<OperationManager>.Instance.SetAccessToken(id, vo.Bearer);
				}
				else
				{
					container.processManager.EnqueueMessage(id, WindowMessageID.EntryErrorAimeLogin);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_ENTRY_AIME_ERROR, id);
					_state = ContinueSequence.Error;
				}
				_isContinueReady[id] = true;
			}, delegate
			{
				_state = ContinueSequence.Error;
				container.processManager.EnqueueMessage(id, WindowMessageID.NetworkError);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_ENTRY_AIME_ERROR, id);
				_isContinueReady[id] = true;
			}));
		}

		private void NextGameOverProcess()
		{
			container.processManager.AddProcess(new FadeProcess(container, this, new GameOverProcess(container), FadeProcess.FadeType.Type3), 50);
		}

		private void NextContinueProcess()
		{
			container.processManager.AddProcess(new FadeProcess(container, this, new PlInformationProcess(true, container)), 50);
			container.processManager.AddProcess(new PleaseWaitProcess(container), 50);
		}
	}
}
