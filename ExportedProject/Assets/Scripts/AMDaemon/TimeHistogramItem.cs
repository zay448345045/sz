using System;

namespace AMDaemon
{
	public sealed class TimeHistogramItem
	{
		public TimeSpan TimeRangeMin => TimeSpan.FromSeconds(0);

		public TimeSpan TimeRangeMax => TimeSpan.MaxValue;

		public int Count => 0;

		internal TimeHistogramItem(int idx)
		{
		}

		public override string ToString()
		{
			TimeSpan timeRangeMin = TimeRangeMin;
			TimeSpan timeRangeMax = TimeRangeMax;
			string format = ((((timeRangeMax == TimeSpan.MaxValue) ? timeRangeMin : timeRangeMax).TotalHours < 1.0) ? "{0:mm'M'ss'S'}" : "{0:hh'H'mm'M'ss'S'}");
			string text = string.Format(format, timeRangeMin);
			return ((timeRangeMax == TimeSpan.MaxValue) ? ("OVER " + text) : (text + "-" + string.Format(format, timeRangeMax))) + " : " + Count;
		}
	}
}
