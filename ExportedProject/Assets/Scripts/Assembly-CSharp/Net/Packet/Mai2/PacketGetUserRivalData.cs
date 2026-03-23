using System;
using System.Collections.Generic;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserRivalData : Packet
	{
		private readonly Action<UserRivalData[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly List<UserRivalData> _userRivalDatas;

		private readonly UserFavoriteItem[] _rivalIds;

		private int _rivalIdIndex;

		private readonly string _accessToken;

		public PacketGetUserRivalData(ulong userId, UserFavoriteItem[] rivalIds, string accessToken, Action<UserRivalData[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_rivalIds = rivalIds;
			_rivalIdIndex = 0;
			_userRivalDatas = new List<UserRivalData>();
			_accessToken = accessToken;
			if (_rivalIds.Length == 0)
			{
				_onDone(_userRivalDatas.ToArray());
			}
			else
			{
				Create(GetNetQuery(userId, rivalIds[0].id, _accessToken));
			}
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserRivalRequestVO, UserRivalResponseVO> netQuery = base.Query as NetQuery<UserRivalRequestVO, UserRivalResponseVO>;
				_userRivalDatas.Add(netQuery.Response.userRivalData);
				_rivalIdIndex++;
				if (_rivalIdIndex < _rivalIds.Length)
				{
					Create(GetNetQuery(netQuery.Response.userId, _rivalIds[_rivalIdIndex].id, _accessToken));
				}
				else
				{
					_onDone(_userRivalDatas.ToArray());
				}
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

		private NetQuery<UserRivalRequestVO, UserRivalResponseVO> GetNetQuery(ulong userId, ulong rivalId, string accessToken)
		{
			NetQuery<UserRivalRequestVO, UserRivalResponseVO> netQuery = new NetQuery<UserRivalRequestVO, UserRivalResponseVO>("GetUserRivalDataApi", userId, accessToken);
			netQuery.Request.userId = userId;
			netQuery.Request.rivalId = rivalId;
			return netQuery;
		}
	}
}
