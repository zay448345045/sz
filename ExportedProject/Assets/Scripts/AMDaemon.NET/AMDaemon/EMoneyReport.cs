using System;

namespace AMDaemon
{
	public sealed class EMoneyReport
	{
		private IntPtr Pointer { get; set; }

		public DateTime Time
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.Call(Pointer, Api.EMoneyReport_getTime), DateTimeKind.Local);
			}
		}

		public bool IsSucceeded
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyReport_isSucceeded);
			}
		}

		public int Count
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyReport_getCount);
			}
		}

		public int Amount
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyReport_getAmount);
			}
		}

		public int AlarmCount
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyReport_getAlarmCount);
			}
		}

		public int AlarmAmount
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyReport_getAlarmAmount);
			}
		}

		internal EMoneyReport(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
