using IO;
using MAI2.Util;
using MAI2System;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Mai2.Voice_Partner_000001;
using Manager;
using Manager.MaiStudio;
using Monitor;
using UnityEngine;

namespace Process.SubSequence
{
	public class MusicSelectSequence : SequenceBase
	{
		private bool _moveAfter;

		private const int CATEGORY_IN_TIME = 750;

		private const int DIFFICULTY_IN_TIME = 1200;

		public override void Initialize()
		{
		}

		public MusicSelectSequence(int index, bool isValidity, IMusicSelectProcessProcessing processing)
			: base(index, isValidity, processing)
		{
		}

		public override void OnStartSequence()
		{
			if (!base.IsValidity)
			{
				return;
			}
			MechaManager.LedIf[PlayerIndex].SetColor(2, Color.white);
			MechaManager.LedIf[PlayerIndex].SetColor(5, Color.white);
			CheckButton();
			CheckLongMusicCaution();
			SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000184, PlayerIndex);
			MusicSelectMonitor[] monitorArray = ProcessProcessing.MonitorArray;
			MusicSelectMonitor[] array = monitorArray;
			foreach (MusicSelectMonitor musicSelectMonitor in array)
			{
				musicSelectMonitor.ActiveGhostData(true);
				musicSelectMonitor.ExtraInfoReset();
				musicSelectMonitor.CheckGhostJump();
				if (ProcessProcessing.IsChallengeFolder())
				{
					musicSelectMonitor.SetChallengeMusicData();
				}
				musicSelectMonitor.UpdateRivalScore();
				musicSelectMonitor.UpdateNationalDataObject();
				musicSelectMonitor.SetActiveMissionWindowOpenButton(false);
				if (musicSelectMonitor.IsOpenMissionWindow())
				{
					musicSelectMonitor.SetMissionWindowAnim("Out");
				}
			}
			_moveAfter = false;
			array = monitorArray;
			foreach (MusicSelectMonitor obj in array)
			{
				obj.SetUtageBG();
				obj.SetUtageSelecterBGIn();
				obj.SetUtageTab();
			}
		}

