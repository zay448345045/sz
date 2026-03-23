using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserMissionData : Packet
	{
		private readonly Action<UserMissionResponseData> _onDone;

		private readonly Action<PacketStatus> _onError;

		private UserMissionResponseData responseData;

		public PacketGetUserMissionData(ulong userId, string accessToken, Action<UserMissionResponseData> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserMissionRequestVO, UserMissionResponseVO> netQuery = new NetQuery<UserMissionRequestVO, UserMissionResponseVO>("GetUserMissionDataApi", userId, accessToken);
			netQuery.Request.userId = userId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserMissionRequestVO, UserMissionResponseVO> netQuery = base.Query as NetQuery<UserMissionRequestVO, UserMissionResponseVO>;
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

		private void SetResponseData(UserMissionResponseVO src)
		{
			responseData.userWeeklyData = src.userWeeklyData;
			responseData.userMissionDataList = src.userMissionDataList;
			if (responseData.userMissionDataList == null)
			{
				responseData.userMissionDataList = Array.Empty<UserMissionData>();
			}
		}
	}
}
