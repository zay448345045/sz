using System;
using System.Diagnostics;
using System.Linq;
using DB;
using Manager.MaiStudio;

namespace Manager.Achieve
{
	public class AchieveTrack
	{
		private static readonly Func<AchieveTrackData, ReleaseItemConditions, bool>[] Commands = new Func<AchieveTrackData, ReleaseItemConditions, bool>[35]
		{
			FuncNone, FuncMusic, FuncFullCombo, FuncPeople, FuncRank, FuncCombo, FuncChain, FuncSync, FuncDifficulty, FuncTitle,
			FuncPlate, FuncIcon, FuncCharaSet, FuncSatellite, FuncMiss, FuncTapSpeed1Sonic, FuncTouchSpeed1Sonic, FuncSlideSpeedm1Speedp1, FuncTodohuken, FuncRating,
			FuncRankWin, FuncRankLose, FuncOtomodachiWin, FuncOtomodachiLose, FuncDanni, FuncFrame, FuncMirror, FuncTrackSkip, FuncDeluxeScore, FuncCategory,
			FuncMatchingPlayerSetTitle, FuncTitleCombinations, FuncPartner, FuncMovieBrightness, FuncCharaSetCombinations
		};

		public static bool Checks(int id, object arg, ReleaseConditions conds)
		{
			AchieveTrackData data = (AchieveTrackData)arg;
			return conds.GetItemConditions().All((ReleaseItemConditions cond) => Commands[(int)cond.kindTrack](data, cond));
		}

		[Conditional("_DEBUG_CHECK")]
		private static void DebugCheck(int id, AchieveTrackData data, ReleaseConditions conds)
		{
			conds.GetItemConditions().Select((ReleaseItemConditions i, int idx) => new
			{
				idx = idx,
				cmd = i.kindTrack,
				res = Commands[(int)i.kindTrack](data, i)
			}).ToArray();
		}

		private static bool FuncNone(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return true;
		}

		private static bool FuncMusic(AchieveTrackData data, ReleaseItemConditions cond)
		{
			if (data.MusicId == cond.musicId.id)
			{
				return FuncDifficulty(data, cond);
			}
			return false;
		}

		private static bool FuncFullCombo(AchieveTrackData data, ReleaseItemConditions cond)
		{
			switch (cond.fcId)
			{
			case FcID.None:
				return true;
			case FcID.FC:
				return data.ComboType >= PlayComboflagID.Silver;
			case FcID.FCp:
				return data.ComboType >= PlayComboflagID.Gold;
			case FcID.AP:
				return data.ComboType >= PlayComboflagID.AllPerfect;
			case FcID.APp:
				return data.ComboType >= PlayComboflagID.AllPerfectPlus;
			default:
				return false;
			}
		}

		private static bool FuncPeople(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.PlayerNum >= cond.param;
		}

		private static bool FuncRank(AchieveTrackData data, ReleaseItemConditions cond)
		{
			switch (cond.rankId)
			{
			case RankID.D:
				return data.Rank >= MusicClearrankID.Rank_D;
			case RankID.C:
				return data.Rank >= MusicClearrankID.Rank_C;
			case RankID.B:
				return data.Rank >= MusicClearrankID.Rank_B;
			case RankID.BB:
				return data.Rank >= MusicClearrankID.Rank_BB;
			case RankID.BBB:
				return data.Rank >= MusicClearrankID.Rank_BBB;
			case RankID.A:
				return data.Rank >= MusicClearrankID.Rank_A;
			case RankID.AA:
				return data.Rank >= MusicClearrankID.Rank_AA;
			case RankID.AAA:
				return data.Rank >= MusicClearrankID.Rank_AAA;
			case RankID.S:
				return data.Rank >= MusicClearrankID.Rank_S;
			case RankID.Sp:
				return data.Rank >= MusicClearrankID.Rank_SP;
			case RankID.SS:
				return data.Rank >= MusicClearrankID.Rank_SS;
			case RankID.SSp:
				return data.Rank >= MusicClearrankID.Rank_SSP;
			case RankID.SSS:
				return data.Rank >= MusicClearrankID.Rank_SSS;
			case RankID.SSSp:
				return data.Rank >= MusicClearrankID.Rank_SSSP;
			default:
				return false;
			}
		}

