using System;

namespace Manager.UserDatas
{
	[Serializable]
	public struct UserCircleChallenge
	{
		public long circleId;

		public string updateDate;

		public int achievement;

		public int musicId;

		public bool rewardGet;

		public void Initialize()
		{
			circleId = 0L;
			updateDate = string.Empty;
			achievement = 0;
			musicId = 0;
			rewardGet = false;
		}
	}
}
