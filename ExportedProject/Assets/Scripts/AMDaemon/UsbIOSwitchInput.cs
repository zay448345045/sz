using System;

namespace AMDaemon
{
	public sealed class UsbIOSwitchInput
	{
		public static readonly int MaxPlayerBitCount = 64;

		private readonly string UnitName;

		public bool IsTestOn => IOHook.Get("system_test") != 0;

		public bool IsTiltOn => false;

		public int PlayerCount => PlayersBits.Count;

		public LazyCollection<BitSet> PlayersBits { get; private set; }

		internal UsbIOSwitchInput(int node)
		{
			UnitName = "usb" + node + "_sw";
			PlayersBits = new LazyCollection<BitSet>(() => Core.PlayerCount, (int index) => new BitSet(MaxPlayerBitCount, (ulong)IOHook.Get(UnitName + index)), cacheEnabled: false);
		}

		public byte GetTestFlipCount(bool toOn)
		{
			return 1;
		}

		public byte GetTiltFlipCount(bool toOn)
		{
			return 0;
		}

		public bool IsPlayerOn(int playerIndex, int bitIndex)
		{
			return PlayersBits[playerIndex][bitIndex];
		}

		public byte GetPlayerFlipCount(int playerIndex, int bitIndex, bool toOn)
		{
			return (byte)Api.dontcare_int(100);
		}
	}
}
