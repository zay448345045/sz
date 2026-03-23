using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class GameNationalDataResponseVO : VOSerializer
	{
		public int nextIndex;

		public NationalData[] nationalDataList;
	}
}
