using System;
using System.Collections.Generic;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserRivalMusic : Packet
	{
		private readonly Action<Dictionary<ulong, UserRivalMusic[]>> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly UserRivalData[] _rivalIds;

		private int _rivalIDIndex;

		private Dictionary<ulong, UserRivalMusic[]> _userRivalMusicLists;

		private List<UserRivalMusic> _userRivalMusicList;

		private readonly string _accessToken;

		public PacketGetUserRivalMusic(ulong userId, UserRivalData[] rivalIds, string accessToken, Action<Dictionary<ulong, UserRivalMusic[]>> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_rivalIds = rivalIds;
			_userRivalMusicLists = new Dictionary<ulong, UserRivalMusic[]>();
			_userRivalMusicList = new List<UserRivalMusic>();
			_accessToken = accessToken;
			Create(GetNetQuery(userId, _rivalIds[_rivalIDIndex].rivalId, 0, _accessToken));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserRivalMusicRequestVO, UserRivalMusicResponseVO> netQuery = base.Query as NetQuery<UserRivalMusicRequestVO, UserRivalMusicResponseVO>;
				bool flag = false;
				for (int i = 0; i < netQuery.Response.userRivalMusicList.Length; i++)
				{
					_userRivalMusicList.Add(netQuery.Response.userRivalMusicList[i]);
				}
				if (netQuery.Response.nextIndex != 0)
				{
					flag = true;
				}
				else
				{
					ulong rivalId = _rivalIds[_rivalIDIndex].rivalId;
					_userRivalMusicLists[rivalId] = _userRivalMusicList.ToArray();
					if (++_rivalIDIndex < _rivalIds.Length)
					{
						flag = true;
						_userRivalMusicList.Clear();
					}
				}
				if (flag)
				{
					Create(GetNetQuery(netQuery.Response.userId, _rivalIds[_rivalIDIndex].rivalId, netQuery.Response.nextIndex, _accessToken));
				}
				else
				{
					_onDone(_userRivalMusicLists);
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

		private NetQuery<UserRivalMusicRequestVO, UserRivalMusicResponseVO> GetNetQuery(ulong userId, ulong rivalId, int nextIndex, string accessToken)
		{
			NetQuery<UserRivalMusicRequestVO, UserRivalMusicResponseVO> netQuery = new NetQuery<UserRivalMusicRequestVO, UserRivalMusicResponseVO>("GetUserRivalMusicApi", userId, accessToken);
			netQuery.Request.userId = userId;
			netQuery.Request.rivalId = rivalId;
			netQuery.Request.nextIndex = nextIndex;
			return netQuery;
		}
	}
}