		public override bool Update()
		{
			if (!base.IsValidity)
			{
				return false;
			}
			MusicSelectMonitor[] monitorArray = ProcessProcessing.MonitorArray;
			if (!IsStart)
			{
				ProcessProcessing.ChangeBGM();
				ProcessProcessing.ChangeTargetRate();
				MusicSelectMonitor[] array = monitorArray;
				foreach (MusicSelectMonitor obj in array)
				{
					obj.UpdateRivalScore();
					obj.UpdateNationalDataObject();
				}
				IsStart = true;
			}
			if (GameManager.IsFreedomMode && GameManager.GetFreedomModeMSec() < 120000 && !ProcessProcessing.BackToMusicSelectOnceTime)
			{
				ProcessProcessing.BackToMusicSelectOnceTime = true;
				CheckButton();
				CheckLongMusicCaution();
				for (int j = 0; j < monitorArray.Length; j++)
				{
					if (base.IsValidity)
					{
						monitorArray[j].SetDeployList(false);
					}
				}
			}
			bool result = false;
			if (ProcessProcessing.SharedIsInputLock)
			{
				MusicSelectMonitor[] array2 = monitorArray;
				for (int k = 0; k < array2.Length; k++)
				{
					array2[k].AnimationUpdate(Timer / 100f);
				}
				Timer += GameManager.GetGameMSecAdd();
				if (Timer > 100f - ProcessProcessing.SharedSlideScrollTime)
				{
					Timer = 0f;
					if (0 < ProcessProcessing.SharedSlideScrollCount)
					{
						ProcessProcessing.SharedSlideScrollCount--;
						ScrollUpdate(monitorArray, ProcessProcessing.SharedSlideScrollCount == 0);
					}
					else
					{
						ProcessProcessing.SharedSlideScrollTime = 0f;
						ProcessProcessing.SharedIsInputLock = false;
						IsChange = true;
					}
					monitorArray[0].AnimationUpdate(1f);
					monitorArray[1].AnimationUpdate(1f);
				}
				result = true;
			}
			else
			{
				if (ProcessProcessing.IsInputLocking(PlayerIndex))
				{
					return false;
				}
				if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Button04))
				{
					if (IsNextEnable())
					{
						ProcessProcessing.SetRandomIndex();
						if (IsChange)
						{
							ProcessProcessing.ChangeBGM();
							IsChange = false;
						}
						for (int l = 0; l < monitorArray.Length; l++)
						{
							if (base.IsValidity)
							{
								monitorArray[l].ChangeButtonImage(InputManager.ButtonSetting.Button04, 14);
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, l);
								monitorArray[l].SetScrollMusicCard(false);
								monitorArray[l].OutGenreTab();
								ProcessProcessing.SetInputLockInfo(l, 1200f);
								if (ProcessProcessing.IsExtraFolder(0))
								{
									ProcessProcessing.CurrentDifficulty[l] = (MusicDifficultyID)ProcessProcessing.GetMusic(0).Difficulty;
								}
							}
						}
						if (ProcessProcessing.IsConnectionFolder())
						{
							ProcessProcessing.JoinActive = true;
						}
						if (ProcessProcessing.IsUtageMusicFolder())
						{
							SyncNext(MusicSelectProcess.SubSequence.UtageDifficulty);
						}
						else
						{
							SyncNext(MusicSelectProcess.SubSequence.Difficulty);
						}
						result = true;
					}
				}
				else if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Button05))
				{
					if (IsBackEnable())
					{
						if (IsChange)
						{
							ProcessProcessing.ChangeBGM();
							IsChange = false;
						}
						for (int m = 0; m < monitorArray.Length; m++)
						{
							if (base.IsValidity)
							{
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CANCEL, m);
								monitorArray[m].SetScrollMusicCard(false);
								ProcessProcessing.SetInputLockInfo(m, 750f);
							}
						}
						MusicSelectMonitor[] array3 = monitorArray;
						for (int n = 0; n < array3.Length; n++)
						{
							array3[n].ExtraInfoReset();
						}
						ProcessProcessing.SetTargetRateActive(false);
						SyncNext(MusicSelectProcess.SubSequence.Genre);
						HideLongMusicCaution();
						result = true;
						IsStart = false;
					}
				}
				else if (InputManager.GetInputDown(PlayerIndex, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(PlayerIndex, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
				{
					if (ProcessProcessing.CurrentMusicSelect + 1 >= ProcessProcessing.CombineMusicDataList[ProcessProcessing.CurrentCategorySelect].Count)
					{
						ProcessProcessing.CurrentCategorySelect = ((ProcessProcessing.CurrentCategorySelect + 1 < ProcessProcessing.CategoryNameList.Count) ? (ProcessProcessing.CurrentCategorySelect + 1) : 0);
						ProcessProcessing.CurrentMusicSelect = 0;
					}
					else
					{
						ProcessProcessing.CurrentMusicSelect++;
					}
					for (int num = 0; num < monitorArray.Length; num++)
					{
						if (base.IsValidity)
						{
							monitorArray[num].ScrollMusicLeft();
							monitorArray[num].SetScrollMusicCard(InputManager.GetInputLongPush(PlayerIndex, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 1000L));
							SoundManager.PreviewEnd();
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, num);
							monitorArray[num].UpdateRivalScore();
							monitorArray[num].UpdateNationalDataObject();
						}
					}
					CheckButton();
					CheckLongMusicCaution();
					ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
					ProcessProcessing.SharedIsInputLock = true;
					result = true;
					_moveAfter = true;
				}
				else if (InputManager.GetInputDown(PlayerIndex, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(PlayerIndex, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
				{
					if (ProcessProcessing.CurrentMusicSelect - 1 < 0)
					{
						ProcessProcessing.CurrentCategorySelect = ((ProcessProcessing.CurrentCategorySelect - 1 >= 0) ? (ProcessProcessing.CurrentCategorySelect - 1) : (ProcessProcessing.CategoryNameList.Count - 1));
						ProcessProcessing.CurrentMusicSelect = ProcessProcessing.CombineMusicDataList[ProcessProcessing.CurrentCategorySelect].Count - 1;
					}
					else
					{
						ProcessProcessing.CurrentMusicSelect--;
					}
					for (int num2 = 0; num2 < monitorArray.Length; num2++)
					{
						if (base.IsValidity)
						{
							monitorArray[num2].ScrollMusicRight();
							monitorArray[num2].SetScrollMusicCard(InputManager.GetInputLongPush(PlayerIndex, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 1000L));
							SoundManager.PreviewEnd();
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, num2);
							monitorArray[num2].UpdateRivalScore();
							monitorArray[num2].UpdateNationalDataObject();
						}
					}
					CheckButton();
					CheckLongMusicCaution();
					ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
					ProcessProcessing.SharedIsInputLock = true;
					result = true;
					_moveAfter = true;
				}
				else if (InputManager.GetInputDown(PlayerIndex, InputManager.ButtonSetting.Button01, InputManager.TouchPanelArea.A1))
				{
					if (!ProcessProcessing.IsExtraFolder(0) && !ProcessProcessing.IsRandomIndex())
					{
						AddDifficulty(monitorArray);
						CheckButton();
					}
				}
				else if (InputManager.GetInputDown(PlayerIndex, InputManager.ButtonSetting.Button08, InputManager.TouchPanelArea.A8))
				{
					if (!ProcessProcessing.IsExtraFolder(0) && !ProcessProcessing.IsRandomIndex())
					{
						SubDifficulty(monitorArray);
						CheckButton();
					}
				}
				else if (EachPushDecision(PlayerIndex, 50L))
				{
					if (ProcessProcessing.CombineMusicDataList[ProcessProcessing.CurrentCategorySelect][ProcessProcessing.CurrentMusicSelect].isChangeScoreKind())
					{
						if (!ProcessProcessing.IsExtraFolder(0))
						{
							ScoreKindChange(monitorArray);
							CheckButton();
						}
					}
					else if (ProcessProcessing.ScoreKindMove())
					{
						ScoreKindMove(monitorArray);
						CheckButton();
					}
				}
				else if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.E2))
				{
					result = true;
					CategoryScrollRight(monitorArray);
					ProcessProcessing.ChangeBGM();
					ProcessProcessing.ChangeTargetRate();
				}
				else if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.E8))
				{
					result = true;
					CategoryScrollLeft(monitorArray);
					ProcessProcessing.ChangeBGM();
					ProcessProcessing.ChangeTargetRate();
				}
				else if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.E6))
				{
					monitorArray[PlayerIndex].ChangeRivalScoreType();
				}
				else if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.E4))
				{
					monitorArray[PlayerIndex].ChangeNationalDataDisplayType();
				}
				else if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Select))
				{
					if (!_moveAfter)
					{
						for (int num3 = 0; num3 < monitorArray.Length; num3++)
						{
							if (base.IsValidity)
							{
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, num3);
							}
						}
						ProcessProcessing.SetTargetRateActive(false);
						SyncNext(MusicSelectProcess.SubSequence.SortSetting);
						result = true;
					}
					MusicSelectMonitor[] array4 = monitorArray;
					for (int num4 = 0; num4 < array4.Length; num4++)
					{
						array4[num4].ExtraInfoReset();
						HideLongMusicCaution();
					}
				}
				else if (InputManager.SlideAreaLr(PlayerIndex))
				{
					ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
					ProcessProcessing.SharedIsInputLock = true;
					ProcessProcessing.SharedSlideScrollToRight = true;
					result = true;
					ProcessProcessing.SharedSlideScrollTime = 50f;
					int num5 = -1;
					int overCount;
					while (num5 >= -10 && !ProcessProcessing.IsMusicBoundary(num5, out overCount))
					{
						ProcessProcessing.SharedSlideScrollCount++;
						num5--;
					}
					ProcessProcessing.SharedSlideScrollCount--;
					ScrollUpdate(monitorArray, ProcessProcessing.SharedSlideScrollCount == 0);
					SoundManager.PreviewEnd();
				}
				else if (InputManager.SlideAreaRl(PlayerIndex))
				{
					ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
					ProcessProcessing.SharedIsInputLock = true;
					ProcessProcessing.SharedSlideScrollToRight = false;
					result = true;
					int overCount2;
					for (int num6 = 1; num6 <= 10 && !ProcessProcessing.IsMusicBoundary(num6, out overCount2); num6++)
					{
						ProcessProcessing.SharedSlideScrollCount++;
					}
					ProcessProcessing.SharedSlideScrollTime = 50f;
					ProcessProcessing.SharedSlideScrollCount--;
					ScrollUpdate(monitorArray, ProcessProcessing.SharedSlideScrollCount == 0);
					SoundManager.PreviewEnd();
				}
				else if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.B8) || InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.B1))
				{
					if (ProcessProcessing.CombineMusicDataList[ProcessProcessing.CurrentCategorySelect][ProcessProcessing.CurrentMusicSelect].IsJumpGhostBattle(diff: ProcessProcessing.GetDifficulty(PlayerIndex), scoreType: ProcessProcessing.ScoreType))
					{
						ProcessProcessing.SetGhostJumpIndex();
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_TAB, PlayerIndex);
						for (int num7 = 0; num7 < monitorArray.Length; num7++)
						{
							monitorArray[num7].SetCompIconSprite();
							monitorArray[num7].SetPlayStatusData();
							monitorArray[num7].UpdateRivalScore();
							monitorArray[num7].UpdateNationalDataObject();
						}
					}
				}
				else
				{
					if (IsChange)
					{
						ProcessProcessing.ChangeBGM();
						for (int num8 = 0; num8 < monitorArray.Length; num8++)
						{
							monitorArray[num8].SetScrollMusicCard(false);
						}
						IsChange = false;
					}
					_moveAfter = false;
				}
				if (_moveAfter)
				{
					ProcessProcessing.ChangeTargetRate();
				}
			}
			return result;
		}

		private bool EachPushDecision(int playerIndex, long msec = 50L)
		{
			bool result = false;
			if (InputManager.GetButtonDown(playerIndex, InputManager.ButtonSetting.Button02) && InputManager.GetButtonDown(playerIndex, InputManager.ButtonSetting.Button07))
			{
				result = true;
			}
			else if (InputManager.GetButtonDown(playerIndex, InputManager.ButtonSetting.Button02))
			{
				long buttonPushTime = InputManager.GetButtonPushTime(playerIndex, InputManager.ButtonSetting.Button07);
				if (buttonPushTime > 0 && buttonPushTime <= msec)
				{
					result = true;
				}
			}
			else if (InputManager.GetButtonDown(playerIndex, InputManager.ButtonSetting.Button07))
			{
				long buttonPushTime2 = InputManager.GetButtonPushTime(playerIndex, InputManager.ButtonSetting.Button02);
				if (buttonPushTime2 > 0 && buttonPushTime2 <= msec)
				{
					result = true;
				}
			}
			return result;
		}

		private void ScrollUpdate(MusicSelectMonitor[] monitorArray, bool ScrollEnd)
		{
			if (ProcessProcessing.SharedSlideScrollToRight)
			{
				if (ProcessProcessing.CurrentMusicSelect - 1 < 0)
				{
					ProcessProcessing.CurrentCategorySelect = ((ProcessProcessing.CurrentCategorySelect - 1 >= 0) ? (ProcessProcessing.CurrentCategorySelect - 1) : (ProcessProcessing.CategoryNameList.Count - 1));
					ProcessProcessing.CurrentMusicSelect = ProcessProcessing.CombineMusicDataList[ProcessProcessing.CurrentCategorySelect].Count - 1;
				}
				else
				{
					ProcessProcessing.CurrentMusicSelect--;
				}
			}
			else if (ProcessProcessing.CurrentMusicSelect + 1 >= ProcessProcessing.CombineMusicDataList[ProcessProcessing.CurrentCategorySelect].Count)
			{
				ProcessProcessing.CurrentCategorySelect = ((ProcessProcessing.CurrentCategorySelect + 1 < ProcessProcessing.CategoryNameList.Count) ? (ProcessProcessing.CurrentCategorySelect + 1) : 0);
				ProcessProcessing.CurrentMusicSelect = 0;
			}
			else
			{
				ProcessProcessing.CurrentMusicSelect++;
			}
			for (int i = 0; i < monitorArray.Length; i++)
			{
				if (ProcessProcessing.SharedSlideScrollToRight)
				{
					monitorArray[i].ScrollMusicRight(ScrollEnd);
				}
				else
				{
					monitorArray[i].ScrollMusicLeft(ScrollEnd);
				}
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, i);
			}
			ProcessProcessing.ChangeTargetRate();
			CheckButton();
			CheckLongMusicCaution();
		}

		private void AddDifficulty(MusicSelectMonitor[] monitorArray)
		{
			if (ProcessProcessing.IsLevelTab())
			{
				MusicSelectProcess.MusicSelectData musicSelectData = ProcessProcessing.CombineMusicDataList[ProcessProcessing.CurrentCategorySelect][ProcessProcessing.CurrentMusicSelect].musicSelectData[(int)ProcessProcessing.ScoreType];
				if (musicSelectData.Difficulty + 1 <= 4 && (ProcessProcessing.IsRemasterEnable() || musicSelectData.Difficulty + 1 < 4))
				{
					MusicSelectProcess.LevelCategoryData levelToListPositoin = ProcessProcessing.GetLevelToListPositoin(musicSelectData.MusicData.name.id, musicSelectData.Difficulty + 1);
					ProcessProcessing.CurrentCategorySelect = levelToListPositoin.Category;
					ProcessProcessing.CurrentMusicSelect = levelToListPositoin.Index;
					for (int i = 0; i < monitorArray.Length; i++)
					{
						monitorArray[i].AddDifficulty((MusicDifficultyID)(musicSelectData.Difficulty + 1), InputManager.ButtonSetting.Button01);
						SoundManager.PlaySE(MusicSelectProcess.DifficultySe[musicSelectData.Difficulty + 1], i);
					}
				}
			}
			else if (ProcessProcessing.CurrentDifficulty[PlayerIndex] + 1 <= MusicDifficultyID.ReMaster && (ProcessProcessing.IsRemasterEnable() || ProcessProcessing.CurrentDifficulty[PlayerIndex] + 1 < MusicDifficultyID.ReMaster))
			{
				ProcessProcessing.CurrentDifficulty[PlayerIndex]++;
				ProcessProcessing.ReCalcLevelSortData();
				monitorArray[PlayerIndex].setForceDiffControlParam(ProcessProcessing.CurrentDifficulty[PlayerIndex] - 1);
				monitorArray[PlayerIndex].AddDifficulty(ProcessProcessing.CurrentDifficulty[PlayerIndex], InputManager.ButtonSetting.Button01);
				SoundManager.PlaySE(MusicSelectProcess.DifficultySe[(int)ProcessProcessing.CurrentDifficulty[PlayerIndex]], PlayerIndex);
				if (ProcessProcessing.SortDecidePlayer == PlayerIndex && ProcessProcessing.IsClearRankSetting())
				{
					for (int j = 0; j < monitorArray.Length; j++)
					{
						monitorArray[j].OnStartMusicSelect();
					}
				}
			}
			ProcessProcessing.SetInputLockInfo(PlayerIndex, 50f);
			monitorArray[PlayerIndex].UpdateRivalScore();
			monitorArray[PlayerIndex].UpdateNationalDataObject();
		}

		private void SubDifficulty(MusicSelectMonitor[] monitorArray)
		{
			if (ProcessProcessing.IsLevelTab())
			{
				MusicSelectProcess.MusicSelectData musicSelectData = ProcessProcessing.CombineMusicDataList[ProcessProcessing.CurrentCategorySelect][ProcessProcessing.CurrentMusicSelect].musicSelectData[(int)ProcessProcessing.ScoreType];
				if (musicSelectData.Difficulty - 1 >= 0)
				{
					MusicSelectProcess.LevelCategoryData levelToListPositoin = ProcessProcessing.GetLevelToListPositoin(musicSelectData.MusicData.name.id, musicSelectData.Difficulty - 1);
					ProcessProcessing.CurrentCategorySelect = levelToListPositoin.Category;
					ProcessProcessing.CurrentMusicSelect = levelToListPositoin.Index;
					for (int i = 0; i < monitorArray.Length; i++)
					{
						monitorArray[i].SubDifficulty((MusicDifficultyID)(musicSelectData.Difficulty - 1), InputManager.ButtonSetting.Button08);
						SoundManager.PlaySE(MusicSelectProcess.DifficultySe[musicSelectData.Difficulty - 1], i);
					}
				}
			}
			else if (ProcessProcessing.CurrentDifficulty[PlayerIndex] - 1 >= MusicDifficultyID.Basic)
			{
				ProcessProcessing.CurrentDifficulty[PlayerIndex]--;
				ProcessProcessing.ReCalcLevelSortData();
				monitorArray[PlayerIndex].setForceDiffControlParam(ProcessProcessing.CurrentDifficulty[PlayerIndex] + 1);
				monitorArray[PlayerIndex].SubDifficulty(ProcessProcessing.CurrentDifficulty[PlayerIndex], InputManager.ButtonSetting.Button08);
				SoundManager.PlaySE(MusicSelectProcess.DifficultySe[(int)ProcessProcessing.CurrentDifficulty[PlayerIndex]], PlayerIndex);
				if (ProcessProcessing.SortDecidePlayer == PlayerIndex && ProcessProcessing.IsClearRankSetting())
				{
					for (int j = 0; j < monitorArray.Length; j++)
					{
						monitorArray[j].OnStartMusicSelect();
					}
				}
			}
			ProcessProcessing.SetInputLockInfo(PlayerIndex, 50f);
			monitorArray[PlayerIndex].UpdateRivalScore();
			monitorArray[PlayerIndex].UpdateNationalDataObject();
		}

		private void ScoreKindChange(MusicSelectMonitor[] monitorArray)
		{
			if (ProcessProcessing.ScoreType == ConstParameter.ScoreKind.Deluxe)
			{
				ProcessProcessing.ScoreType = ConstParameter.ScoreKind.Standard;
				SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000187, PlayerIndex);
			}
			else if (ProcessProcessing.ScoreType == ConstParameter.ScoreKind.Standard)
			{
				ProcessProcessing.ScoreType = ConstParameter.ScoreKind.Deluxe;
				SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000188, PlayerIndex);
			}
			SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_TAB, PlayerIndex);
			ProcessProcessing.ReCalcLevelSortData();
			for (int i = 0; i < monitorArray.Length; i++)
			{
				MusicDifficultyID difficulty = ProcessProcessing.CurrentDifficulty[i];
				if (ProcessProcessing.IsLevelTab())
				{
					difficulty = (MusicDifficultyID)ProcessProcessing.CombineMusicDataList[ProcessProcessing.CurrentCategorySelect][ProcessProcessing.CurrentMusicSelect].musicSelectData[(int)ProcessProcessing.ScoreType].Difficulty;
				}
				ProcessProcessing.MonitorArray[i].ChangeScoreKind(difficulty);
			}
			monitorArray[PlayerIndex].UpdateRivalScore();
			monitorArray[PlayerIndex].UpdateNationalDataObject();
			ProcessProcessing.SetInputLockInfo(PlayerIndex, 200f);
		}

		private void ScoreKindMove(MusicSelectMonitor[] monitorArray)
		{
			ProcessProcessing.GetCombineMusic(0).GetID(ProcessProcessing.ScoreType);
			SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_TAB, PlayerIndex);
			ProcessProcessing.CalcMonitorDifficulty();
			for (int i = 0; i < monitorArray.Length; i++)
			{
				MusicDifficultyID difficulty = ProcessProcessing.CurrentDifficulty[i];
				if (ProcessProcessing.IsLevelTab())
				{
					difficulty = (MusicDifficultyID)ProcessProcessing.CombineMusicDataList[ProcessProcessing.CurrentCategorySelect][ProcessProcessing.CurrentMusicSelect].musicSelectData[(int)ProcessProcessing.ScoreType].Difficulty;
				}
				ProcessProcessing.MonitorArray[i].ChangeScoreKind(difficulty);
				monitorArray[i].UpdateRivalScore();
				monitorArray[i].UpdateNationalDataObject();
				ProcessProcessing.SetInputLockInfo(PlayerIndex, 200f);
			}
		}

		private void CategoryScrollLeft(MusicSelectMonitor[] monitorArray)
		{
			if (ProcessProcessing.CurrentCategorySelect - 1 < 0)
			{
				ProcessProcessing.CurrentCategorySelect = ProcessProcessing.CategoryNameList.Count - 1;
			}
			else
			{
				ProcessProcessing.CurrentCategorySelect--;
			}
			ProcessProcessing.CurrentMusicSelect = ProcessProcessing.CombineMusicDataList[ProcessProcessing.CurrentCategorySelect].Count - 1;
			for (int i = 0; i < monitorArray.Length; i++)
			{
				monitorArray[i].ScrollCategoryRight(InputManager.ButtonSetting.Button08);
				monitorArray[i].UpdateRivalScore();
				monitorArray[i].UpdateNationalDataObject();
			}
			ProcessProcessing.SharedIsInputLock = true;
			CheckButton();
			CheckLongMusicCaution();
			ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
		}

		private void CategoryScrollRight(MusicSelectMonitor[] monitorArray)
		{
			if (ProcessProcessing.CurrentCategorySelect + 1 < ProcessProcessing.CategoryNameList.Count)
			{
				ProcessProcessing.CurrentCategorySelect++;
			}
			else
			{
				ProcessProcessing.CurrentCategorySelect = 0;
			}
			ProcessProcessing.CurrentMusicSelect = 0;
			for (int i = 0; i < monitorArray.Length; i++)
			{
				monitorArray[i].ScrollCategoryLeft(InputManager.ButtonSetting.Button01);
				monitorArray[i].UpdateRivalScore();
				monitorArray[i].UpdateNationalDataObject();
			}
			ProcessProcessing.SharedIsInputLock = true;
			CheckButton();
			CheckLongMusicCaution();
			ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
		}

		private bool IsBackEnable()
		{
			return !ProcessProcessing.IsConnectionFolder();
		}

		private bool IsNextEnable()
		{
			if (!IsUtage())
			{
				if (!ProcessProcessing.IsConnectionFolder() || ProcessProcessing.RecruitData != null)
				{
					return ProcessProcessing.CanPlayMusic();
				}
				return false;
			}
			MusicSelectProcess.MusicSelectData music = ProcessProcessing.GetMusic(0);
			if (Singleton<UserDataManager>.Instance.IsSingleUser())
			{
				return (music.MusicData.utagePlayStyle == UtagePlayStyle.SinglePlayerScore) & ProcessProcessing.CanPlayMusic();
			}
			if (Singleton<UserDataManager>.Instance.IsDoubleUser())
			{
				return ProcessProcessing.CanPlayMusic();
			}
			return false;
		}

		private bool IsUtage()
		{
			return ProcessProcessing.IsUtageMusicFolder();
		}

		private void CheckButton()
		{
			MusicSelectMonitor[] monitorArray = ProcessProcessing.MonitorArray;
			for (int i = 0; i < monitorArray.Length; i++)
			{
				monitorArray[i].SetVisibleButton(IsNextEnable(), InputManager.ButtonSetting.Button04);
				monitorArray[i].SetVisibleButton(IsBackEnable(), InputManager.ButtonSetting.Button05);
			}
		}

		private void CheckLongMusicCaution()
		{
			MusicSelectMonitor[] monitorArray = ProcessProcessing.MonitorArray;
			for (int i = 0; i < monitorArray.Length; i++)
			{
				if (!monitorArray[i].IsActive())
				{
					continue;
				}
				LongMusicCautionController longMusicCautionController = monitorArray[i].GetLongMusicCautionController();
				if (GameManager.IsFreedomMode)
				{
					longMusicCautionController.SetVisable(false);
					break;
				}
				if (ProcessProcessing.CanPlayMusic())
				{
					MusicSelectProcess.MusicSelectData music = ProcessProcessing.GetMusic(0);
					if (Singleton<DataManager>.Instance.IsLong(music.MusicData.longMusic))
					{
						if (!longMusicCautionController.Visable())
						{
							longMusicCautionController.SetVisable(true);
							longMusicCautionController.PlayAnimation(LongMusicCautionController.AnimState.In);
						}
					}
					else
					{
						longMusicCautionController.SetVisable(false);
					}
				}
				else
				{
					longMusicCautionController.SetVisable(false);
				}
			}
		}

		private void HideLongMusicCaution()
		{
			MusicSelectMonitor[] monitorArray = ProcessProcessing.MonitorArray;
			for (int i = 0; i < monitorArray.Length; i++)
			{
				if (monitorArray[i].IsActive())
				{
					monitorArray[i].GetLongMusicCautionController().SetVisable(false);
				}
			}
		}
	}
}
