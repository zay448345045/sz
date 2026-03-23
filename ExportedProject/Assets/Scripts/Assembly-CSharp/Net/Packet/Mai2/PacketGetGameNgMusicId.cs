using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetGameNgMusicId : Packet
	{
		private readonly Action<GameNgMusicIdResponseVO> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly GameNgMusicIdResponseVO _responseData = new GameNgMusicIdResponseVO();

		public PacketGetGameNgMusicId(string authData, Action<GameNgMusicIdResponseVO> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<GameNgMusicIdRequestVO, GameNgMusicIdResponseVO> query = new NetQuery<GameNgMusicIdRequestVO, GameNgMusicIdResponseVO>("GetGameNgMusicIdApi", 0uL, authData);
			Create(query);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<GameNgMusicIdRequestVO, GameNgMusicIdResponseVO> netQuery = base.Query as NetQuery<GameNgMusicIdRequestVO, GameNgMusicIdResponseVO>;
				SetResponseData(netQuery.Response);
				_onDone(_responseData);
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

		private void SetResponseData(GameNgMusicIdResponseVO responseData)
		{
			_responseData.length = responseData.length;
			_responseData.musicIdList = responseData.musicIdList ?? Array.Empty<int>();
			_responseData.ngMusicDataList = responseData.ngMusicDataList ?? Array.Empty<NgMusicData>();
		}
	}
}
