using System;
using System.Collections.Generic;
using System.Linq;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserCourse : Packet
	{
		private readonly Action<UserCourse[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly List<UserCourseResponseVO> _responseVOs;

		private readonly string _accessToken;

		public PacketGetUserCourse(ulong userId, string accessToken, Action<UserCourse[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_responseVOs = new List<UserCourseResponseVO>();
			_accessToken = accessToken;
			Create(GetNetQuery(userId, 0L, _accessToken));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserCourseRequestVO, UserCourseResponseVO> netQuery = base.Query as NetQuery<UserCourseRequestVO, UserCourseResponseVO>;
				SafeNullMember(netQuery.Response);
				_responseVOs.Add(netQuery.Response);
				if (netQuery.Response.nextIndex != 0L)
				{
					Create(GetNetQuery(netQuery.Response.userId, netQuery.Response.nextIndex, _accessToken));
					break;
				}
				_onDone(_responseVOs.SelectMany((UserCourseResponseVO i) => i.userCourseList).ToArray());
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

		private NetQuery<UserCourseRequestVO, UserCourseResponseVO> GetNetQuery(ulong userId, long nextIndex, string accessToken)
		{
			NetQuery<UserCourseRequestVO, UserCourseResponseVO> netQuery = new NetQuery<UserCourseRequestVO, UserCourseResponseVO>("GetUserCourseApi", userId, accessToken);
			netQuery.Request.userId = userId;
			netQuery.Request.nextIndex = nextIndex;
			return netQuery;
		}

		private static void SafeNullMember(UserCourseResponseVO src)
		{
			if (src.userCourseList == null)
			{
				src.userCourseList = Array.Empty<UserCourse>();
			}
		}
	}
}
