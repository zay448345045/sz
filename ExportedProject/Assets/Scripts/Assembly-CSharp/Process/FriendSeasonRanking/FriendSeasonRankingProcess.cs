using System;
using System.Collections.Generic;
using System.Linq;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.UserDatas;
using Monitor.FriendSeasonRanking;
using UnityEngine;

namespace Process.FriendSeasonRanking
{
	public class FriendSeasonRankingProcess : ProcessBase
	{
		private enum ProcessState : byte
		{
			Init = 0,
			Wait = 1,
			PlaySubMode = 2,
			Release = 3,
			Released = 4
		}

		private enum ProcessSubMode
		{
			Init = 0,
			Progress_FadeIn = 1,
			Progress_FadeInAnim = 2,
			Progress_FadeInAnim2 = 3,
			PointRewardFadeIn = 4,
			PointRewardFadeAnim = 5,
			PointRewardWait = 6,
			PointRewardFadeOut = 7,
			Progress_RewardInfoFadeIn = 8,
			Progress_RewardInfoFadeInAnim = 9,
			Result_FadeIn = 10,
			Result_FadeInAnim = 11,
			Result_RewardInfoFadeIn = 12,
			Result_RewardInfoFadeInAnim = 13,
			RankRewardFadeIn = 14,
			RankRewardFadeAnim = 15,
			RankRewardWait = 16,
			RankRewardFadeOut = 17,
			RankRewardFadeOutAnim = 18,
			ResultWait = 19,
			FadeOut = 20,
			FadeOutAnim = 21,
			OtherWaitIn = 22,
			OtherWait = 23,
			End = 24
		}

		public class ShowResultInfo
		{
			public bool isProgressResult;

			public bool isFinishResult;

			public uint seasonNo;

			public string openTime = "";

			public string rewardText = "";

			public uint rewardRank;

			public uint rewardPoint;

			public uint nowPoint;

			public uint winPoint;

			public uint playPoint;

			public uint rank;
		}

		private FriendSeasonRankingMonitor[] _monitors;

		private ProcessState _state;

		private ProcessSubMode[] _subState;

		private ShowResultInfo[] _resultInfo;

		private float[] _timer;

		private int _waitTime;

		private bool _isProgressResult;

		private bool _isFinishResult;

		private bool _isSkipSequence = true;

		private bool[] _isSkipPlayer;

		private bool[] _isRankRewardGet;

		private bool[] _isPointRewardGet;

		private List<FriendSeasonRankingManager.RewardItem>[] _rewardList;

		private int[] _rewardCount;

		private bool _beforeReleaseFlag;

		public bool[] _isMajorVersionUp = new bool[2];

		public FriendSeasonRankingProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public FriendSeasonRankingProcess(ProcessDataContainer dataContainer, params object[] args)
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

