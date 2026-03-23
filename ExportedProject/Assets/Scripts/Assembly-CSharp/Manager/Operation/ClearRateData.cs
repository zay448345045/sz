using Net.VO.Mai2;

namespace Manager.Operation
{
	public class ClearRateData
	{
		public int clearRateAp;

		public int clearRateS;

		public int clearRateSs;

		public int clearRateSss;

		public int clearRateSssPlus;

		public ClearRateData(NationalDataDetail nationalDataDetail)
		{
			clearRateAp = nationalDataDetail.clearRateAp;
			clearRateS = nationalDataDetail.clearRateS;
			clearRateSs = nationalDataDetail.clearRateSs;
			clearRateSss = nationalDataDetail.clearRateSss;
			clearRateSssPlus = nationalDataDetail.clearRateSssPlus;
		}
	}
}
