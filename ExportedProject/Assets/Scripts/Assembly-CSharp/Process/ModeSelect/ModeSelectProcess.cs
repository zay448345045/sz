using System.Collections.Generic;
using AMDaemon;
using Balance;
using DB;
using IO;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.MaiStudio.CardTypeName;
using Manager.UserDatas;
using Monitor.ModeSelect;
using Net;
using Process.CodeRead;
using Process.CourseSelect;
using Process.FriendSeasonRanking;
using UnityEngine;

namespace Process.ModeSelect
{
	public class ModeSelectProcess : ProcessBase
	{
		private enum ProcessState : byte
		{
			Wait = 0,
			Disp = 1,
			Released = 2
		}

		public enum ProccessActiveMode
		{
			Common = 0,
			Individual = 1
		}

		private ModeSelectMonitor[] _monitors;

		private ProcessState _state;

		public ProccessActiveMode _active_mode;

		public ModeSelectMonitor.MonitorState _monitor_state;

		public int _monitor_timer;

		public bool _isEnableOK;

		public bool _isCheckOK;

		public bool _isOK;

		public bool _isCheckLR;

		public bool _isRight;

		public bool _isLeft;

		public bool _isCheckTimeSkip;

		public bool _isTimeSkip;

		public bool _isEnableTimeSkip;

		public bool _isCheckSetting;

		public bool _isSetting;

		public bool _isCheckMission;

		public bool _isMission;

		public bool _isDecidedOK;

		public bool _isTimeUp;

		public int _decidedSelectModeType = -1;

		public bool _isCallSettingBlur;

		public bool _isCallCreditMain;

		public bool _isBlockingDecideCredit;

		public int _blockingCount;

		public int _creditPrevius;

		public int _creditCurrent;

		public int _creditCost;

		public int _isEntryNum;

		public int _isDecidedEntryNum;

		public int _isCanceledEntryNum;

		public bool _isSetAddTrackInfo;

		public bool _isFinishedDispInfoWindow;

		public bool _isJoinActiveModeCommon;

		public bool _isBlockingDecideBalance;

		public int _blockingCount2;

		public bool _isDispCanceledMessage;

		public int _canceldMessagePlayerID = -1;

		public bool[] _isActiveMission = new bool[2];

		public bool[] _isMajorVersionUp = new bool[2];

		private float _kaleidxScopeTimer;

		public ModeSelectProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public ModeSelectProcess(ProcessDataContainer dataContainer, params object[] args)
			: base(dataContainer)
		{
			if (args != null && args.Length == 2)
			{
				for (int i = 0; i < 2; i++)
				{
					_isMajorVersionUp[i] = (bool)args[i];
				}
			}
		}

		public override void OnAddProcess()
		{
		}

