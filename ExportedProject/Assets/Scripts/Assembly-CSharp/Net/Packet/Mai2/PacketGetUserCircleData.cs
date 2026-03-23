using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserCircleData : Packet
	{
		private readonly Action<UserCircleDataResult> _onDone;

		private readonly Action<PacketStatus> _onError;

		private UserCircleDataResult responseData;

		public PacketGetUserCircleData(ulong userId, string accessToken, Action<UserCircleDataResult> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserCircleDataRequestVO, UserCircleDataResponseVO> netQuery = new NetQuery<UserCircleDataRequestVO, UserCircleDataResponseVO>("GetUserCircleDataApi", userId, accessToken);
			netQuery.Request.userId = userId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserCircleDataRequestVO, UserCircleDataResponseVO> netQuery = base.Query as NetQuery<UserCircleDataRequestVO, UserCircleDataResponseVO>;
				SetResponseData(netQuery.Response);
				_onDone(responseData);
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

		private void SetResponseData(UserCircleDataResponseVO src)
		{
			responseData.circleId = src.circleId;
			responseData.circleName = src.circleName;
			responseData.isPlace = src.isPlace;
			responseData.circleClass = src.circleClass;
			responseData.lastLoginDate = src.lastLoginDate;
			responseData.circlePointRankingList = src.circlePointRankingList;
			if (responseData.circlePointRankingList == null)
			{
				responseData.circlePointRankingList = Array.Empty<CirclePointRanking>();
			}
		}
	}
}
