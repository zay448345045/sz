using System;

namespace AMDaemon
{
	public sealed class CreditConfig
	{
		public static readonly int MaxCoinChuteCount = Api.CreditConfig_MaxCoinChuteCount_get();

		public static readonly int MaxGameCostCount = Api.CreditConfig_MaxGameCostCount_get();

		private IntPtr Pointer { get; set; }

		public bool IsCoinChuteCommon
		{
			get
			{
				return Api.CreditConfig_coinChuteCommon_get(Pointer);
			}
		}

		public bool IsServiceCommon
		{
			get
			{
				return Api.CreditConfig_serviceCommon_get(Pointer);
			}
		}

		public bool IsFreePlay
		{
			get
			{
				return Api.CreditConfig_freePlay_get(Pointer);
			}
		}

		public LazyCollection<uint> CoinMultipliers { get; private set; }

		public uint BonusAdder
		{
			get
			{
				return Api.CreditConfig_bonusAdder_get(Pointer);
			}
		}

		public uint CoinToCredit
		{
			get
			{
				return Api.CreditConfig_coinToCredit_get(Pointer);
			}
		}

		public LazyCollection<uint> GameCosts { get; private set; }

		public uint CoinAmount
		{
			get
			{
				return Api.CreditConfig_coinAmount_get(Pointer);
			}
		}

		internal CreditConfig(IntPtr pointer)
		{
			Pointer = pointer;
			CoinMultipliers = new LazyCollection<uint>(() => MaxCoinChuteCount, (int index) => Api.Call(pointer, index, Api.CreditConfig_coinMultipliers_get), false);
			GameCosts = new LazyCollection<uint>(() => MaxGameCostCount, (int index) => Api.Call(pointer, index, Api.CreditConfig_gameCosts_get), false);
		}
	}
}
