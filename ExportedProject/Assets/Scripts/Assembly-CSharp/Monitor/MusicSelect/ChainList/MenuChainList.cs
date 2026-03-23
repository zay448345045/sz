using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.Party.Party;
using Manager.UserDatas;
using Net.VO.Mai2;
using Process;
using UI.DaisyChainList;
using UnityEngine;
using Util;

namespace Monitor.MusicSelect.ChainList
{
	public class MenuChainList : MusicSelectDaisyChainList
	{
		[SerializeField]
		private MusicSelectChainList _musicSelectChainList;

		public void ChangeDifficulty(MusicDifficultyID difficulty)
		{
			MusicSelectProcess.MusicSelectData music = SelectProcess.GetMusic(0);
			if (music != null)
			{
				MusicSelectProcess.CombineMusicSelectData combineMusic = SelectProcess.GetCombineMusic(0);
				MenuCardObject menuCardObject = (MenuCardObject)SpotArray[5];
				UserScore userScore = SelectProcess.GetUserScore(MonitorIndex, (int)difficulty, music.MusicData.name.id);
				int num = -1;
				uint dxScore = 0u;
				uint dxScoreMax = 0u;
				MusicClearrankID musicClearrankID = MusicClearrankID.Invalid;
				PlayComboflagID scoreAchivment = PlayComboflagID.None;
				PlaySyncflagID sync = PlaySyncflagID.None;
				if (userScore != null)
				{
					num = (int)userScore.achivement;
					musicClearrankID = GameManager.GetClearRank(num, music.MusicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore);
					scoreAchivment = userScore.combo;
					sync = userScore.sync;
					dxScore = userScore.deluxscore;
					dxScoreMax = (uint)(music.ScoreData[(int)difficulty].maxNotes * 3);
				}
				string thumbnailName = music.MusicData.thumbnailName;
				menuCardObject.MusicCardObject.SetMusicData(music.MusicData.name.str, music.MusicData.artistName.str, music.ScoreData[(int)difficulty].notesDesigner.str, music.MusicData.bpm, AssetManager.GetJacketThumbTexture2D(thumbnailName), (int)difficulty);
				menuCardObject.MusicCardObject.SetScoreAchivement(musicClearrankID, num, dxScore, dxScoreMax, scoreAchivment, sync);
				int level = music.ScoreData[(int)difficulty].level;
				menuCardObject.MusicCardObject.SetLevel(level, (MusicLevelID)music.ScoreData[(int)difficulty].musicLevelID, (int)difficulty, music.MusicData.GetID() >= 100000);
				bool flag = music.MusicData.GetID() >= 100000;
				bool utage2PScore = music.MusicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
				menuCardObject.MusicCardObject.SetDifficulty(_musicSelectChainList.GetDifficultyBackSprite((int)difficulty, flag), _musicSelectChainList.GetDifficultyTagDeluxeSprite((int)difficulty, flag), _musicSelectChainList.GetDifficultyTagStandardSprite((int)difficulty), _musicSelectChainList.GetDifficultyMiniBackSprite((int)difficulty, flag));
				menuCardObject.MusicCardObject.SetTagAddRank(_musicSelectChainList.GetRankTagAddDeluxeSprite((int)musicClearrankID), _musicSelectChainList.GetRankTagAddStandardSprite((int)musicClearrankID), flag);
				int id = music.MusicData.name.id;
				bool flag2 = id >= 10000 && id < 20000;
				bool deluxeExist = combineMusic.existDeluxeScore;
				bool standardExist = combineMusic.existStandardScore;
				if (flag2)
				{
					standardExist = false;
				}
				else
				{
					deluxeExist = false;
				}
				if (flag)
				{
					flag2 = true;
					standardExist = false;
					deluxeExist = true;
				}
				menuCardObject.MusicCardObject.SetScoreKind(flag2, deluxeExist, standardExist, false);
				menuCardObject.MusicCardObject.SetScoreKindUtage(flag, utage2PScore, music.MusicData.utageKanjiName);
				NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[music.MusicData.GetID()];
				bool isExist = notesWrapper.IsEnable[4];
				bool isUnlock = notesWrapper.IsUnlock[4];
				int ranking = notesWrapper.Ranking;
				int id2 = music.MusicData.genreName.id;
				Color bgColor = Utility.ConvertColor(Singleton<DataManager>.Instance.GetMusicGenre(id2).Color);
				if (difficulty == MusicDifficultyID.Master)
				{
					menuCardObject.MusicCardObject.SetRemasterExistIcon(isExist, isUnlock);
				}
				else
				{
					menuCardObject.MusicCardObject.SetRemasterExistIcon(false, false);
				}
				if (SelectProcess.GetMusicCategoryNameFromMusicIndex(0).Contains(Singleton<DataManager>.Instance.GetMusicGenre(2).genreName))
				{
					menuCardObject.MusicCardObject.SetRanking(_musicSelectChainList.GetRankingGenreSprite(id2), bgColor);
				}
				else
				{
					menuCardObject.MusicCardObject.SetRanking(null, bgColor);
				}
			}
		}

