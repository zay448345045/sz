using System.Collections.Generic;
using Net.VO.Mai2;

namespace Manager.Operation
{
	public class MusicNationalData : Dictionary<int, ClearRateData>
	{
		public MusicNationalData(NationalDataDetail[] nationalDataDetailList)
		{
			for (int i = 0; i < nationalDataDetailList.Length; i++)
			{
				NationalDataDetail nationalDataDetail = nationalDataDetailList[i];
				ClearRateData value = new ClearRateData(nationalDataDetail);
				Add(nationalDataDetail.level, value);
			}
		}
	}
}
