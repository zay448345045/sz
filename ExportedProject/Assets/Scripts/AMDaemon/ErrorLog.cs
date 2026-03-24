using System;
using System.Collections.Generic;

namespace AMDaemon
{
	public sealed class ErrorLog
	{
		public static readonly int MaxHistoryItemCount = 64; // made-up

		public static readonly int MaxTimesItemCount = 64; // made-up

		public List<ErrorInfo> HistoryItems = new List<ErrorInfo>();

		public List<ErrorTimesItem> TimesItems = new List<ErrorTimesItem>();

		public List<ErrorInfo> SystemHistoryItems = new List<ErrorInfo>();

		internal ErrorLog()
		{
		}

		public ErrorTimesItem FindTimesItem(int number)
		{
			return new ErrorTimesItem(number, 0);
		}
	}
}