		public void SetVolume(OptionHeadphonevolumeID volume, float amount)
		{
			((MenuCardObject)SpotArray[5]).SetVolume(volume, amount);
		}

		public void SetTrialData(int index, bool isLeftButtonActive, bool isRightButtonActive)
		{
			((MenuCardObject)SpotArray[5]).SetTrialData(index, isLeftButtonActive, isRightButtonActive);
		}

		public void PressedTrialButton(Direction direction, bool toOut)
		{
			((MenuCardObject)SpotArray[5]).PressedTrialButton(direction, toOut);
		}

		public void HideUnUseCard()
		{
			for (int i = 0; i < GetCardListCount(); i++)
			{
				if (i >= 6)
				{
					MenuCardObject card = GetCard<MenuCardObject>(i);
					if (card != null)
					{
						card.gameObject.SetActive(false);
					}
				}
			}
		}

		public override void Deploy()
		{
			RemoveAll();
			int currentMenu = SelectProcess.GetCurrentMenu(MonitorIndex);
			MusicSelectProcess.MenuType menuType = MusicSelectProcess.MenuType.Matching;
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(MonitorIndex);
			for (int i = 0; i < 11; i++)
			{
				if (i < 5 - currentMenu)
				{
					continue;
				}
				MenuCardObject chain = GetChain<MenuCardObject>();
				chain.ResetChain();
				chain.Initialize(menuType, SelectProcess.TrialPlayIndex);
				chain.SetActiveSuggestOption(false);
				chain.ChangeOptionCard(userData.Option.OptionKind);
				switch (menuType)
				{
				case MusicSelectProcess.MenuType.GameStart:
				{
					chain.MusicCardObject.gameObject.SetActive(true);
					chain.MusicCardObject.ChangeSize(true);
					MusicSelectProcess.CombineMusicSelectData combineMusic = SelectProcess.GetCombineMusic(0);
					MusicSelectProcess.MusicSelectData musicSelectData = combineMusic.musicSelectData[(int)SelectProcess.ScoreType];
					MusicSelectProcess.MusicSelectDetailData msDetailData = combineMusic.msDetailData;
					bool flag2 = SelectProcess.IsGhostFolder(0);
					bool flag3 = SelectProcess.IsRecommendRateFolder(0);
					bool flag4 = SelectProcess.IsRatingFolder(0);
					bool flag5 = SelectProcess.IsMapTaskFolder(0);
					bool flag6 = SelectProcess.IsChallengeFolder(0);
					bool flag7 = SelectProcess.IsTournamentFolder(0);
					bool flag8 = SelectProcess.IsNewMusicFolder();
					bool flag9 = false;
					int scoreAttackRankingId = SelectProcess.GetTournamentRankingID(0);
					bool isRanking = false;
					int score = 0;
					int ranking = -1;
					if (flag7)
					{
						int count = Singleton<ScoreRankingManager>.Instance.getSrDataForMS(scoreAttackRankingId).MusicInfoList.Count;
						MusicSelectProcess.GenreSelectData genreSelectDataForMusicIndex = SelectProcess.GetGenreSelectDataForMusicIndex(MonitorIndex, 0);
						if (genreSelectDataForMusicIndex != null && count == genreSelectDataForMusicIndex.totalMusicNum)
						{
							isRanking = true;
							Manager.UserDatas.UserScoreRanking userScoreRanking = userData.ScoreRankingList.Find((Manager.UserDatas.UserScoreRanking scoreData) => scoreData.tournamentId == scoreAttackRankingId);
							if (userScoreRanking != null)
							{
								score = (int)userScoreRanking.totalScore;
								ranking = userScoreRanking.ranking;
							}
						}
					}
					int num3 = SelectProcess.DifficultySelectIndex[MonitorIndex];
					if (num3 == -1)
					{
						num3 = 0;
					}
					if (Singleton<SpecialRomManager>.Instance.IsSpecialStage())
					{
						int id = musicSelectData.MusicData.name.id;
						bool isDeluxe = id >= 10000 && id < 20000;
						int level = musicSelectData.ScoreData[num3].level;
						MusicLevelID musicLevelID = (MusicLevelID)musicSelectData.ScoreData[num3].musicLevelID;
						StringID notesDesigner = musicSelectData.ScoreData[num3].notesDesigner;
						SetSpecialStageData(chain, num3, isDeluxe, level, musicLevelID, notesDesigner.str);
						chain.Initialize(menuType, SelectProcess.TrialPlayIndex);
						chain.ChangeOptionCard(userData.Option.OptionKind);
						if (i == 5)
						{
							chain.OnCenterIn();
							chain.MatchingCardObject.SetRecruitBaseSize(true);
						}
						else
						{
							chain.OnCenterOut();
							chain.MatchingCardObject.SetRecruitBaseSize(false);
						}
						SetSpot(i, chain);
						menuType++;
						continue;
					}
					UserScore userScore = SelectProcess.GetUserScore(MonitorIndex, num3, musicSelectData.MusicData.name.id);
					NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[combineMusic.GetID(SelectProcess.ScoreType)];
					int num4 = -1;
					uint dxScore = 0u;
					uint dxScoreMax = 0u;
					MusicClearrankID musicClearrankID = MusicClearrankID.Invalid;
					PlayComboflagID scoreAchivment = PlayComboflagID.None;
					PlaySyncflagID sync = PlaySyncflagID.None;
					if (userScore != null)
					{
						num4 = (int)userScore.achivement;
						musicClearrankID = GameManager.GetClearRank(num4, musicSelectData.MusicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore);
						scoreAchivment = userScore.combo;
						sync = userScore.sync;
						dxScore = userScore.deluxscore;
						dxScoreMax = (uint)(musicSelectData.ScoreData[num3].maxNotes * 3);
					}
					string thumbnailName = musicSelectData.MusicData.thumbnailName;
					chain.MusicCardObject.SetMusicData(musicSelectData.MusicData.name.str, musicSelectData.MusicData.artistName.str, musicSelectData.ScoreData[num3].notesDesigner.str, musicSelectData.MusicData.bpm, AssetManager.GetJacketThumbTexture2D(thumbnailName), num3);
					chain.MusicCardObject.SetScoreAchivement(musicClearrankID, num4, dxScore, dxScoreMax, scoreAchivment, sync);
					int level2 = musicSelectData.ScoreData[num3].level;
					chain.MusicCardObject.SetCopyright((string.Empty != musicSelectData.MusicData.rightFile) ? AssetManager.GetRightTexture2D(musicSelectData.MusicData.rightFile) : null);
					chain.MusicCardObject.SetScoreAttackRankingInfo(flag7, isRanking, score, ranking);
					chain.MusicCardObject.SetLevel(level2, (MusicLevelID)musicSelectData.ScoreData[num3].musicLevelID, num3, musicSelectData.MusicData.GetID() >= 100000);
					chain.MusicCardObject.SetLongIconVisable(Singleton<DataManager>.Instance.IsLong(musicSelectData.MusicData.longMusic));
					if (flag8)
					{
						chain.MusicCardObject.SetCircleChallenageIconVisable(combineMusic.isCircleTaskScore);
					}
					else
					{
						chain.MusicCardObject.SetCircleChallenageIconVisable(false);
					}
					bool flag10 = musicSelectData.MusicData.GetID() >= 100000;
					bool utage2PScore = musicSelectData.MusicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
					chain.MusicCardObject.SetDifficulty(_musicSelectChainList.GetDifficultyBackSprite(num3, flag10), _musicSelectChainList.GetDifficultyTagDeluxeSprite(num3, flag10), _musicSelectChainList.GetDifficultyTagStandardSprite(num3), _musicSelectChainList.GetDifficultyMiniBackSprite(num3, flag10));
					chain.MusicCardObject.SetTagAddRank(_musicSelectChainList.GetRankTagAddDeluxeSprite((int)musicClearrankID), _musicSelectChainList.GetRankTagAddStandardSprite((int)musicClearrankID), flag10);
					int id2 = musicSelectData.MusicData.name.id;
					bool flag11 = false;
					bool isUnlock = notesWrapper.IsNeedUnlock[MonitorIndex][num3];
					bool isRating = notesWrapper.IsRating[MonitorIndex][num3];
					bool flag12 = id2 >= 10000 && id2 < 20000;
					bool deluxeExist = combineMusic.existDeluxeScore;
					bool standardExist = combineMusic.existStandardScore;
					int ranking2 = notesWrapper.Ranking;
					int id3 = musicSelectData.MusicData.genreName.id;
					Color bgColor = Utility.ConvertColor(Singleton<DataManager>.Instance.GetMusicGenre(id3).Color);
					if (!GameManager.IsCourseMode && !GameManager.IsFreedomMode)
					{
						for (int num5 = 0; num5 < notesWrapper.IsMapBonus.Count; num5++)
						{
							flag11 |= notesWrapper.IsMapBonus[num5];
						}
					}
					if (flag12)
					{
						standardExist = false;
					}
					else
					{
						deluxeExist = false;
					}
					if (flag10)
					{
						flag12 = true;
						standardExist = false;
						deluxeExist = true;
					}
					chain.MusicCardObject.SetScoreKind(flag12, deluxeExist, standardExist, false);
					chain.MusicCardObject.SetScoreKindUtage(flag10, utage2PScore, musicSelectData.MusicData.utageKanjiName);
					bool isExist = notesWrapper.IsEnable[4];
					bool isUnlock2 = notesWrapper.IsUnlock[4];
					if (num3 == 3)
					{
						chain.MusicCardObject.SetRemasterExistIcon(isExist, isUnlock2);
					}
					else
					{
						chain.MusicCardObject.SetRemasterExistIcon(false, false);
					}
					if (SelectProcess.GetMusicCategoryNameFromMusicIndex(0).Contains(Singleton<DataManager>.Instance.GetMusicGenre(2).genreName))
					{
						chain.MusicCardObject.SetRanking(_musicSelectChainList.GetRankingGenreSprite(id3), bgColor);
					}
					else
					{
						chain.MusicCardObject.SetRanking(null, bgColor);
					}
					chain.MusicCardObject.SetNewLable(notesWrapper.IsNewMusic);
					chain.MusicCardObject.SetBonus(flag11);
					chain.MusicCardObject.SetLabel(isUnlock, isRating);
					if (flag6)
					{
						chain.MusicCardObject.SetChallengeView(true);
						chain.MusicCardObject.SetChallengeLife(msDetailData.startLife);
					}
					else
					{
						chain.MusicCardObject.SetChallengeView(false);
					}
					if (flag2)
					{
						int extraPlayer = SelectProcess.GetExtraPlayer(0);
						GhostManager.GhostType ghostType = SelectProcess.GetGhostType(0);
						bool flag13 = SelectProcess.GetCombineMusic(0).musicSelectData[(int)SelectProcess.ScoreType].Difficulty <= num3;
						chain.MusicCardObject.SetGhost(flag13, (int)ghostType);
						chain.MusicCardObject.SetPlayerPlate(flag13, extraPlayer);
						Manager.UserDatas.UserGhost ghostToEnum = Singleton<GhostManager>.Instance.GetGhostToEnum(musicSelectData.GhostTarget);
						if (ghostToEnum != null)
						{
							if (ghostType == GhostManager.GhostType.Map && flag13)
							{
								int iconId = ghostToEnum.IconId;
								chain.MusicCardObject.SetGhost(Resources.Load<Sprite>("Process/MusicSelect/Sprites/MusicSelect/MusicPlate/NPC/UI_MSS_GhostB_Icon_" + iconId.ToString("000000")));
							}
							if (SelectProcess.IsReliefGhost(0))
							{
								int rank = (int)(ghostToEnum.Rank - 1);
								chain.MusicCardObject.SetGhostRank(flag13, (MusicClearrankID)rank);
							}
							else
							{
								MusicClearrankID clearRank = GameManager.GetClearRank(ghostToEnum.Achievement, false);
								chain.MusicCardObject.SetGhostRank(flag13, clearRank);
							}
							chain.MusicCardObject.SetGhostClass(ghostToEnum.ClassRank);
						}
						else
						{
							chain.MusicCardObject.SetGhostRank(false, MusicClearrankID.Invalid);
						}
					}
					else if (flag3)
					{
						chain.MusicCardObject.SetGhost(false, 0);
						chain.MusicCardObject.SetGhostRank(false, MusicClearrankID.Invalid);
						bool[] array = new bool[2];
						for (int num6 = 0; num6 < 2; num6++)
						{
							Net.VO.Mai2.UserRecommendRateMusic[] userRateMusic = Singleton<NetDataManager>.Instance.GetUserRateMusic(num6);
							for (int num7 = 0; num7 < userRateMusic.Length; num7++)
							{
								if (userRateMusic[num7].musicId == musicSelectData.MusicData.GetID())
								{
									array[num6] = true;
									break;
								}
							}
						}
						int playerIndex = 0;
						int playerIndex2 = -1;
						if (array[0])
						{
							if (array[1])
							{
								playerIndex2 = 1;
							}
						}
						else
						{
							playerIndex = 1;
						}
						chain.MusicCardObject.SetPlayerPlate(true, playerIndex, playerIndex2);
					}
					else if (flag4)
					{
						chain.MusicCardObject.SetGhost(false, 0);
						chain.MusicCardObject.SetPlayerPlate(num3 == musicSelectData.Difficulty, musicSelectData.RatingPlayer);
						chain.MusicCardObject.SetGhostRank(false, MusicClearrankID.Invalid);
					}
					else if (flag5 || flag6)
					{
						chain.MusicCardObject.SetGhost(false, 0);
						chain.MusicCardObject.SetGhostRank(false, MusicClearrankID.Invalid);
						int playerIndex3 = 0;
						int playerIndex4 = -1;
						if (flag5)
						{
							if (notesWrapper.IsMapTaskMusic[0])
							{
								if (notesWrapper.IsMapTaskMusic[1])
								{
									playerIndex4 = 1;
								}
							}
							else
							{
								playerIndex3 = 1;
							}
						}
						else if (flag6)
						{
							if (notesWrapper.ChallengeDetail[0].isEnable)
							{
								if (notesWrapper.ChallengeDetail[1].isEnable)
								{
									playerIndex4 = 1;
								}
							}
							else
							{
								playerIndex3 = 1;
							}
						}
						chain.MusicCardObject.SetPlayerPlate(true, playerIndex3, playerIndex4);
						if (notesWrapper.ChallengeDetail[MonitorIndex].isEnable)
						{
							flag9 = true;
						}
					}
					else if (flag8 && (notesWrapper.IsCircleTaskMusic[0] || notesWrapper.IsCircleTaskMusic[1]))
					{
						chain.MusicCardObject.SetGhost(false, 0);
						chain.MusicCardObject.SetGhostRank(false, MusicClearrankID.Invalid);
						if (Singleton<UserDataManager>.Instance.IsSingleUser())
						{
							chain.MusicCardObject.SetPlayerPlate(false, -1);
						}
						else
						{
							int playerIndex5 = 0;
							int playerIndex6 = -1;
							if (notesWrapper.IsCircleTaskMusic[0])
							{
								if (notesWrapper.IsCircleTaskMusic[1])
								{
									playerIndex6 = 1;
								}
							}
							else
							{
								playerIndex5 = 1;
							}
							chain.MusicCardObject.SetPlayerPlate(true, playerIndex5, playerIndex6);
						}
					}
					else
					{
						chain.MusicCardObject.SetGhost(false, 0);
						chain.MusicCardObject.SetPlayerPlate(false, 0);
						chain.MusicCardObject.SetGhostRank(false, MusicClearrankID.Invalid);
					}
					if (flag6 && flag9)
					{
						chain.MusicCardObject.SetLockScore(5);
					}
					if (SelectProcess.GetCurrentMenu(MonitorIndex) != 2)
					{
						chain.MusicCardObject.ChangeSize(false);
					}
					break;
				}
				case MusicSelectProcess.MenuType.TrialPlay:
				{
					int trialPlayIndex = SelectProcess.TrialPlayIndex;
					bool isLeftButtonActive = trialPlayIndex > 0;
					bool isRightButtonActive = trialPlayIndex < 2;
					chain.SetTrialData(trialPlayIndex, isLeftButtonActive, isRightButtonActive);
					chain.SetTrialDisableReason(GetTrialNGReason());
					bool activeSize2 = SelectProcess.GetCurrentMenu(MonitorIndex) == 1;
					chain.SetActiveSize(activeSize2);
					break;
				}
				case MusicSelectProcess.MenuType.Volume:
				{
					OptionHeadphonevolumeID headPhoneVolume = userData.Option.HeadPhoneVolume;
					chain.SetVolume(headPhoneVolume, SelectProcess.GetVolumeAmount(MonitorIndex));
					break;
				}
				case MusicSelectProcess.MenuType.Matching:
				{
					chain.MatchingCardObject.gameObject.SetActive(true);
					bool flag14 = SelectProcess.IsGhostFolder(0);
					bool flag15 = SelectProcess.IsChallengeFolder(0);
					bool flag16 = SelectProcess.IsUtageMusicFolder();
					if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.MachineGroupID != MachineGroupID.OFF)
					{
						if (GameManager.IsFreedomMode)
						{
							chain.MatchingCardObject.SetMatchingInfo(MatchingChainCardObject.MatchingPattern.Disable);
							chain.MatchingCardObject.SetNgReason(CommonMessageID.MusicSelectConnectNG_Freedom.GetName());
						}
						else if (GameManager.IsCourseMode)
						{
							chain.MatchingCardObject.SetMatchingInfo(MatchingChainCardObject.MatchingPattern.Disable);
							chain.MatchingCardObject.SetNgReason(CommonMessageID.MusicSelectConnectNG_Course.GetName());
						}
						else if (flag14)
						{
							chain.MatchingCardObject.SetMatchingInfo(MatchingChainCardObject.MatchingPattern.Disable);
							chain.MatchingCardObject.SetNgReason(CommonMessageID.MusicSelectConnectNG_Ghost.GetName());
						}
						else if (flag15)
						{
							chain.MatchingCardObject.SetMatchingInfo(MatchingChainCardObject.MatchingPattern.Disable);
							chain.MatchingCardObject.SetNgReason(CommonMessageID.MusicSelectConnectNG_Challenge.GetName());
						}
						else if (flag16)
						{
							chain.MatchingCardObject.SetMatchingInfo(MatchingChainCardObject.MatchingPattern.Disable);
							chain.MatchingCardObject.SetNgReason(CommonMessageID.MusicSelectConnectNG_Utage.GetName());
						}
						else if (Party.Get().IsHost() || Party.Get().IsClient())
						{
							chain.MatchingCardObject.SetMatchingInfo(MatchingChainCardObject.MatchingPattern.Matching);
							IEnumerable<MechaInfo> joinMembers = Party.Get().GetPartyMemberInfo().GetJoinMembers();
							int num8 = 0;
							int num9 = 0;
							int num10 = 4;
							foreach (MechaInfo item in joinMembers)
							{
								MatchingPlayerObject.PlayerState playerState = MatchingPlayerObject.PlayerState.Entry;
								if (SelectProcess.IsActiveJoined() || Party.Get().IsClient())
								{
									playerState = MatchingPlayerObject.PlayerState.Setup;
								}
								if (Party.Get().IsHost() && num9 >= 1 && SelectProcess.IsClientFinishSetting())
								{
									playerState = MatchingPlayerObject.PlayerState.Ready;
								}
								for (int num11 = 0; num11 < item.Entrys.Length; num11++)
								{
									if (item.Entrys[num11])
									{
										int difficulty = item.FumenDifs[num11];
										string userName = item.UserNames[num11];
										int num12 = num11;
										if ((Party.Get().IsHost() && num9 >= 1) || (Party.Get().IsClient() && num9 < 1))
										{
											num12 += 2;
										}
										Texture2D iconTexture2D = AssetManager.GetIconTexture2D(num12, item.IconIDs[num11]);
										chain.MatchingCardObject.SetPlayerInfo(num8, difficulty, playerState, userName, iconTexture2D);
									}
									else
									{
										chain.MatchingCardObject.SetPlayerInfo(num8, 0, MatchingPlayerObject.PlayerState.None, null, null);
									}
									num8++;
								}
								num9++;
							}
							for (int num13 = num8; num13 < num10; num13++)
							{
								chain.MatchingCardObject.SetPlayerInfo(num13, 0, MatchingPlayerObject.PlayerState.None, null, null);
							}
						}
						else
						{
							chain.MatchingCardObject.SetMatchingInfo(MatchingChainCardObject.MatchingPattern.Enable);
						}
					}
					else
					{
						chain.MatchingCardObject.SetMatchingInfo(MatchingChainCardObject.MatchingPattern.Disable);
						chain.MatchingCardObject.SetNgReason(CommonMessageID.MusicSelectConnectNG_Single.GetName());
					}
					break;
				}
				case MusicSelectProcess.MenuType.Option:
				{
					int num = userData.Detail.PlayCount + 1;
					OptionKindID optionKind = userData.Option.OptionKind;
					int num2 = SelectProcess.DifficultySelectIndex[MonitorIndex];
					bool flag = !GameManager.IsCourseMode && !SelectProcess.IsGhostFolder(0) && !SelectProcess.IsChallengeFolder(0) && !SelectProcess.IsUtageMusicFolder();
					if (num <= 20 && num2 < 3 && (int)optionKind < num2 && flag)
					{
						chain.SetActiveSuggestOption(true);
					}
					break;
				}
				case MusicSelectProcess.MenuType.Favorite:
				{
					chain.FavoriteCardObject.gameObject.SetActive(true);
					chain.FavoriteCardObject.Initialize(MonitorIndex, SelectProcess.GetMusic(0).MusicData.GetID());
					bool activeSize = SelectProcess.GetCurrentMenu(MonitorIndex) == 4;
					chain.SetActiveSize(activeSize);
					break;
				}
				}
				if (i == 5)
				{
					chain.OnCenterIn();
					chain.MatchingCardObject.SetRecruitBaseSize(true);
				}
				else
				{
					chain.OnCenterOut();
					chain.MatchingCardObject.SetRecruitBaseSize(false);
				}
				SetSpot(i, chain);
				menuType++;
			}
			base.IsListEnable = true;
		}

