using System.Collections.Generic;
using DB;
using Manager.MaiStudio;
using Manager.UserDatas;

namespace Manager.Achieve
{
	public class Util
	{
		public static int ToScoreId(int musicId, int difficulty)
		{
			return musicId * 100 + difficulty;
		}

		public static MusicDifficultyID ToMusicDifficultyID(DifficultyID src)
		{
			switch (src)
			{
			case DifficultyID.BAS:
				return MusicDifficultyID.Basic;
			case DifficultyID.ADV:
				return MusicDifficultyID.Advanced;
			case DifficultyID.EXP:
				return MusicDifficultyID.Expert;
			case DifficultyID.MAS:
				return MusicDifficultyID.Master;
			case DifficultyID.REM:
				return MusicDifficultyID.ReMaster;
			case DifficultyID.ANY:
				return MusicDifficultyID.Invalid;
			case DifficultyID.ALL:
				return MusicDifficultyID.Invalid;
			default:
				return MusicDifficultyID.Invalid;
			}
		}

		public static bool CheckCombo(PlayComboflagID id, ReleaseItemConditions cond)
		{
			switch (cond.fcId)
			{
			case FcID.None:
				return true;
			case FcID.FC:
				return id >= PlayComboflagID.Silver;
			case FcID.FCp:
				return id >= PlayComboflagID.Gold;
			case FcID.AP:
				return id >= PlayComboflagID.AllPerfect;
			case FcID.APp:
				return id >= PlayComboflagID.AllPerfectPlus;
			default:
				return false;
			}
		}

		public static bool CheckSync(PlaySyncflagID id, ReleaseItemConditions cond)
		{
			bool flag = id == PlaySyncflagID.SyncPlay;
			switch (cond.syncId)
			{
			case SyncID.None:
				return true;
			case SyncID.FS:
				if (id >= PlaySyncflagID.ChainLow)
				{
					return !flag;
				}
				return false;
			case SyncID.FSp:
				if (id >= PlaySyncflagID.ChainHi)
				{
					return !flag;
				}
				return false;
			case SyncID.FSD:
				if (id >= PlaySyncflagID.SyncLow)
				{
					return !flag;
				}
				return false;
			case SyncID.FSDp:
				if (id >= PlaySyncflagID.SyncHi)
				{
					return !flag;
				}
				return false;
			default:
				return false;
			}
		}

		public static bool CheckRank(MusicClearrankID id, ReleaseItemConditions cond)
		{
			switch (cond.rankId)
			{
			case RankID.D:
				return id >= MusicClearrankID.Rank_D;
			case RankID.C:
				return id >= MusicClearrankID.Rank_C;
			case RankID.B:
				return id >= MusicClearrankID.Rank_B;
			case RankID.BB:
				return id >= MusicClearrankID.Rank_BB;
			case RankID.BBB:
				return id >= MusicClearrankID.Rank_BBB;
			case RankID.A:
				return id >= MusicClearrankID.Rank_A;
			case RankID.AA:
				return id >= MusicClearrankID.Rank_AA;
			case RankID.AAA:
				return id >= MusicClearrankID.Rank_AAA;
			case RankID.S:
				return id >= MusicClearrankID.Rank_S;
			case RankID.Sp:
				return id >= MusicClearrankID.Rank_SP;
			case RankID.SS:
				return id >= MusicClearrankID.Rank_SS;
			case RankID.SSp:
				return id >= MusicClearrankID.Rank_SSP;
			case RankID.SSS:
				return id >= MusicClearrankID.Rank_SSS;
			case RankID.SSSp:
				return id >= MusicClearrankID.Rank_SSSP;
			default:
				return false;
			}
		}

		public static PlaySyncflagID MaxSyncFlag(PlaySyncflagID[] syncList)
		{
			PlaySyncflagID playSyncflagID = PlaySyncflagID.None;
			foreach (PlaySyncflagID playSyncflagID2 in syncList)
			{
				if (playSyncflagID2 == PlaySyncflagID.SyncPlay)
				{
					if (playSyncflagID < playSyncflagID2 && playSyncflagID == PlaySyncflagID.None)
					{
						playSyncflagID = playSyncflagID2;
					}
				}
				else if (playSyncflagID < playSyncflagID2 || (playSyncflagID2 != PlaySyncflagID.None && playSyncflagID == PlaySyncflagID.SyncPlay))
				{
					playSyncflagID = playSyncflagID2;
				}
			}
			return playSyncflagID;
		}

		public static PlaySyncflagID MaxSyncFlag(UserScore[] scoreList)
		{
			List<PlaySyncflagID> list = new List<PlaySyncflagID>();
			for (int i = 0; i < scoreList.Length; i++)
			{
				list.Add(scoreList[i].sync);
			}
			return MaxSyncFlag(list.ToArray());
		}

		public static PlaySyncflagID MaxSyncFlag(GameScoreList[] scoreList)
		{
			List<PlaySyncflagID> list = new List<PlaySyncflagID>();
			for (int i = 0; i < scoreList.Length; i++)
			{
				list.Add(scoreList[i].SyncType);
			}
			return MaxSyncFlag(list.ToArray());
		}
	}
}
