using System;
using AMDaemon;
using AMDaemon.Allnet;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketCreateToken : Packet
	{
		private readonly Action<CreateTokenResponseVO> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketCreateToken(ulong monitorIndex, string authData, Action<CreateTokenResponseVO> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<CreateTokenRequestVO, CreateTokenResponseVO> netQuery = new NetQuery<CreateTokenRequestVO, CreateTokenResponseVO>("CreateTokenApi", monitorIndex, authData);
			netQuery.Request.userId = monitorIndex;
			netQuery.Request.accessCode = "";
			netQuery.Request.regionId = Auth.RegionCode;
			netQuery.Request.placeId = (int)Auth.LocationId;
			netQuery.Request.clientId = AMDaemon.System.KeychipId.ShortValue;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<CreateTokenRequestVO, CreateTokenResponseVO> netQuery = base.Query as NetQuery<CreateTokenRequestVO, CreateTokenResponseVO>;
				netQuery.Response.Bearer = BearerResponse;
				_onDone(netQuery.Response);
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