		private static bool FuncCombo(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.ComboNum >= cond.param;
		}

		private static bool FuncChain(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.ChainNum >= cond.param;
		}

		private static bool FuncSync(AchieveTrackData data, ReleaseItemConditions cond)
		{
			bool flag = data.SyncType == PlaySyncflagID.SyncPlay;
			switch (cond.syncId)
			{
			case SyncID.None:
				return true;
			case SyncID.FS:
				if (data.SyncType >= PlaySyncflagID.ChainLow)
				{
					return !flag;
				}
				return false;
			case SyncID.FSp:
				if (data.SyncType >= PlaySyncflagID.ChainHi)
				{
					return !flag;
				}
				return false;
			case SyncID.FSD:
				if (data.SyncType >= PlaySyncflagID.SyncLow)
				{
					return !flag;
				}
				return false;
			case SyncID.FSDp:
				if (data.SyncType >= PlaySyncflagID.SyncHi)
				{
					return !flag;
				}
				return false;
			default:
				return false;
			}
		}

		private static bool FuncDifficulty(AchieveTrackData data, ReleaseItemConditions cond)
		{
			switch (cond.difficultyId)
			{
			case DifficultyID.BAS:
				return data.Difficulty == MusicDifficultyID.Basic;
			case DifficultyID.ADV:
				return data.Difficulty == MusicDifficultyID.Advanced;
			case DifficultyID.EXP:
				return data.Difficulty == MusicDifficultyID.Expert;
			case DifficultyID.MAS:
				return data.Difficulty == MusicDifficultyID.Master;
			case DifficultyID.REM:
				return data.Difficulty == MusicDifficultyID.ReMaster;
			case DifficultyID.ANY:
				return true;
			case DifficultyID.ALL:
				return false;
			default:
				return false;
			}
		}

		private static bool FuncTitle(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.EquipTitle == cond.titleId.id;
		}

		private static bool FuncPlate(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.EquipPlate == cond.plateId.id;
		}

		private static bool FuncIcon(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.EquipIcon == cond.iconId.id;
		}

		private static bool FuncCharaSet(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.CharaSlot.FirstOrDefault((int i) => i == cond.charaId.id) != 0;
		}

		private static bool FuncSatellite(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.Satellite == (int)cond.satelliteId;
		}

		private static bool FuncMiss(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.MissNum == cond.param;
		}

