using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserFavorite : Packet
	{
		private readonly Action<UserFavorite> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetUserFavorite(ulong userId, int kind, string accessToken, Action<UserFavorite> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserFavoriteRequestVO, UserFavoriteResponseVO> netQuery = new NetQuery<UserFavoriteRequestVO, UserFavoriteResponseVO>("GetUserFavoriteApi", userId, accessToken);
			netQuery.Request.userId = userId;
			netQuery.Request.itemKind = kind;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserFavoriteRequestVO, UserFavoriteResponseVO> netQuery = base.Query as NetQuery<UserFavoriteRequestVO, UserFavoriteResponseVO>;
				SafeNullMember(netQuery.Response);
				_onDone(netQuery.Response.userFavorite);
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

		private static void SafeNullMember(UserFavoriteResponseVO src)
		{
			if (src.userFavorite.itemIdList == null)
			{
				src.userFavorite.itemIdList = Array.Empty<int>();
			}
		}
	}
}
