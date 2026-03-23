using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserCircleChallengeRequestVO : VOSerializer
	{
		public long userId;

		public long circleId;
	}
}
