using System;

namespace AMDaemon
{
	public sealed class CreditBookkeeping
	{
		public static readonly int CoinChuteCount = Api.CreditBookkeeping_CoinChuteCount_get();

		private IntPtr Pointer { get; set; }

		public LazyCollection<uint> Coins { get; private set; }

		public uint TotalCoin
		{
			get
			{
				return Api.CreditBookkeeping_totalCoin_get(Pointer);
			}
		}

		public uint CoinCredit
		{
			get
			{
				return Api.CreditBookkeeping_coinCredit_get(Pointer);
			}
		}

		public uint ServiceCredit
		{
			get
			{
				return Api.CreditBookkeeping_serviceCredit_get(Pointer);
			}
		}

		public uint EMoneyCoin
		{
			get
			{
				return Api.CreditBookkeeping_eMoneyCoin_get(Pointer);
			}
		}

		public uint EMoneyCredit
		{
			get
			{
				return Api.CreditBookkeeping_eMoneyCredit_get(Pointer);
			}
		}

		public uint TotalCredit
		{
			get
			{
				return Api.CreditBookkeeping_totalCredit_get(Pointer);
			}
		}

		internal CreditBookkeeping(IntPtr pointer)
		{
			Pointer = pointer;
			Coins = new LazyCollection<uint>(() => CoinChuteCount, (int index) => Api.Call(pointer, index, Api.CreditBookkeeping_coins_get), false);
		}
	}
}
