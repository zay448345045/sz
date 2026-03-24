using System;

namespace AMDaemon
{
	public sealed class JvsSwitchInput
	{
		public static readonly int MaxSystemBitCount = 8;

		public static readonly int MaxPlayerBitCount = 64;

		private IntPtr Pointer { get; set; }

		public BitSet SystemBits => new BitSet(MaxSystemBitCount, (ulong)Api.dontcare_int(0));

		public int PlayerCount => PlayersBits.Count;

		public LazyCollection<BitSet> PlayersBits { get; private set; }

		internal JvsSwitchInput(IntPtr pointer)
		{
			Pointer = pointer;
			PlayersBits = new LazyCollection<BitSet>(() => 0, (int index) => new BitSet(MaxPlayerBitCount, (ulong)Api.dontcare_int(0)), cacheEnabled: false);
		}

		public bool IsSystemOn(int bitIndex)
		{
			return Api.dontcare_bool(true);
		}

		public byte GetSystemFlipCount(int bitIndex, bool toOn)
		{
			return (byte) Api.dontcare_int(0);
		}

		public bool IsPlayerOn(int playerIndex, int bitIndex)
		{
			return Api.dontcare_bool(true);
		}

		public byte GetPlayerFlipCount(int playerIndex, int bitIndex, bool toOn)
		{
			return (byte) Api.dontcare_int(0);
		}
	}
}
