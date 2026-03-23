using System;

namespace AMDaemon
{
	public class AimePayDealSummary
	{
		private IntPtr Pointer { get; set; }

		public DateTime Date
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.Call(Pointer, Api.AimePayDealSummary_getDate), DateTimeKind.Local);
			}
		}

		public uint Amount
		{
			get
			{
				return Api.Call(Pointer, Api.AimePayDealSummary_getAmount);
			}
		}

		public uint Count
		{
			get
			{
				return Api.Call(Pointer, Api.AimePayDealSummary_getCount);
			}
		}

		internal AimePayDealSummary(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
