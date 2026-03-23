using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class CreditUnit
	{
		private IntPtr Pointer { get; set; }

		public uint Credit
		{
			get
			{
				return Api.Call(Pointer, Api.CreditUnit_getCredit);
			}
		}

		public uint Remain
		{
			get
			{
				return Api.Call(Pointer, Api.CreditUnit_getRemain);
			}
		}

		public bool IsZero
		{
			get
			{
				return Api.Call(Pointer, Api.CreditUnit_isZero);
			}
		}

		public uint AddableCoin
		{
			get
			{
				return Api.Call(Pointer, Api.CreditUnit_getAddableCoin);
			}
		}

		public uint CoinToCredit
		{
			get
			{
				return Api.Call(Pointer, Api.CreditUnit_getCoinToCredit);
			}
		}

		public bool IsFreePlay
		{
			get
			{
				return Api.Call(Pointer, Api.CreditUnit_isFreePlay);
			}
		}

		public LazyCollection<uint> GameCosts { get; private set; }

		internal CreditUnit(IntPtr pointer)
		{
			Pointer = pointer;
			GameCosts = new LazyCollection<uint>(() => CreditConfig.MaxGameCostCount, (int index) => Api.Call(pointer, index, Api.CreditUnit_getGameCost), false);
		}

		public override string ToString()
		{
			return Marshal.PtrToStringUni(Api.Call(Pointer, Api.CreditUnit_toString));
		}

		public bool IsGameCostEnough(int gameCostIndex)
		{
			return IsGameCostEnough(gameCostIndex, 1);
		}

		public bool IsGameCostEnough(int gameCostIndex, int count)
		{
			return Api.Call(() => Api.CreditUnit_isGameCostEnough(Pointer, gameCostIndex, count));
		}

		public bool PayGameCost(int gameCostIndex)
		{
			return PayGameCost(gameCostIndex, 1);
		}

		public bool PayGameCost(int gameCostIndex, int count)
		{
			return Api.Call(() => Api.CreditUnit_payGameCost(Pointer, gameCostIndex, count));
		}
	}
}