		private static bool FuncTapSpeed1Sonic(AchieveTrackData data, ReleaseItemConditions cond)
		{
			switch (cond.hiSpeedTapTouchId)
			{
			case HiSpeedTapTouchID.SPEED_10:
				return data.NoteSpeed == OptionNotespeedID.Speed1_0;
			case HiSpeedTapTouchID.SPEED_125:
				return data.NoteSpeed == OptionNotespeedID.Speed_1_25;
			case HiSpeedTapTouchID.SPEED_15:
				return data.NoteSpeed == OptionNotespeedID.Speed1_5;
			case HiSpeedTapTouchID.SPEED_175:
				return data.NoteSpeed == OptionNotespeedID.Speed_1_75;
			case HiSpeedTapTouchID.SPEED_20:
				return data.NoteSpeed == OptionNotespeedID.Speed2_0;
			case HiSpeedTapTouchID.SPEED_225:
				return data.NoteSpeed == OptionNotespeedID.Speed_2_25;
			case HiSpeedTapTouchID.SPEED_25:
				return data.NoteSpeed == OptionNotespeedID.Speed2_5;
			case HiSpeedTapTouchID.SPEED_275:
				return data.NoteSpeed == OptionNotespeedID.Speed_2_75;
			case HiSpeedTapTouchID.SPEED_30:
				return data.NoteSpeed == OptionNotespeedID.Speed3_0;
			case HiSpeedTapTouchID.SPEED_325:
				return data.NoteSpeed == OptionNotespeedID.Speed_3_25;
			case HiSpeedTapTouchID.SPEED_35:
				return data.NoteSpeed == OptionNotespeedID.Speed3_5;
			case HiSpeedTapTouchID.SPEED_375:
				return data.NoteSpeed == OptionNotespeedID.Speed_3_75;
			case HiSpeedTapTouchID.SPEED_40:
				return data.NoteSpeed == OptionNotespeedID.Speed4_0;
			case HiSpeedTapTouchID.SPEED_425:
				return data.NoteSpeed == OptionNotespeedID.Speed_4_25;
			case HiSpeedTapTouchID.SPEED_45:
				return data.NoteSpeed == OptionNotespeedID.Speed4_5;
			case HiSpeedTapTouchID.SPEED_475:
				return data.NoteSpeed == OptionNotespeedID.Speed_4_75;
			case HiSpeedTapTouchID.SPEED_50:
				return data.NoteSpeed == OptionNotespeedID.Speed5_0;
			case HiSpeedTapTouchID.SPEED_525:
				return data.NoteSpeed == OptionNotespeedID.Speed_5_25;
			case HiSpeedTapTouchID.SPEED_55:
				return data.NoteSpeed == OptionNotespeedID.Speed5_5;
			case HiSpeedTapTouchID.SPEED_575:
				return data.NoteSpeed == OptionNotespeedID.Speed_5_75;
			case HiSpeedTapTouchID.SPEED_60:
				return data.NoteSpeed == OptionNotespeedID.Speed6_0;
			case HiSpeedTapTouchID.SPEED_625:
				return data.NoteSpeed == OptionNotespeedID.Speed_6_25;
			case HiSpeedTapTouchID.SPEED_65:
				return data.NoteSpeed == OptionNotespeedID.Speed6_5;
			case HiSpeedTapTouchID.SPEED_675:
				return data.NoteSpeed == OptionNotespeedID.Speed_6_75;
			case HiSpeedTapTouchID.SPEED_70:
				return data.NoteSpeed == OptionNotespeedID.Speed7_0;
			case HiSpeedTapTouchID.SPEED_725:
				return data.NoteSpeed == OptionNotespeedID.Speed7_25;
			case HiSpeedTapTouchID.SPEED_75:
				return data.NoteSpeed == OptionNotespeedID.Speed7_5;
			case HiSpeedTapTouchID.SPEED_775:
				return data.NoteSpeed == OptionNotespeedID.Speed7_75;
			case HiSpeedTapTouchID.SPEED_80:
				return data.NoteSpeed == OptionNotespeedID.Speed8_0;
			case HiSpeedTapTouchID.SPEED_825:
				return data.NoteSpeed == OptionNotespeedID.Speed8_25;
			case HiSpeedTapTouchID.SPEED_85:
				return data.NoteSpeed == OptionNotespeedID.Speed8_5;
			case HiSpeedTapTouchID.SPEED_875:
				return data.NoteSpeed == OptionNotespeedID.Speed8_75;
			case HiSpeedTapTouchID.SPEED_90:
				return data.NoteSpeed == OptionNotespeedID.Speed9_0;
			case HiSpeedTapTouchID.SPEED_925:
				return data.NoteSpeed == OptionNotespeedID.Speed9_25;
			case HiSpeedTapTouchID.SPEED_95:
				return data.NoteSpeed == OptionNotespeedID.Speed9_5;
			case HiSpeedTapTouchID.SPEED_975:
				return data.NoteSpeed == OptionNotespeedID.Speed9_75;
			case HiSpeedTapTouchID.SPEED_100:
				return data.NoteSpeed == OptionNotespeedID.Speed10_0;
			case HiSpeedTapTouchID.SPEED_SONIC:
				return data.NoteSpeed == OptionNotespeedID.Speed_Sonic;
			default:
				return false;
			}
		}

