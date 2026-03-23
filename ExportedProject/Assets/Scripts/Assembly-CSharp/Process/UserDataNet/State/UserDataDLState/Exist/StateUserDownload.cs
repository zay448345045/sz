using System;
using System.Collections.Generic;
using MAI2.Util;
using MAI2System;
using Manager;
using Manager.MaiStudio;
using Net.Packet.Helper;
using Net.Packet.Mai2;
using Net.VO.Mai2;
using UnityEngine;
using Util;

namespace Process.UserDataNet.State.UserDataDLState.Exist
{
	public class StateUserDownload : ProcessState<UserDataDLProcess>
	{
		protected Queue<Action> _actions;

		protected int _index;

		protected ulong _userId;

		protected NetUserData _dst;

		protected int _rivalIdIndex;

		protected string _accessCode;

		protected string _accessToken;

		public override void Init(params object[] args)
		{
			_index = (int)args[0];
			_userId = Singleton<UserDataManager>.Instance.GetUserData(_index).Detail.UserID;
			_dst = Singleton<NetDataManager>.Instance.GetNetUserData(_index);
			_accessCode = Singleton<UserDataManager>.Instance.GetUserData(_index).Detail.AccessCode;
			_accessToken = Singleton<OperationManager>.Instance.GetAccessToken(_index);
			if (_actions == null)
			{
				_actions = new Queue<Action>();
			}
			if (!Process._isFriendRegist)
			{
				Init();
			}
			else
			{
				InitFriendRegist();
			}
			_actions.Enqueue(GotoNextState);
			_actions.Dequeue()();
		}

		private void Init()
		{
			_actions.Enqueue(GetUserData);
			_actions.Enqueue(GetUserCard);
			_actions.Enqueue(GetUserCharacter);
			_actions.Enqueue(GetUserItemPlate);
			_actions.Enqueue(GetUserItemTitle);
			_actions.Enqueue(GetUserItemPartner);
			_actions.Enqueue(GetUserItemIcon);
			_actions.Enqueue(GetUserPresent);
			_actions.Enqueue(GetUserItemFrame);
			_actions.Enqueue(GetUserItemTicket);
			_actions.Enqueue(GetUserMusicUnlock);
			_actions.Enqueue(GetUserMusicUnlockMaster);
			_actions.Enqueue(GetUserMusicUnlockReMaster);
			_actions.Enqueue(GetUserMusicUnlockStrong);
			_actions.Enqueue(GetUserCourse);
			_actions.Enqueue(GetUserCharge);
			_actions.Enqueue(GetUserFavoriteIcon);
			_actions.Enqueue(GetUserFavoritePlate);
			_actions.Enqueue(GetUserFavoriteTitle);
			_actions.Enqueue(GetUserFavoriteChara);
			_actions.Enqueue(GetUserFavoriteFrame);
			_actions.Enqueue(GetUserGhost);
			_actions.Enqueue(GetUserMap);
			_actions.Enqueue(GetUserLoginBonus);
			_actions.Enqueue(GetUserRegion);
			_actions.Enqueue(GetUserRecommendRateMusic);
			_actions.Enqueue(GetUserOption);
			_actions.Enqueue(GetUserExtend);
			_actions.Enqueue(GetUserRating);
			_actions.Enqueue(GetUserMusic);
			_actions.Enqueue(GetUserPortrait);
			_actions.Enqueue(GetUserActivity);
			_actions.Enqueue(GetUserFriendSeasonRanking);
			_actions.Enqueue(GetUserRival);
			_actions.Enqueue(GetUserRivalData);
			_actions.Enqueue(GetUserRivalMusic);
			_actions.Enqueue(GetUserFavoriteMusic);
			_actions.Enqueue(GetUserMission);
			_actions.Enqueue(GetUserFriendBonus);
			_actions.Enqueue(GetUserPartnerCloseness);
			_actions.Enqueue(GetUserIntimateItem);
			_actions.Enqueue(GetUserShopStock);
			_actions.Enqueue(GetUserCircleData);
			_actions.Enqueue(GetUserCirclePointRanking);
			_actions.Enqueue(GetUserCirclePointData);
			_actions.Enqueue(GetUserFesta);
			_actions.Enqueue(GetUserCircleChallenge);
			if (Singleton<ScoreRankingManager>.Instance.ScoreRankings.Count != 0)
			{
				_actions.Enqueue(GetUserScoreRanking);
			}
		}

