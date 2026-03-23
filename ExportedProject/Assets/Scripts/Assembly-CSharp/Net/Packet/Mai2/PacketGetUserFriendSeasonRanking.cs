using System;
using System.Collections.Generic;
using System.Linq;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserFriendSeasonRanking : Packet
	{
		private readonly Action<UserFriendSeasonRanking[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly List<UserFriendSeasonRankingResponseVO> _responseVOs;

		private readonly string _accessToken;

		public PacketGetUserFriendSeasonRanking(ulong userId, string accessToken, Action<UserFriendSeasonRanking[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_responseVOs = new List<UserFriendSeasonRankingResponseVO>();
			_accessToken = accessToken;
			Create(GetNetQuery(userId, 0L, _accessToken));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserFriendSeasonRankingRequestVO, UserFriendSeasonRankingResponseVO> netQuery = base.Query as NetQuery<UserFriendSeasonRankingRequestVO, UserFriendSeasonRankingResponseVO>;
				SafeNullMember(netQuery.Response);
				_responseVOs.Add(netQuery.Response);
				if (netQuery.Response.nextIndex != 0L)
				{
					Create(GetNetQuery(netQuery.Response.userId, netQuery.Response.nextIndex, _accessToken));
					break;
				}
				_onDone(_responseVOs.SelectMany((UserFriendSeasonRankingResponseVO i) => i.userFriendSeasonRankingList).ToArray());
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

		private NetQuery<UserFriendSeasonRankingRequestVO, UserFriendSeasonRankingResponseVO> GetNetQuery(ulong userId, long nextIndex, string accessToken)
		{
			NetQuery<UserFriendSeasonRankingRequestVO, UserFriendSeasonRankingResponseVO> netQuery = new NetQuery<UserFriendSeasonRankingRequestVO, UserFriendSeasonRankingResponseVO>("GetUserFriendSeasonRankingApi", userId, accessToken);
			netQuery.Request.userId = userId;
			netQuery.Request.nextIndex = nextIndex;
			return netQuery;
		}

		private static void SafeNullMember(UserFriendSeasonRankingResponseVO src)
		{
			if (src.userFriendSeasonRankingList == null)
			{
				src.userFriendSeasonRankingList = Array.Empty<UserFriendSeasonRanking>();
			}
		}
	}
}