		private static bool FuncTouchSpeed1Sonic(AchieveTrackData data, ReleaseItemConditions cond)
		{
			switch (cond.hiSpeedTapTouchId)
			{
			case HiSpeedTapTouchID.SPEED_10:
				return data.TouchSpeed == OptionTouchspeedID.Speed1_0;
			case HiSpeedTapTouchID.SPEED_125:
				return data.TouchSpeed == OptionTouchspeedID.Speed1_25;
			case HiSpeedTapTouchID.SPEED_15:
				return data.TouchSpeed == OptionTouchspeedID.Speed1_5;
			case HiSpeedTapTouchID.SPEED_175:
				return data.TouchSpeed == OptionTouchspeedID.Speed1_75;
			case HiSpeedTapTouchID.SPEED_20:
				return data.TouchSpeed == OptionTouchspeedID.Speed2_0;
			case HiSpeedTapTouchID.SPEED_225:
				return data.TouchSpeed == OptionTouchspeedID.Speed2_25;
			case HiSpeedTapTouchID.SPEED_25:
				return data.TouchSpeed == OptionTouchspeedID.Speed2_5;
			case HiSpeedTapTouchID.SPEED_275:
				return data.TouchSpeed == OptionTouchspeedID.Speed2_75;
			case HiSpeedTapTouchID.SPEED_30:
				return data.TouchSpeed == OptionTouchspeedID.Speed3_0;
			case HiSpeedTapTouchID.SPEED_325:
				return data.TouchSpeed == OptionTouchspeedID.Speed3_25;
			case HiSpeedTapTouchID.SPEED_35:
				return data.TouchSpeed == OptionTouchspeedID.Speed3_5;
			case HiSpeedTapTouchID.SPEED_375:
				return data.TouchSpeed == OptionTouchspeedID.Speed3_75;
			case HiSpeedTapTouchID.SPEED_40:
				return data.TouchSpeed == OptionTouchspeedID.Speed4_0;
			case HiSpeedTapTouchID.SPEED_425:
				return data.TouchSpeed == OptionTouchspeedID.Speed4_25;
			case HiSpeedTapTouchID.SPEED_45:
				return data.TouchSpeed == OptionTouchspeedID.Speed4_5;
			case HiSpeedTapTouchID.SPEED_475:
				return data.TouchSpeed == OptionTouchspeedID.Speed4_75;
			case HiSpeedTapTouchID.SPEED_50:
				return data.TouchSpeed == OptionTouchspeedID.Speed5_0;
			case HiSpeedTapTouchID.SPEED_525:
				return data.TouchSpeed == OptionTouchspeedID.Speed5_25;
			case HiSpeedTapTouchID.SPEED_55:
				return data.TouchSpeed == OptionTouchspeedID.Speed5_5;
			case HiSpeedTapTouchID.SPEED_575:
				return data.TouchSpeed == OptionTouchspeedID.Speed5_75;
			case HiSpeedTapTouchID.SPEED_60:
				return data.TouchSpeed == OptionTouchspeedID.Speed6_0;
			case HiSpeedTapTouchID.SPEED_625:
				return data.TouchSpeed == OptionTouchspeedID.Speed6_25;
			case HiSpeedTapTouchID.SPEED_65:
				return data.TouchSpeed == OptionTouchspeedID.Speed6_5;
			case HiSpeedTapTouchID.SPEED_675:
				return data.TouchSpeed == OptionTouchspeedID.Speed6_75;
			case HiSpeedTapTouchID.SPEED_70:
				return data.TouchSpeed == OptionTouchspeedID.Speed7_0;
			case HiSpeedTapTouchID.SPEED_725:
				return data.TouchSpeed == OptionTouchspeedID.Speed7_25;
			case HiSpeedTapTouchID.SPEED_75:
				return data.TouchSpeed == OptionTouchspeedID.Speed7_5;
			case HiSpeedTapTouchID.SPEED_775:
				return data.TouchSpeed == OptionTouchspeedID.Speed7_75;
			case HiSpeedTapTouchID.SPEED_80:
				return data.TouchSpeed == OptionTouchspeedID.Speed8_0;
			case HiSpeedTapTouchID.SPEED_825:
				return data.TouchSpeed == OptionTouchspeedID.Speed8_25;
			case HiSpeedTapTouchID.SPEED_85:
				return data.TouchSpeed == OptionTouchspeedID.Speed8_5;
			case HiSpeedTapTouchID.SPEED_875:
				return data.TouchSpeed == OptionTouchspeedID.Speed8_75;
			case HiSpeedTapTouchID.SPEED_90:
				return data.TouchSpeed == OptionTouchspeedID.Speed9_0;
			case HiSpeedTapTouchID.SPEED_925:
				return data.TouchSpeed == OptionTouchspeedID.Speed9_25;
			case HiSpeedTapTouchID.SPEED_95:
				return data.TouchSpeed == OptionTouchspeedID.Speed9_5;
			case HiSpeedTapTouchID.SPEED_975:
				return data.TouchSpeed == OptionTouchspeedID.Speed9_75;
			case HiSpeedTapTouchID.SPEED_100:
				return data.TouchSpeed == OptionTouchspeedID.Speed10_0;
			case HiSpeedTapTouchID.SPEED_SONIC:
				return data.TouchSpeed == OptionTouchspeedID.Speed_Sonic;
			default:
				return false;
			}
		}