		private void InitFriendRegist()
		{
			_actions.Enqueue(GetUserRival);
			_actions.Enqueue(GetUserRivalData);
			_actions.Enqueue(GetUserRivalMusic);
		}

		private void GetUserData()
		{
			PacketHelper.StartPacket(new PacketGetUserData(_userId, _accessToken, delegate(UserDetail data, int banState)
			{
				_dst.Detail = data;
				_dst.Detail.accessCode = _accessCode;
				_dst.Detail.banState = banState;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserCard()
		{
			PacketHelper.StartPacket(new PacketGetUserCard(_userId, _accessToken, delegate(UserCard[] data)
			{
				_dst.CardList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserCharacter()
		{
			if (Singleton<SystemConfig>.Instance.config.IsAllPass)
			{
				List<UserCard> list = new List<UserCard>();
				DateTime today = DateTime.Today;
				foreach (KeyValuePair<int, CardData> card in Singleton<DataManager>.Instance.GetCards())
				{
					list.Add(new UserCard
					{
						cardId = card.Value.GetID(),
						cardTypeId = card.Value.type.id,
						charaId = card.Value.chara.id,
						mapId = 0,
						startDate = today.ToString("yyyy-MM-dd HH:mm:ss.f"),
						endDate = today.AddDays(15.0).ToString("yyyy-MM-dd HH:mm:ss.f")
					});
				}
				_dst.CardList = list.ToArray();
				_actions.Dequeue()();
			}
			else
			{
				PacketHelper.StartPacket(new PacketGetUserCharacter(_userId, _accessToken, delegate(UserCharacter[] data)
				{
					_dst.CharacterList = data;
					_actions.Dequeue()();
				}, Process.OnError));
			}
		}

		protected void GetUserItemPlate()
		{
			GetUserItem(ItemKind.Plate);
		}

		protected void GetUserItemTitle()
		{
			GetUserItem(ItemKind.Title);
		}

		protected void GetUserItemIcon()
		{
			GetUserItem(ItemKind.Icon);
		}

		private void GetUserItemPartner()
		{
			GetUserItem(ItemKind.Partner);
		}

		private void GetUserPresent()
		{
			GetUserItem(ItemKind.Present);
		}

		private void GetUserItemFrame()
		{
			GetUserItem(ItemKind.Frame);
		}

		private void GetUserItemTicket()
		{
			GetUserItem(ItemKind.Ticket);
		}

		private void GetUserMusicUnlock()
		{
			GetUserItem(ItemKind.Music);
		}

		private void GetUserMusicUnlockMaster()
		{
			GetUserItem(ItemKind.MusicMas);
		}

		private void GetUserMusicUnlockReMaster()
		{
			GetUserItem(ItemKind.MusicRem);
		}

		private void GetUserMusicUnlockStrong()
		{
			GetUserItem(ItemKind.MusicSrg);
		}

		private void GetUserIntimateItem()
		{
			GetUserItem(ItemKind.IntimateItem);
		}

		private void GetUserItem(ItemKind kind)
		{
			PacketHelper.StartPacket(new PacketGetUserItem(_userId, (long)kind, _accessToken, delegate(UserItem[] data)
			{
				_dst.ItemLists[kind] = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserFavoriteIcon()
		{
			PacketHelper.StartPacket(new PacketGetUserFavorite(_userId, 3, _accessToken, delegate(UserFavorite data)
			{
				_dst.FavoriteList[(ItemKind)data.itemKind] = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserFavoritePlate()
		{
			PacketHelper.StartPacket(new PacketGetUserFavorite(_userId, 1, _accessToken, delegate(UserFavorite data)
			{
				_dst.FavoriteList[(ItemKind)data.itemKind] = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserFavoriteTitle()
		{
			PacketHelper.StartPacket(new PacketGetUserFavorite(_userId, 2, _accessToken, delegate(UserFavorite data)
			{
				_dst.FavoriteList[(ItemKind)data.itemKind] = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserFavoriteChara()
		{
			PacketHelper.StartPacket(new PacketGetUserFavorite(_userId, 10, _accessToken, delegate(UserFavorite data)
			{
				_dst.FavoriteList[(ItemKind)data.itemKind] = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserFavoriteFrame()
		{
			PacketHelper.StartPacket(new PacketGetUserFavorite(_userId, 11, _accessToken, delegate(UserFavorite data)
			{
				_dst.FavoriteList[(ItemKind)data.itemKind] = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserGhost()
		{
			PacketHelper.StartPacket(new PacketGetUserGhost(_userId, _accessToken, delegate(UserGhost[] data)
			{
				_dst.GhostList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserMap()
		{
			PacketHelper.StartPacket(new PacketGetUserMap(_userId, _accessToken, delegate(UserMap[] data)
			{
				_dst.MapList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserLoginBonus()
		{
			PacketHelper.StartPacket(new PacketGetUserLoginBonus(_userId, _accessToken, delegate(Net.VO.Mai2.UserLoginBonus[] data)
			{
				_dst.LoginBonusList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserRegion()
		{
			PacketHelper.StartPacket(new PacketGetUserRegion(_userId, _accessToken, delegate(UserRegion[] data)
			{
				_dst.RegionList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserRecommendRateMusic()
		{
			PacketHelper.StartPacket(new PacketGetUserRecommendRateMusic(_userId, _accessToken, delegate(UserRecommendRateMusic[] data)
			{
				_dst.RateMusicList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserOption()
		{
			PacketHelper.StartPacket(new PacketGetUserOption(_userId, _accessToken, delegate(UserOption data)
			{
				_dst.Option = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserExtend()
		{
			PacketHelper.StartPacket(new PacketGetUserExtend(_userId, _accessToken, delegate(UserExtend data)
			{
				_dst.Extend = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserScoreRanking()
		{
			PacketHelper.StartPacket(new PacketGetUserScoreRanking(_userId, _accessToken, delegate(UserScoreRanking[] data)
			{
				_dst.ScoreRanking = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		protected void GetUserFriendSeasonRanking()
		{
			PacketHelper.StartPacket(new PacketGetUserFriendSeasonRanking(_userId, _accessToken, delegate(UserFriendSeasonRanking[] data)
			{
				_dst.FriendSeasonRankingList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserRating()
		{
			PacketHelper.StartPacket(new PacketGetUserRating(_userId, _accessToken, delegate(UserRating data)
			{
				_dst.Rating = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		protected void GetUserMusic()
		{
			PacketHelper.StartPacket(new PacketGetUserMusic(_userId, _accessToken, delegate(UserMusicDetail[] data)
			{
				_dst.MusicDetailList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		protected void GetUserCourse()
		{
			PacketHelper.StartPacket(new PacketGetUserCourse(_userId, _accessToken, delegate(UserCourse[] data)
			{
				_dst.CourseList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		protected void GetUserCharge()
		{
			PacketHelper.StartPacket(new PacketGetUserCharge(_userId, _accessToken, delegate(UserCharge[] data)
			{
				_dst.ChargeList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserPortrait()
		{
			PacketHelper.StartPacket(new PacketGetUserPortrait(_userId, _accessToken, delegate(UserPortrait[] _, byte[] bytes)
			{
				if (bytes.Length != 0)
				{
					Texture2D texture2D = new Texture2D(256, 256);
					texture2D.LoadImage(bytes);
					GameManager.FaceIconTexture[_index] = texture2D;
				}
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserActivity()
		{
			PacketHelper.StartPacket(new PacketGetUserActivity(_userId, _accessToken, delegate(UserActivity data)
			{
				_dst.Activity = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserRival()
		{
			GetUserFavoriteItem(FavoriteItemKind.RivalScore, false);
		}

		private void GetUserFavoriteItem(FavoriteItemKind kind, bool isAllFavoriteItem)
		{
			PacketHelper.StartPacket(new PacketGetUserFavoriteItem(_userId, (int)kind, isAllFavoriteItem, _accessToken, delegate(UserFavoriteItem[] data)
			{
				_dst.FavoriteItemLists[kind] = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserRivalData()
		{
			if (_dst.FavoriteItemLists[FavoriteItemKind.RivalScore].Length == 0)
			{
				_actions.Dequeue()();
				return;
			}
			PacketHelper.StartPacket(new PacketGetUserRivalData(_userId, _dst.FavoriteItemLists[FavoriteItemKind.RivalScore], _accessToken, delegate(UserRivalData[] data)
			{
				_dst.UserRivalDataList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserRivalMusic()
		{
			if (_dst.FavoriteItemLists[FavoriteItemKind.RivalScore].Length == 0)
			{
				_actions.Dequeue()();
				return;
			}
			PacketHelper.StartPacket(new PacketGetUserRivalMusic(_userId, _dst.UserRivalDataList, _accessToken, delegate(Dictionary<ulong, UserRivalMusic[]> data)
			{
				_dst.UserRivalMusicLists = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserFavoriteMusic()
		{
			PacketHelper.StartPacket(new PacketGetUserFavoriteItem(_userId, 1, false, _accessToken, delegate(UserFavoriteItem[] data)
			{
				_dst.FavoriteItemLists[FavoriteItemKind.FavoriteMusic] = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserMission()
		{
			PacketHelper.StartPacket(new PacketGetUserMissionData(_userId, _accessToken, delegate(UserMissionResponseData data)
			{
				_dst.WeeklyData = data.userWeeklyData;
				_dst.MissionList = data.userMissionDataList;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserFriendBonus()
		{
			PacketHelper.StartPacket(new PacketGetUserFriendBonus(_userId, _accessToken, delegate(UserFriendBonus data)
			{
				_dst.FriendBonusData = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserPartnerCloseness()
		{
			PacketHelper.StartPacket(new PacketGetUserPartnerCloseness(_userId, _accessToken, delegate(UserIntimate[] data)
			{
				_dst.UserPartnerClosenessDataList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserShopStock()
		{
			Safe.ReadonlySortedDictionary<int, ShopItemData> shopItems = Singleton<DataManager>.Instance.GetShopItems();
			List<long> list = new List<long>();
			foreach (KeyValuePair<int, ShopItemData> item in shopItems)
			{
				list.Add(item.Value.name.id);
			}
			PacketHelper.StartPacket(new PacketGetUserShopStock(_userId, list, _accessToken, delegate(UserShopStock[] data)
			{
				_dst.UserShopStockDataList = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserCircleData()
		{
			PacketHelper.StartPacket(new PacketGetUserCircleData(_userId, _accessToken, delegate(UserCircleDataResult data)
			{
				_dst.CircleDataResult = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserCirclePointRanking()
		{
			PacketHelper.StartPacket(new PacketGetUserCirclePointRanking(_userId, _dst.CircleDataResult.circleId, _accessToken, delegate(UserCirclePointRankingResult data)
			{
				_dst.CirclePointRankingResult = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserCirclePointData()
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_index);
			long circleId = _dst.CircleDataResult.circleId;
			userData.userCircleDataResult.circleId = _dst.CircleDataResult.circleId;
			if (userData.IsJoinProvisionalCircle())
			{
				circleId = Singleton<OperationManager>.Instance.GetPlaceCircle().circleId;
				userData.userCircleDataResult.circleId = 0L;
			}
			PacketHelper.StartPacket(new PacketGetUserCirclePointData(_userId, circleId, _accessToken, delegate(UserCirclePointDataResult data)
			{
				_dst.CirclePointDataResult = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserFesta()
		{
			PacketHelper.StartPacket(new PacketGetUserFesta(_userId, _accessToken, delegate(UserFestaResponseData data)
			{
				_dst.FestaResponseData = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void GetUserCircleChallenge()
		{
			PacketHelper.StartPacket(new PacketGetUserCircleChallenge(_userId, _dst.CircleDataResult.circleId, _accessToken, delegate(UserCircleChallengeData data)
			{
				_dst.CircleChallengeData = data;
				_actions.Dequeue()();
			}, Process.OnError));
		}

		protected void GotoNextState()
		{
			_dst.UserId = _userId;
			Context.NextState(_index);
		}
	}
}
