using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class EMoneyResult
	{
		public static readonly int MaxDealNumberLength = Api.MaxEMoneyDealNumberLength_get();

		public static readonly int MaxCardNumberLength = Api.MaxEMoneyCardNumberLength_get();

		private IntPtr Pointer { get; set; }

		public bool IsValid
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyResult_valid);
			}
		}

		public EMoneyResultStatus Status
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyResult_getStatus);
			}
		}

		public DateTime Time
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.Call(Pointer, Api.EMoneyResult_getTime), DateTimeKind.Local);
			}
		}

		public EMoneyBrand Brand { get; private set; }

		public string DealNumber
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.EMoneyResult_getDealNumber));
			}
		}

		public string CardNumber
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.EMoneyResult_getCardNumber));
			}
		}

		public int Amount
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyResult_getAmount);
			}
		}

		public int BalanceBefore
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyResult_getBalanceBefore);
			}
		}

		public int BalanceAfter
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyResult_getBalanceAfter);
			}
		}

		internal EMoneyResult(IntPtr pointer)
		{
			Pointer = pointer;
			Brand = new EMoneyBrand(Api.Call(pointer, Api.EMoneyResult_getBrand));
		}
	}
}
