using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class UserCircleChallengeData
	{
		public UserCircleChallenge userCircleChallenge;

		public CircleCircleChallenge circleCircleChallenge;

		public int achievement;

		public UserCircleChallengeData()
		{
			Initialize();
		}

		public void Initialize()
		{
			userCircleChallenge.Initialize();
			circleCircleChallenge.Initialize();
			achievement = 0;
		}
	}
}
