using System;
using System.Threading;

namespace AMDaemon
{
	public sealed class EMoneyOperation
	{
		public static readonly int MaxItemIdLength = Api.MaxEMoneyItemIdLength_get();

		public static readonly uint MaxAmountCount = Api.MaxEMoneyAmountCount_get();

		private Func<EMoneyResult, bool> payAmountHook;

		private int payAmountHookCheckLock;

		private IntPtr Pointer { get; set; }

		public bool IsDealAvailable
		{
			get
			{
				return Api.EMoneyOperation_isDealAvailable(Pointer);
			}
		}

		public bool CanOperateDeal
		{
			get
			{
				return Api.EMoneyOperation_canOperateDeal(Pointer);
			}
		}

		public bool IsBusy
		{
			get
			{
				return Api.EMoneyOperation_isBusy(Pointer);
			}
		}

		public bool IsCancellable
		{
			get
			{
				return Api.EMoneyOperation_isCancellable(Pointer);
			}
		}

		public bool IsHeldOver
		{
			get
			{
				return Api.EMoneyOperation_isHeldOver(Pointer);
			}
		}

		public bool IsErrorOccurred
		{
			get
			{
				return Api.EMoneyOperation_isErrorOccurred(Pointer);
			}
		}

		public bool HasResult
		{
			get
			{
				return Api.EMoneyOperation_hasResult(Pointer);
			}
		}

		public EMoneyResult Result { get; private set; }

		private Func<EMoneyResult, bool> PayAmountHook
		{
			get
			{
				return payAmountHook;
			}
			set
			{
				bool num = payAmountHook != null;
				payAmountHook = value;
				bool flag = payAmountHook != null;
				if (num != flag)
				{
					if (flag)
					{
						Core.PreExecute += CheckPayAmountHook;
					}
					else
					{
						Core.PreExecute -= CheckPayAmountHook;
					}
				}
			}
		}

		internal EMoneyOperation(IntPtr pointer)
		{
			Pointer = pointer;
			Result = new EMoneyResult(Api.EMoneyOperation_getResult(pointer));
		}

		public bool Cancel()
		{
			return Api.Call(Pointer, Api.EMoneyOperation_cancel);
		}

		public bool CheckDisplay()
		{
			return Api.Call(Pointer, Api.EMoneyOperation_checkDisplay);
		}

		public bool AuthTerminal()
		{
			return Api.Call(Pointer, Api.EMoneyOperation_authTerminal);
		}

		public bool RemoveTerminal()
		{
			return Api.Call(Pointer, Api.EMoneyOperation_removeTerminal);
		}

		public bool RequestBalance(EMoneyBrandId brandId)
		{
			return Api.Call(Pointer, brandId, Api.EMoneyOperation_requestBalance);
		}

		public bool PayToCoin(int playerIndex, EMoneyBrandId brandId, uint coin)
		{
			return Api.Call(() => Api.EMoneyOperation_payToCoin(Pointer, playerIndex, brandId, coin));
		}

		public bool CanAddCoin(int playerIndex, uint coin)
		{
			return Api.Call(() => Api.EMoneyOperation_canAddCoin(Pointer, playerIndex, coin));
		}

		public bool PayAmount(EMoneyBrandId brandId, string itemId, int amount, uint count, Func<EMoneyResult, bool> hook)
		{
			bool num = Api.Call(() => Api.EMoneyOperation_payAmount(Pointer, brandId, itemId, amount, count, hook != null));
			if (num)
			{
				PayAmountHook = hook;
			}
			return num;
		}

		public bool PayAmount(EMoneyBrandId brandId, string itemId, int amount, uint count)
		{
			return PayAmount(brandId, itemId, amount, count, null);
		}

		public bool PayAmount(EMoneyBrandId brandId, string itemId, int amount)
		{
			return PayAmount(brandId, itemId, amount, 1u);
		}

		private void CheckPayAmountHook()
		{
			if (Interlocked.Exchange(ref payAmountHookCheckLock, 1) != 0)
			{
				return;
			}
			try
			{
				if (Api.EMoneyOperation_payAmount_check())
				{
					if (PayAmountHook(Result))
					{
						PayAmountHook = null;
						Api.EMoneyOperation_payAmount_done();
					}
				}
				else if (!IsBusy)
				{
					PayAmountHook = null;
				}
			}
			finally
			{
				payAmountHookCheckLock = 0;
			}
		}
	}
}
