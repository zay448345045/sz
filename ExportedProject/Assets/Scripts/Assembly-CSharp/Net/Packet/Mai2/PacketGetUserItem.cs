using System;
using System.Collections.Generic;
using System.Linq;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserItem : Packet
	{
		private readonly Action<UserItem[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly List<UserItemResponseVO> _responseVOs;

		private readonly string _accessToken;

		public PacketGetUserItem(ulong userId, long itemId, string accessToken, Action<UserItem[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_responseVOs = new List<UserItemResponseVO>();
			_accessToken = accessToken;
			Create(GetNetQuery(userId, itemId * 10000000000L, _accessToken));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserItemRequestVO, UserItemResponseVO> netQuery = base.Query as NetQuery<UserItemRequestVO, UserItemResponseVO>;
				SafeNullMember(netQuery.Response);
				_responseVOs.Add(netQuery.Response);
				if (netQuery.Response.nextIndex != 0L)
				{
					Create(GetNetQuery(netQuery.Response.userId, netQuery.Response.nextIndex, _accessToken));
					break;
				}
				_onDone(_responseVOs.SelectMany((UserItemResponseVO i) => i.userItemList).ToArray());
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

		private NetQuery<UserItemRequestVO, UserItemResponseVO> GetNetQuery(ulong userId, long nextIndex, string accessToken)
		{
			NetQuery<UserItemRequestVO, UserItemResponseVO> netQuery = new NetQuery<UserItemRequestVO, UserItemResponseVO>("GetUserItemApi", userId, accessToken);
			netQuery.Request.userId = userId;
			netQuery.Request.nextIndex = nextIndex;
			return netQuery;
		}

		private static void SafeNullMember(UserItemResponseVO src)
		{
			if (src.userItemList == null)
			{
				src.userItemList = Array.Empty<UserItem>();
			}
		}
	}
}
