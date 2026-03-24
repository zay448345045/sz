using System;
using System.Collections.Generic;

namespace AMDaemon
{
	public sealed class CreditBookkeeping
	{
		public static readonly int CoinChuteCount = 4;

		public List<uint> Coins = new List<uint>(new uint[CoinChuteCount]);

		public uint TotalCoin = 0;

		public uint TotalCredit = 0;

		public uint CoinCredit = 0;

		public uint ServiceCredit = 0;

		public uint EMoneyCoin = 0;

		public uint EMoneyCredit = 0;

	}
}
