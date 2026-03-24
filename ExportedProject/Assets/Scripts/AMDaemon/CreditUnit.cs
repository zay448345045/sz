using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class CreditUnit
	{
		public static readonly int GameCostConfigCount = CreditConfig.MaxGameCostCount;

		public static readonly int PayCountLimit = 99999;

		public static CreditUnit Common = new CreditUnit();

		public uint Credit;

		public uint Remain;

		public bool IsZero => Credit == 0 && Remain == 0;

		public uint AddableCoin => IsFreePlay ? 0u : 99u;

		public uint CoinToCredit => AMDaemon.Credit.Config.CoinToCredit;

		public bool IsFreePlay => AMDaemon.Credit.Config.IsFreePlay;

		public List<uint> GameCosts => AMDaemon.Credit.Config.GameCosts;

		internal CreditUnit()
		{
		}

		public override string ToString()
		{
			if (CoinToCredit == 1)
			{
				return Credit.ToString();
			}
			if (Credit == 0)
			{
				return string.Format("{0}/{1}", Remain, CoinToCredit);
			} else
			{
				return string.Format("{0} {1}/{2}", Credit, Remain, CoinToCredit);
			}
		}

		public bool IsGameCostEnough(int gameCostIndex, int count = 1)
		{
			return Credit >= GameCosts[gameCostIndex] * count || IsFreePlay;
		}

		public bool PayGameCost(int gameCostIndex, int count = 1)
		{
			uint cost = GameCosts[gameCostIndex] * (uint)count;
			if (Credit < cost)
				return false;
			Credit -= cost;
			return true;
		}

		internal CreditSound Increment(uint coins = 1)
		{
			Remain += coins;

			if (Remain >= CoinToCredit)
			{
				Credit += Remain / CoinToCredit;
				Remain %= CoinToCredit;
				return CreditSound.Credit;
			}

			return CreditSound.Coin;
		}
	}
}
