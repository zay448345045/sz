using System;
using AMDaemon;
using AMDaemon.Allnet;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetGameSetting : Packet
	{
		private readonly Action<GameSetting> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetGameSetting(string authData, Action<GameSetting> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<GameSettingRequestVO, GameSettingResponseVO> netQuery = new NetQuery<GameSettingRequestVO, GameSettingResponseVO>("GetGameSettingApi", 0uL, authData);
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
				NetQuery<GameSettingRequestVO, GameSettingResponseVO> netQuery = base.Query as NetQuery<GameSettingRequestVO, GameSettingResponseVO>;
				_onDone(netQuery.Response.gameSetting);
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
