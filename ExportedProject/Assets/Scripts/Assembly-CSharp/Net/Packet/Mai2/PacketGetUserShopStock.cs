using System;
using System.Collections.Generic;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserShopStock : Packet
	{
		private readonly Action<UserShopStock[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetUserShopStock(ulong userId, List<long> shopItemIdList, string accessToken, Action<UserShopStock[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserShopStockRequestVO, UserShopStockResponseVO> netQuery = new NetQuery<UserShopStockRequestVO, UserShopStockResponseVO>("GetUserShopStockApi", userId, accessToken);
			netQuery.Request.userId = userId;
			netQuery.Request.shopItemIdList = shopItemIdList;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserShopStockRequestVO, UserShopStockResponseVO> netQuery = base.Query as NetQuery<UserShopStockRequestVO, UserShopStockResponseVO>;
				_onDone(netQuery.Response.userShopStockList ?? Array.Empty<UserShopStock>());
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
	}
}
