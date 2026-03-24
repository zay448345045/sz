using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class EMoneyResult
	{
		public static readonly int MaxDealNumberLength = 20;

		public static readonly int MaxCardNumberLength = 20;

		private IntPtr Pointer { get; set; }

		public bool IsValid => Api.dontcare_bool(false);

		public EMoneyResultStatus Status => (EMoneyResultStatus)Api.dontcare_int();

		public DateTime Time => InnerUtil.MakeDateTime((ulong)Api.dontcare_int(0), DateTimeKind.Local);

		public EMoneyBrand Brand { get; private set; }

		public string DealNumber => Api.dontcare_string("EMoneyResultDeal_NOTIMPL");

		public string CardNumber => Api.dontcare_string("EMoneyResultCard_NOTIMPL");

		public int Amount => Api.dontcare_int(0);

		public int BalanceBefore => Api.dontcare_int(0);

		public int BalanceAfter => Api.dontcare_int(0);

		internal EMoneyResult(IntPtr pointer)
		{
			Pointer = pointer;
			Brand = new EMoneyBrand(pointer);
		}
	}
}
