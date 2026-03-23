using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketRemoveToken : Packet
	{
		private readonly Action _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketRemoveToken(ulong userId, string accessToken, Action onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<RemoveTokenRequestVO, RemoveTokenResponseVO> query = new NetQuery<RemoveTokenRequestVO, RemoveTokenResponseVO>("RemoveTokenApi", userId, accessToken);
			Create(query);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				INetQuery query = base.Query;
				_onDone();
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
