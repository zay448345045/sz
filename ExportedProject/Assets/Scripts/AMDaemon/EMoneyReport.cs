using System;

namespace AMDaemon
{
	public sealed class EMoneyReport
	{
		public DateTime Time => DateTime.MinValue;

		public bool IsSucceeded => false;

		public int Count => 0;

		public int Amount => 0;

		public int AlarmCount => 0;

		public int AlarmAmount => 0;

		internal EMoneyReport()
		{
		}
	}
}