		public void SetSpecialStageData(MenuCardObject card, int difficulty, bool isDeluxe, int level, MusicLevelID levelId, string designer)
		{
			Texture2D jacketThumbTexture2D = AssetManager.GetJacketThumbTexture2D(Singleton<SpecialRomManager>.Instance.GetJacketFileName());
			string specialTitle = Singleton<SpecialRomManager>.Instance.GetSpecialTitle();
			string specialArtist = Singleton<SpecialRomManager>.Instance.GetSpecialArtist();
			int specialBpm = Singleton<SpecialRomManager>.Instance.GetSpecialBpm();
			if (Singleton<SpecialRomManager>.Instance.UseSpecialNotesDesigner)
			{
				designer = Singleton<SpecialRomManager>.Instance.GetSpecialNotesDesigner();
				if (difficulty <= 1)
				{
					designer = "";
				}
			}
			card.MusicCardObject.SetMusicData(specialTitle, specialArtist, designer, specialBpm, jacketThumbTexture2D, difficulty);
			card.MusicCardObject.SetScoreAchivement(MusicClearrankID.Invalid, -1, 0u, 0u, PlayComboflagID.None, PlaySyncflagID.None);
			card.MusicCardObject.SetCopyright(null);
			card.MusicCardObject.SetScoreAttackRankingInfo(false);
			card.MusicCardObject.SetLevel(level, levelId, difficulty, false);
			card.MusicCardObject.SetDifficulty(_musicSelectChainList.GetDifficultyBackSprite(difficulty, false), _musicSelectChainList.GetDifficultyTagDeluxeSprite(difficulty, false), _musicSelectChainList.GetDifficultyTagStandardSprite(difficulty), _musicSelectChainList.GetDifficultyMiniBackSprite(difficulty, false));
			card.MusicCardObject.SetTagAddRank(_musicSelectChainList.GetRankTagAddDeluxeSprite(0), _musicSelectChainList.GetRankTagAddStandardSprite(0), false);
			card.MusicCardObject.SetScoreKind(isDeluxe, isDeluxe, !isDeluxe, false);
			card.MusicCardObject.SetRemasterExistIcon(false, false);
			card.MusicCardObject.SetRanking(null, Color.white);
			card.MusicCardObject.SetNewLable(false);
			card.MusicCardObject.SetBonus(false);
			card.MusicCardObject.SetChallengeView(false);
			card.MusicCardObject.SetGhost(false, 0);
			card.MusicCardObject.SetGhostRank(false, MusicClearrankID.Invalid);
			card.MusicCardObject.SetPlayerPlate(false, 0);
		}

