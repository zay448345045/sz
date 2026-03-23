using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class UserRivalMusic
	{
		public int MusicId;

		public int Level;

		public int Achievement;

		public int DeluxscoreMax;

		public int ComboStatus;

		public UserRivalMusic(int _id)
		{
			MusicId = _id;
			Level = 0;
			Achievement = -1;
			DeluxscoreMax = -1;
			ComboStatus = 0;
		}
	}
}
