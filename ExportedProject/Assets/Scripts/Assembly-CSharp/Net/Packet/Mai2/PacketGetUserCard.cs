using System;
using System.Collections.Generic;
using System.Linq;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserCard : Packet
	{
		private readonly Action<UserCard[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly List<UserCardResponseVO> _responseVOs;

		private readonly string _accessToken;

		public PacketGetUserCard(ulong userId, string accessToken, Action<UserCard[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_responseVOs = new List<UserCardResponseVO>();
			_accessToken = accessToken;
			Create(GetNetQuery(userId, 0, _accessToken));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserCardRequestVO, UserCardResponseVO> netQuery = base.Query as NetQuery<UserCardRequestVO, UserCardResponseVO>;
				SafeNullMember(netQuery.Response);
				_responseVOs.Add(netQuery.Response);
				if (netQuery.Response.nextIndex != 0)
				{
					Create(GetNetQuery(netQuery.Response.userId, netQuery.Response.nextIndex, _accessToken));
					break;
				}
				_onDone(_responseVOs.SelectMany((UserCardResponseVO i) => i.userCardList).ToArray());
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

		private NetQuery<UserCardRequestVO, UserCardResponseVO> GetNetQuery(ulong userId, int nextIndex, string accessToken)
		{
			NetQuery<UserCardRequestVO, UserCardResponseVO> netQuery = new NetQuery<UserCardRequestVO, UserCardResponseVO>("GetUserCardApi", userId, accessToken);
			netQuery.Request.userId = userId;
			netQuery.Request.nextIndex = nextIndex;
			return netQuery;
		}

		private static void SafeNullMember(UserCardResponseVO src)
		{
			if (src.userCardList == null)
			{
				src.userCardList = Array.Empty<UserCard>();
			}
		}
	}
}
