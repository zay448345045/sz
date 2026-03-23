using System;
using System.Collections.Generic;
using AMDaemon.Allnet;
using MAI2.Util;
using MAI2System;
using Manager;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserNewItem : Packet
	{
		private readonly Action<UserItem> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly string _accessToken;

		public PacketGetUserNewItem(int index, UserData src, int maxTrackNo, string accessToken, Action<UserItem> onDone, Action<PacketStatus> onError = null)
			: this(UserID.IsGuest(src.Detail.UserID) ? UserID.GuestID(Auth.LocationId) : src.Detail.UserID, Convert(index, src, maxTrackNo), accessToken, onDone, onError)
		{
		}

		public PacketGetUserNewItem(ulong userId, List<UserPlaylog> userPlaylogList, string accessToken, Action<UserItem> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			VersionNo versionNo = Singleton<SystemConfig>.Instance.config.romVersionInfo.versionNo;
			_accessToken = accessToken;
			Create(GetNetQuery(userId, (int)versionNo.versionCode, userPlaylogList, _accessToken));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				UserItem obj = SafeNullMember((base.Query as NetQuery<UserNewItemRequestVO, UserNewItemResponseVO>).Response);
				_onDone(obj);
				break;
			}
			case PacketState.Error:
			{
				Action<PacketStatus> onError = _onError;
				if (onError != null)
				{
					onError(base.Status);
				}
				break;
			}
			}
			return base.State;
		}

		private NetQuery<UserNewItemRequestVO, UserNewItemResponseVO> GetNetQuery(ulong userId, int romVersion, List<UserPlaylog> userPlaylogList, string accessToken)
		{
			NetQuery<UserNewItemRequestVO, UserNewItemResponseVO> netQuery = new NetQuery<UserNewItemRequestVO, UserNewItemResponseVO>("GetUserNewItemApi", userId, accessToken);
			netQuery.Request.userId = userId;
			netQuery.Request.version = romVersion;
			netQuery.Request.userPlaylogList = userPlaylogList.ToArray();
			return netQuery;
		}

		private static UserItem SafeNullMember(UserNewItemResponseVO src)
		{
			return new UserItem
			{
				itemKind = src.itemKind,
				itemId = src.itemId,
				stock = 1,
				isValid = true
			};
		}

		private static List<UserPlaylog> Convert(int index, UserData src, int maxTrackNo)
		{
			List<UserPlaylog> list = new List<UserPlaylog>();
			for (int i = 0; i < maxTrackNo; i++)
			{
				list.Add(src.ExportUserPlaylog(index, i));
			}
			return list;
		}
	}
}