		public void SetBeforeReleaseFlag()
		{
			_beforeReleaseFlag = true;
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
					UnityEngine.Object.Destroy(_monitors[i].gameObject);
				}
			}
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/FriendSeasonRanking/FriendSeasonRankingProcess");
			_monitors = new FriendSeasonRankingMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<FriendSeasonRankingMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<FriendSeasonRankingMonitor>()
			};
			_subState = new ProcessSubMode[_monitors.Length];
			_resultInfo = new ShowResultInfo[_monitors.Length];
			_timer = new float[_monitors.Length];
			_isSkipPlayer = new bool[_monitors.Length];
			_isRankRewardGet = new bool[_monitors.Length];
			_isPointRewardGet = new bool[_monitors.Length];
			_rewardList = new List<FriendSeasonRankingManager.RewardItem>[_monitors.Length];
			_rewardCount = new int[_monitors.Length];
			for (int i = 0; i < _monitors.Length; i++)
			{
				_subState[i] = ProcessSubMode.Init;
				_resultInfo[i] = new ShowResultInfo();
				_timer[i] = 0f;
				_isSkipPlayer[i] = true;
				_isRankRewardGet[i] = false;
				_isPointRewardGet[i] = false;
				_rewardCount[i] = 0;
			}
			_waitTime = 0;
			if (Singleton<GamePlayManager>.Instance.GetScoreListCount() != 0)
			{
				_isProgressResult = true;
			}
			else
			{
				_isFinishResult = true;
			}
			if (_isProgressResult)
			{
				FriendSeasonRankingManager.EventData seasonRankingData = Singleton<FriendSeasonRankingManager>.Instance.GetOpenSeasonEventData();
				if (seasonRankingData != null)
				{
					if (GameManager.IsCourseMode)
					{
						_beforeReleaseFlag = true;
					}
					DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds(seasonRankingData.resultStartUnixTime).LocalDateTime;
					DateTime dateTime = DateTimeOffset.FromUnixTimeSeconds(seasonRankingData.resultEndUnixTime).LocalDateTime - new TimeSpan(7, 0, 0);
					string openTime = string.Format("{0:yyyy/MM/dd}～{1:yyyy/MM/dd}まで", localDateTime, dateTime);
					int ghostServerDataNum = Singleton<GhostManager>.Instance.GetGhostServerDataNum();
					for (int j = 0; j < _monitors.Length; j++)
					{
						UserData userData = Singleton<UserDataManager>.Instance.GetUserData(j);
						if (userData.IsGuest())
						{
							continue;
						}
						IEnumerable<UserFriendSeasonRanking> source = from t in userData.FriendSeasonRankingList
							where seasonRankingData.seasonId == t.seasonId
							select (t);
						UserFriendSeasonRanking userFriendSeasonRanking = null;
						int num = 0;
						int rank = 0;
						if (source.Count() != 0)
						{
							userFriendSeasonRanking = source.First();
							num = userFriendSeasonRanking.point;
							rank = userFriendSeasonRanking.rank;
						}
						_resultInfo[j].isProgressResult = true;
						_resultInfo[j].seasonNo = (uint)seasonRankingData.seasonNo;
						_resultInfo[j].openTime = openTime;
						_resultInfo[j].rewardRank = 0u;
						for (int num2 = 0; num2 < Singleton<GamePlayManager>.Instance.GetScoreListCount(); num2++)
						{
							GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(j, num2);
							GameScoreList gameScore2 = Singleton<GamePlayManager>.Instance.GetGameScore(2, num2);
							if (gameScore2.IsEnable && !gameScore2.IsHuman() && gameScore.IsFriendBattle)
							{
								bool isWin = Singleton<GamePlayManager>.Instance.GetVsGhostWin(j, num2);
								UdemaeID preDan = gameScore.PreDan;
								UdemaeID preDan2 = gameScore2.PreDan;
								bool isClear = GameManager.GetClearRank(Singleton<GamePlayManager>.Instance.GetAchivement(j, num2), false) >= MusicClearrankID.Rank_A;
								_isSkipSequence = false;
								_isSkipPlayer[j] = false;
								if (gameScore.IsRivalBoss)
								{
									isWin = false;
								}
								_resultInfo[j].winPoint += GetWinPoint(isWin, preDan, preDan2);
								_resultInfo[j].playPoint += GetPlayPoint(isClear);
							}
						}
						if (num == 0 && ghostServerDataNum > 0 && !GameManager.IsEventMode && !GameManager.IsCourseMode)
						{
							num = 10;
							_isSkipSequence = false;
							_isSkipPlayer[j] = false;
						}
						else
						{
							_monitors[j].HideOpenBonus();
						}
						uint num3 = _resultInfo[j].winPoint + _resultInfo[j].playPoint;
						int nextRewardPoint = Singleton<FriendSeasonRankingManager>.Instance.GetNextRewardPoint(j, (int)num3);
						string rewardText = ((nextRewardPoint > 0) ? CommonMessageID.FriendSeasonSPToGet.GetName().Replace(CommonMessageID.FriendSeasonReplaceNumber.GetName(), nextRewardPoint.ToString()) : CommonMessageID.FriendSeasonRewardEarned.GetName());
						_resultInfo[j].rewardText = rewardText;
						_resultInfo[j].rewardPoint = (uint)nextRewardPoint;
						_resultInfo[j].nowPoint = (uint)num + num3;
						_resultInfo[j].rank = (uint)rank;
						_rewardList[j] = Singleton<FriendSeasonRankingManager>.Instance.GetRewardPointItemList(j, (int)_resultInfo[j].nowPoint);
						if (_rewardList[j].Count > 0)
						{
							_isPointRewardGet[j] = true;
							for (int num4 = 0; num4 < _rewardList[j].Count; num4++)
							{
								GetItemData(j, _rewardList[j][num4]);
							}
						}
						string nowDateString = TimeManager.GetNowDateString();
						if (userFriendSeasonRanking != null)
						{
							if (userFriendSeasonRanking.point != (int)_resultInfo[j].nowPoint)
							{
								userFriendSeasonRanking.seasonId = seasonRankingData.seasonId;
								userFriendSeasonRanking.point = (int)_resultInfo[j].nowPoint;
								userFriendSeasonRanking.userName = userData.Detail.UserName;
								userFriendSeasonRanking.recordDate = nowDateString;
								if (userFriendSeasonRanking.point >= 100000)
								{
									userFriendSeasonRanking.point = 99999;
								}
							}
						}
						else if (_resultInfo[j].nowPoint != 0)
						{
							userFriendSeasonRanking = new UserFriendSeasonRanking();
							userFriendSeasonRanking.seasonId = seasonRankingData.seasonId;
							userFriendSeasonRanking.point = (int)_resultInfo[j].nowPoint;
							userFriendSeasonRanking.rank = (int)_resultInfo[j].rank;
							userFriendSeasonRanking.rewardGet = false;
							userFriendSeasonRanking.userName = userData.Detail.UserName;
							userFriendSeasonRanking.recordDate = nowDateString;
							if (userFriendSeasonRanking.point >= 100000)
							{
								userFriendSeasonRanking.point = 99999;
							}
							userData.FriendSeasonRankingList.Add(userFriendSeasonRanking);
						}
					}
				}
				if (!Singleton<FestaManager>.Instance.IsFestaAppearance())
				{
					SoundManager.StopBGM(2);
				}
			}
			else if (_isFinishResult)
			{
				_beforeReleaseFlag = true;
				FriendSeasonRankingManager.EventData seasonRankingData2 = Singleton<FriendSeasonRankingManager>.Instance.GetResultSeasonEventData();
				if (seasonRankingData2 != null)
				{
					DateTime localDateTime2 = DateTimeOffset.FromUnixTimeSeconds(seasonRankingData2.resultStartUnixTime).LocalDateTime;
					DateTime dateTime2 = DateTimeOffset.FromUnixTimeSeconds(seasonRankingData2.resultEndUnixTime).LocalDateTime - new TimeSpan(7, 0, 0);
					string openTime2 = string.Format("{0:yyyy/MM/dd}～{1:yyyy/MM/dd}まで", localDateTime2, dateTime2);
					for (int num5 = 0; num5 < _monitors.Length; num5++)
					{
						IEnumerable<UserFriendSeasonRanking> source2 = from t in Singleton<UserDataManager>.Instance.GetUserData(num5).FriendSeasonRankingList
							where seasonRankingData2.seasonId == t.seasonId
							select (t);
						UserFriendSeasonRanking userFriendSeasonRanking2 = null;
						if (source2.Count() != 0)
						{
							userFriendSeasonRanking2 = source2.First();
						}
						if (userFriendSeasonRanking2 == null || userFriendSeasonRanking2.rewardGet)
						{
							continue;
						}
						if (userFriendSeasonRanking2.rank != 0)
						{
							int rewardRanking = Singleton<FriendSeasonRankingManager>.Instance.GetRewardRanking();
							_isSkipSequence = false;
							_isSkipPlayer[num5] = false;
							_resultInfo[num5].isFinishResult = true;
							_resultInfo[num5].seasonNo = (uint)seasonRankingData2.seasonNo;
							_resultInfo[num5].openTime = openTime2;
							_resultInfo[num5].rewardText = "※" + CommonMessageID.FriendSeasonRankToGet.GetName().Replace(CommonMessageID.FriendSeasonReplaceNumber.GetName(), rewardRanking.ToString());
							_resultInfo[num5].rewardRank = (uint)rewardRanking;
							_resultInfo[num5].rewardPoint = 0u;
							_resultInfo[num5].nowPoint = (uint)userFriendSeasonRanking2.point;
							_resultInfo[num5].rank = (uint)userFriendSeasonRanking2.rank;
							List<FriendSeasonRankingManager.RewardItem> rewardRankItemList = Singleton<FriendSeasonRankingManager>.Instance.GetRewardRankItemList(num5);
							_rewardList[num5] = new List<FriendSeasonRankingManager.RewardItem>();
							if (rewardRankItemList.Count > 0)
							{
								int num6 = -1;
								for (int num7 = 0; num7 < rewardRankItemList.Count; num7++)
								{
									GetItemData(num5, rewardRankItemList[num7]);
									if (rewardRankItemList[num7].itemKind == 3 && (rewardRankItemList[num7].point < num6 || num6 == -1))
									{
										num6 = rewardRankItemList[num7].point;
									}
								}
								for (int num8 = 0; num8 < rewardRankItemList.Count; num8++)
								{
									if (rewardRankItemList[num8].itemKind == 3)
									{
										if (rewardRankItemList[num8].point == num6)
										{
											_isRankRewardGet[num5] = true;
											_rewardList[num5].Add(rewardRankItemList[num8]);
										}
									}
									else
									{
										_isRankRewardGet[num5] = true;
										_rewardList[num5].Add(rewardRankItemList[num8]);
									}
								}
							}
						}
						userFriendSeasonRanking2.rewardGet = true;
					}
				}
				for (int num9 = 0; num9 < _monitors.Length; num9++)
				{
					foreach (UserFriendSeasonRanking friendSeasonRanking in Singleton<UserDataManager>.Instance.GetUserData(num9).FriendSeasonRankingList)
					{
						if (friendSeasonRanking.rewardGet)
						{
							continue;
						}
						FriendSeasonRankingManager.EventData seasonEventData = Singleton<FriendSeasonRankingManager>.Instance.GetSeasonEventData(friendSeasonRanking.seasonId);
						if (seasonEventData != null)
						{
							long resultEndUnixTime = seasonEventData.resultEndUnixTime;
							if (resultEndUnixTime != 0L && resultEndUnixTime < TimeManager.PlayBaseTime)
							{
								friendSeasonRanking.rewardGet = true;
							}
						}
					}
				}
			}
			if (!_isSkipSequence)
			{
				container.processManager.NotificationFadeIn();
			}
			for (int num10 = 0; num10 < _monitors.Length; num10++)
			{
				UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(num10);
				_monitors[num10].Initialize(num10, userData2.IsEntry);
				_monitors[num10].SetButtonOut();
				_monitors[num10].SetSeasonPointRankingData(_resultInfo[num10]);
			}
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case ProcessState.Init:
				if (_waitTime >= 5)
				{
					if (_isProgressResult && (!Singleton<FestaManager>.Instance.IsFestaAppearance() || !GameManager.IsNormalMode))
					{
						SoundManager.PlayBGM(Cue.BGM_COLLECTION, 2);
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, 106));
					}
					if (_isSkipSequence)
					{
						_state = ProcessState.Release;
					}
					else
					{
						_state = ProcessState.Wait;
					}
				}
				_waitTime++;
				break;
			case ProcessState.Wait:
				if (_beforeReleaseFlag)
				{
					for (int j = 0; j < _monitors.Length; j++)
					{
						_timer[j] = 50f;
					}
					_state = ProcessState.PlaySubMode;
				}
				break;
			case ProcessState.PlaySubMode:
				SubUpdate();
				if (subModeAllEnd())
				{
					_state = ProcessState.Release;
				}
				break;
			case ProcessState.Release:
			{
				ProcessBase processBase = null;
				if (_isProgressResult)
				{
					processBase = ((!Singleton<GamePlayManager>.Instance.IsPlayLog()) ? ((!GameManager.IsEventMode) ? ((!_isSkipSequence) ? ((ProcessBase)new FadeProcess(container, this, new UnlockMusicProcess(container))) : ((ProcessBase)new UnlockMusicProcess(container))) : ((!_isSkipSequence) ? ((ProcessBase)new FadeProcess(container, this, new DataSaveProcess(container))) : ((ProcessBase)new DataSaveProcess(container)))) : ((!_isSkipSequence) ? ((ProcessBase)new FadeProcess(container, this, new PhotoEditProcess(container))) : ((ProcessBase)new PhotoEditProcess(container))));
				}
				else
				{
					processBase = ((!_isSkipSequence) ? ((ProcessBase)new FadeProcess(container, this, new CircleRewardProcess(container, _isMajorVersionUp[0], _isMajorVersionUp[1]))) : ((ProcessBase)new CircleRewardProcess(container, _isMajorVersionUp[0], _isMajorVersionUp[1])));
					for (int i = 0; i < 2; i++)
					{
						UserDetail detail = Singleton<UserDataManager>.Instance.GetUserData(i).Detail;
						UserOption option = Singleton<UserDataManager>.Instance.GetUserData(i).Option;
						MessageUserInformationData messageUserInformationData = new MessageUserInformationData(i, container.assetManager, detail, option.DispRate, true);
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20011, i, messageUserInformationData));
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30013, i));
					}
				}
				container.processManager.AddProcess(processBase, 50);
				if (_isSkipSequence)
				{
					container.processManager.ReleaseProcess(this);
				}
				container.processManager.SetVisibleTimers(false);
				_state = ProcessState.Released;
				break;
			}
			case ProcessState.Released:
				break;
			}
		}

		private void SubUpdate()
		{
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_timer[i] > 0f)
				{
					_timer[i] -= GameManager.GetGameMSecAdd();
				}
				switch (_subState[i])
				{
				case ProcessSubMode.Init:
					if (_timer[i] <= 0f)
					{
						if (!Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
						{
							_subState[i] = ProcessSubMode.End;
						}
						else if (_isSkipPlayer[i])
						{
							_subState[i] = ProcessSubMode.OtherWaitIn;
						}
						else if (_isProgressResult)
						{
							_subState[i] = ProcessSubMode.Progress_FadeIn;
						}
						else if (_isFinishResult)
						{
							_subState[i] = ProcessSubMode.Result_FadeIn;
						}
						else
						{
							_subState[i] = ProcessSubMode.OtherWaitIn;
						}
					}
					break;
				case ProcessSubMode.Progress_FadeIn:
					_monitors[i].Progress_FadeIn();
					_monitors[i].SetButtonIn();
					_timer[i] = 2000f;
					_subState[i] = ProcessSubMode.Progress_FadeInAnim;
					break;
				case ProcessSubMode.Progress_FadeInAnim:
					if (_timer[i] <= 0f)
					{
						_monitors[i].PointCountUp();
						_timer[i] = 2000f;
						_subState[i] = ProcessSubMode.Progress_FadeInAnim2;
					}
					break;
				case ProcessSubMode.Progress_FadeInAnim2:
					if (_timer[i] <= 0f)
					{
						if (_isPointRewardGet[i])
						{
							_timer[i] = 1000f;
							_subState[i] = ProcessSubMode.PointRewardFadeIn;
						}
						else
						{
							_subState[i] = ProcessSubMode.Progress_RewardInfoFadeIn;
						}
					}
					break;
				case ProcessSubMode.PointRewardFadeIn:
					if (_timer[i] <= 0f)
					{
						FriendSeasonRankingManager.RewardItem rewardItem = _rewardList[i][_rewardCount[i]];
						_monitors[i].SetRewardData(rewardItem.itemKind, rewardItem.itemId);
						_monitors[i].RewardFadeIn();
						_timer[i] = 2000f;
						_subState[i] = ProcessSubMode.PointRewardFadeAnim;
					}
					break;
				case ProcessSubMode.PointRewardFadeAnim:
					if (_timer[i] <= 0f)
					{
						_monitors[i].SetButtonOK();
						_timer[i] = 12000f;
						_subState[i] = ProcessSubMode.PointRewardWait;
					}
					break;
				case ProcessSubMode.PointRewardWait:
					if (_timer[i] <= 0f)
					{
						_timer[i] = 200f;
						_subState[i] = ProcessSubMode.PointRewardFadeOut;
					}
					break;
				case ProcessSubMode.PointRewardFadeOut:
					if (_timer[i] <= 0f)
					{
						_monitors[i].SetButtonOut();
						_monitors[i].RewardFadeOut();
						_rewardCount[i]++;
						if (_rewardCount[i] < _rewardList[i].Count)
						{
							_timer[i] = 1000f;
							_subState[i] = ProcessSubMode.PointRewardFadeIn;
						}
						else
						{
							_timer[i] = 1000f;
							_subState[i] = ProcessSubMode.Progress_RewardInfoFadeIn;
						}
					}
					break;
				case ProcessSubMode.Progress_RewardInfoFadeIn:
					if (_timer[i] <= 0f)
					{
						_monitors[i].PointRewardFadeIn();
						_timer[i] = 1000f;
						_subState[i] = ProcessSubMode.Progress_RewardInfoFadeInAnim;
					}
					break;
				case ProcessSubMode.Progress_RewardInfoFadeInAnim:
					if (_timer[i] <= 0f)
					{
						_monitors[i].SetButtonOK();
						_timer[i] = 15000f;
						_subState[i] = ProcessSubMode.ResultWait;
					}
					break;
				case ProcessSubMode.Result_FadeIn:
					_monitors[i].Result_FadeIn();
					_timer[i] = 3000f;
					_subState[i] = ProcessSubMode.Result_FadeInAnim;
					break;
				case ProcessSubMode.Result_FadeInAnim:
					if (_timer[i] <= 0f)
					{
						_timer[i] = 0f;
						_subState[i] = ProcessSubMode.Result_RewardInfoFadeIn;
					}
					break;
				case ProcessSubMode.Result_RewardInfoFadeIn:
					if (_timer[i] <= 0f)
					{
						_monitors[i].RankRewardFadeIn();
						_timer[i] = 1000f;
						_subState[i] = ProcessSubMode.Result_RewardInfoFadeInAnim;
					}
					break;
				case ProcessSubMode.Result_RewardInfoFadeInAnim:
					if (_timer[i] <= 0f)
					{
						if (_isRankRewardGet[i])
						{
							_subState[i] = ProcessSubMode.RankRewardFadeIn;
							break;
						}
						_monitors[i].SetButtonIn();
						_timer[i] = 12000f;
						_subState[i] = ProcessSubMode.ResultWait;
					}
					break;
				case ProcessSubMode.RankRewardFadeIn:
					if (_timer[i] <= 0f)
					{
						FriendSeasonRankingManager.RewardItem rewardItem2 = _rewardList[i][_rewardCount[i]];
						_monitors[i].SetRewardData(rewardItem2.itemKind, rewardItem2.itemId);
						_monitors[i].RewardFadeIn();
						_timer[i] = 2000f;
						_subState[i] = ProcessSubMode.RankRewardFadeAnim;
					}
					break;
				case ProcessSubMode.RankRewardFadeAnim:
					if (_timer[i] <= 0f)
					{
						_monitors[i].SetButtonIn();
						_timer[i] = 12000f;
						_subState[i] = ProcessSubMode.RankRewardWait;
					}
					break;
				case ProcessSubMode.RankRewardWait:
					if (_timer[i] <= 0f)
					{
						_timer[i] = 200f;
						_subState[i] = ProcessSubMode.RankRewardFadeOut;
					}
					break;
				case ProcessSubMode.RankRewardFadeOut:
					_monitors[i].SetButtonOut();
					_monitors[i].RewardFadeOut();
					_timer[i] = 1000f;
					_subState[i] = ProcessSubMode.RankRewardFadeOutAnim;
					break;
				case ProcessSubMode.RankRewardFadeOutAnim:
					if (_timer[i] <= 0f)
					{
						_rewardCount[i]++;
						if (_rewardCount[i] < _rewardList[i].Count)
						{
							_timer[i] = 0f;
							_subState[i] = ProcessSubMode.RankRewardFadeIn;
						}
						else
						{
							_monitors[i].SetButtonIn();
							_timer[i] = 12000f;
							_subState[i] = ProcessSubMode.ResultWait;
						}
					}
					break;
				case ProcessSubMode.ResultWait:
					if (_timer[i] <= 0f)
					{
						_timer[i] = 200f;
						_subState[i] = ProcessSubMode.FadeOut;
					}
					break;
				case ProcessSubMode.FadeOut:
					if (_timer[i] <= 0f)
					{
						_monitors[i].SetButtonOut();
						_monitors[i].FadeOut();
						_timer[i] = 500f;
						_subState[i] = ProcessSubMode.FadeOutAnim;
					}
					break;
				case ProcessSubMode.FadeOutAnim:
					if (_timer[i] <= 0f)
					{
						_timer[i] = 0f;
						_subState[i] = ProcessSubMode.OtherWaitIn;
					}
					break;
				case ProcessSubMode.OtherWaitIn:
					if (_timer[i] <= 0f)
					{
						if (subModeAllFinish())
						{
							_subState[i] = ProcessSubMode.End;
						}
						else if (!container.processManager.IsOpening(_monitors[i].MonitorIndex, WindowPositionID.Middle))
						{
							container.processManager.EnqueueMessage(_monitors[i].MonitorIndex, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
							_subState[i] = ProcessSubMode.OtherWait;
						}
					}
					break;
				case ProcessSubMode.OtherWait:
					if (subModeAllFinish())
					{
						_subState[i] = ProcessSubMode.End;
					}
					break;
				}
			}
		}

		protected override void UpdateInput(int monitorId)
		{
			if (!Singleton<UserDataManager>.Instance.GetUserData(monitorId).IsEntry)
			{
				return;
			}
			if (ProcessSubMode.Progress_FadeIn <= _subState[monitorId] && _subState[monitorId] < ProcessSubMode.PointRewardFadeIn)
			{
				if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
				{
					_timer[monitorId] = 0f;
					_monitors[monitorId].Skip();
					_monitors[monitorId].SetButtonSkip();
					_subState[monitorId] = (_isPointRewardGet[monitorId] ? ProcessSubMode.PointRewardFadeIn : ProcessSubMode.PointRewardFadeAnim);
				}
			}
			else
			{
				ProcessSubMode processSubMode = _subState[monitorId];
				if ((processSubMode == ProcessSubMode.PointRewardWait || processSubMode == ProcessSubMode.RankRewardWait || processSubMode == ProcessSubMode.ResultWait) && InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
				{
					_timer[monitorId] = 0f;
					_monitors[monitorId].SetButtonSkip();
				}
			}
		}

		public override void OnLateUpdate()
		{
		}

		private uint GetWinPoint(bool isWin, UdemaeID playerUdemae, UdemaeID ghostUdemae)
		{
			uint num = 0u;
			if (isWin)
			{
				int num2 = ghostUdemae - playerUdemae;
				if (num2 <= -3)
				{
					num = 0u;
				}
				else if (num2 < 0)
				{
					num = 1u;
				}
				else if (num2 == 0)
				{
					num = 3u;
					if (playerUdemae == UdemaeID.Class_LEGEND)
					{
						num = 4u;
					}
				}
				else
				{
					num = 4u;
				}
			}
			else
			{
				num = 0u;
			}
			return num;
		}

		private uint GetPlayPoint(bool isClear)
		{
			uint result = 1u;
			if (isClear)
			{
				result = 5u;
			}
			return result;
		}

		private void GetItemData(int playerIndex, FriendSeasonRankingManager.RewardItem itemData)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(playerIndex);
			switch (itemData.itemKind)
			{
			case 0:
				userData.AddCollections(UserData.Collection.Partner, itemData.itemId, true);
				break;
			case 1:
				userData.AddCollections(UserData.Collection.Chara, itemData.itemId, true);
				break;
			case 2:
				userData.AddUnlockMusic(UserData.MusicUnlock.Base, itemData.itemId);
				break;
			case 3:
				userData.AddCollections(UserData.Collection.Title, itemData.itemId, true);
				break;
			case 4:
				userData.AddCollections(UserData.Collection.Plate, itemData.itemId, true);
				break;
			case 5:
				userData.AddCollections(UserData.Collection.Icon, itemData.itemId, true);
				break;
			case 6:
				userData.AddCollections(UserData.Collection.Frame, itemData.itemId, true);
				break;
			case 7:
				Singleton<TicketManager>.Instance.checkAndSaveFriendBattleTicketGet(playerIndex, itemData.itemId, true);
				break;
			}
		}

		private bool subModeAllFinish()
		{
			bool result = true;
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && _subState[i] <= ProcessSubMode.FadeOut)
				{
					result = false;
				}
			}
			return result;
		}

		private bool subModeAllEnd()
		{
			bool result = true;
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && _subState[i] <= ProcessSubMode.OtherWait)
				{
					result = false;
				}
			}
			return result;
		}
	}
}