		protected override void Next(int targetIndex, Direction direction)
		{
		}

		public void SetConnectMember()
		{
			MenuCardObject menuCardObject = (MenuCardObject)SpotArray[5];
			if ((bool)menuCardObject)
			{
				menuCardObject.MatchingCardObject.SetMatchingInfo(MatchingChainCardObject.MatchingPattern.Matching);
			}
		}

		public void SetChangeConnectCardSize()
		{
			for (int i = 0; i < 11; i++)
			{
				if (i == 5)
				{
					MenuCardObject obj = (MenuCardObject)SpotArray[i];
					if ((object)obj != null)
					{
						obj.MatchingCardObject.SetRecruitBaseSize(true);
					}
				}
				else
				{
					MenuCardObject obj2 = (MenuCardObject)SpotArray[i];
					if ((object)obj2 != null)
					{
						obj2.MatchingCardObject.SetRecruitBaseSize(false);
					}
				}
			}
		}

		public void SetCardSize()
		{
			for (int i = 0; i < 11; i++)
			{
				MenuCardObject obj = (MenuCardObject)SpotArray[i];
				if ((object)obj != null)
				{
					obj.SetActiveSize(i == 5);
				}
			}
		}

		public void PressedButton(Direction direction)
		{
			MenuCardObject menuCardObject = (MenuCardObject)SpotArray[5];
			if ((bool)menuCardObject)
			{
				menuCardObject.PressedButton(direction);
			}
		}

