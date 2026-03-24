using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace AMDaemon
{
	public static class Credit
	{
		private static Func<CreditSound, bool> coinInHook;

		private static Func<CreditSound, int[], bool> coinInHookWithPlayer;

		private static bool coinInHookRegistered;

		private static int coinInHookCheckLock;

		public static bool IsAvailable => true;

		public static bool CoinInIgnored = false;

		public static CreditBookkeeping Bookkeeping { get; private set; }

		public static CreditConfig Config { get; private set; }

		public static Func<CreditSound, bool> CoinInHook
		{
			get
			{
				return coinInHook;
			}
			set
			{
				coinInHookWithPlayer = null;
				coinInHook = value;
				IsCoinInHookRegistered = value != null;
			}
		}

		public static Func<CreditSound, int[], bool> CoinInHookWithPlayer
		{
			get
			{
				return coinInHookWithPlayer;
			}
			set
			{
				coinInHook = null;
				coinInHookWithPlayer = value;
				IsCoinInHookRegistered = value != null;
			}
		}

		private static bool IsCoinInHookRegistered
		{
			get
			{
				return coinInHookRegistered;
			}
			set
			{
				if (value != coinInHookRegistered)
				{
					if (value)
					{
						Core.PreExecute += CheckCoinInHook;
					}
					else
					{
						Core.PreExecute -= CheckCoinInHook;
					}
					coinInHookRegistered = value;
				}
			}
		}

		public static int PlayerCount => Players.Count;

		public static LazyCollection<CreditUnit> Players { get; private set; }

		public static CreditSpecialDevice SpecialDevice { get; private set; }

		static Credit()
		{
			Bookkeeping = new CreditBookkeeping();
			Config = new CreditConfig(STConfig.am.credit.config);

			Players = new LazyCollection<CreditUnit>(() => Core.PlayerCount, (int index) => Config.IsCoinChuteCommon ? CreditUnit.Common : new CreditUnit(), cacheEnabled: true);
			SpecialDevice = new CreditSpecialDevice();
		}

		public static bool SetCoinInIgnored(bool ignored)
		{
			CoinInIgnored = ignored;
			SpecialDevice.Lockout(ignored);
			return true;
		}

		public static bool ClearBackup()
		{
			// No bookkeeping backup
			return true;
		}

		private static int CoinEvent = 0;

		public static void InjectCoin(int playerIndex = 0, uint amount = 1, string src = "coin")
		{
			if (src.Equals("service"))
			{
				amount *= Config.CoinToCredit;
			}

			CoinEvent |= 1 << playerIndex;
			CreditSound snd = Players[playerIndex].Increment(amount);

			if (snd == CreditSound.Credit )
			{
				if (CoinEvent > 0)
					CoinEvent = -CoinEvent;
			}

			// Update bookkeeping here if there is reason to
		}

		private static void CheckCoinInHook()
		{
			if (Interlocked.Exchange(ref coinInHookCheckLock, 1) != 0)
			{
				return;
			}
			try
			{
				// Check credit event
				if (CoinEvent == 0)
				{
					return;
				}
				CreditSound snd = CoinEvent < 0 ? CreditSound.Credit : CreditSound.Coin;
				int ecnt = 0;
				for (int i = 0; i < PlayerCount; i++)
				{
					if ((CoinEvent & (1 << i)) != 0)
						ecnt++;
				}
				int[] playerIndices = new int[ecnt];
				ecnt = 0;
				for (int i = 0; i < PlayerCount; i++)
				{
					if ((CoinEvent & (1 << i)) != 0)
					{
						playerIndices[ecnt] = i;
						ecnt++;
					}
				}

				// Process hooks
				bool ack = false;
				if (CoinInHookWithPlayer != null)
				{
					ack = CoinInHookWithPlayer(snd, playerIndices);
				}
				else
				{
					ack = CoinInHook(snd);
				}
				if (ack)
				{
					// ACK received, clear event
					CoinEvent = 0;
				}
			}
			finally
			{
				coinInHookCheckLock = 0;
			}
		}
	}
}
