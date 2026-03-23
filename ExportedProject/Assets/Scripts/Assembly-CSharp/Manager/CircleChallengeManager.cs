using System;
using System.Globalization;
using MAI2.Util;
using Manager.MaiStudio;
using Manager.UserDatas;
using UnityEngine;

namespace Manager
{
	public class CircleChallengeManager : Singleton<CircleChallengeManager>
	{
		public int GetCandidateMusicId(int monitorId)
		{
			int result = 0;
			GameScoreList[] gameScores = Singleton<GamePlayManager>.Instance.GetGameScores(monitorId);
			foreach (GameScoreList gameScoreList in gameScores)
			{
				MusicData music = Singleton<DataManager>.Instance.GetMusic(gameScoreList.SessionInfo.musicId);
				if (music == null || music.lockType == MusicLockType.Challenge || music.lockType == MusicLockType.Transmission || music.lockType == MusicLockType.KaleidScope || music.lockType == MusicLockType.NextGenTrans || music.lockType == MusicLockType.Hide || gameScoreList.IsLongMusic || music.name.id >= 100000)
				{
					continue;
				}
				string updateDate = Singleton<UserDataManager>.Instance.GetUserData(monitorId).userCircleChallengeData.circleCircleChallenge.updateDate;
				DateTime result2 = DateTime.MinValue;
				if (DateTime.TryParseExact(updateDate, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out result2))
				{
					result2 = result2.AddDays(13.0);
					if (!Singleton<OperationManager>.Instance.IsGameNgMusicData(music.name.id, result2))
					{
						result = music.name.id;
					}
				}
			}
			return result;
		}

		public void AddCircleChallengeAchievement(int monitorId, int achievement)
		{
			UserCircleChallengeData userCircleChallengeData = Singleton<UserDataManager>.Instance.GetUserData(monitorId).userCircleChallengeData;
			if (userCircleChallengeData.achievement < 10000000)
			{
				userCircleChallengeData.userCircleChallenge.achievement += achievement;
				userCircleChallengeData.userCircleChallenge.achievement = Mathf.Clamp(userCircleChallengeData.userCircleChallenge.achievement, 0, 10000000);
			}
		}
	}
}
