using System;
using System.Collections.Generic;
using System.Linq;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserMap : Packet
	{
		private readonly Action<UserMap[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly List<UserMapResponseVO> _responseVOs;

		private readonly string _accessToken;

		public PacketGetUserMap(ulong userId, string accessToken, Action<UserMap[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_responseVOs = new List<UserMapResponseVO>();
			_accessToken = accessToken;
			Create(GetNetQuery(userId, 0L, _accessToken));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserMapRequestVO, UserMapResponseVO> netQuery = base.Query as NetQuery<UserMapRequestVO, UserMapResponseVO>;
				SafeNullMember(netQuery.Response);
				_responseVOs.Add(netQuery.Response);
				if (netQuery.Response.nextIndex != 0L)
				{
					Create(GetNetQuery(netQuery.Response.userId, netQuery.Response.nextIndex, _accessToken));
					break;
				}
				_onDone(_responseVOs.SelectMany((UserMapResponseVO i) => i.userMapList).ToArray());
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

		private NetQuery<UserMapRequestVO, UserMapResponseVO> GetNetQuery(ulong userId, long nextIndex, string accessToken)
		{
			NetQuery<UserMapRequestVO, UserMapResponseVO> netQuery = new NetQuery<UserMapRequestVO, UserMapResponseVO>("GetUserMapApi", userId, accessToken);
			netQuery.Request.userId = userId;
			netQuery.Request.nextIndex = nextIndex;
			return netQuery;
		}

		private static void SafeNullMember(UserMapResponseVO src)
		{
			if (src.userMapList == null)
			{
				src.userMapList = Array.Empty<UserMap>();
			}
		}
	}
}
