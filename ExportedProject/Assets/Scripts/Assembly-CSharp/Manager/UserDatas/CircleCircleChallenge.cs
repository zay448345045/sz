using System;

namespace Manager.UserDatas
{
	[Serializable]
	public struct CircleCircleChallenge
	{
		public long circleId;

		public string updateDate;

		public int musicId;

		public bool rewardStatus;

		public void Initialize()
		{
			circleId = 0L;
			updateDate = string.Empty;
			musicId = 0;
			rewardStatus = false;
		}
	}
}
