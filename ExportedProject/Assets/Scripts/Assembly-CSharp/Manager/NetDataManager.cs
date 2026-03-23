using System;
using System.Text.RegularExpressions;
using AMDaemon;
using MAI2.Util;
using Net.VO.Mai2;

namespace Manager
{
	public class NetDataManager : Singleton<NetDataManager>
	{
		private readonly NetUserData[] _netUserData;

		private readonly UserLoginResponseVO[] _loginVOs;

		public NetDataManager()
		{
			_netUserData = new NetUserData[2]
			{
				new NetUserData(),
				new NetUserData()
			};
			_loginVOs = new UserLoginResponseVO[2];
		}

		public void Initialize()
		{
			NetUserData[] netUserData = _netUserData;
			for (int i = 0; i < netUserData.Length; i++)
			{
				netUserData[i].Clear();
			}
			for (int j = 0; j < _loginVOs.Length; j++)
			{
				_loginVOs[j] = null;
			}
		}

		public NetUserData GetNetUserData(int index)
		{
			if (index < 0 || index >= _netUserData.Length)
			{
				return null;
			}
			return _netUserData[index];
		}

		public UserCourse[] GetUserCourses(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			return ((UserCourse[])((netUserData != null) ? netUserData.CourseList.Clone() : null)) ?? Array.Empty<UserCourse>();
		}

		public UserCharge[] GetUserCharges(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			return ((UserCharge[])((netUserData != null) ? netUserData.ChargeList.Clone() : null)) ?? Array.Empty<UserCharge>();
		}

		public UserMap[] GetUserMaps(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			return ((UserMap[])((netUserData != null) ? netUserData.MapList.Clone() : null)) ?? Array.Empty<UserMap>();
		}

		public Net.VO.Mai2.UserLoginBonus[] GetUserLoginBonuses(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			return ((Net.VO.Mai2.UserLoginBonus[])((netUserData != null) ? netUserData.LoginBonusList.Clone() : null)) ?? Array.Empty<Net.VO.Mai2.UserLoginBonus>();
		}

		public UserCharacter[] GetUserCharacters(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			return ((UserCharacter[])((netUserData != null) ? netUserData.CharacterList.Clone() : null)) ?? Array.Empty<UserCharacter>();
		}

		public UserGhost[] GetUserGhosts(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			return ((UserGhost[])((netUserData != null) ? netUserData.GhostList.Clone() : null)) ?? Array.Empty<UserGhost>();
		}

		public UserRating GetUserRating(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			if (netUserData == null)
			{
				return default(UserRating);
			}
			return netUserData.Rating.Clone();
		}

		public UserActivity GetUserActivity(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			if (netUserData == null)
			{
				return default(UserActivity);
			}
			return netUserData.Activity.Clone();
		}

		public UserRegion[] GetUserRegions(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			return ((UserRegion[])((netUserData != null) ? netUserData.RegionList.Clone() : null)) ?? Array.Empty<UserRegion>();
		}

		public UserRecommendRateMusic[] GetUserRateMusic(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			return ((UserRecommendRateMusic[])((netUserData != null) ? netUserData.RateMusicList.Clone() : null)) ?? Array.Empty<UserRecommendRateMusic>();
		}

		public UserFavoriteItem[] GetUserFavoriteMusic(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			return ((UserFavoriteItem[])((netUserData != null) ? netUserData.FavoriteItemLists[(FavoriteItemKind)0].Clone() : null)) ?? Array.Empty<UserFavoriteItem>();
		}

		public UserScoreRanking[] GetUserScoreRankings(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			return ((UserScoreRanking[])((netUserData != null) ? netUserData.ScoreRanking.Clone() : null)) ?? Array.Empty<UserScoreRanking>();
		}

		public UserFriendSeasonRanking[] GetUserFriendSeasonRankings(int index)
		{
			NetUserData netUserData = GetNetUserData(index);
			return ((UserFriendSeasonRanking[])((netUserData != null) ? netUserData.FriendSeasonRankingList.Clone() : null)) ?? Array.Empty<UserFriendSeasonRanking>();
		}

		public void SetLoginVO(int index, UserLoginResponseVO vo)
		{
			_loginVOs[index] = (UserLoginResponseVO)vo.Clone();
		}

		public UserLoginResponseVO GetLoginVO(int index)
		{
			return _loginVOs[index];
		}

		public ulong GetGuestLogId(int index)
		{
			ulong result = 0uL;
			string text = (index + 1).ToString("0");
			string s = Regex.Replace(AMDaemon.System.KeychipId.ShortValue, "[^0-9]", "");
			int result2 = 0;
			int.TryParse(s, out result2);
			string text2 = (result2 % 100000000).ToString("00000000");
			string text3 = Singleton<GamePlayManager>.Instance.GetGameScore(index, 0).UnixTime.ToString("0000000000");
			ulong.TryParse(text + text2 + text3, out result);
			return result;
		}
	}
}
