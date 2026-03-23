using System;
using System.Collections.Generic;
using DB;
using Datas.DebugData;
using Game;
using IO;
using MAI2.Util;
using MAI2System;
using Mai2.Mai2Cue;
using Mai2.Voice_Partner_000001;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Monitor;
using Monitor.Result;
using UI;
using UnityEngine;

namespace Process
{
	public class ResultProcess : ProcessBase
	{
		public enum ResultSequence
		{
			Init = 0,
			Start = 1,
			Staging = 2,
			Convention = 3,
			Update = 4,
			GhostResult = 5,
			Release = 6
		}

		public enum ResultStagingSequence
		{
			Init = 0,
			Staging = 1,
			SyncWait = 2,
			End = 3
		}

		public enum ResultScoreViewType
		{
			VSResult = 0,
			ScoreDetail = 1,
			RivalScore = 2
		}

		private readonly string[] _derakkumaMessages = new string[5]
		{
			CommonMessageID.ResultKumaMessage01.GetName(),
			CommonMessageID.ResultKumaMessage02.GetName(),
			CommonMessageID.ResultKumaMessage03.GetName(),
			CommonMessageID.ResultKumaMessage04.GetName(),
			CommonMessageID.ResultKumaMessage05.GetName()
		};

		private ResultSequence _sequence;

		private float _timer;

		private bool _isConvention;

		private bool _conventionSkipEnable;

		private float _conventionSkipWaitTimer;

		private ResultMonitor[] _monitors;

		private GameObject _leftInstance;

		private GameObject _rightInstance;

		private UserData[] _userData;

		private UserScore[] _userScores;

		private GameScoreList[] _gameScoreLists;

		private GameScoreList[,] _conventionScores;

		private DebugGameScoreListData[] _debugGameScore;

		private int _musicID;

		private bool[] _isSinglePlay;

		private float[] _waitTimers;

		private float[] _touchWaitTimers;

		private float[] _waitMissionClearTimer;

		private bool[] _isInitMissionClearAnim;

		private bool[] _isFinishMissionClearAnim;

		private uint[] _rateAchivementScore;

		private int[] _touchCounter;

		private bool[] _isNewRecord;

		private ResultScoreViewType[] _resultScoreViewType;

		private bool[] _isButtonActive;

		private bool[] _isNextWait;

		private bool _isDebug;

		private int[] _prevHighestRating;

		private FriendBattleResultProcess _battleResultProcess;

		private bool _isGhostResult;

		private bool _initiative;

		private List<int> ratingBorderTable = new List<int>();

		public ResultStagingSequence[] StagingSequence { get; private set; }

