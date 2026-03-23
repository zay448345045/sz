using System.Collections.Generic;
using System.Linq;
using MAI2.Util;
using Manager.MaiStudio;
using Net.VO.Mai2;

namespace Manager
{
	public class ScoreRankingManager : Singleton<ScoreRankingManager>
	{
		private Dictionary<int, ScoreRankingForMusicSeq> enableRankings = new Dictionary<int, ScoreRankingForMusicSeq>();

		private List<ScoreRankingForAdvertiseSeq> enableAdvertise = new List<ScoreRankingForAdvertiseSeq>();

		public Dictionary<int, ScoreRankingForMusicSeq> ScoreRankings
		{
			get
			{
				return enableRankings;
			}
		}

		public List<ScoreRankingForAdvertiseSeq> Advertise
		{
			get
			{
				return enableAdvertise;
			}
		}

		public void UpdateData()
		{
			enableRankings.Clear();
			enableAdvertise.Clear();
			GameTournamentInfo[] gameTournamentInfoDataList = Singleton<OperationManager>.Instance.GetGameTournamentInfoDataList();
			long playBaseTime = TimeManager.PlayBaseTime;
			Singleton<DataManager>.Instance.GetScoreRankings().Where(delegate(KeyValuePair<int, ScoreRankingData> x)
			{
				EventManager instance = Singleton<EventManager>.Instance;
				KeyValuePair<int, ScoreRankingData> keyValuePair = x;
				return instance.IsOpenEvent(keyValuePair.Value.eventName.id);
			}).Select(delegate(KeyValuePair<int, ScoreRankingData> x)
			{
				KeyValuePair<int, ScoreRankingData> keyValuePair = x;
				return keyValuePair.Key;
			});
			GameTournamentInfo[] array = gameTournamentInfoDataList;
			for (int num = 0; num < array.Length; num++)
			{
				GameTournamentInfo gameTournamentInfo = array[num];
				if (TimeManager.GetUnixTime(gameTournamentInfo.startDate) > playBaseTime || playBaseTime > TimeManager.GetUnixTime(gameTournamentInfo.endDate))
				{
					continue;
				}
				int tournamentId = gameTournamentInfo.tournamentId;
				ScoreRankingData scoreRanking = Singleton<DataManager>.Instance.GetScoreRanking(tournamentId);
				if (scoreRanking == null)
				{
					continue;
				}
				if (gameTournamentInfo.rankingKind == 0 || gameTournamentInfo.rankingKind == 1)
				{
					ScoreRankingForMusicSeq scoreRankingForMusicSeq = new ScoreRankingForMusicSeq(tournamentId);
					if (scoreRankingForMusicSeq != null)
					{
						scoreRankingForMusicSeq.FileName = scoreRanking.FileName;
						scoreRankingForMusicSeq.GenreColor = scoreRanking.Color;
						scoreRankingForMusicSeq.GenreName = scoreRanking.genreNameTwoLine;
						scoreRankingForMusicSeq.MusicInfoList.Clear();
						GameTournamentMusic[] gameTournamentMusicList = gameTournamentInfo.gameTournamentMusicList;
						for (int num2 = 0; num2 < gameTournamentMusicList.Length; num2++)
						{
							GameTournamentMusic gameTournamentMusic = gameTournamentMusicList[num2];
							ScoreRankingMusicInfo item = new ScoreRankingMusicInfo
							{
								MusicID = gameTournamentMusic.musicId,
								IsLock = gameTournamentMusic.isFirstLock
							};
							scoreRankingForMusicSeq.MusicInfoList.Add(item);
						}
						enableRankings.Add(scoreRanking.GetID(), scoreRankingForMusicSeq);
					}
				}
				if (gameTournamentInfo.rankingKind == 0 || gameTournamentInfo.rankingKind == 2)
				{
					ScoreRankingForAdvertiseSeq item2 = new ScoreRankingForAdvertiseSeq
					{
						Id = tournamentId,
						FileName = scoreRanking.FileName
					};
					enableAdvertise.Add(item2);
				}
			}
		}

		public ScoreRankingForMusicSeq getSrDataForMS(int rankingID)
		{
			if (enableRankings.ContainsKey(rankingID))
			{
				return enableRankings[rankingID];
			}
			return null;
		}

		public List<int> GetUnlockMusicList(int monitorId)
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, ScoreRankingForMusicSeq> enableRanking in enableRankings)
			{
				List<int> list2 = new List<int>();
				bool flag = true;
				foreach (ScoreRankingMusicInfo musicInfo in enableRanking.Value.MusicInfoList)
				{
					if (musicInfo.IsLock)
					{
						list2.Add(musicInfo.MusicID);
						continue;
					}
					uint num = GameManager.GetMaxTrackCount();
					if (num > (uint)Singleton<GamePlayManager>.Instance.GetScoreListCount())
					{
						num = (uint)Singleton<GamePlayManager>.Instance.GetScoreListCount();
					}
					bool flag2 = false;
					for (int i = 0; i < num; i++)
					{
						if (musicInfo.MusicID == Singleton<GamePlayManager>.Instance.GetGameScore(monitorId, i).SessionInfo.musicId)
						{
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						continue;
					}
					flag = false;
					break;
				}
				if (!flag)
				{
					continue;
				}
				foreach (int item in list2)
				{
					list.Add(item);
				}
			}
			return list;
		}
	}
}