		public void ChangeOptionCard(OptionKindID kind)
		{
			for (int i = 0; i < 11; i++)
			{
				if (SpotArray[i] != null)
				{
					((MenuCardObject)SpotArray[i]).ChangeOptionCard(kind);
				}
			}
		}

		public void SetSpeed(string speed)
		{
			foreach (MenuCardObject chainObject in ChainObjectList)
			{
				chainObject.SetSpeed(speed);
			}
		}

		public void SetDetils(string mirror, string trackSkip)
		{
			foreach (MenuCardObject chainObject in ChainObjectList)
			{
				chainObject.SetCustomDetils(mirror, trackSkip);
			}
		}

		public void SetCharacterSelectMessage(bool isActive, string message)
		{
			foreach (MenuCardObject chainObject in ChainObjectList)
			{
				chainObject.SetCharacterSelectMessage(isActive, message);
			}
		}

		public void UpdateActiveSuggestOption()
		{
			MenuCardObject menuCardObject = (MenuCardObject)SpotArray[5];
			if (menuCardObject.GetMenuType() == MusicSelectProcess.MenuType.Option)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(MonitorIndex);
				int num = userData.Detail.PlayCount + 1;
				OptionKindID optionKind = userData.Option.OptionKind;
				int num2 = SelectProcess.DifficultySelectIndex[MonitorIndex];
				bool flag = !GameManager.IsCourseMode && !SelectProcess.IsGhostFolder(0) && !SelectProcess.IsChallengeFolder(0) && !SelectProcess.IsUtageMusicFolder();
				if (num <= 20 && num2 < 3 && (int)optionKind < num2 && flag)
				{
					menuCardObject.SetActiveSuggestOption(true);
				}
				else
				{
					menuCardObject.SetActiveSuggestOption(false);
				}
			}
		}

		private string GetTrialNGReason()
		{
			bool flag = Singleton<UserDataManager>.Instance.GetUserData(0L).IsEntry && Singleton<UserDataManager>.Instance.GetUserData(1L).IsEntry;
			bool flag2 = Singleton<UserDataManager>.Instance.GetUserData(MonitorIndex).IsGuest();
			bool flag3 = SelectProcess.IsUtageMusicFolder();
			string result = "";
			if (GameManager.IsEventMode)
			{
				result = CommonMessageID.TrialNGbyEventMode.GetName();
			}
			else if (flag)
			{
				result = CommonMessageID.TrialNGbyBothEntry.GetName();
			}
			else if (flag2)
			{
				result = CommonMessageID.TrialNGbyGuestPlay.GetName();
			}
			else if (GameManager.IsCourseMode)
			{
				result = CommonMessageID.TrialNGbyGameMode.GetName();
			}
			else if (GameManager.IsFreedomMode)
			{
				result = CommonMessageID.TrialNGbyGameMode.GetName();
			}
			else if (Singleton<UserDataManager>.Instance.GetUserData(MonitorIndex).IsPlayedTrialToday())
			{
				result = CommonMessageID.TrialNGbyPlayedToday.GetName();
			}
			else if (flag3)
			{
				result = CommonMessageID.TrialNGbyUtage.GetName();
			}
			return result;
		}

		public MenuCardObject GetCenterCard()
		{
			return (MenuCardObject)SpotArray[5];
		}
	}
}