		private static bool FuncSlideSpeedm1Speedp1(AchieveTrackData data, ReleaseItemConditions cond)
		{
			switch (cond.hiSpeedSlideId)
			{
			case HiSpeedSlideID.SPEED_m10:
				return data.SlideSpeed == OptionSlidespeedID.Fast1_0;
			case HiSpeedSlideID.SPEED_m09:
				return data.SlideSpeed == OptionSlidespeedID.Fast0_9;
			case HiSpeedSlideID.SPEED_m08:
				return data.SlideSpeed == OptionSlidespeedID.Fast0_8;
			case HiSpeedSlideID.SPEED_m07:
				return data.SlideSpeed == OptionSlidespeedID.Fast0_7;
			case HiSpeedSlideID.SPEED_m06:
				return data.SlideSpeed == OptionSlidespeedID.Fast0_6;
			case HiSpeedSlideID.SPEED_m05:
				return data.SlideSpeed == OptionSlidespeedID.Fast0_5;
			case HiSpeedSlideID.SPEED_m04:
				return data.SlideSpeed == OptionSlidespeedID.Fast0_4;
			case HiSpeedSlideID.SPEED_m03:
				return data.SlideSpeed == OptionSlidespeedID.Fast0_3;
			case HiSpeedSlideID.SPEED_m02:
				return data.SlideSpeed == OptionSlidespeedID.Fast0_2;
			case HiSpeedSlideID.SPEED_m01:
				return data.SlideSpeed == OptionSlidespeedID.Fast0_1;
			case HiSpeedSlideID.SPEED_00:
				return data.SlideSpeed == OptionSlidespeedID.Normal;
			case HiSpeedSlideID.SPEED_p01:
				return data.SlideSpeed == OptionSlidespeedID.Late0_1;
			case HiSpeedSlideID.SPEED_p02:
				return data.SlideSpeed == OptionSlidespeedID.Late0_2;
			case HiSpeedSlideID.SPEED_p03:
				return data.SlideSpeed == OptionSlidespeedID.Late0_3;
			case HiSpeedSlideID.SPEED_p04:
				return data.SlideSpeed == OptionSlidespeedID.Late0_4;
			case HiSpeedSlideID.SPEED_p05:
				return data.SlideSpeed == OptionSlidespeedID.Late0_5;
			case HiSpeedSlideID.SPEED_p06:
				return data.SlideSpeed == OptionSlidespeedID.Late0_6;
			case HiSpeedSlideID.SPEED_p07:
				return data.SlideSpeed == OptionSlidespeedID.Late0_7;
			case HiSpeedSlideID.SPEED_p08:
				return data.SlideSpeed == OptionSlidespeedID.Late0_8;
			case HiSpeedSlideID.SPEED_p09:
				return data.SlideSpeed == OptionSlidespeedID.Late0_9;
			case HiSpeedSlideID.SPEED_p10:
				return data.SlideSpeed == OptionSlidespeedID.Late1_0;
			default:
				return false;
			}
		}

		private static bool FuncTodohuken(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.PlayRegionId == (int)(cond.todohukenId + 1);
		}

		private static bool FuncRating(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.Rating >= cond.param;
		}

		private static bool FuncRankWin(AchieveTrackData data, ReleaseItemConditions cond)
		{
			if (data.PlayerNum >= 2 && data.VsRank <= data.PlayerNum - 1)
			{
				return FuncRank(data, cond);
			}
			return false;
		}

		private static bool FuncRankLose(AchieveTrackData data, ReleaseItemConditions cond)
		{
			if (data.PlayerNum >= 2 && data.VsRank >= 2)
			{
				return FuncRank(data, cond);
			}
			return false;
		}

		private static bool FuncOtomodachiWin(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return false;
		}

		private static bool FuncOtomodachiLose(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return false;
		}

		private static bool FuncDanni(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return false;
		}

		private static bool FuncFrame(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.EquipFrame == cond.frameId.id;
		}

