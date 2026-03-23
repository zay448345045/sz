using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserFriendBonus : Packet
	{
		private readonly Action<UserFriendBonus> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly string _accessToken;

		public PacketGetUserFriendBonus(ulong userId, string accessToken, Action<UserFriendBonus> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_accessToken = accessToken;
			Create(GetNetQuery(userId, _accessToken));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserFriendBonusRequestVO, UserFriendBonusResponseVO> netQuery = base.Query as NetQuery<UserFriendBonusRequestVO, UserFriendBonusResponseVO>;
				UserFriendBonus obj = CreateFriendBonus(netQuery.Response);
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

		private NetQuery<UserFriendBonusRequestVO, UserFriendBonusResponseVO> GetNetQuery(ulong userId, string accessToken)
		{
			NetQuery<UserFriendBonusRequestVO, UserFriendBonusResponseVO> netQuery = new NetQuery<UserFriendBonusRequestVO, UserFriendBonusResponseVO>("GetUserFriendBonusApi", userId, accessToken);
			netQuery.Request.userId = userId;
			return netQuery;
		}

		private UserFriendBonus CreateFriendBonus(UserFriendBonusResponseVO response)
		{
			return new UserFriendBonus
			{
				returnCode = response.returnCode,
				getMiles = response.getMiles
			};
		}
	}
}
