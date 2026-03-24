using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class NetworkTestInfo
	{
		public bool IsRunning = false;

		public bool IsCompleted = false;

		public int AvailableItemCount => AvailableItems.Count;

		public LazyCollection<NetworkTestItem> AvailableItems { get; private set; }

		public int Hops;

		public ErrorInfo ErrorInfo { get; private set; }

		public TestResult[] status;

		public static string GetBusyStatusText(bool blink)
		{
			if (blink && (DateTime.Now.Second & 1) == 0)
				return "";
			return "CHECK";
		}

		public static string GetBusyStatusText()
		{
			return GetBusyStatusText(blink: true);
		}

		internal NetworkTestInfo()
		{
			AvailableItems = new LazyCollection<NetworkTestItem>(() => (int)NetworkTestItem.MAX, (int index) => (NetworkTestItem)index, cacheEnabled: false);
			ErrorInfo = new ErrorInfo();
			status = new TestResult[(int)NetworkTestItem.MAX];
		}

		public bool IsAvailableItem(NetworkTestItem item)
		{
			return AvailableItems.Contains(item);
		}

		public NetworkTestState GetState(NetworkTestItem item)
		{
			return IsAvailableItem(item) ? NetworkTestState.Done : NetworkTestState.None;
		}

		public bool IsBusy(NetworkTestItem item)
		{
			return false;
		}

		public bool IsDone(NetworkTestItem item)
		{
			return IsAvailableItem(item);
		}

		public TestResult GetResult(NetworkTestItem item)
		{
			return IsAvailableItem(item) ? status[(int)item] : TestResult.NA;
		}

		public string GetStatusText(NetworkTestItem item, bool blinkBusy)
		{
			if (!IsAvailableItem(item)) {
				return "N/A";
			}
			switch(status[(int)item]) {
				case TestResult.None:
					if ((int)item == 0 || status[(int)item-1] != TestResult.None) {
						return GetBusyStatusText(blinkBusy);
					}
					return "WAIT";
				case TestResult.Good: return "GOOD";
				case TestResult.Bad: return "BAD";
				case TestResult.NA: return "N/A";
				default: return "ERROR";
			}
		}

		public string GetStatusText(NetworkTestItem item)
		{
			return GetStatusText(item, blinkBusy: true);
		}
	}
}
