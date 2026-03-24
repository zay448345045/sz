using System;
using System.Collections.Generic;

namespace AMDaemon
{
	public sealed class CreditConfig
	{
		// Hardcode because why not

		public static readonly int MaxCoinChuteCount = 2;

		public static readonly int MaxGameCostCount = 8;

		public bool IsCoinChuteCommon;

		public bool IsServiceCommon;

		public bool IsFreePlay;

		public List<uint> CoinMultipliers { get; private set; }

		public uint BonusAdder;

		public uint CoinToCredit;

		public List<uint> GameCosts { get; private set; }

		public uint CoinAmount; // yen

		internal CreditConfig(Config.Credit.CreditConfig cfg)
		{
			IsCoinChuteCommon = STConfig.am.credit.config.coin_chute_type_common;
			IsServiceCommon = STConfig.am.credit.config.service_type_common;
			IsFreePlay = STConfig.am.credit.config.freeplay;
			BonusAdder = STConfig.am.credit.config.bonus_adder;
			CoinToCredit = STConfig.am.credit.config.coin_to_credit;
			if (CoinToCredit == 0) CoinToCredit = 1;
			CoinAmount = STConfig.am.credit.config.coin_amount;
			if (CoinAmount == 0) CoinAmount = 100;
			CoinMultipliers =  new List<uint>(STConfig.am.credit.config.coin_chute_multiplier);
			GameCosts = new List<uint>(STConfig.am.credit.config.game_cost);
		}
	}
}
