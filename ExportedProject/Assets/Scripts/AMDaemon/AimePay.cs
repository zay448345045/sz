using System;

namespace AMDaemon
{
	public static class AimePay
	{
		public static readonly int MaxDealResultCount = 5;

		public static readonly int MaxDealSummaryCount = 7;

		public static bool IsAvailable => false;

		public static bool IsActivated => Api.dontcare_bool(false);

		public static AimePayLocationInfo ActivatedLocationInfo { get; private set; }

		public static AimePayLocationInfo CurrentLocationInfo { get; private set; }

		public static AimePayOperation Operation { get; private set; }

		public static int DealResultCount => Api.dontcare_int(0);

		public static LazyCollection<AimePayDealResult> DealResults { get; private set; }

		public static int DealSummaryCount => Api.dontcare_int(0);

		public static LazyCollection<AimePayDealSummary> DealSummaries { get; private set; }

		static AimePay()
		{
			ActivatedLocationInfo = new AimePayLocationInfo(IntPtr.Zero);
			CurrentLocationInfo = new AimePayLocationInfo(IntPtr.Zero);
			Operation = new AimePayOperation(IntPtr.Zero);
			DealResults = new LazyCollection<AimePayDealResult>(() => 0, (int index) => new AimePayDealResult(Api.dontcare_ptr()), cacheEnabled: true);
			DealSummaries = new LazyCollection<AimePayDealSummary>(() => 0, (int index) => new AimePayDealSummary(Api.dontcare_ptr()), cacheEnabled: true);
		}
	}
}