		private static bool FuncMirror(AchieveTrackData data, ReleaseItemConditions cond)
		{
			switch (cond.mirrorModeId)
			{
			case MirrorModeID.NORMAL:
				return data.MirrorMode == OptionMirrorID.Normal;
			case MirrorModeID.LR:
				return data.MirrorMode == OptionMirrorID.LR;
			case MirrorModeID.UD:
				return data.MirrorMode == OptionMirrorID.UD;
			case MirrorModeID.UDLR:
				return data.MirrorMode == OptionMirrorID.UDLR;
			default:
				return false;
			}
		}

		private static bool FuncTrackSkip(AchieveTrackData data, ReleaseItemConditions cond)
		{
			if (FuncDifficulty(data, cond) && data.MusicId == cond.musicId.id)
			{
				return data.TrackSkip;
			}
			return false;
		}

		private static bool FuncDeluxeScore(AchieveTrackData data, ReleaseItemConditions cond)
		{
			switch (cond.deluxeScoreId)
			{
			case DeluxeScoreID.STAR_0:
				return data.Deluxcorerankrate >= DeluxcorerankrateID.Rank_00;
			case DeluxeScoreID.STAR_1:
				return data.Deluxcorerankrate >= DeluxcorerankrateID.Rank_01;
			case DeluxeScoreID.STAR_2:
				return data.Deluxcorerankrate >= DeluxcorerankrateID.Rank_02;
			case DeluxeScoreID.STAR_3:
				return data.Deluxcorerankrate >= DeluxcorerankrateID.Rank_03;
			case DeluxeScoreID.STAR_4:
				return data.Deluxcorerankrate >= DeluxcorerankrateID.Rank_04;
			case DeluxeScoreID.STAR_5:
				return data.Deluxcorerankrate >= DeluxcorerankrateID.Rank_05;
			default:
				return false;
			}
		}

		private static bool FuncCategory(AchieveTrackData data, ReleaseItemConditions cond)
		{
			if (data.MusicId != cond.musicId.id)
			{
				return false;
			}
			if (data.CategoryIndex != cond.musicGenreId.id)
			{
				return false;
			}
			return FuncDifficulty(data, cond);
		}

		private static bool FuncMatchingPlayerSetTitle(AchieveTrackData data, ReleaseItemConditions cond)
		{
			for (int i = 0; i < 4; i++)
			{
				if (i != data.Satellite && cond.matchingUserTitle.id == data.allEquipTitles[i])
				{
					return true;
				}
			}
			return false;
		}

		private static bool FuncTitleCombinations(AchieveTrackData data, ReleaseItemConditions cond)
		{
			bool[] array = new bool[2];
			for (int i = 0; i < cond.allEquipTitles.list.Count; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					if (cond.allEquipTitles.list[i].id == data.allEquipTitles[j])
					{
						array[i] = true;
					}
				}
			}
			if (array[0])
			{
				return array[1];
			}
			return false;
		}

		private static bool FuncPartner(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.PartnerId == cond.partnerId.id;
		}

		private static bool FuncMovieBrightness(AchieveTrackData data, ReleaseItemConditions cond)
		{
			return data.MoviebrightnessId == (OptionMoviebrightnessID)cond.moviebrightnessID;
		}

		private static bool FuncCharaSetCombinations(AchieveTrackData data, ReleaseItemConditions cond)
		{
			bool[] array = new bool[2];
			int[] charaSlot = ((data.Satellite == 0) ? data.CharaSlot : data.otherPlayerCharaSlot);
			int[] charaSlot2 = ((data.Satellite == 0) ? data.otherPlayerCharaSlot : data.CharaSlot);
			for (int i = 0; i < cond.allEquipCharas.list.Count; i++)
			{
				int id = cond.allEquipCharas.list[i].id;
				if (!array[0] && FuncCharaSet(id, charaSlot))
				{
					array[0] = true;
				}
				else if (!array[1] && FuncCharaSet(id, charaSlot2))
				{
					array[1] = true;
				}
			}
			if (array[0])
			{
				return array[1];
			}
			return false;
		}

		private static bool FuncCharaSet(int charaId, int[] charaSlot)
		{
			for (int i = 0; i < 5; i++)
			{
				if (charaId == charaSlot[i])
				{
					return true;
				}
			}
			return false;
		}
	}
}
