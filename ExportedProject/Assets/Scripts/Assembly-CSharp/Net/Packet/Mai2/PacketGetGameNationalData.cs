using System;
using System.Collections.Generic;
using Manager.Operation;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetGameNationalData : Packet
	{
		private readonly Action<Dictionary<int, MusicNationalData>> _onDone;

		private readonly Action<PacketStatus> _onError;

		private Dictionary<int, MusicNationalData> _nationalDataDictionary;

		private int[] _levelList;

		private readonly string _authData;

		public PacketGetGameNationalData(Dictionary<int, MusicNationalData> nationalDataDictionary, int[] levelList, string authData, Action<Dictionary<int, MusicNationalData>> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_nationalDataDictionary = nationalDataDictionary;
			_levelList = levelList;
			_authData = authData;
			Create(GetNetQuery(0, _levelList, _authData));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<GameNationalDataRequestVO, GameNationalDataResponseVO> netQuery = base.Query as NetQuery<GameNationalDataRequestVO, GameNationalDataResponseVO>;
				if (netQuery == null || netQuery.Response == null)
				{
					Action<PacketStatus> onError2 = _onError;
					if (onError2 != null)
					{
						onError2(PacketStatus.ErrorDecodeResponse);
					}
					break;
				}
				NationalData[] nationalDataList = netQuery.Response.nationalDataList;
				if (nationalDataList != null)
				{
					for (int i = 0; i < nationalDataList.Length; i++)
					{
						NationalData nationalData = nationalDataList[i];
						MusicNationalData value = new MusicNationalData(nationalData.nationalDataDetailList);
						_nationalDataDictionary.Add(nationalData.musicId, value);
					}
				}
				if (netQuery.Response.nextIndex != 0 && nationalDataList != null)
				{
					Create(GetNetQuery(netQuery.Response.nextIndex, _levelList, _authData));
				}
				else
				{
					_onDone(_nationalDataDictionary);
				}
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

		private NetQuery<GameNationalDataRequestVO, GameNationalDataResponseVO> GetNetQuery(int nextIndex, int[] levelList, string accessToken)
		{
			NetQuery<GameNationalDataRequestVO, GameNationalDataResponseVO> netQuery = new NetQuery<GameNationalDataRequestVO, GameNationalDataResponseVO>("GetGameNationalDataApi", 0uL, accessToken);
			netQuery.Request.nextIndex = nextIndex;
			netQuery.Request.levelList = levelList;
			return netQuery;
		}
	}
}
