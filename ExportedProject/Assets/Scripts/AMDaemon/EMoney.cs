using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace AMDaemon
{
	public static class EMoney
	{
		public static readonly int BrandIdCount = 7;

		public static readonly int MaxDealResultCount = 20;

		public static readonly int MaxTerminalIdLength = 30;

		public static readonly int MaxTerminalSerialLength = 20;

		public static readonly int MaxReportCount = 20;

		private static Action<EMoneySound> soundHook;

		private static readonly LazyCollection<EMoneyBrand> BrandsCache;

		public static bool IsAvailable => false;

		public static Action<EMoneySound> SoundHook
		{
			get
			{
				return soundHook;
			}
			set
			{
				bool num = soundHook != null;
				soundHook = value;
				bool flag = soundHook != null;
				if (num != flag)
				{
					if (flag)
					{
						Core.PreExecute += CheckSoundHook;
					}
					else
					{
						Core.PreExecute -= CheckSoundHook;
					}
				}
			}
		}

		public static bool IsServiceAlive => Api.dontcare_bool(false);

		public static bool IsAuthCompleted => Api.dontcare_bool(false);

		public static string TerminalId => Api.dontcare_string("EmoneyTerminalId_NOTIMPL");

		public static string TerminalSerial => Api.dontcare_string("EmoneyTerminalSN_NOTIMPL");

		public static int AvailableBrandCount => GetAvailableBrandCount(forBalance: false);

		public static LazyCollection<EMoneyBrand> AvailableBrands { get; private set; }

		public static LazyCollection<EMoneyBrand> AvailableBrandsForBalance { get; private set; }

		public static EMoneyOperation Operation { get; private set; }

		public static int DealResultCount => DealResults.Count;

		public static LazyCollection<EMoneyResult> DealResults { get; private set; }

		public static bool IsReporting => false;

		public static int ReportCount => Reports.Count;

		public static LazyCollection<EMoneyReport> Reports { get; private set; }

		public static int soundHookCheckLock;

		static EMoney()
		{
			soundHook = null;
			BrandsCache = null;
			AvailableBrands = new LazyCollection<EMoneyBrand>(() => 0, (int index) => new EMoneyBrand(Api.dontcare_ptr()), cacheEnabled: true);
			AvailableBrandsForBalance = new LazyCollection<EMoneyBrand>(() => 0, (int index) => new EMoneyBrand(Api.dontcare_ptr()), cacheEnabled: true);
			Operation = new EMoneyOperation(IntPtr.Zero);
			DealResults = new LazyCollection<EMoneyResult>(() => 0, (int index) => new EMoneyResult(Api.dontcare_ptr()), cacheEnabled: true);
			BrandsCache = new LazyCollection<EMoneyBrand>(() => 0, (int index) => new EMoneyBrand(Api.dontcare_ptr()), cacheEnabled: true);
			Reports = new LazyCollection<EMoneyReport>(() => 0, (int index) => new EMoneyReport(), cacheEnabled: true);
		}

		private static void CheckSoundHook()
		{
			if (Interlocked.Exchange(ref soundHookCheckLock, 1) != 0)
			{
				return;
			}
			try
			{
				/*
				if (EMoneyEvent)
				{
					SoundHook(new EMoneySound(id, filePath));
				}
				*/
			}
			finally
			{
				soundHookCheckLock = 0;
			}
		}

		public static bool IsBrandAvailable(EMoneyBrandId brandId)
		{
			return IsBrandAvailable(brandId, forBalance: false);
		}

		public static bool IsBrandAvailable(EMoneyBrandId brandId, bool forBalance)
		{
			return Api.dontcare_bool(false);
		}

		public static int GetAvailableBrandCount(bool forBalance)
		{
			return Api.dontcare_int(0);
		}

		public static LazyCollection<EMoneyBrand> GetAvailableBrands(bool forBalance)
		{
			if (!forBalance)
			{
				return AvailableBrands;
			}
			return AvailableBrandsForBalance;
		}

		public static EMoneyBrand GetBrand(EMoneyBrandId brandId)
		{
			return BrandsCache[(int)brandId];
		}
	}
}
