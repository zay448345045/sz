using System;
using AMDaemon.Allnet;
using MAI2.Util;
using Manager;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketUpsertUserAll : Packet
	{
		private readonly Action<int> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketUpsertUserAll(int index, UserData src, string accessToken, Action<int> onDone, Action<PacketStatus> onError = null)
			: this(index, UserID.IsGuest(src.Detail.UserID) ? UserID.GuestID(Auth.LocationId) : src.Detail.UserID, ToUserAll(index, src), accessToken, onDone, onError)
		{
		}

		public PacketUpsertUserAll(int index, ulong userId, UserAll src, string accessToken, Action<int> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserAllRequestVO, UpsertResponseVO> netQuery = new NetQuery<UserAllRequestVO, UpsertResponseVO>("UpsertUserAllApi", userId, accessToken);
			netQuery.Request.userId = userId;
			UserAllRequestVO request = netQuery.Request;
			UserLoginResponseVO loginVO = Singleton<NetDataManager>.Instance.GetLoginVO(index);
			request.playlogId = ((loginVO != null) ? loginVO.loginId : Singleton<NetDataManager>.Instance.GetGuestLogId(index));
			netQuery.Request.isEventMode = GameManager.IsEventMode;
			netQuery.Request.isFreePlay = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsFreePlay();
			netQuery.Request.upsertUserAll = src;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserAllRequestVO, UpsertResponseVO> netQuery = base.Query as NetQuery<UserAllRequestVO, UpsertResponseVO>;
				_onDone(netQuery.Response.returnCode);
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

		private static UserAll ToUserAll(int index, UserData src)
		{
			UserAll dst = new UserAll();
			src.ExportUserAll(index, ref dst);
			return dst;
		}
	}
}
