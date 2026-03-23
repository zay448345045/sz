using System;
using System.Collections.Generic;

namespace AMDaemon.Allnet
{
	public static class Accounting
	{
		private static readonly Dictionary<AccountingPlayCountMonth, AccountingPlayCountItem> PlayCountItems;

		public static bool IsAvailable
		{
			get
			{
				return Api.allnet_Accounting_isAvailable();
			}
		}

		public static AccountingMode Mode
		{
			get
			{
				return Api.allnet_Accounting_getMode();
			}
		}

		public static bool IsPlayable
		{
			get
			{
				return Api.allnet_Accounting_isPlayable();
			}
		}

		public static bool IsReporting
		{
			get
			{
				return Api.allnet_Accounting_isReporting();
			}
		}

		public static TimeSpan SpanUntilReport
		{
			get
			{
				return InnerUtil.MakeTimeSpan(Api.allnet_Accounting_getSpanUntilReport());
			}
		}

		public static DateTime ReportTime
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.allnet_Accounting_getReportTime(), DateTimeKind.Local);
			}
		}

		public static DateTime BackgroundReportTime
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.allnet_Accounting_getBackgroundReportTime(), DateTimeKind.Local);
			}
		}

		public static bool IsLogFull
		{
			get
			{
				return Api.allnet_Accounting_isLogFull();
			}
		}

		public static bool IsNearFullEnabled
		{
			get
			{
				return Api.allnet_Accounting_isNearFullEnabled();
			}
		}

		public static int PlayerCount
		{
			get
			{
				return Players.Count;
			}
		}

		public static LazyCollection<AccountingUnit> Players { get; private set; }

		static Accounting()
		{
			PlayCountItems = new Dictionary<AccountingPlayCountMonth, AccountingPlayCountItem>();
			foreach (AccountingPlayCountMonth value in Enum.GetValues(typeof(AccountingPlayCountMonth)))
			{
				PlayCountItems.Add(value, new AccountingPlayCountItem(Api.Call(value, Api.allnet_Accounting_getPlayCountItem)));
			}
			Players = new LazyCollection<AccountingUnit>(Api.allnet_Accounting_getPlayerCount, (int index) => new AccountingUnit(Api.Call(index, Api.allnet_Accounting_getPlayer)), true);
		}

		public static AccountingPlayCountItem GetPlayCountItem(AccountingPlayCountMonth month)
		{
			AccountingPlayCountItem value = null;
			if (!PlayCountItems.TryGetValue(month, out value))
			{
				throw new ArgumentException("`month` is invalid value.", "month");
			}
			return value;
		}

		public static bool SetNearFullEnabled(bool enabled)
		{
			return Api.Call(enabled, Api.allnet_Accounting_setNearFullEnabled);
		}
	}
}