		public override void OnRelease()
		{
			if (_monitors == null)
			{
				return;
			}
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i] != null)
				{
					Object.Destroy(_monitors[i].gameObject);
				}
			}
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/ModeSelect/ModeSelectProcess");
			_monitors = new ModeSelectMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<ModeSelectMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<ModeSelectMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].Initialize(i, true);
				_monitors[i]._isMajorVersionUp = _isMajorVersionUp[i];
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (int j = 0; j < _monitors.Length; j++)
			{
				if (_monitors[j]._isEntry)
				{
					if (_monitors[j]._isGuest)
					{
						num2++;
					}
					if (Singleton<UserDataManager>.Instance.GetUserData(j).UserType == UserData.UserIDType.New)
					{
						num3++;
					}
					_isActiveMission[j] = Singleton<UserDataManager>.Instance.GetUserData(j).IsActiveMission();
					num++;
				}
			}
			for (int k = 0; k < _monitors.Length; k++)
			{
				_monitors[k]._isEntryNum = num;
			}
			_isEntryNum = num;
			if (num == _monitors.Length)
			{
				for (int l = 0; l < _monitors.Length; l++)
				{
					_monitors[l].SetModeSelectTypeDisable(2);
				}
				if (num3 > 0)
				{
					for (int m = 0; m < _monitors.Length; m++)
					{
						_monitors[m].SetModeSelectTypeDisable(1);
					}
				}
			}
			else if (num == _monitors.Length - 1)
			{
				if (num3 > 0 || num2 > 0)
				{
					for (int n = 0; n < _monitors.Length; n++)
					{
						_monitors[n].SetModeSelectTypeDisable(2);
					}
				}
				if (num3 > 0)
				{
					for (int num4 = 0; num4 < _monitors.Length; num4++)
					{
						_monitors[num4].SetModeSelectTypeDisable(1);
					}
				}
			}
			if (GameManager.IsEventMode)
			{
				for (int num5 = 0; num5 < _monitors.Length; num5++)
				{
					_monitors[num5].SetModeSelectTypeDisable(2);
					_monitors[num5].SetModeSelectTypeDisable(1);
				}
			}
			for (int num6 = 0; num6 < _monitors.Length; num6++)
			{
				_monitors[num6].InitSelector();
				_monitors[num6].SetMiniSelector();
				_monitors[num6].SetBigSelector();
			}
			bool flag = false;
			for (int num7 = 0; num7 < _monitors.Length; num7++)
			{
				if (_monitors[num7]._isAwake)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				container.processManager.PrepareTimer(99, 0, false, TimeUp);
				int num8 = 0;
				for (int num9 = 0; num9 < _monitors.Length; num9++)
				{
					if (_monitors[num9]._isAwake)
					{
						_monitors[num9]._isEnableTimer = true;
						_monitors[num9]._isTimerVisible = true;
						_monitors[num9]._isBothDecidedEntry = false;
						num8++;
					}
					else
					{
						container.processManager.SetVisibleTimer(num9, false);
					}
				}
				if (num8 == 2)
				{
					for (int num10 = 0; num10 < _monitors.Length; num10++)
					{
						_monitors[num10]._isBothDecidedEntry = true;
					}
				}
			}
			_creditPrevius = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.NowCredit;
			_creditCurrent = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.NowCredit;
			_creditCost = 0;
			container.processManager.NotificationFadeIn();
		}

		public bool SyncedState(ModeSelectMonitor.MonitorState current_monitor_state, ModeSelectMonitor.MonitorState next_monitor_state)
		{
			bool result = false;
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i]._isEntry)
				{
					num++;
				}
				if (_monitors[i]._state == current_monitor_state)
				{
					num2++;
				}
			}
			if (num2 == num)
			{
				_monitor_state = next_monitor_state;
				result = true;
			}
			return result;
		}

		public void SyncedParam(bool update)
		{
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i]._isEntry)
				{
					_monitors[i]._isEnableOK = _isEnableOK;
					_monitors[i]._isCheckOK = _isCheckOK;
					_monitors[i]._isOK = _isOK;
					_monitors[i]._isCheckLR = _isCheckLR;
					_monitors[i]._isRight = _isRight;
					_monitors[i]._isLeft = _isLeft;
					_monitors[i]._isEnableTimeSkip = _isEnableTimeSkip;
					_monitors[i]._isCheckTimeSkip = _isCheckTimeSkip;
					_monitors[i]._isTimeSkip = _isTimeSkip;
					_monitors[i]._isCheckSetting = _isCheckSetting;
					_monitors[i]._isSetting = _isSetting;
					_monitors[i]._isCheckMission = _isCheckMission;
					_monitors[i]._isMission = _isMission;
					if (update)
					{
						_monitors[i]._state = _monitor_state;
					}
				}
			}
		}

		public override void OnUpdate()
		{
			_creditPrevius = _creditCurrent;
			_creditCost = 0;
			base.OnUpdate();
			int num = 0;
			int num2 = 0;
			switch (_state)
			{
			case ProcessState.Wait:
			{
				_active_mode = ProccessActiveMode.Individual;
				_monitor_state = ModeSelectMonitor.MonitorState.None;
				_monitor_timer = 0;
				_state = ProcessState.Disp;
				for (int num15 = 0; num15 < _monitors.Length; num15++)
				{
					if (_monitors[num15]._isEntry)
					{
						UserData userData3 = Singleton<UserDataManager>.Instance.GetUserData(num15);
						UserDetail detail = userData3.Detail;
						UserOption option = userData3.Option;
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20010, num15, true));
						MessageUserInformationData messageUserInformationData = new MessageUserInformationData(num15, container.assetManager, detail, option.DispRate, true);
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20011, num15, messageUserInformationData));
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30008, num15, option.SubmonitorAppeal));
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30013, num15));
					}
				}
				break;
			}
			case ProcessState.Disp:
			{
				if (_monitors[0].IsEnd() && _monitors[1].IsEnd())
				{
					_state = ProcessState.Released;
					if (_monitors[0]._isCanceledEntry || _monitors[1]._isCanceledEntry)
					{
						for (int i = 0; i < _monitors.Length; i++)
						{
							if (_monitors[i]._isEntry && !_monitors[i]._isCanceledEntry)
							{
								_decidedSelectModeType = 0;
							}
						}
					}
					switch (_decidedSelectModeType)
					{
					case 0:
						GameManager.IsNormalMode = true;
						break;
					case 1:
						GameManager.IsCourseMode = true;
						break;
					case 2:
						GameManager.IsFreedomMode = true;
						break;
					}
					GameManager.SelectedModeID = _decidedSelectModeType;
					GameManager.SetMaxTrack();
					bool flag = false;
					int num3 = 0;
					num2 = 0;
					for (int j = 0; j < _monitors.Length; j++)
					{
						if (_monitors[j]._isAwake)
						{
							num3++;
							if (_monitors[j]._isCanceledEntry)
							{
								num2++;
							}
						}
					}
					if (num2 >= num3)
					{
						flag = true;
					}
					for (int k = 0; k < _monitors.Length; k++)
					{
						if (_monitors[k]._isEntry && _monitors[k]._isCanceledEntry)
						{
							NetPacketUtil.ForcedUserLogout(k);
							Singleton<UserDataManager>.Instance.GetUserData(k).SetEntry(false);
							Singleton<UserDataManager>.Instance.GetUserData(k).Initialize();
							Singleton<UserDataManager>.Instance.SetDefault(k);
							Singleton<NetDataManager>.Instance.GetNetUserData(k).Clear();
							_monitors[k]._isEntry = false;
							container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20000));
						}
					}
					if (flag)
					{
						container.processManager.AddProcess(new FadeProcess(container, this, new AdvertiseProcess(container)), 50);
						container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20000));
					}
					else
					{
						if (!GameManager.IsFreedomMode)
						{
							int num4 = 0;
							int num5 = 0;
							for (int l = 0; l < _monitors.Length; l++)
							{
								if (_monitors[l]._isAwake && _monitors[l]._isDecidedEntry)
								{
									int decidedSelectModeType = _monitors[l]._decidedSelectModeType;
									int num6 = _monitors[l].GetSelectorCreditNum(decidedSelectModeType, _monitors[l]._isNewAime);
									if (!_monitors[l]._isCreditResult)
									{
										num6 = 0;
									}
									num4++;
									num5 += num6;
								}
							}
							if (num4 > 0 && num5 > 0)
							{
								switch (num4)
								{
								case 1:
									SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.bookkeep.addCredit1P((uint)num5);
									break;
								case 2:
									SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.bookkeep.addCredit2P((uint)num5);
									break;
								default:
									SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.bookkeep.addCredit1P((uint)num5);
									break;
								}
							}
						}
						int monitorIndex = -1;
						for (int m = 0; m < _monitors.Length; m++)
						{
							if (_monitors[m]._isCanceledEntry)
							{
								monitorIndex = m;
							}
						}
						for (int n = 0; n < _monitors.Length; n++)
						{
							_monitors[n].SetGotoParam();
						}
						if (!GameManager.IsGotoCodeRead)
						{
							int[] array = new int[_monitors.Length];
							for (int num7 = 0; num7 < _monitors.Length; num7++)
							{
								array[num7] = 0;
							}
							for (int num8 = 0; num8 < _monitors.Length; num8++)
							{
								if (_monitors[num8]._isAwake && _monitors[num8]._isDecidedEntry)
								{
									List<int> selectedCardList = Singleton<UserDataManager>.Instance.GetUserData(num8).Extend.SelectedCardList;
									if (selectedCardList.Count > 0 && selectedCardList[0] != 0)
									{
										array[num8] = selectedCardList[0];
									}
								}
							}
							for (int num9 = 0; num9 < _monitors.Length; num9++)
							{
								if (_monitors[num9]._isAwake && _monitors[num9]._isDecidedEntry)
								{
									CodeReadProcess.CardStatus status;
									UserCard userCard = CodeReadProcess.GetUserCard(num9, array[num9], out status);
									bool flag2 = false;
									if (userCard != null)
									{
										flag2 = CodeReadProcess.IsInPeriod(userCard.startDate, userCard.endDataDate) && status == CodeReadProcess.CardStatus.Normal;
									}
									Singleton<UserDataManager>.Instance.GetUserData(num9).Detail.CardType = ((!flag2) ? 1 : array[num9]);
									if (userCard == null || status == CodeReadProcess.CardStatus.Unowned)
									{
										Singleton<UserDataManager>.Instance.GetUserData(num9).Detail.CardType = 0;
									}
									if (Singleton<UserDataManager>.Instance.GetUserData(num9).Detail.CardType > 1)
									{
										string dxCardTypeText = CodeReadProcess.GetDxCardTypeText((Table)Singleton<UserDataManager>.Instance.GetUserData(num9).Detail.CardType);
										Sprite sprite = Resources.Load<Sprite>("Process/Common/Sprites/UpperMonitor/UI_CMN_DXPass_" + dxCardTypeText);
										container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30005, num9, sprite));
									}
									CardTypeData cardType = Singleton<DataManager>.Instance.GetCardType(Singleton<UserDataManager>.Instance.GetUserData(num9).Detail.CardType);
									if (cardType != null)
									{
										GameManager.SetCardEffect(cardType.extendBitParameter, num9);
									}
								}
							}
						}
						if (GameManager.IsEventMode)
						{
							if (GameManager.IsCourseMode)
							{
								container.processManager.AddProcess(new FadeProcess(container, this, new CourseSelectProcess(container), monitorIndex), 50);
							}
							else
							{
								container.processManager.AddProcess(new FadeProcess(container, this, new MusicSelectProcess(container), monitorIndex), 50);
							}
						}
						else
						{
							for (int num10 = 0; num10 < _monitors.Length; num10++)
							{
								if (!_monitors[num10]._isEntry)
								{
									continue;
								}
								UserData userData = Singleton<UserDataManager>.Instance.GetUserData(num10);
								if (!userData.IsGuest())
								{
									Singleton<TicketManager>.Instance.checkAndSaveEventTicketGet(num10);
									if (userData.Detail.FirstPlayOnDay)
									{
										Singleton<MissionManager>.Instance.IsCheckClear(num10, MissionTypeID.Login);
									}
									if (userData.FriendBonusData.ReturnCode > 0 && !userData.WeeklyData.FriendBonusFlag)
									{
										userData.AddFriendBonusMile((int)userData.FriendBonusData.GetMiles);
										userData.WeeklyData.FriendBonusFlag = true;
									}
								}
							}
							if (Singleton<OperationManager>.Instance.IsAliveServer && Singleton<UserDataManager>.Instance.IsDoubleAimeUser() && GameManager.FriendRegistReturnCode > 0 && !Singleton<UserDataManager>.Instance.IsSkipAddFriendProcess() && !GameManager.IsSelectContinue[0] && !GameManager.IsSelectContinue[1])
							{
								container.processManager.AddProcess(new FadeProcess(container, this, new AddFriendProcess(container, _monitors[0]._isMajorVersionUp, _monitors[1]._isMajorVersionUp), monitorIndex), 50);
							}
							else if (Singleton<FestaManager>.Instance.isOpenFestaResult && Singleton<FestaManager>.Instance.CanAnyUserWatchFestaResult() && GameManager.IsNormalMode && !GameManager.IsEventMode)
							{
								container.processManager.AddProcess(new FadeProcess(container, this, new FestaFinalResultProcess(container, _monitors[0]._isMajorVersionUp, _monitors[1]._isMajorVersionUp), monitorIndex), 50);
							}
							else
							{
								container.processManager.AddProcess(new FadeProcess(container, this, new FriendSeasonRankingProcess(container, _monitors[0]._isMajorVersionUp, _monitors[1]._isMajorVersionUp), monitorIndex), 50);
							}
							for (int num11 = 0; num11 < _monitors.Length; num11++)
							{
								UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(num11);
								userData2.Detail.SetPairFirstOnDay(num11);
								if (!userData2.IsGuest() && userData2.Detail.FirstPairPlayOnDay)
								{
									Singleton<MissionManager>.Instance.IsCheckClear(num11, MissionTypeID.Buddy);
								}
							}
						}
					}
					if (_isCallCreditMain)
					{
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30001));
						_isCallCreditMain = false;
					}
					for (int num12 = 0; num12 < _monitors.Length; num12++)
					{
						if (_monitors[num12]._isAwake && _monitors[num12]._isCanceledEntry && _monitors[num12]._isEntryNum >= 2 && container.processManager.IsOpening(num12, WindowPositionID.Middle) && (_monitors[num12]._isCanceledEntryNum >= _monitors[num12]._isEntryNum || _monitors[num12]._isDecidedEntryNum >= _monitors[num12]._isEntryNum || _monitors[num12]._isDecidedEntryNum + _monitors[num12]._isCanceledEntryNum >= _monitors[num12]._isEntryNum))
						{
							container.processManager.CloseWindow(num12);
						}
					}
					break;
				}
				if (!_isCallCreditMain)
				{
					for (int num13 = 0; num13 < _monitors.Length; num13++)
					{
						if (_monitors[num13]._isAwake && _monitors[num13]._state >= ModeSelectMonitor.MonitorState.SelectCardFadeInJudge)
						{
							container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30000));
							_isCallCreditMain = true;
							break;
						}
					}
				}
				for (int num14 = 0; num14 < _monitors.Length; num14++)
				{
					if (!_monitors[num14]._isAwake || !_monitors[num14]._isCanceledEntry || _monitors[num14]._isEntryNum < 2)
					{
						continue;
					}
					if (!container.processManager.IsOpening(num14, WindowPositionID.Middle))
					{
						if (_monitors[num14]._isCanceledEntryNum < _monitors[num14]._isEntryNum && _monitors[num14]._isDecidedEntryNum < _monitors[num14]._isEntryNum && _monitors[num14]._isDecidedEntryNum + _monitors[num14]._isCanceledEntryNum < _monitors[num14]._isEntryNum)
						{
							container.processManager.EnqueueMessage(num14, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
						}
					}
					else if (container.processManager.IsOpening(num14, WindowPositionID.Middle) && (_monitors[num14]._isCanceledEntryNum >= _monitors[num14]._isEntryNum || _monitors[num14]._isDecidedEntryNum >= _monitors[num14]._isEntryNum || _monitors[num14]._isDecidedEntryNum + _monitors[num14]._isCanceledEntryNum >= _monitors[num14]._isEntryNum) && (!_isDispCanceledMessage || _canceldMessagePlayerID != num14))
					{
						container.processManager.CloseWindow(num14);
					}
				}
				break;
			}
			}
			for (int num16 = 0; num16 < _monitors.Length; num16++)
			{
				if (_monitors[num16]._isAwake && _monitors[num16]._isEnableTimer && !_monitors[num16]._isTimeUp && container.processManager.IsTimeUp(num16))
				{
					container.processManager.ForceTimeUp(num16);
					container.processManager.SetVisibleTimer(num16, false);
					_monitors[num16]._isEnableTimer = false;
					_monitors[num16]._isTimeUp = true;
				}
			}
			if (_isCallCreditMain)
			{
				int num17 = 0;
				int num18 = 0;
				int num19 = 0;
				int num20 = 0;
				int num21 = 0;
				int num22 = 0;
				bool flag3 = false;
				int num23 = 0;
				for (int num24 = 0; num24 < _monitors.Length; num24++)
				{
					if (!_monitors[num24]._isAwake)
					{
						continue;
					}
					num17 = _monitors[num24].GetSelectorCreditNum(_monitors[num24]._decidedSelectModeType, _monitors[num24]._isNewAime);
					num18 = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.NowCredit;
					num21 = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.CoinToCredit;
					num22 = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.Remain;
					if (num21 > 1)
					{
						flag3 = true;
						num23 = num21 * num17;
						num23 -= num21 * num18;
						if (num23 < 0)
						{
							num23 = 0;
						}
						num23 -= num22;
						if (num23 < 0)
						{
							num23 = 0;
						}
						num19 = num23 / num21;
						num23 %= num21;
					}
					else if (!flag3)
					{
						num19 = num17 - num18;
						if (num19 < 0)
						{
							num19 = 0;
						}
					}
					if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsFreePlay())
					{
						num19 = 0;
					}
					if (flag3)
					{
						if (num19 != 0 || num23 != 0)
						{
							num20 = num19;
							_monitors[num24]._needCreditNum = num19;
							_monitors[num24]._needCoinNum = num20;
							_monitors[num24]._needCreditDenominator = num21;
							_monitors[num24]._needCreditNumerator = num23;
							_monitors[num24]._isNeedCreditFraction = true;
						}
						else
						{
							num20 = 0;
							_monitors[num24]._needCreditNum = 0;
							_monitors[num24]._needCoinNum = 0;
							_monitors[num24]._needCreditDenominator = num21;
							_monitors[num24]._needCreditNumerator = 0;
							_monitors[num24]._isNeedCreditFraction = true;
						}
					}
					else if (!flag3)
					{
						if (num19 > 0)
						{
							num20 = num19;
							_monitors[num24]._needCreditNum = num19;
							_monitors[num24]._needCoinNum = num20;
							_monitors[num24]._needCreditDenominator = 1;
							_monitors[num24]._needCreditNumerator = 0;
							_monitors[num24]._isNeedCreditFraction = false;
						}
						else
						{
							num20 = 0;
							_monitors[num24]._needCreditNum = 0;
							_monitors[num24]._needCoinNum = 0;
							_monitors[num24]._needCreditDenominator = 1;
							_monitors[num24]._needCreditNumerator = 0;
							_monitors[num24]._isNeedCreditFraction = false;
						}
					}
					_monitors[num24].SetNeedCreditNum();
				}
				if (_isBlockingDecideCredit)
				{
					_blockingCount++;
					if (_blockingCount > 5)
					{
						_isBlockingDecideCredit = false;
						for (int num25 = 0; num25 < _monitors.Length; num25++)
						{
							if (_monitors[num25]._isAwake)
							{
								_monitors[num25]._isBlockingDecideCredit = false;
							}
						}
					}
				}
				if (_isBlockingDecideBalance)
				{
					_blockingCount2++;
					if (_blockingCount2 > 5)
					{
						_isBlockingDecideBalance = false;
						for (int num26 = 0; num26 < _monitors.Length; num26++)
						{
							if (_monitors[num26]._isAwake)
							{
								_monitors[num26]._isBlockingDecideBalance = false;
							}
						}
					}
				}
				int num27 = 0;
				for (int num28 = 0; num28 < _monitors.Length; num28++)
				{
					int num29 = (num28 + 1) % _monitors.Length;
					if (_monitors[num28]._isAwake && _monitors[num28]._isResetAnotherBalanceBlocking)
					{
						if (_monitors[num29]._isAwake && _monitors[num29]._isOwnBalanceBlocking)
						{
							_monitors[num29]._isOwnBalanceBlocking = false;
						}
						_monitors[num28]._isResetAnotherBalanceBlocking = false;
						if (num27 == 0)
						{
							Singleton<OperationManager>.Instance.SetCoinBlockerMode(CoinBlocker.Mode.Game);
							num27++;
						}
					}
				}
				if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.IsEnableEmoneyExecute)
				{
					for (int num30 = 0; num30 < _monitors.Length; num30++)
					{
						if (!_monitors[num30]._isAwake)
						{
							continue;
						}
						if ((AMDaemon.EMoney.IsAuthCompleted && (!AMDaemon.EMoney.IsServiceAlive || !AMDaemon.EMoney.Operation.CanOperateDeal)) || SingletonStateMachine<AmManager, AmManager.EState>.Instance.IsEmoneyUnconfirm)
						{
							if (!_monitors[num30]._isBalanceNetworkDisconnection)
							{
								_monitors[num30]._isBalanceNetworkDisconnection = true;
							}
						}
						else if (((AMDaemon.EMoney.IsAuthCompleted && AMDaemon.EMoney.IsServiceAlive && AMDaemon.EMoney.Operation.CanOperateDeal) || !SingletonStateMachine<AmManager, AmManager.EState>.Instance.IsEmoneyUnconfirm) && _monitors[num30]._isBalanceNetworkDisconnection)
						{
							_monitors[num30]._isBalanceNetworkDisconnection = false;
						}
					}
				}
			}
			if (_active_mode == ProccessActiveMode.Common)
			{
				CommonViewUpdate();
				SyncedParam(false);
				ModeSelectMonitor.MonitorState monitorState = ModeSelectMonitor.MonitorState.None;
				ModeSelectMonitor.MonitorState monitorState2 = ModeSelectMonitor.MonitorState.None;
				switch (_monitor_state)
				{
				case ModeSelectMonitor.MonitorState.SelectCardMoveRight:
				case ModeSelectMonitor.MonitorState.SelectCardMoveLeft:
					monitorState = ModeSelectMonitor.MonitorState.SelectCardWaitSyncBoth;
					monitorState2 = monitorState;
					SyncedState(monitorState, monitorState2);
					break;
				case ModeSelectMonitor.MonitorState.SelectCardWaitSyncBoth:
					monitorState = ModeSelectMonitor.MonitorState.SelectCardWaitSyncBoth;
					monitorState2 = ModeSelectMonitor.MonitorState.SelectCardWait;
					if (SyncedState(monitorState, monitorState2))
					{
						_isRight = false;
						_isLeft = false;
						SyncedParam(true);
					}
					break;
				case ModeSelectMonitor.MonitorState.SettingOpen_SyncAnimWait:
					monitorState = ModeSelectMonitor.MonitorState.SettingOpen_SyncBothReached;
					monitorState2 = monitorState;
					SyncedState(monitorState, monitorState2);
					_isCheckSetting = false;
					_isCheckMission = false;
					break;
				case ModeSelectMonitor.MonitorState.SettingOpen_SyncBothReached:
					monitorState = ModeSelectMonitor.MonitorState.SettingOpen_SyncBothReached;
					monitorState2 = ModeSelectMonitor.MonitorState.SettingWait;
					if (SyncedState(monitorState, monitorState2))
					{
						_isRight = false;
						_isLeft = false;
						_isCheckOK = false;
						_isCheckLR = false;
						_isCheckSetting = true;
						_isCheckMission = false;
						SyncedParam(true);
					}
					break;
				case ModeSelectMonitor.MonitorState.SettingClose_SyncAnimWait:
					monitorState = ModeSelectMonitor.MonitorState.SettingClose_SyncBothReached;
					monitorState2 = monitorState;
					SyncedState(monitorState, monitorState2);
					_isCheckSetting = false;
					_isCheckMission = false;
					break;
				case ModeSelectMonitor.MonitorState.SettingClose_SyncBothReached:
					monitorState = ModeSelectMonitor.MonitorState.SettingClose_SyncBothReached;
					monitorState2 = ModeSelectMonitor.MonitorState.SelectCardWait;
					if (SyncedState(monitorState, monitorState2))
					{
						_isRight = false;
						_isLeft = false;
						_isCheckOK = true;
						_isCheckLR = true;
						_isCheckSetting = true;
						_isCheckMission = true;
						OKStart();
						SyncedParam(true);
					}
					break;
				case ModeSelectMonitor.MonitorState.MissionOpen_SyncAnimWait:
					monitorState = ModeSelectMonitor.MonitorState.MissionOpen_SyncBothReached;
					monitorState2 = monitorState;
					SyncedState(monitorState, monitorState2);
					_isCheckSetting = false;
					_isCheckMission = false;
					break;
				case ModeSelectMonitor.MonitorState.MissionOpen_SyncBothReached:
					monitorState = ModeSelectMonitor.MonitorState.MissionOpen_SyncBothReached;
					monitorState2 = ModeSelectMonitor.MonitorState.MissionWait;
					if (SyncedState(monitorState, monitorState2))
					{
						_isRight = false;
						_isLeft = false;
						_isCheckOK = false;
						_isCheckLR = false;
						_isCheckSetting = false;
						_isCheckMission = true;
						SyncedParam(true);
					}
					break;
				case ModeSelectMonitor.MonitorState.MissionClose_SyncAnimWait:
					monitorState = ModeSelectMonitor.MonitorState.MissionClose_SyncBothReached;
					monitorState2 = monitorState;
					SyncedState(monitorState, monitorState2);
					_isCheckSetting = false;
					_isCheckMission = false;
					break;
				case ModeSelectMonitor.MonitorState.MissionClose_SyncBothReached:
					monitorState = ModeSelectMonitor.MonitorState.MissionClose_SyncBothReached;
					monitorState2 = ModeSelectMonitor.MonitorState.SelectCardWait;
					if (SyncedState(monitorState, monitorState2))
					{
						_isRight = false;
						_isLeft = false;
						_isCheckOK = true;
						_isCheckLR = true;
						_isCheckSetting = true;
						_isCheckMission = true;
						OKStart();
						SyncedParam(true);
					}
					break;
				}
				for (int num31 = 0; num31 < _monitors.Length; num31++)
				{
					if (_monitors[num31]._isEntry)
					{
						switch (_monitors[num31]._state)
						{
						default:
							_monitors[num31]._state = _monitor_state;
							break;
						case ModeSelectMonitor.MonitorState.SelectCardWaitSyncBoth:
						case ModeSelectMonitor.MonitorState.SettingOpen_SyncBothReached:
						case ModeSelectMonitor.MonitorState.SettingClose_SyncBothReached:
						case ModeSelectMonitor.MonitorState.MissionOpen_SyncBothReached:
						case ModeSelectMonitor.MonitorState.MissionClose_SyncBothReached:
							break;
						}
					}
					if (_monitors[num31]._isEnableTimer && (_monitors[num31]._isDecidedEntry || _monitors[num31]._isCanceledEntry) && _monitors[num31]._isTimerVisible)
					{
						container.processManager.IsTimeCounting(num31, false);
						container.processManager.SetVisibleTimer(num31, false);
						_monitors[num31]._isTimerVisible = false;
					}
				}
			}
			else
			{
				int num32 = 0;
				if (!_isFinishedDispInfoWindow)
				{
					for (int num33 = 0; num33 < _monitors.Length; num33++)
					{
						if (_monitors[num33]._isAwake && _monitors[num33]._state >= ModeSelectMonitor.MonitorState.SelectCardFadeInSyncWait)
						{
							num32++;
						}
					}
					if (num32 >= _isEntryNum)
					{
						for (int num34 = 0; num34 < _monitors.Length; num34++)
						{
							if (_monitors[num34]._isAwake)
							{
								container.processManager.ForcedCloseWindow(num34);
								_monitors[num34]._isCallBlur = false;
							}
						}
						_isFinishedDispInfoWindow = true;
					}
					else
					{
						for (int num35 = 0; num35 < _monitors.Length; num35++)
						{
							if (_monitors[num35]._isAwake && _monitors[num35]._state >= ModeSelectMonitor.MonitorState.SelectCardFadeInSyncWait)
							{
								if (!container.processManager.IsOpening(num35, WindowPositionID.Middle))
								{
									container.processManager.EnqueueMessage(num35, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
								}
								_monitors[num35]._isCallBlur = true;
							}
						}
					}
				}
				bool flag4 = false;
				bool flag5 = false;
				int num36 = 0;
				int num37 = 0;
				int num38 = 0;
				if (!_isSetAddTrackInfo)
				{
					for (int num39 = 0; num39 < _monitors.Length; num39++)
					{
						if (_monitors[num39]._isAwake && (_monitors[num39]._isDecidedEntry || _monitors[num39]._isCanceledEntry) && _monitors[num39]._state >= ModeSelectMonitor.MonitorState.EntryTimeOutJudge)
						{
							num36++;
						}
					}
					if (num36 >= _isEntryNum)
					{
						switch (_isEntryNum)
						{
						case 1:
							if (_isCanceledEntryNum >= _isEntryNum)
							{
								flag4 = false;
							}
							else if (_isDecidedEntryNum >= _isEntryNum)
							{
								flag4 = true;
							}
							break;
						case 2:
							if (_isCanceledEntryNum >= _isEntryNum)
							{
								flag4 = false;
							}
							else if (_isDecidedEntryNum >= _isEntryNum)
							{
								flag4 = true;
							}
							else if (_isDecidedEntryNum + _isCanceledEntryNum >= _isEntryNum)
							{
								flag4 = true;
							}
							break;
						}
					}
					if (flag4)
					{
						for (int num40 = 0; num40 < _monitors.Length; num40++)
						{
							if (_monitors[num40]._isAwake && (_monitors[num40]._isDecidedEntry || _monitors[num40]._isCanceledEntry) && _monitors[num40]._state >= ModeSelectMonitor.MonitorState.AddTrackInfoJudgeWait)
							{
								num37++;
								if (_monitors[num40]._isDecidedEntry)
								{
									num38++;
								}
							}
						}
					}
					if (num37 >= _isEntryNum)
					{
						flag5 = true;
					}
				}
				for (int num41 = 0; num41 < _monitors.Length; num41++)
				{
					if (_monitors[num41]._isDispInfoWindow)
					{
						if (_monitors[num41]._info_timer != 0)
						{
							_monitors[num41]._info_timer--;
						}
						WindowMessageID windowMessageID = WindowMessageID.ModeSelectFirst;
						uint info_timer = 180u;
						uint info_timer2 = 420u;
						if (_monitors[num41]._isDispInfoWindow)
						{
							if (_monitors[num41]._windowMessageList.Count > 0 && _monitors[num41]._info_count < _monitors[num41]._windowMessageList.Count)
							{
								windowMessageID = _monitors[num41]._windowMessageList[(int)_monitors[num41]._info_count];
							}
							info_timer = 120u;
							info_timer2 = 420u;
						}
						switch (_monitors[num41]._info_state)
						{
						case ModeSelectMonitor.InfoWindowState.None:
							_monitors[num41]._isCallBlur = true;
							_monitors[num41].ResetOKStart();
							if (!container.processManager.IsOpening(num41, WindowPositionID.Middle))
							{
								container.processManager.EnqueueMessage(num41, windowMessageID, WindowPositionID.Middle);
								_monitors[num41]._info_state = ModeSelectMonitor.InfoWindowState.Open;
							}
							break;
						case ModeSelectMonitor.InfoWindowState.Judge:
							_monitors[num41].ResetOKStart();
							if (!container.processManager.IsOpening(num41, WindowPositionID.Middle))
							{
								container.processManager.EnqueueMessage(num41, windowMessageID, WindowPositionID.Middle);
								_monitors[num41]._info_state = ModeSelectMonitor.InfoWindowState.Open;
							}
							break;
						case ModeSelectMonitor.InfoWindowState.Open:
							_monitors[num41]._info_state = ModeSelectMonitor.InfoWindowState.OpenWait;
							_monitors[num41]._info_timer = info_timer;
							if (!_monitors[num41]._isInfoWindowVoice)
							{
								_monitors[num41]._isInfoWindowVoice = true;
							}
							break;
						case ModeSelectMonitor.InfoWindowState.OpenWait:
							if (_monitors[num41]._info_timer == 0)
							{
								_monitors[num41].OKStart();
								_monitors[num41]._info_state = ModeSelectMonitor.InfoWindowState.Wait;
								_monitors[num41]._info_timer = info_timer2;
							}
							break;
						case ModeSelectMonitor.InfoWindowState.Wait:
							if (_monitors[num41]._isOK)
							{
								_monitors[num41]._info_timer = 0u;
							}
							if (_monitors[num41]._info_timer == 0)
							{
								_monitors[num41].ResetOKStart();
								_monitors[num41]._info_state = ModeSelectMonitor.InfoWindowState.Close;
							}
							break;
						case ModeSelectMonitor.InfoWindowState.Close:
							container.processManager.CloseWindow(num41);
							if (_monitors[num41]._isEntry && !_monitors[num41]._isGuest && _monitors[num41]._isDispInfoWindow)
							{
								if (_monitors[num41]._windowMessageList.Count > 0 && _monitors[num41]._info_count < _monitors[num41]._windowMessageList.Count)
								{
									windowMessageID = _monitors[num41]._windowMessageList[(int)_monitors[num41]._info_count];
								}
								switch (windowMessageID)
								{
								case WindowMessageID.ModeSelectFirst:
									Singleton<UserDataManager>.Instance.GetUserData(num41).Detail.ContentBit.SetFlag(ContentBitID.FirstModeSelect, true);
									break;
								case WindowMessageID.Mission:
									Singleton<UserDataManager>.Instance.GetUserData(num41).Detail.ContentBit.SetFlag(ContentBitID.FirstMission, true);
									break;
								}
							}
							if (_monitors[num41]._windowMessageList.Count <= 0 || _monitors[num41]._info_count >= _monitors[num41]._windowMessageList.Count - 1)
							{
								_monitors[num41]._info_state = ModeSelectMonitor.InfoWindowState.CloseWait;
								break;
							}
							_monitors[num41]._info_count++;
							_monitors[num41]._info_state = ModeSelectMonitor.InfoWindowState.Judge;
							break;
						case ModeSelectMonitor.InfoWindowState.CloseWait:
							_monitors[num41]._info_state = ModeSelectMonitor.InfoWindowState.End;
							if (_monitors[num41]._isDispInfoWindow)
							{
								_monitors[num41]._isDispInfoWindow = false;
							}
							break;
						}
					}
					_monitors[num41].ViewUpdate();
					if (_monitors[num41]._isEnableTimer && (_monitors[num41]._isDecidedEntry || _monitors[num41]._isCanceledEntry) && _monitors[num41]._isTimerVisible)
					{
						container.processManager.IsTimeCounting(num41, false);
						container.processManager.SetVisibleTimer(num41, false);
						_monitors[num41]._isTimerVisible = false;
					}
				}
				if (_isFinishedDispInfoWindow && !_isJoinActiveModeCommon)
				{
					for (int num42 = 0; num42 < _monitors.Length; num42++)
					{
						if (_monitors[num42]._isAwake)
						{
							_monitors[num42]._state = ModeSelectMonitor.MonitorState.SelectCardWaitInit;
							_monitors[num42]._active_mode = ProccessActiveMode.Common;
						}
					}
					_active_mode = ProccessActiveMode.Common;
					_monitor_state = ModeSelectMonitor.MonitorState.SelectCardWaitInit;
					_isJoinActiveModeCommon = true;
				}
				if (!_isSetAddTrackInfo && flag5)
				{
					int num43 = -1;
					_isSetAddTrackInfo = true;
					switch (num38)
					{
					case 1:
					{
						for (int num45 = 0; num45 < _monitors.Length; num45++)
						{
							if (_monitors[num45]._isAwake && _monitors[num45]._isDecidedEntry)
							{
								num43 = num45;
								break;
							}
						}
						if (num43 >= 0)
						{
							int num46 = num43;
							if (_decidedSelectModeType == 0)
							{
								_monitors[num46]._state = ModeSelectMonitor.MonitorState.Finish;
								_monitors[num46]._addTrackType = 2;
								GameManager.IsMaxTrack = false;
								if (GameManager.IsEventMode)
								{
									_monitors[num46]._state = ModeSelectMonitor.MonitorState.Finish;
									_monitors[num46]._addTrackType = 1;
									GameManager.IsMaxTrack = false;
								}
								else if (_monitors[num46]._isWeekDayBonus)
								{
									_monitors[num46]._state = ModeSelectMonitor.MonitorState.AddTrackInfoFadeIn;
									_monitors[num46]._addTrackType = 4;
									GameManager.IsMaxTrack = true;
								}
								else if (_monitors[num46]._isDailyBonus)
								{
									_monitors[num46]._state = ModeSelectMonitor.MonitorState.AddTrackInfoFadeIn;
									_monitors[num46]._addTrackType = 3;
									GameManager.IsMaxTrack = true;
								}
							}
							else
							{
								_monitors[num46]._state = ModeSelectMonitor.MonitorState.Finish;
								_monitors[num46]._addTrackType = 0;
							}
							switch (_monitors[num46]._addTrackType)
							{
							case 3:
								container.processManager.EnqueueMessage(num46, WindowMessageID.EntryDoneEntryDailyBonus, WindowPositionID.Middle);
								break;
							case 4:
								container.processManager.EnqueueMessage(num46, WindowMessageID.EntryDoneEntryWeekdayBonus, WindowPositionID.Middle);
								break;
							}
						}
						int num47 = -1;
						if (num43 >= 0)
						{
							num47 = num43 + 1;
							num47 %= 2;
						}
						if (_isEntryNum == 2 && num47 >= 0)
						{
							int monitorId = num47;
							container.processManager.EnqueueMessage(monitorId, WindowMessageID.ModeSelectWhichOneTimeOut, WindowPositionID.Middle);
							_isDispCanceledMessage = true;
							_canceldMessagePlayerID = num47;
						}
						break;
					}
					case 2:
					{
						for (int num44 = 0; num44 < _monitors.Length; num44++)
						{
							if (!_monitors[num44]._isAwake || !_monitors[num44]._isDecidedEntry)
							{
								continue;
							}
							if (_decidedSelectModeType == 0)
							{
								_monitors[num44]._state = ModeSelectMonitor.MonitorState.AddTrackInfoFadeIn;
								_monitors[num44]._addTrackType = 6;
								GameManager.IsMaxTrack = true;
								if (GameManager.IsEventMode)
								{
									_monitors[num44]._state = ModeSelectMonitor.MonitorState.AddTrackInfoFadeIn;
									_monitors[num44]._addTrackType = 5;
									GameManager.IsMaxTrack = false;
								}
								else if (Singleton<UserDataManager>.Instance.GetUserData(num44).UserType == UserData.UserIDType.New)
								{
									_monitors[num44]._state = ModeSelectMonitor.MonitorState.AddTrackInfoFadeIn;
									_monitors[num44]._addTrackType = 7;
									GameManager.IsMaxTrack = true;
								}
							}
							else
							{
								_monitors[num44]._state = ModeSelectMonitor.MonitorState.AddTrackInfoFadeIn;
								_monitors[num44]._addTrackType = 0;
							}
							switch (_monitors[num44]._addTrackType)
							{
							case 6:
								container.processManager.EnqueueMessage(num44, WindowMessageID.EntryDoneEntryTwoPlayer, WindowPositionID.Middle);
								break;
							case 7:
								container.processManager.EnqueueMessage(num44, WindowMessageID.EntryDoneEntryTwoPlayerNew, WindowPositionID.Middle);
								break;
							}
						}
						break;
					}
					}
					for (int num48 = 0; num48 < _monitors.Length; num48++)
					{
						bool flag6 = false;
						if (_monitors[num48]._isAwake && _monitors[num48]._isDecidedEntry)
						{
							switch (_monitors[num48]._addTrackType)
							{
							case 3:
								flag6 = true;
								break;
							case 4:
								flag6 = true;
								break;
							case 6:
								flag6 = true;
								break;
							case 7:
								flag6 = true;
								break;
							}
						}
						if (flag6)
						{
							_monitors[num48]._isCallBlur = false;
							_monitors[num48].SetLastBlur();
							_monitors[num48]._isCallLastBlur = true;
						}
					}
				}
			}
			if (_isSetting || _isMission)
			{
				if (!_isCallSettingBlur)
				{
					for (int num49 = 0; num49 < _monitors.Length; num49++)
					{
						_monitors[num49]._isChangeSettingSibling = true;
						_monitors[num49].SetSettingBlur();
					}
					_isCallSettingBlur = true;
				}
			}
			else if (_isCallSettingBlur)
			{
				for (int num50 = 0; num50 < _monitors.Length; num50++)
				{
					_monitors[num50]._isChangeSettingSibling = false;
					_monitors[num50].ResetSettingBlur();
				}
				_isCallSettingBlur = false;
			}
			for (int num51 = 0; num51 < _monitors.Length; num51++)
			{
				if (_monitors[num51]._isCallBlur)
				{
					if (!_monitors[num51]._isChangeSibling)
					{
						_monitors[num51]._isChangeSibling = true;
						_monitors[num51].SetBlur();
					}
				}
				else if (_monitors[num51]._isChangeSibling)
				{
					_monitors[num51]._isChangeSibling = false;
					_monitors[num51].ResetBlur();
				}
			}
			for (int num52 = 0; num52 < _monitors.Length; num52++)
			{
				if (!_monitors[num52]._isBothDecidedEntry || _monitors[num52]._isDecidedEntry)
				{
					continue;
				}
				for (int num53 = 0; num53 < _monitors.Length; num53++)
				{
					if (num52 != num53 && !_monitors[num53]._isBothDecidedEntry && _monitors[num53]._isDecidedEntry)
					{
						_monitors[num52]._isDecidedEntry = true;
						break;
					}
				}
			}
			for (int num54 = 0; num54 < _monitors.Length; num54++)
			{
				if (_monitors[num54]._isEnableTimer && _monitors[num54]._isDecidedEntry && !_monitors[num54]._isTimeUp)
				{
					container.processManager.ForceTimeUp(num54);
					_monitors[num54]._isTimeUp = true;
				}
			}
			num = 0;
			num2 = 0;
			for (int num55 = 0; num55 < _monitors.Length; num55++)
			{
				if (_monitors[num55]._isAwake)
				{
					if (_monitors[num55]._isDecidedEntry)
					{
						num++;
					}
					if (_monitors[num55]._isCanceledEntry)
					{
						num2++;
					}
					if (_monitors[num55]._isDecidedEntry && _decidedSelectModeType == -1)
					{
						_decidedSelectModeType = _monitors[num55]._decidedSelectModeType;
					}
				}
			}
			for (int num56 = 0; num56 < _monitors.Length; num56++)
			{
				_monitors[num56]._isDecidedEntryNum = num;
				_monitors[num56]._isCanceledEntryNum = num2;
			}
			_isDecidedEntryNum = num;
			_isCanceledEntryNum = num2;
			_creditCurrent = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.NowCredit;
			if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsAddCoinNow())
			{
				int num57 = _creditPrevius - _creditCost;
				if (_creditCurrent - num57 > 0)
				{
					container.processManager.PrepareTimer(99, 0, false, TimeUp);
					for (int num58 = 0; num58 < _monitors.Length; num58++)
					{
						if (_monitors[num58]._isAwake)
						{
							if (_monitors[num58]._isDecidedEntry || _monitors[num58]._isCanceledEntry || _monitors[num58]._isTimeUp)
							{
								container.processManager.ForceTimeUp(num58);
								container.processManager.SetVisibleTimer(num58, false);
								_monitors[num58]._isEnableTimer = false;
							}
						}
						else
						{
							container.processManager.SetVisibleTimer(num58, false);
						}
					}
				}
			}
			for (int num59 = 0; num59 < _monitors.Length; num59++)
			{
				if (_monitors[num59]._isAwake)
				{
					if (_creditCurrent > 0)
					{
						_monitors[num59]._isRemainCredit = true;
					}
					else
					{
						_monitors[num59]._isRemainCredit = false;
					}
				}
			}
		}

		public void OKButtonAnim(InputManager.ButtonSetting button)
		{
			if (!_isCheckOK || _isOK)
			{
				return;
			}
			bool isOK = false;
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i]._isAwake && !_monitors[i]._isDecidedEntry && !_monitors[i]._isCanceledEntry && _monitors[i].IsEnableModeSelectType() && !_monitors[i]._isRight && !_monitors[i]._isLeft)
				{
					_monitors[i].OKButtonAnim(button);
					isOK = true;
				}
			}
			_isOK = isOK;
		}

		public void TimeSkipButtonAnim(InputManager.ButtonSetting button)
		{
			if (!_isCheckTimeSkip || _isTimeSkip)
			{
				return;
			}
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i]._isEntry)
				{
					_monitors[i].TimeSkipButtonAnim(button);
				}
			}
		}

		public void RightButtonAnim(InputManager.ButtonSetting button)
		{
			if (!_isCheckLR || _isRight || _isLeft)
			{
				return;
			}
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i]._isEntry)
				{
					_monitors[i].RightButtonAnim(button);
				}
			}
			_isRight = true;
		}

		public void LeftButtonAnim(InputManager.ButtonSetting button)
		{
			if (!_isCheckLR || _isRight || _isLeft)
			{
				return;
			}
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i]._isEntry)
				{
					_monitors[i].LeftButtonAnim(button);
				}
			}
			_isLeft = true;
		}

		public void SettingButtonAnim(InputManager.ButtonSetting button)
		{
			if (!_isCheckSetting)
			{
				return;
			}
			if (!_isSetting)
			{
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (_monitors[i]._isEntry)
					{
						_monitors[i].SettingButtonAnim(button);
					}
				}
				_isSetting = true;
				return;
			}
			for (int j = 0; j < _monitors.Length; j++)
			{
				if (_monitors[j]._isEntry)
				{
					_monitors[j].SettingButtonAnim(button);
				}
			}
			_isSetting = false;
		}

		public void MissionButtonAnim(InputManager.ButtonSetting button)
		{
			if (!_isCheckMission)
			{
				return;
			}
			if (!_isMission)
			{
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (_monitors[i]._isEntry && !_monitors[i]._isGuest && _monitors[i].IsActiveMission)
					{
						_monitors[i].MissionButtonAnim(button);
					}
					else if ((_monitors[i]._isEntry && _monitors[i]._isGuest) || (_monitors[i]._isEntry && !_monitors[i]._isGuest && !_monitors[i].IsActiveMission))
					{
						_monitors[i]._isMission = true;
						container.processManager.EnqueueMessage(_monitors[i].MonitorIndex, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
					}
				}
				_isMission = true;
				return;
			}
			for (int j = 0; j < _monitors.Length; j++)
			{
				if (_monitors[j]._isEntry && !_monitors[j]._isGuest && _monitors[j].IsActiveMission)
				{
					_monitors[j].MissionButtonAnim(button);
				}
				else if ((_monitors[j]._isEntry && _monitors[j]._isGuest) || (_monitors[j]._isEntry && !_monitors[j]._isGuest && !_monitors[j].IsActiveMission))
				{
					_monitors[j]._isMission = false;
					container.processManager.ForcedCloseWindow(_monitors[j].MonitorIndex);
				}
			}
			_isMission = false;
		}

		public void isOKTimerZero()
		{
			if (_isOK)
			{
				_monitor_timer = 0;
			}
		}

		public void OKStart()
		{
			if (!_isEnableOK)
			{
				_isEnableOK = true;
				_isCheckOK = true;
			}
		}

		public void ResetOKStart()
		{
			bool isEnableOK = _isEnableOK;
			_isEnableOK = false;
			_isCheckOK = false;
			_isOK = false;
		}

		public void TimeSkipStart()
		{
			if (!_isEnableTimeSkip)
			{
				_isEnableTimeSkip = true;
				_isCheckTimeSkip = true;
			}
		}

		public void ResetTimeSkipStart()
		{
			bool isEnableTimeSkip = _isEnableTimeSkip;
			_isEnableTimeSkip = false;
			_isCheckTimeSkip = false;
			_isTimeSkip = false;
		}

		public void CommonViewUpdate()
		{
			if (_monitor_timer > 0)
			{
				_monitor_timer--;
			}
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i]._isEntry)
				{
					_monitors[i]._timer = _monitor_timer;
				}
			}
			for (int j = 0; j < _monitors.Length; j++)
			{
				if (_monitors[j]._isEntry)
				{
					_monitors[j].ViewUpdate();
				}
			}
			switch (_monitor_state)
			{
			case ModeSelectMonitor.MonitorState.Init:
				_isCheckOK = false;
				_isCheckLR = false;
				_isCheckTimeSkip = false;
				_isCheckSetting = false;
				_isCheckMission = false;
				break;
			case ModeSelectMonitor.MonitorState.SelectCardWaitInit:
				if (_monitor_timer == 0)
				{
					_isCheckLR = true;
					_isCheckTimeSkip = true;
					_isCheckSetting = true;
					_isCheckMission = true;
					OKStart();
					TimeSkipStart();
					_monitor_state = ModeSelectMonitor.MonitorState.SelectCardWait;
				}
				break;
			case ModeSelectMonitor.MonitorState.SelectCardWait:
				if (_kaleidxScopeTimer > 0f)
				{
					_kaleidxScopeTimer -= Time.deltaTime;
				}
				if (_isOK || _isTimeUp)
				{
					_monitor_state = ModeSelectMonitor.MonitorState.CreditJudgeInit;
					if (_isOK)
					{
						_isDecidedOK = true;
					}
					else if (_isTimeUp)
					{
						_isDecidedOK = false;
						_decidedSelectModeType = -1;
						for (int m = 0; m < _monitors.Length; m++)
						{
							container.processManager.ForcedCloseWindow(m);
						}
						_monitor_state = ModeSelectMonitor.MonitorState.EntryResetInit;
					}
					_isCheckLR = false;
					_isRight = false;
					_isLeft = false;
					_isCheckOK = false;
					_isTimeSkip = false;
					_isCheckSetting = false;
					_isCheckMission = false;
					_monitor_timer = 60;
					ResetOKStart();
					ResetTimeSkipStart();
				}
				else if (_isSetting)
				{
					_isCheckLR = false;
					_isRight = false;
					_isLeft = false;
					_isCheckOK = false;
					ResetOKStart();
					_monitor_state = ModeSelectMonitor.MonitorState.SettingOpen_SyncAnimWait;
					_isCheckSetting = false;
					_isCheckMission = false;
				}
				else if (_isMission)
				{
					_isCheckLR = false;
					_isRight = false;
					_isLeft = false;
					_isCheckOK = false;
					ResetOKStart();
					_monitor_state = ModeSelectMonitor.MonitorState.MissionOpen_SyncAnimWait;
					_isCheckSetting = false;
					_isCheckMission = false;
				}
				else
				{
					if (_isRight)
					{
						_monitor_state = ModeSelectMonitor.MonitorState.SelectCardMoveRight;
					}
					else if (_isLeft)
					{
						_monitor_state = ModeSelectMonitor.MonitorState.SelectCardMoveLeft;
					}
					if (!_isRight)
					{
						bool isLeft = _isLeft;
					}
				}
				break;
			case ModeSelectMonitor.MonitorState.SelectCardMoveRight:
			case ModeSelectMonitor.MonitorState.SelectCardMoveLeft:
			{
				ProccessActiveMode active_mode2 = _active_mode;
				if (active_mode2 != ProccessActiveMode.Common && active_mode2 == ProccessActiveMode.Individual)
				{
					_monitor_state = ModeSelectMonitor.MonitorState.SelectCardWait;
				}
				break;
			}
			case ModeSelectMonitor.MonitorState.SettingOpen_SyncAnimWait:
			{
				ProccessActiveMode active_mode4 = _active_mode;
				if (active_mode4 != ProccessActiveMode.Common && active_mode4 == ProccessActiveMode.Individual)
				{
					_monitor_state = ModeSelectMonitor.MonitorState.SettingWait;
				}
				break;
			}
			case ModeSelectMonitor.MonitorState.SettingWait:
				if (_isTimeUp || (!_isSetting && !_monitors[0].IsToggleAnim() && !_monitors[1].IsToggleAnim()))
				{
					_monitor_state = ModeSelectMonitor.MonitorState.SettingClose_SyncAnimWait;
					_isCheckSetting = false;
					_isCheckMission = false;
				}
				break;
			case ModeSelectMonitor.MonitorState.SettingClose_SyncAnimWait:
			{
				ProccessActiveMode active_mode5 = _active_mode;
				if (active_mode5 != ProccessActiveMode.Common && active_mode5 == ProccessActiveMode.Individual)
				{
					_monitor_state = ModeSelectMonitor.MonitorState.SelectCardWait;
				}
				_isCheckOK = false;
				_isCheckLR = false;
				_isCheckSetting = false;
				_isCheckMission = false;
				break;
			}
			case ModeSelectMonitor.MonitorState.MissionOpen_SyncAnimWait:
			{
				ProccessActiveMode active_mode = _active_mode;
				if (active_mode != ProccessActiveMode.Common && active_mode == ProccessActiveMode.Individual)
				{
					_monitor_state = ModeSelectMonitor.MonitorState.MissionWait;
				}
				break;
			}
			case ModeSelectMonitor.MonitorState.MissionWait:
				if (_isTimeUp || !_isMission)
				{
					_monitor_state = ModeSelectMonitor.MonitorState.MissionClose_SyncAnimWait;
					_isCheckSetting = false;
					_isCheckMission = false;
				}
				break;
			case ModeSelectMonitor.MonitorState.MissionClose_SyncAnimWait:
			{
				ProccessActiveMode active_mode3 = _active_mode;
				if (active_mode3 != ProccessActiveMode.Common && active_mode3 == ProccessActiveMode.Individual)
				{
					_monitor_state = ModeSelectMonitor.MonitorState.SelectCardWait;
				}
				_isCheckOK = false;
				_isCheckLR = false;
				_isCheckSetting = false;
				_isCheckMission = false;
				break;
			}
			case ModeSelectMonitor.MonitorState.CreditJudgeInit:
				if (_monitor_timer == 0)
				{
					_isOK = false;
					_monitor_state = ModeSelectMonitor.MonitorState.CreditJudge;
					for (int l = 0; l < _monitors.Length; l++)
					{
						_monitors[l]._active_mode = ProccessActiveMode.Individual;
					}
					_active_mode = ProccessActiveMode.Individual;
				}
				break;
			case ModeSelectMonitor.MonitorState.EntryResetInit:
			{
				_monitor_state = ModeSelectMonitor.MonitorState.EntryReset;
				for (int k = 0; k < _monitors.Length; k++)
				{
					_monitors[k]._active_mode = ProccessActiveMode.Individual;
				}
				_active_mode = ProccessActiveMode.Individual;
				break;
			}
			}
		}

		protected override void UpdateInput(int monitorId)
		{
			if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
			{
				if (_active_mode == ProccessActiveMode.Common)
				{
					if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry)
					{
						OKButtonAnim(InputManager.ButtonSetting.Button04);
					}
				}
				else if (_isCallCreditMain)
				{
					if (!_isBlockingDecideCredit)
					{
						if (_monitors[monitorId]._state >= ModeSelectMonitor.MonitorState.DecideCreditFadeIn && _monitors[monitorId]._state <= ModeSelectMonitor.MonitorState.DecideCreditWait)
						{
							if (_monitors[monitorId].IsEnoughCreditNum())
							{
								_monitors[monitorId].OKButtonAnim(InputManager.ButtonSetting.Button04);
							}
							else if (_monitors[monitorId]._isSelectButton || _monitors[monitorId]._button_mode == ModeSelectMonitor.MonitorButtonMode.MonitorButtonModeEMoney)
							{
								_monitors[monitorId].OKButtonAnim(InputManager.ButtonSetting.Button04);
							}
						}
						else
						{
							_monitors[monitorId].OKButtonAnim(InputManager.ButtonSetting.Button04);
						}
						if (_monitors[monitorId]._isOK && _monitors[monitorId]._state >= ModeSelectMonitor.MonitorState.DecideCreditFadeIn)
						{
							int num = -1;
							int num2 = 0;
							num = _monitors[monitorId]._decidedSelectModeType;
							num2 = _monitors[monitorId].GetSelectorCreditNum(num, _monitors[monitorId]._isNewAime);
							switch (num2)
							{
							case 1:
								_monitors[monitorId]._isCreditResult = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.PayItemCost(monitorId);
								_creditCost++;
								break;
							case 2:
								SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.PayGameCostFreedom(monitorId);
								_creditCost += 2;
								break;
							}
							_isBlockingDecideCredit = true;
							_blockingCount = 0;
							int num3 = (monitorId + 1) % _monitors.Length;
							if (_monitors[num3]._isAwake && !_monitors[num3]._isDecidedEntry && !_monitors[num3]._isCanceledEntry && _monitors[num3]._state >= ModeSelectMonitor.MonitorState.CreditJudge && !_monitors[num3]._isSelectButton && _monitors[num3]._button_mode != ModeSelectMonitor.MonitorButtonMode.MonitorButtonModeEMoney)
							{
								_monitors[num3]._state = ModeSelectMonitor.MonitorState.CreditJudgeReset;
							}
							for (int i = 0; i < _monitors.Length; i++)
							{
								if (_monitors[i]._isAwake)
								{
									_monitors[i]._isBlockingDecideCredit = true;
								}
							}
							if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isSetBookkeepStartTime)
							{
								UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
								if (!_monitors[monitorId]._isNewAime)
								{
									if (_monitors[monitorId]._decidedSelectModeType != 2)
									{
										SingletonStateMachine<AmManager, AmManager.EState>.Instance.Accounting.BeginPlay(monitorId, Accounting.KindCoe.Credit, Accounting.StatusCode.PayToPlay_Start);
										if (!userData.IsGuest())
										{
											SingletonStateMachine<AmManager, AmManager.EState>.Instance.Accounting.PutGeneralId(monitorId, Accounting.KindCoe.Common, userData.Detail.UserID.ToString());
										}
									}
									else
									{
										SingletonStateMachine<AmManager, AmManager.EState>.Instance.Accounting.BeginPlay(monitorId, Accounting.KindCoe.Freedom, Accounting.StatusCode.PayToPlay_Start);
										SingletonStateMachine<AmManager, AmManager.EState>.Instance.Accounting.PutGeneralId(monitorId, Accounting.KindCoe.Common, userData.Detail.UserID.ToString());
									}
									if (!userData.IsGuest())
									{
										if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsFreePlay())
										{
											SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.SendAimeLog(userData.AimeId, AimeLogStatus.Enter);
										}
										else
										{
											SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.SendAimeLog(userData.AimeId, AimeLogStatus.Enter, num2);
										}
									}
								}
								else
								{
									SingletonStateMachine<AmManager, AmManager.EState>.Instance.Accounting.BeginPlay(monitorId, Accounting.KindCoe.Credit, Accounting.StatusCode.FreeToPlay_Start);
									SingletonStateMachine<AmManager, AmManager.EState>.Instance.Accounting.PutGeneralId(monitorId, Accounting.KindCoe.Common, userData.Detail.UserID.ToString());
									SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.SendAimeLog(userData.AimeId, AimeLogStatus.Enter);
								}
								Manager.Backup backup = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup;
								BackupBookkeep.EntryState entry = new BackupBookkeep.EntryState
								{
									entry = true
								};
								if (UserID.IsGuest(userData.Detail.UserID))
								{
									entry.type = BackupBookkeep.LoginType.Guest;
								}
								else
								{
									entry.type = BackupBookkeep.LoginType.Aime;
								}
								backup.bookkeep.startPlayTime(entry, monitorId);
								_monitors[monitorId]._isSetBookkeepStartTime = true;
							}
						}
					}
				}
				else
				{
					_monitors[monitorId].OKButtonAnim(InputManager.ButtonSetting.Button04);
				}
			}
			else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
			{
				if (_active_mode == ProccessActiveMode.Common)
				{
					if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry)
					{
						TimeSkipButtonAnim(InputManager.ButtonSetting.Button05);
						for (int j = 0; j < _monitors.Length; j++)
						{
							if (_monitors[j]._isEntry)
							{
								container.processManager.DecrementTime(j, 10);
							}
						}
					}
				}
				else if (_monitors[monitorId]._isAwake)
				{
					switch (_monitors[monitorId]._button_mode)
					{
					case ModeSelectMonitor.MonitorButtonMode.MonitorButtonModeCommon:
						if (_monitors[monitorId]._state >= ModeSelectMonitor.MonitorState.SelectCardWaitInit)
						{
							_monitors[monitorId].TimeSkipButtonAnim(InputManager.ButtonSetting.Button05);
							container.processManager.DecrementTime(monitorId, 10);
						}
						break;
					case ModeSelectMonitor.MonitorButtonMode.MonitorButtonModeEMoney:
						_monitors[monitorId].BackButtonAnim(InputManager.ButtonSetting.Button05);
						break;
					}
				}
			}
			else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button08, InputManager.TouchPanelArea.A8) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button08, InputManager.TouchPanelArea.A8, 500L))
			{
				if (_active_mode == ProccessActiveMode.Common)
				{
					if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry && !_monitors[0].IsToggleAnim() && !_monitors[1].IsToggleAnim())
					{
						SettingButtonAnim(InputManager.ButtonSetting.Button08);
					}
				}
				else
				{
					_monitors[monitorId].SettingButtonAnim(InputManager.ButtonSetting.Button08);
				}
			}
			else if (_isActiveMission[monitorId] && ((!_isMission && (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button01, InputManager.TouchPanelArea.A1) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button01, InputManager.TouchPanelArea.A1, 500L))) || (_isMission && (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button01, InputManager.TouchPanelArea.A1) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button01, InputManager.TouchPanelArea.A1, 500L)))))
			{
				if (_active_mode == ProccessActiveMode.Common)
				{
					if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry)
					{
						MissionButtonAnim(InputManager.ButtonSetting.Button01);
					}
				}
				else
				{
					_monitors[monitorId].MissionButtonAnim(InputManager.ButtonSetting.Button01);
				}
			}
			else if (!_isBlockingDecideBalance && (_monitors[monitorId]._state == ModeSelectMonitor.MonitorState.InsertCoinWait || _monitors[monitorId]._state == ModeSelectMonitor.MonitorState.DecideCreditWait) && (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Select) || InputManager.GetButtonLongPush(monitorId, InputManager.ButtonSetting.Select, 500L)))
			{
				if (_active_mode == ProccessActiveMode.Individual && _monitors[monitorId]._isAwake)
				{
					bool flag = false;
					int num4 = (monitorId + 1) % _monitors.Length;
					if (_monitors[num4]._isAwake && (_monitors[num4]._isSelectButton || _monitors[num4]._button_mode == ModeSelectMonitor.MonitorButtonMode.MonitorButtonModeEMoney))
					{
						flag = true;
					}
					if (!flag && _monitors[monitorId]._button_mode == ModeSelectMonitor.MonitorButtonMode.MonitorButtonModeCommon)
					{
						_monitors[monitorId].SelectButtonAnim(InputManager.ButtonSetting.Select);
						if (_monitors[monitorId]._isSelectButton)
						{
							_isBlockingDecideBalance = true;
							_blockingCount2 = 0;
							Singleton<OperationManager>.Instance.SetCoinBlockerMode(CoinBlocker.Mode.Balance);
							if (_monitors[num4]._isAwake)
							{
								_monitors[num4]._isOwnBalanceBlocking = true;
							}
							for (int k = 0; k < _monitors.Length; k++)
							{
								if (_monitors[k]._isAwake)
								{
									_monitors[k]._isBlockingDecideBalance = true;
								}
							}
						}
					}
				}
			}
			else if (_monitors[monitorId]._balanceCommon._state == BalanceCommon.BalanceCommonState.EMoney01CreditWait && (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button02) || InputManager.GetButtonLongPush(monitorId, InputManager.ButtonSetting.Button02, 500L)))
			{
				if (_active_mode == ProccessActiveMode.Individual && _monitors[monitorId]._isAwake && _monitors[monitorId]._button_mode == ModeSelectMonitor.MonitorButtonMode.MonitorButtonModeEMoney)
				{
					_monitors[monitorId].BalanceButtonAnim(InputManager.ButtonSetting.Button02);
				}
			}
			else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
			{
				if (_active_mode == ProccessActiveMode.Common)
				{
					if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry)
					{
						RightButtonAnim(InputManager.ButtonSetting.Button03);
					}
				}
				else if (_monitors[monitorId]._isAwake)
				{
					switch (_monitors[monitorId]._button_mode)
					{
					case ModeSelectMonitor.MonitorButtonMode.MonitorButtonModeCommon:
						_monitors[monitorId].RightButtonAnim(InputManager.ButtonSetting.Button03);
						break;
					case ModeSelectMonitor.MonitorButtonMode.MonitorButtonModeEMoney:
						if (!_monitors[monitorId]._balanceCommon._isRightLimits)
						{
							_monitors[monitorId].RightButtonAnim(InputManager.ButtonSetting.Button03);
						}
						break;
					}
				}
			}
			else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
			{
				if (_active_mode == ProccessActiveMode.Common)
				{
					if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry)
					{
						LeftButtonAnim(InputManager.ButtonSetting.Button06);
					}
				}
				else if (_monitors[monitorId]._isAwake)
				{
					switch (_monitors[monitorId]._button_mode)
					{
					case ModeSelectMonitor.MonitorButtonMode.MonitorButtonModeCommon:
						_monitors[monitorId].LeftButtonAnim(InputManager.ButtonSetting.Button06);
						break;
					case ModeSelectMonitor.MonitorButtonMode.MonitorButtonModeEMoney:
						if (!_monitors[monitorId]._balanceCommon._isLeftLimits)
						{
							_monitors[monitorId].LeftButtonAnim(InputManager.ButtonSetting.Button06);
						}
						break;
					}
				}
			}
			if (!_isSetting)
			{
				return;
			}
			int num5 = -1;
			if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.A1) || InputManager.GetTouchPanelAreaLongPush(monitorId, InputManager.TouchPanelArea.A1, 500L))
			{
				num5 = 0;
				if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry && !_monitors[monitorId].IsToggleAnim(num5))
				{
					_monitors[monitorId].ToggleButtonAnim(InputManager.TouchPanelArea.A1);
				}
				return;
			}
			if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.D2) || InputManager.GetTouchPanelAreaLongPush(monitorId, InputManager.TouchPanelArea.D2, 500L))
			{
				num5 = 0;
				if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry && !_monitors[monitorId].IsToggleAnim(num5))
				{
					_monitors[monitorId].ToggleButtonAnim(InputManager.TouchPanelArea.D2);
				}
				return;
			}
			if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E2) || InputManager.GetTouchPanelAreaLongPush(monitorId, InputManager.TouchPanelArea.E2, 500L))
			{
				num5 = 1;
				if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry && !_monitors[monitorId].IsToggleAnim(num5))
				{
					_monitors[monitorId].ToggleButtonAnim(InputManager.TouchPanelArea.E2);
				}
				return;
			}
			if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B2) || InputManager.GetTouchPanelAreaLongPush(monitorId, InputManager.TouchPanelArea.B2, 500L))
			{
				num5 = 2;
				if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry && !_monitors[monitorId].IsToggleAnim(num5))
				{
					_monitors[monitorId].ToggleButtonAnim(InputManager.TouchPanelArea.B2);
				}
				return;
			}
			if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B3) || InputManager.GetTouchPanelAreaLongPush(monitorId, InputManager.TouchPanelArea.B3, 500L))
			{
				num5 = 3;
				if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry && !_monitors[monitorId].IsToggleAnim(num5))
				{
					_monitors[monitorId].ToggleButtonAnim(InputManager.TouchPanelArea.B3);
				}
				return;
			}
			bool touchPanelAreaLongPush = InputManager.GetTouchPanelAreaLongPush(monitorId, InputManager.TouchPanelArea.E6, 500L);
			if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E6) || touchPanelAreaLongPush)
			{
				num5 = 0;
				if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry && !_monitors[monitorId].IsVolumeAnim(num5))
				{
					_monitors[monitorId].VolumeButtonAnim(InputManager.TouchPanelArea.E6, touchPanelAreaLongPush);
					if (_monitors[monitorId]._isHoldVolume)
					{
						SetInputLockInfo(monitorId, 100f);
					}
				}
				return;
			}
			bool touchPanelAreaLongPush2 = InputManager.GetTouchPanelAreaLongPush(monitorId, InputManager.TouchPanelArea.E4, 500L);
			if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E4) || touchPanelAreaLongPush2)
			{
				num5 = 1;
				if (_monitors[monitorId]._isAwake && !_monitors[monitorId]._isDecidedEntry && !_monitors[monitorId]._isCanceledEntry && !_monitors[monitorId].IsVolumeAnim(num5))
				{
					_monitors[monitorId].VolumeButtonAnim(InputManager.TouchPanelArea.E4, touchPanelAreaLongPush2);
					if (_monitors[monitorId]._isHoldVolume)
					{
						SetInputLockInfo(monitorId, 100f);
					}
				}
			}
			else if (_monitors[monitorId]._isHoldVolume)
			{
				_monitors[monitorId]._settingVolumeMinus.GetComponent<Animator>().Play("Loop", 0, 0f);
				_monitors[monitorId]._settingVolumePlus.GetComponent<Animator>().Play("Loop", 0, 0f);
				_monitors[monitorId]._isHoldVolume = false;
			}
		}

		public override void OnLateUpdate()
		{
		}

		private void TimeUp()
		{
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i]._isEnableTimer)
				{
					container.processManager.ForceTimeUp(i);
					container.processManager.SetVisibleTimer(i, false);
					_monitors[i]._isEnableTimer = false;
				}
				_monitors[i]._isTimeUp = true;
			}
			_isTimeUp = true;
		}
	}
}
