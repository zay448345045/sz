using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserCircleChallenge : Packet
	{
		private readonly Action<UserCircleChallengeData> _onDone;

		private readonly Action<PacketStatus> _onError;

		private UserCircleChallengeData responseData = new UserCircleChallengeData();

		public PacketGetUserCircleChallenge(ulong userId, long circleId, string accessToken, Action<UserCircleChallengeData> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserCircleChallengeRequestVO, UserCircleChallengeResponseVO> netQuery = new NetQuery<UserCircleChallengeRequestVO, UserCircleChallengeResponseVO>("GetUserCircleChallengeApi", userId, accessToken);
			netQuery.Request.userId = (long)userId;
			netQuery.Request.circleId = circleId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserCircleChallengeRequestVO, UserCircleChallengeResponseVO> netQuery = base.Query as NetQuery<UserCircleChallengeRequestVO, UserCircleChallengeResponseVO>;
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

		private void SetResponseData(UserCircleChallengeResponseVO src)
		{
			responseData.userCircleChallenge = src.userCircleChallenge;
			responseData.circleCircleChallenge = src.circleCircleChallenge;
			responseData.achievement = src.achievement;
		}
	}
}
