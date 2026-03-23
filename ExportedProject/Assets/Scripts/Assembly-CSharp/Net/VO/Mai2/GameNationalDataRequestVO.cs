using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class GameNationalDataRequestVO : VOSerializer
	{
		public int nextIndex;

		public int maxCount = 50;

		public int[] levelList;
	}
}
