using System;
using System.Diagnostics;
using System.Linq;
using DB;
using Manager.MaiStudio;
using Manager.UserDatas;

namespace Manager.Achieve
{
	public class AchieveCredit
	{
		private static readonly Func<AchieveCreditData, ReleaseItemConditions, bool>[] Commands = new Func<AchieveCreditData, ReleaseItemConditions, bool>[25]
		{
			FuncNone, FuncMusic, FuncFullCombo, FuncPeople, FuncRank, FuncCombo, FuncChain, FuncSync, FuncDifficulty, FuncTitle,
			FuncPlate, FuncIcon, FuncCharaSet, FuncSatellite, FuncTapSpeed1Sonic, FuncTouchSpeed1Sonic, FuncSlideSpeedm1Speedp1, FuncTenpo, FuncMusicGroup, FuncNPlay,
			FuncLoginRenzoku, FuncClearGrade, FuncFrame, FuncMirror, FuncMovieBrightness
		};

		public static bool Checks(int id, object arg, ReleaseConditions conds)
		{
			AchieveCreditData data = (AchieveCreditData)arg;
			return conds.GetItemConditions().All((ReleaseItemConditions cond) => Commands[(int)cond.kindCredit](data, cond));
		}

		[Conditional("_DEBUG_CHECK")]
		private static void DebugCheck(int id, AchieveCreditData data, ReleaseConditions conds)
		{
			conds.GetItemConditions().Select((ReleaseItemConditions i, int idx) => new
			{
				idx = idx,
				cmd = i.kindCredit,
				res = Commands[(int)i.kindCredit](data, i)
			}).ToArray();
		}

		private static bool FuncNone(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return true;
		}

		private static bool FuncMusic(AchieveCreditData data, ReleaseItemConditions cond)
		{
			switch (cond.difficultyId)
			{
			case DifficultyID.BAS:
			case DifficultyID.ADV:
			case DifficultyID.EXP:
			case DifficultyID.MAS:
			case DifficultyID.REM:
			{
				GameScoreList[] value2;
				if (!data.ScoreIdScores.TryGetValue(Util.ToScoreId(cond.musicId.id, (int)Util.ToMusicDifficultyID(cond.difficultyId)), out value2))
				{
					return false;
				}
				return value2.Count((GameScoreList i) => Util.CheckCombo(i.ComboType, cond) && Util.CheckSync(i.SyncType, cond) && Util.CheckRank(GameManager.GetClearRank(i.Achivement, false), cond)) >= cond.param;
			}
			case DifficultyID.ANY:
			{
				UserScore value;
				if (!data.AnyScores.TryGetValue(cond.musicId.id, out value))
				{
					return false;
				}
				if (value.playcount >= cond.param && Util.CheckCombo(value.combo, cond) && Util.CheckSync(value.sync, cond))
				{
					return Util.CheckRank(value.scoreRank, cond);
				}
				return false;
			}
			case DifficultyID.ALL:
				return false;
			default:
				return false;
			}
		}

		private static bool FuncFullCombo(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return Util.CheckCombo(data.ComboType, cond);
		}

		private static bool FuncPeople(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.PlayerNum >= cond.param;
		}

		private static bool FuncRank(AchieveCreditData data, ReleaseItemConditions cond)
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

		private static bool FuncCombo(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.ComboNum >= cond.param;
		}

		private static bool FuncChain(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.ChainNum >= cond.param;
		}

		private static bool FuncSync(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return Util.CheckSync(data.SyncType, cond);
		}

		private static bool FuncDifficulty(AchieveCreditData data, ReleaseItemConditions cond)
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
			case DifficultyID.ALL:
				return true;
			default:
				return false;
			}
		}

		private static bool FuncTitle(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.EquipTitle == cond.titleId.id;
		}

		private static bool FuncPlate(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.EquipPlate == cond.plateId.id;
		}

		private static bool FuncIcon(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.EquipIcon == cond.iconId.id;
		}

		private static bool FuncCharaSet(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.CommonCharaIds.FirstOrDefault((int i) => i == cond.charaId.id) != 0;
		}

		private static bool FuncSatellite(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.Satellite == (int)cond.satelliteId;
		}

		private static bool FuncTapSpeed1Sonic(AchieveCreditData data, ReleaseItemConditions cond)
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

		private static bool FuncTouchSpeed1Sonic(AchieveCreditData data, ReleaseItemConditions cond)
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

		private static bool FuncSlideSpeedm1Speedp1(AchieveCreditData data, ReleaseItemConditions cond)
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

		private static bool FuncTenpo(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.Tenpo == cond.param;
		}

		private static bool FuncMusicGroup(AchieveCreditData data, ReleaseItemConditions cond)
		{
			int[] value;
			if (!data.MusicGroups.TryGetValue(cond.musicGroupId.id, out value))
			{
				return false;
			}
			data.SConditions.difficultyId = cond.difficultyId;
			data.SConditions.param = 1;
			data.SConditions.fcId = cond.fcId;
			data.SConditions.syncId = cond.syncId;
			data.SConditions.rankId = cond.rankId;
			return value.All(delegate(int id)
			{
				data.SConditions.musicId.id = id;
				data.Conditions.Init(data.SConditions);
				return FuncMusic(data, data.Conditions);
			});
		}

		private static bool FuncNPlay(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.TrackNum >= cond.param;
		}

		private static bool FuncLoginRenzoku(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.ContinueLoginCount >= cond.param;
		}

		private static bool FuncClearGrade(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.ClearGradeId == (int)cond.gradeId;
		}

		private static bool FuncFrame(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.EquipFrame == cond.frameId.id;
		}

		private static bool FuncMirror(AchieveCreditData data, ReleaseItemConditions cond)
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

		private static bool FuncMovieBrightness(AchieveCreditData data, ReleaseItemConditions cond)
		{
			return data.MoviebrightnessId == (OptionMoviebrightnessID)cond.moviebrightnessID;
		}
	}
}
