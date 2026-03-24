using System;
using System.Threading;

namespace AMDaemon
{
	public sealed class EMoneyOperation
	{
		public static readonly uint CoinLimit = 24; // made-up

		public static readonly int MaxItemIdLength = 13;

		public static readonly uint AmountCountLimit = 99999;

		public static readonly uint MaxAmountCount = AmountCountLimit;

		public bool IsDealAvailable => Api.dontcare_bool(false);

		public bool CanOperateDeal => Api.dontcare_bool(false);

		public bool IsBusy => Api.dontcare_bool(false);

		public bool IsCancellable => Api.dontcare_bool(false);

		public bool IsHeldOver => Api.dontcare_bool(false);

		public bool IsErrorOccurred => Api.dontcare_bool(false);

		public bool HasResult => Api.dontcare_bool(false);

		public EMoneyResult Result { get; private set; }

		internal EMoneyOperation(IntPtr pointer)
		{
			Result = new EMoneyResult(pointer);
		}

		public bool Cancel()
		{
			return Api.dontcare_bool(true);
		}

		public bool CheckDisplay()
		{
			return Api.dontcare_bool(true);
		}

		public bool AuthTerminal()
		{
			return Api.dontcare_bool(true);
		}

		public bool RemoveTerminal()
		{
			return Api.dontcare_bool(true);
		}

		public bool RequestBalance(EMoneyBrandId brandId)
		{
			return Api.dontcare_bool(true);
		}

		public bool PayToCoin(int playerIndex, EMoneyBrandId brandId, uint coin)
		{
			Credit.InjectCoin(playerIndex, coin, "emoney");
			return Api.dontcare_bool(true);
		}

		public bool CanAddCoin(int playerIndex, uint coin)
		{
			bool ret = Credit.Players[playerIndex].AddableCoin >= coin;
			return Api.dontcare_bool(ret);
		}

		public bool PayAmount(EMoneyBrandId brandId, string itemId, int amount, uint count, Func<EMoneyResult, bool> hook)
		{
			/*
			bool num = Api.Call(() => Api.EMoneyOperation_payAmount(Pointer, brandId, itemId, amount, count, hook != null));
			if (num)
			{
				PayAmountHook = hook;
			}
			return num;
			*/
			return Api.dontcare_bool(true);
		}

		public bool PayAmount(EMoneyBrandId brandId, string itemId, int amount, uint count)
		{
			return PayAmount(brandId, itemId, amount, count, null);
		}

		public bool PayAmount(EMoneyBrandId brandId, string itemId, int amount)
		{
			return PayAmount(brandId, itemId, amount, 1u);
		}
	}
}