		public ResultProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public ResultStagingSequence GetStagingSequence(int index)
		{
			return StagingSequence[index];
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/Result/ResultProcess");
			_initiative = true;
			_leftInstance = CreateInstanceAndSetParent(prefs, container.LeftMonitor);
			_rightInstance = CreateInstanceAndSetParent(prefs, container.RightMonitor);
			DebugGameScoreList debugGameScoreList = null;
			for (int i = 0; i < 2; i++)
			{
				debugGameScoreList = Singleton<GamePlayManager>.Instance.GetDebugGameScore(i);
				if (debugGameScoreList != null)
				{
					break;
				}
			}
			if (debugGameScoreList == null)
			{
				_musicID = GameManager.SelectMusicID[0];
			}
			else
			{
				_musicID = debugGameScoreList.GameScoreData[GameManager.MusicTrackNumber - 1].Score.id;
			}
			MusicData music = Singleton<DataManager>.Instance.GetMusic(_musicID);
			Texture2D jacketThumbTexture2D = container.assetManager.GetJacketThumbTexture2D(music.thumbnailName);
			_monitors = new ResultMonitor[2]
			{
				_leftInstance.GetComponent<ResultMonitor>(),
				_rightInstance.GetComponent<ResultMonitor>()
			};
			_userData = new UserData[4];
			_userScores = new UserScore[4];
			_gameScoreLists = new GameScoreList[4];
			_debugGameScore = new DebugGameScoreListData[4];
			_conventionScores = new GameScoreList[_monitors.Length, 4];
			StagingSequence = new ResultStagingSequence[2];
			_rateAchivementScore = new uint[2];
			_isNewRecord = new bool[2];
			_resultScoreViewType = new ResultScoreViewType[2];
			_isGhostResult = false;
			_isNextWait = new bool[_monitors.Length];
			_prevHighestRating = new int[2];
			_isButtonActive = new bool[_monitors.Length];
			_touchCounter = new int[_monitors.Length];
			_isSinglePlay = new bool[2] { true, true };
			_waitTimers = new float[2];
			_touchWaitTimers = new float[2];
			_waitMissionClearTimer = new float[2] { 2500f, 2500f };
			_isInitMissionClearAnim = new bool[2];
			_isFinishMissionClearAnim = new bool[2];
			ratingBorderTable.Clear();
			for (int j = 0; j < 12; j++)
			{
				int rating = ((RateStarID)j).GetRating();
				ratingBorderTable.Add(rating);
			}
			for (int k = 0; k < 4; k++)
			{
				DebugGameScoreList debugGameScore = Singleton<GamePlayManager>.Instance.GetDebugGameScore(k);
				if (debugGameScore == null)
				{
					_userScores[k] = new UserScore(_musicID)
					{
						achivement = Singleton<GamePlayManager>.Instance.GetAchivement(k),
						combo = Singleton<GamePlayManager>.Instance.GetComboType(k),
						sync = Singleton<GamePlayManager>.Instance.GetSyncType(k),
						deluxscore = Singleton<GamePlayManager>.Instance.GetDeluxeScore(k),
						scoreRank = Singleton<GamePlayManager>.Instance.GetClearRank(k, music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore)
					};
					_gameScoreLists[k] = Singleton<GamePlayManager>.Instance.GetGameScore(k);
					continue;
				}
				_isDebug = true;
				int num = k;
				_gameScoreLists[num] = debugGameScore.GetGameScoreList(num, (int)(GameManager.MusicTrackNumber - 1));
				debugGameScore = Singleton<GamePlayManager>.Instance.GetDebugGameScore(num);
				DebugGameScoreListData debugGameScoreListData = debugGameScore.GameScoreData[GameManager.MusicTrackNumber - 1];
				GameManager.SelectMusicID[num] = debugGameScoreListData.Score.id;
				GameManager.SelectDifficultyID[num] = (int)debugGameScoreListData.Difficulty;
				_userScores[k] = debugGameScoreListData.Score;
				for (int l = 0; l < 4; l++)
				{
					DebugGameScoreListData debugGameScoreListData2 = debugGameScore.GameScoreData[l];
					_conventionScores[k, l] = debugGameScoreListData2.GetGameScoreList(k);
				}
				Singleton<GamePlayManager>.Instance.DebugSetGameScore(num, _gameScoreLists[num]);
				int id = debugGameScoreListData.Score.id;
				int difficulty = (int)debugGameScoreListData.Difficulty;
				Singleton<GamePlayManager>.Instance.GetGameScore(num).SessionInfo = new SessionInfo
				{
					notesData = Singleton<DataManager>.Instance.GetMusic(id).notesData[difficulty],
					musicId = debugGameScoreListData.Score.id,
					difficulty = (int)debugGameScoreListData.Difficulty
				};
				if (num < 2)
				{
					_resultScoreViewType[num] = debugGameScore.resultScoreViewType;
				}
				_debugGameScore[num] = debugGameScoreListData;
			}
			_isConvention = GameManager.IsEventMode;
			_conventionSkipEnable = false;
			_conventionSkipWaitTimer = 0f;
			for (int m = 0; m < _monitors.Length; m++)
			{
				StagingSequence[m] = ResultStagingSequence.Init;
				_userData[m] = Singleton<UserDataManager>.Instance.GetUserData(m);
				_monitors[m].Initialize(m, _userData[m].IsEntry);
				container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 45001, !_userData[m].IsEntry));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50015, m));
				_isSinglePlay[m] = Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay() <= 1 || _userData[m].IsTrial();
				_touchCounter[m] = 1;
				if (_debugGameScore[m] == null)
				{
					_resultScoreViewType[m] = GameManager.SelectResultScoreViewType[m];
				}
				_resultScoreViewType[m] = (ResultScoreViewType)_userData[m].Extend.SelectResultScoreViewType;
				if (_resultScoreViewType[m] == ResultScoreViewType.RivalScore && !_userData[m].IsActiveRivalData())
				{
					_resultScoreViewType[m] = ResultScoreViewType.VSResult;
				}
				if (!_userData[m].IsEntry)
				{
					StagingSequence[m] = ResultStagingSequence.End;
					_isNextWait[m] = true;
					_monitors[m].SetDisable();
					continue;
				}
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20020, m, false));
				_isNextWait[m] = false;
				_monitors[m].SetDerakkumaMessages(_derakkumaMessages);
				int num2 = GameManager.SelectDifficultyID[m];
				Notes notes = null;
				if ((uint)num2 <= 4u)
				{
					notes = Singleton<DataManager>.Instance.GetMusic(_musicID).notesData[num2];
				}
				int level = ((notes != null) ? notes.level : 0);
				int levelID = ((notes != null) ? notes.musicLevelID : 0);
				_monitors[m].SetMusicData(music.name.str, GameManager.MusicTrackNumber, jacketThumbTexture2D, Singleton<DataManager>.Instance.IsLong(music.longMusic));
				_monitors[m].SetLevel(level, (MusicLevelID)levelID, num2, music.GetID() >= 100000);
				bool flag = _userData[m].IsFavoriteItemMusic(_musicID);
				_monitors[m].UpdateFavoriteMusic(flag ? FavoriteMusicButtonObject.SpriteType.ON : FavoriteMusicButtonObject.SpriteType.OFF);
				_rateAchivementScore[m] = 0u;
				uint rating2 = _userData[m].Detail.Rating;
				uint gradeRating2 = _userData[m].Detail.GradeRating;
				uint musicRating2 = _userData[m].Detail.MusicRating;
				UdemaeID preDan = Singleton<GamePlayManager>.Instance.GetGameScore(m).PreDan;
				uint preClassValue = Singleton<GamePlayManager>.Instance.GetGameScore(m).PreClassValue;
				_prevHighestRating[m] = (int)_userData[m].Detail.HighestRating;
				if (!_userData[m].IsTrial() && !GameManager.IsUtage)
				{
					_userData[m].UpdateScore(_musicID, num2, _userScores[m].achivement, (uint)music.version, _userScores[m].combo);
					if (GameManager.SelectGhostID[m] != GhostManager.GhostTarget.End)
					{
						bool vsGhostWin = Singleton<GamePlayManager>.Instance.GetVsGhostWin(m);
						int classValue = (int)Singleton<GamePlayManager>.Instance.GetGhostScore().ClassValue;
						bool isBoss = (m == 0 && GameManager.SelectGhostID[m] == GhostManager.GhostTarget.BossGhost_1P) || (m == 1 && GameManager.SelectGhostID[m] == GhostManager.GhostTarget.BossGhost_2P);
						_userData[m].RatingList.Udemae.UpdateResult(vsGhostWin, classValue, Singleton<GamePlayManager>.Instance.GetGhostScore().IsNpc(), isBoss);
					}
					_userData[m].UpdateUserRate();
				}
				uint rating3 = _userData[m].Detail.Rating;
				uint gradeRating = _userData[m].Detail.GradeRating;
				uint musicRating = _userData[m].Detail.MusicRating;
				int classValue2 = _userData[m].RatingList.Udemae.ClassValue;
				UserUdemae.GetRateToUdemaeID((int)preClassValue);
				UdemaeID rateToUdemaeID = UserUdemae.GetRateToUdemaeID(classValue2);
				Singleton<GamePlayManager>.Instance.GetGameScore(m).SetPlayAfterRate((int)musicRating, (int)gradeRating, rateToUdemaeID, classValue2);
				if (CheckGhostUpload(m))
				{
					_userData[m].CreateGhost(m);
				}
				int arrowState = ((rating3 <= rating2) ? ((rating3 >= rating2) ? 1 : 2) : 0);
				bool isColorChange = GetRateingColorID(rating2) < GetRateingColorID(rating3) || IsRatingStarUp((int)rating2, (int)rating3);
				Sprite prevPlate = Resources.Load<Sprite>("Common/Sprites/DXRating/UI_CMN_DXRating_" + GetRatePlate(rating2));
				Sprite currentPlate = Resources.Load<Sprite>("Common/Sprites/DXRating/UI_CMN_DXRating_" + GetRatePlate(rating3));
				_monitors[m].SetDxRate(rating3, (int)rating2, (int)(rating3 - rating2), arrowState, currentPlate, prevPlate, isColorChange);
				Resources.Load<Sprite>(string.Format("Common/Sprites/Dani/UI_CMN_MatchLevel_{0:00}", (int)(rateToUdemaeID + 1)));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30007, m, rating3));
				ConstParameter.ScoreKind scoreKind = GameManager.GetScoreKind(_musicID);
				_monitors[m].SetGameScoreType(scoreKind, GameManager.IsUtage, music.utageKanjiName, music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore);
				UserScore value = null;
				_userData[m].ScoreDic[num2].TryGetValue(_musicID, out value);
				uint bestScore = 0u;
				uint diffScore = 0u;
				uint deluxscore = _userScores[m].deluxscore;
				int num3 = Singleton<GamePlayManager>.Instance.GetGameScore(m).SessionInfo.notesData.maxNotes * 3;
				int percent = 0;
				if (num3 > 0)
				{
					percent = (int)(deluxscore * 100) / num3;
				}
				DeluxcorerankrateID deluxcoreRank = GameManager.GetDeluxcoreRank(percent);
				bool isChallenge = Singleton<GamePlayManager>.Instance.GetGameScore(m).IsChallenge;
				uint life = Singleton<GamePlayManager>.Instance.GetGameScore(m).Life;
				_monitors[m].SetActivePerfectChallenge(isChallenge);
				_monitors[m].SetPerfectChallenge((int)life, life != 0);
				uint musicTrackNumber = GameManager.MusicTrackNumber;
				if (value == null)
				{
					_monitors[m].SetDxScore(deluxscore, (int)deluxscore, num3, deluxcoreRank);
					_userScores[m].playcount++;
					int num4 = 1010000;
					if (music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore)
					{
						num4 *= 2;
					}
					if (_userScores[m].achivement >= num4)
					{
						_userScores[m].extNum1++;
					}
					_userData[m].ScoreDic[num2].Add(_userScores[m].id, _userScores[m]);
					if (_userScores[m].achivement != 0)
					{
						_isNewRecord[m] = true;
						bestScore = 0u;
						diffScore = _userScores[m].achivement;
					}
				}
				else
				{
					int deluxscore2 = (int)value.deluxscore;
					int fluctuation = (int)_userScores[m].deluxscore - deluxscore2;
					if (_isDebug)
					{
						deluxscore2 = (int)_debugGameScore[m].DxScore;
						fluctuation = (int)_userScores[m].deluxscore - deluxscore2;
					}
					_monitors[m].SetDxScore(deluxscore, fluctuation, num3, deluxcoreRank);
					int num5 = 0;
					if (value.achivement < _userScores[m].achivement)
					{
						int num6 = 1010000;
						bool flag2 = music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
						if (flag2)
						{
							num6 *= 2;
						}
						if (_userScores[m].achivement >= num6)
						{
							num5++;
						}
						diffScore = _userScores[m].achivement - value.achivement;
						bestScore = value.achivement;
						value.achivement = _userScores[m].achivement;
						value.scoreRank = GameManager.GetClearRank((int)value.achivement, flag2);
						_isNewRecord[m] = true;
					}
					else
					{
						int num7 = 1010000;
						if (music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore)
						{
							num7 *= 2;
						}
						if (_userScores[m].achivement >= num7)
						{
							num5 = ((value.extNum1 != 0) ? 1 : 2);
						}
						diffScore = value.achivement - _userScores[m].achivement;
						bestScore = value.achivement;
						_isNewRecord[m] = false;
					}
					value.extNum1 += (uint)num5;
					if (value.combo < _userScores[m].combo)
					{
						value.combo = _userScores[m].combo;
					}
					if (_userScores[m].sync == PlaySyncflagID.SyncPlay)
					{
						if (value.sync == PlaySyncflagID.None)
						{
							value.sync = _userScores[m].sync;
						}
					}
					else if (value.sync == PlaySyncflagID.SyncPlay)
					{
						if (_userScores[m].sync != PlaySyncflagID.None)
						{
							value.sync = _userScores[m].sync;
						}
					}
					else if (value.sync < _userScores[m].sync)
					{
						value.sync = _userScores[m].sync;
					}
					if (value.deluxscore < _userScores[m].deluxscore)
					{
						value.deluxscore = _userScores[m].deluxscore;
					}
					value.playcount++;
				}
				SetPlayResultParam(m);
				_monitors[m].SetMyBestAchievement(bestScore, diffScore, _isNewRecord[m]);
				bool flag3 = _userData[m].Option.DispJudge.IsCritical();
				_monitors[m].SetActiveCriticalScore(flag3);
				NoteScore.EScoreType[] array = (NoteScore.EScoreType[])Enum.GetValues(typeof(NoteScore.EScoreType));
				foreach (NoteScore.EScoreType eScoreType in array)
				{
					if (eScoreType != NoteScore.EScoreType.End)
					{
						uint num8 = _gameScoreLists[m].GetJudgeTotalNum(eScoreType);
						float perfect = 0f;
						float critical = 0f;
						float great = 0f;
						float good = 0f;
						uint num9 = _gameScoreLists[m].GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Critical);
						uint num10 = _gameScoreLists[m].GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Perfect);
						uint num11 = _gameScoreLists[m].GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Great);
						uint num12 = _gameScoreLists[m].GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Good);
						uint miss = _gameScoreLists[m].GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Miss);
						if (0 < num8)
						{
							perfect = (float)(num9 + num10) / (float)num8;
							critical = (float)num9 / (float)num8;
							great = (float)num11 / (float)num8;
							good = (float)num12 / (float)num8;
						}
						if (_isDebug)
						{
							critical = _debugGameScore[m].GetNoteScore(eScoreType, NoteJudge.ETiming.Critical);
							perfect = _debugGameScore[m].GetNoteScore(eScoreType, NoteJudge.ETiming.LatePerfect);
							great = _debugGameScore[m].GetNoteScore(eScoreType, NoteJudge.ETiming.LateGreat);
							good = _debugGameScore[m].GetNoteScore(eScoreType, NoteJudge.ETiming.LateGood);
							num8 = _debugGameScore[m].GetCount(eScoreType);
							num9 = _debugGameScore[m].GetScore(eScoreType, NoteJudge.JudgeBox.Critical);
							num10 = _debugGameScore[m].GetScore(eScoreType, NoteJudge.JudgeBox.Perfect);
							num11 = _debugGameScore[m].GetScore(eScoreType, NoteJudge.JudgeBox.Great);
							num12 = _debugGameScore[m].GetScore(eScoreType, NoteJudge.JudgeBox.Good);
							miss = _debugGameScore[m].GetScore(eScoreType, NoteJudge.JudgeBox.Miss);
						}
						if (!flag3)
						{
							num10 += num9;
							num9 = 0u;
						}
						if (eScoreType == NoteScore.EScoreType.Break)
						{
							num9 = _gameScoreLists[m].GetJudgeBreakNum(NoteJudge.JudgeBox.Critical);
							num10 = _gameScoreLists[m].GetJudgeBreakNum(NoteJudge.JudgeBox.Perfect);
						}
						_monitors[m].SetScoreData(eScoreType, num9, num10, num11, num12, miss);
						if (!flag3)
						{
							critical = 0f;
						}
						_monitors[m].SetScoreGauge(eScoreType, perfect, critical, great, good, num8);
					}
				}
				if (_isDebug)
				{
					_monitors[m].SetTotalScoreDetils(_debugGameScore[m].Critical, _debugGameScore[m].Perfect, _debugGameScore[m].Great, _debugGameScore[m].Good, _debugGameScore[m].Miss);
				}
				else
				{
					_monitors[m].SetTotalScoreDetils(_gameScoreLists[m].CriticalNum, _gameScoreLists[m].PerfectNum, _gameScoreLists[m].GreatNum, _gameScoreLists[m].GoodNum, _gameScoreLists[m].MissNum);
				}
				_monitors[m].SetVisibleFastLate(true);
				_monitors[m].SetFastLate(_gameScoreLists[m].Fast, _gameScoreLists[m].Late);
				bool utageDoublePlayerScoreFlag = music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
				_monitors[m].SetUtageDoublePlayerScoreFlag(utageDoublePlayerScoreFlag);
				_monitors[m].SetAchievementRate(_userScores[m].achivement);
				for (int num13 = 0; num13 < 4; num13++)
				{
					if (num13 != m)
					{
						GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(num13);
						if (gameScore.IsEnable && gameScore.IsHuman() && !gameScore.IsTrial())
						{
							int difficulty2 = ((gameScore.SessionInfo.musicId >= 100000) ? 10 : gameScore.SessionInfo.difficulty);
							Singleton<GamePlayManager>.Instance.GetGameScore(m).AddRival((int)gameScore.UserID, gameScore.UserName, difficulty2);
						}
					}
				}
			}
			for (int num14 = 0; num14 < _monitors.Length; num14++)
			{
				int num15 = ((num14 == 0) ? 1 : 0);
				if (_userData[num14].IsHuman() && _userData[num15].IsHuman())
				{
					int difficulty3 = ((_musicID >= 100000) ? 10 : GameManager.SelectDifficultyID[num15]);
					_userData[num14].UpdateUserRivalMusic(_userData[num15].Detail.UserID, _musicID, difficulty3, (int)_userScores[num15].achivement, (int)_userScores[num15].deluxscore, _userScores[num15].combo);
				}
				int num16 = GameManager.SelectDifficultyID[num14];
				UserScore value2 = null;
				_userData[num14].ScoreDic[num16].TryGetValue(_musicID, out value2);
				int achivement = (int)((value2 != null) ? value2.achivement : _userScores[num14].achivement);
				int dxScore = (int)((value2 != null) ? value2.deluxscore : _userScores[num14].deluxscore);
				PlayComboflagID comboStatus = ((value2 != null) ? value2.combo : _userScores[num14].combo);
				UserRivalScoreDataList rivalScoreDataList = _userData[num14].CreateUserRivalScoreData(_musicID, num16, achivement, dxScore, comboStatus);
				_monitors[num14].SetRivalScore(ref rivalScoreDataList);
			}
			if (GameManager.IsTrialPlay)
			{
				bool isClearedTrial = true;
				for (int num17 = 0; num17 < _monitors.Length; num17++)
				{
					if (!Singleton<GamePlayManager>.Instance.GetGameScore(num17).IsClear)
					{
						isClearedTrial = false;
					}
				}
				if (!GameManager.IsPlayedTrial)
				{
					GameManager.IsPlayedTrial = true;
				}
				if (!GameManager.IsClearedTrial)
				{
					GameManager.IsClearedTrial = isClearedTrial;
				}
			}
			if (_isConvention)
			{
				int[] array2 = new int[_monitors.Length];
				int[] array3 = new int[_monitors.Length];
				int num18 = 0;
				for (int num19 = 0; num19 < _monitors.Length; num19++)
				{
					if (!_userData[num19].IsEntry)
					{
						continue;
					}
					_monitors[num19].InitConventionResultWindow((int)GameManager.GetMaxTrackCount());
					for (int num20 = 0; num20 < 4; num20++)
					{
						DebugGameScoreList debugGameScore2 = Singleton<GamePlayManager>.Instance.GetDebugGameScore(num19);
						if (num20 < Singleton<GamePlayManager>.Instance.GetScoreListCount() && debugGameScore2 == null)
						{
							_conventionScores[num19, num20] = Singleton<GamePlayManager>.Instance.GetGameScore(num19, num20);
						}
						else if (debugGameScore2 == null)
						{
							_conventionScores[num19, num20] = null;
						}
						if (_conventionScores[num19, num20] != null)
						{
							int musicId = _conventionScores[num19, num20].SessionInfo.musicId;
							MusicData music2 = Singleton<DataManager>.Instance.GetMusic(musicId);
							int difficulty4 = _conventionScores[num19, num20].SessionInfo.difficulty;
							Notes notes2 = music2.notesData[difficulty4];
							int num21 = (int)((debugGameScore2 == null) ? Singleton<GamePlayManager>.Instance.GetAchivement(num19, num20) : debugGameScore2.GameScoreData[num20].Score.achivement);
							ConstParameter.ScoreKind scoreKind2 = GameManager.GetScoreKind(musicId);
							int num22 = (int)((debugGameScore2 == null) ? Singleton<GamePlayManager>.Instance.GetDeluxeScore(num19, num20) : debugGameScore2.GameScoreData[num20].DxScore);
							int level2 = notes2.level;
							MusicLevelID musicLevelID = (MusicLevelID)notes2.musicLevelID;
							array2[num19] += num21;
							array3[num19] += num22;
							Texture2D jacketThumbTexture2D2 = container.assetManager.GetJacketThumbTexture2D(music2.thumbnailName);
							_monitors[num19].SetConventionData(num20, num21, num22, difficulty4, musicLevelID, level2, scoreKind2, music2.name.str, jacketThumbTexture2D2, Singleton<DataManager>.Instance.IsLong(music2.longMusic));
						}
						else
						{
							_monitors[num19].SetConventionTrack(num20);
						}
					}
					if (num18 < array2[num19])
					{
						num18 = array2[num19];
					}
					_monitors[num19].SetTotalConventionData((uint)array2[num19], array3[num19]);
				}
				for (int num23 = 0; num23 < _monitors.Length; num23++)
				{
					int num24 = 0;
					for (int num25 = 0; num25 < array2.Length; num25++)
					{
						if (num18 == array2[num23])
						{
							break;
						}
						if (array2[num23] < array2[num25])
						{
							num24++;
						}
					}
					_monitors[num23].SetTotalRankData(num24, array2[num23] - num18);
				}
			}
			for (int num26 = 0; num26 < _monitors.Length; num26++)
			{
				if (GameManager.IsCircleTaskMusic[num26])
				{
					int achivement2 = (int)Singleton<GamePlayManager>.Instance.GetAchivement(num26);
					Singleton<CircleChallengeManager>.Instance.AddCircleChallengeAchievement(num26, achivement2);
				}
			}
			for (int num27 = 0; num27 < _monitors.Length; num27++)
			{
				if (_gameScoreLists[num27] != null)
				{
					DebugGameScoreList debugGameScore3 = Singleton<GamePlayManager>.Instance.GetDebugGameScore(num27);
					int difficulty5 = GameManager.SelectDifficultyID[num27];
					if (_isDebug && debugGameScore3 != null)
					{
						difficulty5 = (int)debugGameScore3.GameScoreData[GameManager.MusicTrackNumber - 1].Difficulty;
					}
					MusicClearrankID clearRank = GameManager.GetClearRank((int)_userScores[num27].achivement, _gameScoreLists[num27].SessionInfo.isUtageCoop);
					string name = clearRank.GetName();
					Animator clearRankOriginal = Resources.Load<Animator>("Process/Result/Prefabs/ClearRank/" + name);
					int equipPartnerID = Singleton<UserDataManager>.Instance.GetUserData(num27).Detail.EquipPartnerID;
					SoundManager.SetPartnerVoiceCue(num27, equipPartnerID);
					int id2 = Singleton<DataManager>.Instance.GetPartner(equipPartnerID).naviChara.id;
					_monitors[num27].SetStartData(clearRankOriginal, clearRank, difficulty5, _resultScoreViewType[num27], _isSinglePlay[num27], clearRank >= MusicClearrankID.Rank_A, id2, GameManager.IsUtage);
					float rate = 0f;
					if (_gameScoreLists[num27].TheoryCombo != 0)
					{
						rate = (float)_gameScoreLists[num27].MaxCombo / (float)_gameScoreLists[num27].TheoryCombo;
					}
					_monitors[num27].SetCombo(_gameScoreLists[num27].MaxCombo, _gameScoreLists[num27].TheoryCombo, rate);
					MedalDisplayObject.MedalTarget medalTarget = ((!_isSinglePlay[num27]) ? MedalDisplayObject.MedalTarget.Sync : MedalDisplayObject.MedalTarget.Combo);
					uint toValue = (_isSinglePlay[num27] ? _gameScoreLists[num27].MaxCombo : _gameScoreLists[num27].MaxChain);
					_monitors[num27].SetMedalData(_userScores[num27].combo, _userScores[num27].sync, medalTarget, toValue);
					int level3 = music.notesData[GameManager.SelectDifficultyID[num27]].level * 10 + music.notesData[GameManager.SelectDifficultyID[num27]].levelDecimal;
					if (_userData[num27].Detail.HighestRating >= 1000)
					{
						int num28 = _prevHighestRating[num27] / 1000;
						int num29 = (int)_userData[num27].Detail.HighestRating / 1000;
						if (num29 - num28 > 0)
						{
							_userData[num27].Activity.DxRate(num29 * 1000);
						}
					}
					if (Singleton<GamePlayManager>.Instance.GetGameScore(num27).Dan > Singleton<GamePlayManager>.Instance.GetGameScore(num27).PreDan)
					{
						_userData[num27].Activity.ClassUp(Singleton<GamePlayManager>.Instance.GetGameScore(num27).Dan);
					}
					if (_userScores[num27].sync > PlaySyncflagID.None)
					{
						UserAct.ActivityCode code = (UserAct.ActivityCode)(_userScores[num27].sync + 39);
						switch (_userScores[num27].sync)
						{
						case PlaySyncflagID.ChainHi:
							code = UserAct.ActivityCode.FullSyncP;
							break;
						case PlaySyncflagID.SyncLow:
							code = UserAct.ActivityCode.FullSyncDx;
							break;
						case PlaySyncflagID.SyncHi:
							code = UserAct.ActivityCode.FullSyncDxP;
							break;
						}
						_userData[num27].Activity.MusicAchivement(_musicID, GameManager.SelectDifficultyID[num27], code, level3);
					}
					if (_userScores[num27].combo > PlayComboflagID.None)
					{
						UserAct.ActivityCode code2 = UserAct.ActivityCode.FullCombo;
						switch (_userScores[num27].combo)
						{
						case PlayComboflagID.Gold:
							code2 = UserAct.ActivityCode.FullComboP;
							break;
						case PlayComboflagID.AllPerfect:
							code2 = UserAct.ActivityCode.AllPerfect;
							break;
						case PlayComboflagID.AllPerfectPlus:
							code2 = UserAct.ActivityCode.AllPerfectP;
							break;
						}
						_userData[num27].Activity.MusicAchivement(_musicID, GameManager.SelectDifficultyID[num27], code2, level3);
					}
					if (clearRank >= MusicClearrankID.Rank_S)
					{
						UserActivity activity = _userData[num27].Activity;
						int n = _musicID;
						int difficulty6 = GameManager.SelectDifficultyID[num27];
						UserAct.ActivityCode code3;
						switch (clearRank)
						{
						case MusicClearrankID.Rank_S:
							code3 = UserAct.ActivityCode.RankS;
							break;
						case MusicClearrankID.Rank_SP:
							code3 = UserAct.ActivityCode.RankSP;
							break;
						case MusicClearrankID.Rank_SS:
							code3 = UserAct.ActivityCode.RankSS;
							break;
						case MusicClearrankID.Rank_SSP:
							code3 = UserAct.ActivityCode.RankSSP;
							break;
						case MusicClearrankID.Rank_SSS:
							code3 = UserAct.ActivityCode.RankSSS;
							break;
						case MusicClearrankID.Rank_SSSP:
							code3 = UserAct.ActivityCode.RankSSSP;
							break;
						default:
							code3 = UserAct.ActivityCode.RankS;
							break;
						}
						activity.MusicAchivement(n, difficulty6, code3, level3);
					}
					_userData[num27].Activity.PlayMusic(_musicID);
					int num30 = Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay();
					if (_userData[num27].IsTrial())
					{
						num30 = 1;
					}
					if (num30 > 1)
					{
						SortedDictionary<int, List<int>> sortedDictionary = new SortedDictionary<int, List<int>>();
						_monitors[num27].InitMultiUserData(num30);
						for (int num31 = 0; num31 < 4; num31++)
						{
							GameScoreList gameScore2 = Singleton<GamePlayManager>.Instance.GetGameScore(num31);
							if (gameScore2.IsEnable && gameScore2.IsHuman() && !gameScore2.IsTrial())
							{
								int vsRank = (int)Singleton<GamePlayManager>.Instance.GetVsRank(num31);
								if (sortedDictionary.ContainsKey(vsRank))
								{
									sortedDictionary[vsRank].Add(num31);
									continue;
								}
								sortedDictionary.Add(vsRank, new List<int> { num31 });
							}
						}
						int num32 = 0;
						foreach (KeyValuePair<int, List<int>> item in sortedDictionary)
						{
							if (item.Value.Count > 1)
							{
								item.Value.Sort((int a, int b) => Singleton<GamePlayManager>.Instance.GetGameScore(a).PlayerIndex - Singleton<GamePlayManager>.Instance.GetGameScore(b).PlayerIndex);
							}
							foreach (int item2 in item.Value)
							{
								UserData userData = Singleton<UserDataManager>.Instance.GetUserData(item2);
								Texture2D iconTexture2D = container.assetManager.GetIconTexture2D(item2, userData.Detail.ViewIconID);
								Sprite userIcon = Sprite.Create(iconTexture2D, new Rect(0f, 0f, iconTexture2D.width, iconTexture2D.height), new Vector2(0.5f, 0.5f));
								MusicDifficultyID difficulty7 = (_isDebug ? Singleton<GamePlayManager>.Instance.GetDebugGameScore(item2).GameScoreData[GameManager.MusicTrackNumber - 1].Difficulty : ((MusicDifficultyID)GameManager.SelectDifficultyID[item2]));
								uint achivement3 = _userScores[item2].achivement;
								PlayComboflagID combo = _userScores[item2].combo;
								bool utage = _userScores[item2].id >= 100000;
								_monitors[num27].SetMultiUserData(num32, userData.Detail.UserName, userIcon, difficulty7, achivement3, item.Key, combo, num27 == item2, utage);
								num32++;
							}
						}
					}
					_monitors[num27].TimelineInterpretation();
				}
				if (_isSinglePlay[num27])
				{
					_monitors[num27].SetActiveMultiPlayObject(false);
					continue;
				}
				_monitors[num27].SetActiveMultiPlayObject(true);
				_monitors[num27].SetRankOrder(Singleton<GamePlayManager>.Instance.GetVsRank(num27));
				int num33 = ((num27 != 0) ? 1 : 0);
				int num34 = ((num27 == 0) ? 1 : 0);
				float num35 = (float)_gameScoreLists[num33].MaxChain / (float)_gameScoreLists[num33].TheoryChain;
				float num36 = (float)_gameScoreLists[num34].MaxChain / (float)_gameScoreLists[num34].TheoryChain;
				_monitors[num27].SetSync(_gameScoreLists[num27].MaxChain, _gameScoreLists[num27].TheoryChain, num35 * 0.5f, num36 * 0.5f);
			}
			_isGhostResult = false;
			for (int num37 = 0; num37 < 2; num37++)
			{
				if (GameManager.SelectGhostID[num37] != GhostManager.GhostTarget.End)
				{
					_isGhostResult = true;
					break;
				}
			}
			if (_isGhostResult)
			{
				_battleResultProcess = new FriendBattleResultProcess(container, OnGhostResultProcessCallback);
				container.processManager.AddProcess(_battleResultProcess, 15);
			}
		}

		public override void OnUpdate()
		{
			LogicUpdate();
			ResultMonitor[] monitors = _monitors;
			for (int i = 0; i < monitors.Length; i++)
			{
				monitors[i].ViewUpdate();
			}
		}

		public override void OnLateUpdate()
		{
		}

		private void LogicUpdate()
		{
			switch (_sequence)
			{
			case ResultSequence.Init:
				if (_timer >= 100f)
				{
					for (int k = 0; k < _monitors.Length; k++)
					{
						if (!_userData[k].IsEntry || _gameScoreLists[k] == null)
						{
							continue;
						}
						MusicClearrankID clearRank = GameManager.GetClearRank((int)_userScores[k].achivement, _gameScoreLists[k].SessionInfo.isUtageCoop);
						SoundManager.StopBGM(k);
						if (!_isConvention)
						{
							if (clearRank >= MusicClearrankID.Rank_A)
							{
								SoundManager.PlayBGM(Mai2.Mai2Cue.Cue.BGM_RESULT_CLEAR, k);
							}
							else
							{
								SoundManager.PlayBGM(Mai2.Mai2Cue.Cue.BGM_RESULT, k);
							}
							_monitors[k].SetAnimeBPM(142);
							container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, 142));
						}
					}
					_timer = 0f;
					container.processManager.NotificationFadeIn();
					if (_isGhostResult)
					{
						for (int l = 0; l < _monitors.Length; l++)
						{
							_monitors[l].SetActive(false);
						}
						_initiative = false;
						_battleResultProcess.PlayStart();
						for (int m = 0; m < 2; m++)
						{
							if (_userData[m].IsEntry)
							{
								_monitors[m].SetGhostResult();
							}
						}
						_sequence = ResultSequence.GhostResult;
					}
					else
					{
						_sequence = ResultSequence.Start;
					}
				}
				else
				{
					_timer += GameManager.GetGameMSecAdd();
				}
				break;
			case ResultSequence.Start:
			{
				_sequence = ResultSequence.Staging;
				for (int j = 0; j < _monitors.Length; j++)
				{
					if (_userData[j].IsEntry)
					{
						_isButtonActive[j] = false;
						_monitors[j].PlayStaging();
						_monitors[j].SetVisibleButton(InputManager.ButtonSetting.Button03, false);
						_monitors[j].SetVisibleButton(InputManager.ButtonSetting.Button04, false);
						_monitors[j].SetVisibleButton(InputManager.ButtonSetting.Button06, false);
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, j, false));
						StagingSequence[j] = ResultStagingSequence.Staging;
					}
				}
				_timer = 0f;
				break;
			}
			case ResultSequence.Staging:
			{
				for (int num3 = 0; num3 < _monitors.Length; num3++)
				{
					if (_monitors[num3].IsSkip() && !_isButtonActive[num3] && !_isConvention)
					{
						_isButtonActive[num3] = true;
						if (!_monitors[num3].IsDXRatingUP)
						{
							_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button03, true);
							_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button06, IsViewFavoriteButton(num3));
						}
						_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, true);
					}
					else if (_monitors[num3].IsSkip() && _monitors[num3].IsColorChange && _isConvention)
					{
						_monitors[num3].Skip();
					}
					if (_isButtonActive[num3] && !_monitors[num3].IsSkip())
					{
						_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, false);
					}
					if (_userData[num3].IsEntry && _monitors[num3].IsSkip() && StagingSequence[num3] == ResultStagingSequence.Staging && !_isConvention)
					{
						if (InputManager.GetInputDown(num3, InputManager.ButtonSetting.Button04, InputManager.TouchPanelArea.A4))
						{
							_monitors[num3].PreseedButton(InputManager.ButtonSetting.Button04);
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_SKIP, num3);
							_monitors[num3].Skip();
							int num4 = ((num3 == 0) ? 1 : 0);
							if (_userData[num4].IsEntry && StagingSequence[num4] == ResultStagingSequence.Staging)
							{
								_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, false);
							}
							if (!_monitors[num3].IsDXRatingUP)
							{
								StagingSequence[num3] = ResultStagingSequence.SyncWait;
							}
							else
							{
								_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, false);
							}
							_waitTimers[num3] = 100f;
							continue;
						}
						if (!_monitors[num3].IsDXRatingUP && InputManager.GetInputDown(num3, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3))
						{
							_monitors[num3].PreseedButton(InputManager.ButtonSetting.Button03);
							_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, false);
							_monitors[num3].Skip();
							StagingSequence[num3] = ResultStagingSequence.SyncWait;
							bool isViewRivalScore2 = ChangeResultScoreViewType(num3);
							_monitors[num3].ChangeScoreBoard(_resultScoreViewType[num3], isViewRivalScore2);
							_waitTimers[num3] = 100f;
							continue;
						}
						if (!_monitors[num3].IsDXRatingUP && InputManager.GetInputDown(num3, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6))
						{
							if (IsViewFavoriteButton(num3))
							{
								_monitors[num3].PreseedButton(InputManager.ButtonSetting.Button06);
								_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, false);
								_monitors[num3].Skip();
								bool flag3 = _userData[num3].UpdateFavoriteItemMusic(_musicID);
								_monitors[num3].UpdateFavoriteMusic(flag3 ? FavoriteMusicButtonObject.SpriteType.ON : FavoriteMusicButtonObject.SpriteType.OFF);
								if (flag3)
								{
									container.processManager.EnqueueMessage(num3, WindowMessageID.AddFavoriteMusic);
								}
								StagingSequence[num3] = ResultStagingSequence.SyncWait;
								_waitTimers[num3] = 100f;
							}
							continue;
						}
					}
					if (_monitors[num3].IsStagingEnd() && StagingSequence[num3] == ResultStagingSequence.Staging)
					{
						StagingSequence[num3] = ResultStagingSequence.End;
					}
					if (StagingSequence[num3] == ResultStagingSequence.SyncWait)
					{
						int num5 = ((num3 == 0) ? 1 : 0);
						if (StagingSequence[num5] != ResultStagingSequence.Staging)
						{
							StagingSequence[num3] = ResultStagingSequence.End;
						}
					}
					if (_waitTimers[num3] > 0f)
					{
						_waitTimers[num3] -= GameManager.GetGameMSecAdd();
					}
					else
					{
						if (StagingSequence[num3] != ResultStagingSequence.SyncWait)
						{
							continue;
						}
						if (InputManager.GetInputDown(num3, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3))
						{
							_monitors[num3].PreseedButton(InputManager.ButtonSetting.Button03);
							bool isViewRivalScore3 = ChangeResultScoreViewType(num3);
							_monitors[num3].ChangeScoreBoard(_resultScoreViewType[num3], isViewRivalScore3);
							_waitTimers[num3] = 100f;
						}
						else if (InputManager.GetInputDown(num3, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) && IsViewFavoriteButton(num3))
						{
							_monitors[num3].PreseedButton(InputManager.ButtonSetting.Button06);
							bool flag4 = _userData[num3].UpdateFavoriteItemMusic(_musicID);
							_monitors[num3].UpdateFavoriteMusic(flag4 ? FavoriteMusicButtonObject.SpriteType.ON : FavoriteMusicButtonObject.SpriteType.OFF);
							if (flag4)
							{
								container.processManager.EnqueueMessage(num3, WindowMessageID.AddFavoriteMusic);
							}
							_waitTimers[num3] = 100f;
						}
					}
				}
				if (StagingSequence[0] != ResultStagingSequence.End || StagingSequence[1] != ResultStagingSequence.End)
				{
					break;
				}
				for (int num6 = 0; num6 < 2; num6++)
				{
					if (!_isConvention)
					{
						_monitors[num6].ChangeButtonSymbol(InputManager.ButtonSetting.Button04, 5);
						_monitors[num6].SetVisibleButton(InputManager.ButtonSetting.Button04, true);
						_monitors[num6].SetVisibleButton(InputManager.ButtonSetting.Button03, true);
						_monitors[num6].SetVisibleButton(InputManager.ButtonSetting.Button06, IsViewFavoriteButton(num6));
					}
					StagingSequence[num6] = ResultStagingSequence.End;
				}
				if (!GameManager.IsEventMode)
				{
					if (GameManager.IsFreedomMode)
					{
						container.processManager.PrepareTimer(60, 0, false, ToNextCheck, false);
					}
					else
					{
						container.processManager.PrepareTimer(20, 0, false, ToNextCheck, false);
					}
				}
				if (_isConvention)
				{
					for (int num7 = 0; num7 < _monitors.Length; num7++)
					{
						if (_userData[num7].IsEntry)
						{
							_monitors[num7].PlayConventionFadeIn((int)GameManager.MusicTrackNumber);
						}
					}
					_waitTimers[0] = 500f;
					_timer = 0f;
					_sequence = ResultSequence.Convention;
				}
				else
				{
					_sequence = ResultSequence.Update;
				}
				break;
			}
			case ResultSequence.Update:
			{
				for (int n = 0; n < _monitors.Length; n++)
				{
					if (_waitTimers[n] > 0f)
					{
						_waitTimers[n] -= GameManager.GetGameMSecAdd();
						continue;
					}
					if (!_isInitMissionClearAnim[n])
					{
						_isInitMissionClearAnim[n] = true;
						if (_monitors[n].IsMissionClear())
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_RESULT_MISSION_CLEAR, n);
							_monitors[n].MissionClearBannerPlayAnimation("In");
						}
					}
					else if (_waitMissionClearTimer[n] > 0f)
					{
						_waitMissionClearTimer[n] -= GameManager.GetGameMSecAdd();
					}
					else if (!_isFinishMissionClearAnim[n])
					{
						_isFinishMissionClearAnim[n] = true;
						if (_monitors[n].IsMissionClear())
						{
							_monitors[n].MissionClearBannerPlayAnimation("Out");
						}
					}
					if (!_userData[n].IsEntry || _isNextWait[n])
					{
						continue;
					}
					if (InputManager.GetButtonDown(n, InputManager.ButtonSetting.Button04))
					{
						_isNextWait[n] = true;
						bool flag = true;
						for (int num = 0; num < _monitors.Length; num++)
						{
							if (!_isNextWait[num])
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							ToNextCheck();
						}
						else
						{
							_monitors[n].SetNextWait();
							container.processManager.EnqueueMessage(n, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
						}
						_monitors[n].PreseedButton(InputManager.ButtonSetting.Button04);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, n);
					}
					else if (InputManager.GetInputDown(n, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3))
					{
						_monitors[n].PreseedButton(InputManager.ButtonSetting.Button03);
						bool isViewRivalScore = ChangeResultScoreViewType(n);
						_monitors[n].ChangeScoreBoard(_resultScoreViewType[n], isViewRivalScore);
						_waitTimers[n] = 100f;
					}
					else if (InputManager.GetInputDown(n, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6))
					{
						if (!IsViewFavoriteButton(n))
						{
							continue;
						}
						_monitors[n].PreseedButton(InputManager.ButtonSetting.Button06);
						bool flag2 = _userData[n].UpdateFavoriteItemMusic(_musicID);
						_monitors[n].UpdateFavoriteMusic(flag2 ? FavoriteMusicButtonObject.SpriteType.ON : FavoriteMusicButtonObject.SpriteType.OFF);
						if (flag2)
						{
							container.processManager.EnqueueMessage(n, WindowMessageID.AddFavoriteMusic);
						}
						StagingSequence[n] = ResultStagingSequence.SyncWait;
						_waitTimers[n] = 100f;
					}
					if (_touchWaitTimers[n] > 0f)
					{
						_touchWaitTimers[n] -= GameManager.GetGameMSecAdd();
					}
					else if (InputManager.GetTouchPanelAreaDown(n, InputManager.TouchPanelArea.B1, InputManager.TouchPanelArea.E2, InputManager.TouchPanelArea.B2, InputManager.TouchPanelArea.B3, InputManager.TouchPanelArea.E3, InputManager.TouchPanelArea.E4))
					{
						if (_touchCounter[n] <= 0)
						{
							SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000252, n);
							_monitors[n].TouchPartnerCharacter();
							_waitTimers[n] = 100f;
							_touchWaitTimers[n] = 2500f;
							_touchCounter[n] = 1;
						}
						else
						{
							_touchCounter[n]--;
						}
					}
				}
				break;
			}
			case ResultSequence.Convention:
				if (_conventionSkipWaitTimer >= 3000f && !_conventionSkipEnable)
				{
					_conventionSkipEnable = true;
				}
				if (_conventionSkipEnable)
				{
					if (InputManager.GetButtonPush(0, InputManager.ButtonSetting.Select) && InputManager.GetButtonPush(1, InputManager.ButtonSetting.Select))
					{
						_timer += GameManager.GetGameMSecAdd();
						_waitTimers[0] += GameManager.GetGameMSecAdd();
						if (2000f <= _timer)
						{
							for (int num2 = 0; num2 < _monitors.Length; num2++)
							{
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, num2);
								_waitTimers[num2] = 0f;
								if (_userData[num2].IsEntry)
								{
									_monitors[num2].PlayConventionFadeOut();
									_monitors[num2].ChangeButtonSymbol(InputManager.ButtonSetting.Button04, 5);
									_monitors[num2].SetVisibleButton(InputManager.ButtonSetting.Button04, true);
									_monitors[num2].SetVisibleButton(InputManager.ButtonSetting.Button03, true);
								}
							}
							_sequence = ResultSequence.Update;
						}
						else if (_waitTimers[0] >= 500f)
						{
							SoundManager.PlayGameSE(Mai2.Mai2Cue.Cue.SE_GAME_CLICK, 0, 1f);
							SoundManager.PlayGameSE(Mai2.Mai2Cue.Cue.SE_GAME_CLICK, 1, 1f);
							_waitTimers[0] = 0f;
						}
					}
					else
					{
						if (_timer > 0f)
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CANCEL, 0);
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CANCEL, 1);
						}
						_timer = 0f;
					}
				}
				else
				{
					_conventionSkipWaitTimer += GameManager.GetGameMSecAdd();
				}
				break;
			case ResultSequence.GhostResult:
			{
				if (!_initiative)
				{
					break;
				}
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
					{
						_monitors[i].SetActive(true);
					}
				}
				_sequence = ResultSequence.Start;
				break;
			}
			case ResultSequence.Release:
				break;
			}
		}

		private void OnGhostResultProcessCallback()
		{
			_initiative = true;
		}

		public override void OnRelease()
		{
			if (_leftInstance != null)
			{
				UnityEngine.Object.Destroy(_leftInstance);
			}
			if (_rightInstance != null)
			{
				UnityEngine.Object.Destroy(_rightInstance);
			}
		}

		private void ToNextCheck()
		{
			if (_sequence != ResultSequence.Release)
			{
				container.processManager.ForceTimeUp();
				ToNextProcess();
				_sequence = ResultSequence.Release;
			}
		}

		private void ToNextProcess()
		{
			if (Singleton<SystemConfig>.Instance.config.IsMovieSupervision)
			{
				container.processManager.AddProcess(new FadeProcess(container, this, new MusicSelectProcess(container), FadeProcess.FadeType.Type2), 50);
			}
			else
			{
				bool flag = false;
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
					{
						bool flag2 = false;
						bool flag3 = false;
						GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(i);
						int musicId = gameScore.SessionInfo.musicId;
						int difficulty = gameScore.SessionInfo.difficulty;
						bool flag4 = Singleton<NotesListManager>.Instance.HasMasterScore(musicId, i);
						bool flag5 = Singleton<NotesListManager>.Instance.HasReMasterScore(musicId, i);
						bool flag6 = difficulty >= 2;
						bool flag7 = GameManager.ConvAchiveDecimalToInt(gameScore.GetAchivement()) >= MusicClearrankID.Rank_S.GetAchvement();
						flag2 = !flag4 && flag6 && flag7;
						flag3 = !flag5 && flag6 && flag7;
						if (!Singleton<NotesListManager>.Instance.GetNotesList()[musicId].IsEnable[3])
						{
							flag2 = false;
						}
						if (!Singleton<NotesListManager>.Instance.GetNotesList()[musicId].IsEnable[4] || Singleton<DataManager>.Instance.GetMusics()[musicId].subLockType != MusicLockType.Unlock)
						{
							flag3 = false;
						}
						if (flag2 || flag3)
						{
							flag = true;
						}
					}
				}
				bool flag8 = true;
				for (int j = 0; j < _monitors.Length; j++)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(j);
					if (userData.MapList.Count != 0 && userData.IsEntry && !userData.IsGuest())
					{
						flag8 = false;
						break;
					}
				}
				if (flag && !GameManager.IsEventMode)
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new UnlockProcess(container)), 50);
				}
				else if (GameManager.IsEventMode)
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (GameManager.IsFreedomMapSkip())
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (GameManager.IsCourseMode)
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (!GameManager.IsFinalTrack(GameManager.MusicTrackNumber) && GameManager.CategoryIndex != 196 && GameManager.CategoryIndex != 195)
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (flag8)
				{
					container.processManager.AddProcess(new MapResultProcess(container), 50);
					container.processManager.ReleaseProcess(this);
				}
				else
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new MapResultProcess(container)), 50);
				}
			}
			if (_battleResultProcess != null)
			{
				container.processManager.ReleaseProcess(_battleResultProcess);
			}
			for (int k = 0; k < 2; k++)
			{
				UserDetail detail = Singleton<UserDataManager>.Instance.GetUserData(k).Detail;
				UserOption option = Singleton<UserDataManager>.Instance.GetUserData(k).Option;
				MessageUserInformationData messageUserInformationData = new MessageUserInformationData(k, container.assetManager, detail, option.DispRate, true);
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20011, k, messageUserInformationData));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30013, k));
			}
			for (int l = 0; l < 2; l++)
			{
				GameManager.SelectResultScoreViewType[l] = _resultScoreViewType[l];
				if (_monitors[l].IsActive())
				{
					MechaManager.LedIf[l].ButtonLedReset();
				}
				UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(l);
				if (userData2.IsEntry)
				{
					userData2.Extend.SelectResultScoreViewType = (int)GameManager.SelectResultScoreViewType[l];
				}
			}
			if (GameManager.IsUtage)
			{
				GameManager.RecoverUserOption();
			}
			for (int m = 0; m < _monitors.Length; m++)
			{
				if (_userData[m].IsEntry)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, m, true));
				}
			}
		}

		private bool CheckGhostUpload(int playerId)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(playerId);
			GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(playerId);
			int musicId = gameScore.SessionInfo.musicId;
			int difficulty = gameScore.SessionInfo.difficulty;
			if (difficulty > 4)
			{
				return false;
			}
			if (musicId >= 100000)
			{
				return false;
			}
			if (Singleton<GamePlayManager>.Instance.GetGameScore(playerId).IsTrackSkip)
			{
				return false;
			}
			if (!Singleton<GamePlayManager>.Instance.GetGameScore(playerId).IsClear)
			{
				return false;
			}
			if (GameManager.IsEventMode)
			{
				return false;
			}
			if (userData.Detail.PlayCount == 0)
			{
				return false;
			}
			UdemaeID rateToUdemaeID = UserUdemae.GetRateToUdemaeID(userData.RatingList.Udemae.ClassValue);
			int npcParamBoss = rateToUdemaeID.GetNpcParamBoss();
			UdemaeBossData udemaeBoss = Singleton<DataManager>.Instance.GetUdemaeBoss(npcParamBoss);
			if (udemaeBoss == null)
			{
				return false;
			}
			MusicData music = Singleton<DataManager>.Instance.GetMusic(musicId);
			if (music.lockType == MusicLockType.Challenge || music.lockType == MusicLockType.Transmission || music.lockType == MusicLockType.KaleidScope || music.lockType == MusicLockType.NextGenTrans || music.lockType == MusicLockType.Hide)
			{
				return false;
			}
			Notes notes = music.notesData[difficulty];
			int num = notes.level * 10 + notes.levelDecimal;
			MusicData music2 = Singleton<DataManager>.Instance.GetMusic(udemaeBoss.music.id);
			if (music2 == null)
			{
				npcParamBoss = Mathf.Max(npcParamBoss - 1, 0);
				udemaeBoss = Singleton<DataManager>.Instance.GetUdemaeBoss(npcParamBoss);
				music2 = Singleton<DataManager>.Instance.GetMusic(udemaeBoss.music.id);
			}
			Notes notes2 = music2.notesData[udemaeBoss.difficulty.id];
			int achieve = udemaeBoss.achieve;
			int num2 = notes2.level * 10 + notes2.levelDecimal;
			int num3 = achieve - rateToUdemaeID.GetNpcFluctuateAchieveLower();
			int num4 = achieve + rateToUdemaeID.GetNpcFluctuateAchieveUpper();
			int num5 = num2 - rateToUdemaeID.GetNpcFluctuateLevelLower();
			int num6 = num2 + rateToUdemaeID.GetNpcFluctuateLevelUpper();
			int num7 = (int)(gameScore.Achivement * 10000m);
			if (num5 <= num && num <= num6 && num3 <= num7 && num7 <= num4)
			{
				return true;
			}
			return false;
		}

		private bool ChangeResultScoreViewType(int monitorIndex)
		{
			bool flag = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).IsActiveRivalData();
			if (flag)
			{
				_resultScoreViewType[monitorIndex] = ((_resultScoreViewType[monitorIndex] + 1 <= ResultScoreViewType.RivalScore) ? (++_resultScoreViewType[monitorIndex]) : ResultScoreViewType.VSResult);
				return flag;
			}
			_resultScoreViewType[monitorIndex] = ((_resultScoreViewType[monitorIndex] + 1 < ResultScoreViewType.RivalScore) ? (++_resultScoreViewType[monitorIndex]) : ResultScoreViewType.VSResult);
			return flag;
		}

		public static string GetRatePlate(uint rating)
		{
			string result = "01";
			if (rating >= RateColorID.Rainbow2.GetRate())
			{
				result = "12";
			}
			else if (rating >= RateColorID.Rainbow1.GetRate())
			{
				result = "11";
			}
			else if (rating >= RateColorID.Platinum1.GetRate())
			{
				result = "10";
			}
			else if (rating >= RateColorID.Gold1.GetRate())
			{
				result = "09";
			}
			else if (rating >= RateColorID.Silver1.GetRate())
			{
				result = "08";
			}
			else if (rating >= RateColorID.Copper1.GetRate())
			{
				result = "07";
			}
			else if (rating >= RateColorID.Purple1.GetRate())
			{
				result = "06";
			}
			else if (rating >= RateColorID.Red1.GetRate())
			{
				result = "05";
			}
			else if (rating >= RateColorID.Yellow1.GetRate())
			{
				result = "04";
			}
			else if (rating >= RateColorID.Green1.GetRate())
			{
				result = "03";
			}
			else if (rating >= RateColorID.Blue1.GetRate())
			{
				result = "02";
			}
			return result;
		}

		public RateColorID GetRateingColorID(uint rating)
		{
			RateColorID result = RateColorID.White1;
			if (rating >= RateColorID.Rainbow2.GetRate())
			{
				result = RateColorID.Rainbow2;
			}
			else if (rating >= RateColorID.Rainbow1.GetRate())
			{
				result = RateColorID.Rainbow1;
			}
			else if (rating >= RateColorID.Platinum1.GetRate())
			{
				result = RateColorID.Platinum1;
			}
			else if (rating >= RateColorID.Gold1.GetRate())
			{
				result = RateColorID.Gold1;
			}
			else if (rating >= RateColorID.Silver1.GetRate())
			{
				result = RateColorID.Silver1;
			}
			else if (rating >= RateColorID.Copper1.GetRate())
			{
				result = RateColorID.Copper1;
			}
			else if (rating >= RateColorID.Purple1.GetRate())
			{
				result = RateColorID.Purple1;
			}
			else if (rating >= RateColorID.Red1.GetRate())
			{
				result = RateColorID.Red1;
			}
			else if (rating >= RateColorID.Yellow1.GetRate())
			{
				result = RateColorID.Yellow1;
			}
			else if (rating >= RateColorID.Green1.GetRate())
			{
				result = RateColorID.Green1;
			}
			else if (rating >= RateColorID.Blue1.GetRate())
			{
				result = RateColorID.Blue1;
			}
			return result;
		}

		public bool IsRatingStarUp(int prevRate, int currentRate)
		{
			int num = -1;
			for (int i = 0; i < ratingBorderTable.Count && prevRate >= ratingBorderTable[i]; i++)
			{
				num = i;
			}
			int num2 = -1;
			for (int j = 0; j < ratingBorderTable.Count && currentRate >= ratingBorderTable[j]; j++)
			{
				num2 = j;
			}
			return num2 > num;
		}

		private bool IsViewFavoriteButton(int monitorIndex)
		{
			bool flag = Singleton<NotesListManager>.Instance.IsUnlock(monitorIndex, _musicID);
			if (!GameManager.IsEventMode && !GameManager.IsUtage && flag && _userData[monitorIndex].IsAimeUser())
			{
				if (_userData[monitorIndex].IsMaxFavoriteMusic())
				{
					if (_userData[monitorIndex].IsMaxFavoriteMusic())
					{
						return _userData[monitorIndex].IsFavoriteItemMusic(_musicID);
					}
					return false;
				}
				return true;
			}
			return false;
		}

		private void SetPlayResultParam(int playerIndex)
		{
			GameManager.PlayResultParams[playerIndex].SetPlayComboflagID(_userScores[playerIndex].combo);
			GameManager.PlayResultParams[playerIndex].SetSyncflagID(_userScores[playerIndex].sync);
			int num = ((playerIndex == 0) ? 1 : 0);
			if (num >= 0 && Singleton<UserDataManager>.Instance.GetUserData(num).IsTrial() && _userScores[playerIndex].scoreRank >= MusicClearrankID.Rank_A && _userScores[num].scoreRank >= MusicClearrankID.Rank_A)
			{
				GameManager.PlayResultParams[playerIndex].SetIsTrialPlayBonus(true);
			}
			if (Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay() > 1)
			{
				GameManager.PlayResultParams[playerIndex].SetIsMultiPlayBonus(true);
			}
		}
	}
}
