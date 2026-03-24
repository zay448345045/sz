using System;
using System.Collections.Generic;

namespace AMDaemon.Allnet
{
	public static class Accounting
	{

		private static readonly Dictionary<AccountingPlayCountMonth, AccountingPlayCountItem> PlayCountItems;

		public static bool IsAvailable => false;

		public static AccountingMode Mode => (AccountingMode) Api.dontcare_int((int) AccountingMode.A);

		public static bool IsPlayable => Api.dontcare_bool(true);

		public static bool IsReporting => Api.dontcare_bool(false);

		public static TimeSpan SpanUntilReport => InnerUtil.MakeTimeSpan(Api.dontcare_int(0));

		public static DateTime ReportTime => InnerUtil.MakeDateTime((ulong)Api.dontcare_int(0), DateTimeKind.Local);

		public static DateTime BackgroundReportTime => InnerUtil.MakeDateTime((ulong)Api.dontcare_int(0), DateTimeKind.Local);

		public static bool IsLogFull => Api.dontcare_bool(false);

		public static bool IsNearFullEnabled => Api.dontcare_bool(false);

		public static int PlayerCount => Players.Count;

		public static LazyCollection<AccountingUnit> Players { get; private set; }

		static Accounting()
		{
			PlayCountItems = new Dictionary<AccountingPlayCountMonth, AccountingPlayCountItem>();
			foreach (AccountingPlayCountMonth value in Enum.GetValues(typeof(AccountingPlayCountMonth)))
			{
				PlayCountItems.Add(value, new AccountingPlayCountItem(IntPtr.Zero));
			}
			Players = new LazyCollection<AccountingUnit>(() => 0, (int index) => new AccountingUnit(Api.dontcare_ptr()), cacheEnabled: true);
		}

		public static AccountingPlayCountItem GetPlayCountItem(AccountingPlayCountMonth month)
		{
			if (!PlayCountItems.TryGetValue(month, out AccountingPlayCountItem value))
			{
				throw new ArgumentException("`month` is invalid value.", "month");
			}
			return value;
		}

		public static bool SetNearFullEnabled(bool enabled)
		{
			return Api.dontcare_bool(false);
		}
	}
}
