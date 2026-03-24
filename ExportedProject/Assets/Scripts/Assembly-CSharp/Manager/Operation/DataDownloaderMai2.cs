using System.Collections.Generic;
// using System.Runtime.CompilerServices;
using MAI2.Util;
using Net.Packet;
using Net.Packet.Mai2;
using Net.VO.Mai2;

namespace Manager.Operation
{
	public class DataDownloaderMai2 : DataDownloader
	{
		private enum PacketType
		{
			GameSetting = 0,
			GameRanking = 1,
			GameEvent = 2,
			GameTournamentInfo = 3,
			GameCharge = 4,
			GameNgMusicId = 5,
			GameWeeklyData = 6,
			GameMusicScore = 7,
			GameFesta = 8,
			PlaceCircle = 9,
			GameNationalData = 10
		}

		private Packet _current;

		private readonly Queue<PacketType> _queue = new Queue<PacketType>();

		// [CompilerGenerated]
		private readonly OperationData _003COperationData_003Ek__BackingField = new OperationData();

		public OperationData OperationData
		{
			// [CompilerGenerated]
			get
			{
				return _003COperationData_003Ek__BackingField;
			}
		}

		protected override void InitPacketList(bool isNetworkTest, bool isSpecialDownload = false)
		{
			if (_current == null)
			{
				_queue.Clear();
				if (isNetworkTest)
				{
					_queue.Enqueue(PacketType.GameSetting);
				}
				else if (!base.WasDownloadSuccessOnce)
				{
					_queue.Enqueue(PacketType.GameSetting);
					_queue.Enqueue(PacketType.GameRanking);
					_queue.Enqueue(PacketType.GameEvent);
					_queue.Enqueue(PacketType.GameTournamentInfo);
					_queue.Enqueue(PacketType.GameCharge);
					_queue.Enqueue(PacketType.GameNgMusicId);
					_queue.Enqueue(PacketType.GameWeeklyData);
					_queue.Enqueue(PacketType.GameFesta);
					_queue.Enqueue(PacketType.PlaceCircle);
					_queue.Enqueue(PacketType.GameNationalData);
				}
				else if (isSpecialDownload)
				{
					_queue.Enqueue(PacketType.GameMusicScore);
				}
				else
				{
					_queue.Enqueue(PacketType.GameSetting);
					_queue.Enqueue(PacketType.GameEvent);
					_queue.Enqueue(PacketType.GameTournamentInfo);
					_queue.Enqueue(PacketType.GameCharge);
					_queue.Enqueue(PacketType.GameNgMusicId);
					_queue.Enqueue(PacketType.GameWeeklyData);
					_queue.Enqueue(PacketType.GameMusicScore);
					_queue.Enqueue(PacketType.GameFesta);
					_queue.Enqueue(PacketType.PlaceCircle);
				}
				_current = CreatePacket(_queue.Dequeue());
			}
		}

		protected override PacketState ProcPacket()
		{
			Packet current = _current;
			if (current == null)
			{
				return PacketState.Done;
			}
			return current.Proc();
		}

		protected override bool NextPacket()
		{
			if (_queue.Count > 0)
			{
				_current = CreatePacket(_queue.Dequeue());
				return true;
			}
			OperationData.IsUpdate = true;
			_current = null;
			return false;
		}

		protected override void EndPacket()
		{
			_current = null;
		}

		private Packet CreatePacket(PacketType type)
		{
			switch (type)
			{
			case PacketType.GameSetting:
				return new PacketGetGameSetting(Singleton<OperationManager>.Instance.GetAuthData(), delegate(GameSetting data)
				{
					OperationData.GameSetting = data;
				});
			case PacketType.GameRanking:
				return new PacketGetGameRanking(1, Singleton<OperationManager>.Instance.GetAuthData(), delegate(GameRanking[] data)
				{
					OperationData.GameRankings = data;
				});
			case PacketType.GameEvent:
				return new PacketGetGameEvent(Singleton<OperationManager>.Instance.GetAuthData(), delegate(GameEvent[] data)
				{
					OperationData.GameEvents = data;
				});
			case PacketType.GameTournamentInfo:
				return new PacketGetGameTournamentInfo(Singleton<OperationManager>.Instance.GetAuthData(), delegate(GameTournamentInfo[] data)
				{
					OperationData.GameTournamentInfos = data;
				});
			case PacketType.GameCharge:
				return new PacketGetGameCharge(Singleton<OperationManager>.Instance.GetAuthData(), delegate(GameCharge[] data)
				{
					OperationData.GameCharges = data;
				});
			case PacketType.GameNgMusicId:
				return new PacketGetGameNgMusicId(Singleton<OperationManager>.Instance.GetAuthData(), delegate(GameNgMusicIdResponseVO data)
				{
					OperationData.GameNgMusicIds = data.musicIdList;
					OperationData.GameNgMusicDatas = data.ngMusicDataList;
				});
			case PacketType.GameWeeklyData:
				return new PacketGetGameWeeklyData(Singleton<OperationManager>.Instance.GetAuthData(), delegate(GameWeeklyData data)
				{
					OperationData.GameWeeklyData = data;
				});
			case PacketType.GameMusicScore:
				return new PacketGetGameMusicScore(Singleton<OperationManager>.Instance.GetAuthData());
			case PacketType.GameFesta:
				return new PacketGetGameFesta(Singleton<OperationManager>.Instance.GetAuthData(), delegate(GameFestaResponseData data)
				{
					OperationData.GameFestaResponseResult = data;
				});
			case PacketType.PlaceCircle:
				return new PacketGetPlaceCircle(Singleton<OperationManager>.Instance.GetAuthData(), delegate(PlaceCircleResponseData data)
				{
					OperationData.PlaceCircleResponseResult = data;
				});
			case PacketType.GameNationalData:
			{
				int[] levelList = new int[3] { 2, 3, 4 };
				return new PacketGetGameNationalData(Singleton<OperationManager>.Instance.GetGameNationalDataDictionary(), levelList, Singleton<OperationManager>.Instance.GetAuthData(), delegate(Dictionary<int, MusicNationalData> data)
				{
					OperationData.GameNationalDataDictionary = data;
				});
			}
			default:
				return null;
			}
		}
	}
}
