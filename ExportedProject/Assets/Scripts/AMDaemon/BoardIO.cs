namespace AMDaemon
{
	public static class BoardIO
	{
		public static readonly int DipSwitchCount = 8;

		public static readonly int PushSwitchCount = 2;

		public static readonly int LedCount = 2;

		public static int DipswState;

		public static int PushswState = 0;

		public static int LedState = 0;

		public static BitSet DipSwitchBits => new BitSet(DipSwitchCount, (ulong)DipSwitchAppValue);

		public static int DipSwitchAppValue => DipswState;

		public static BitSet PushSwitchBits => new BitSet(PushSwitchCount, (ulong)PushswState);

		public static BitSet CurrentLedStateBits => new BitSet(LedCount, (ulong)LedState);

		static BoardIO() {
			DipswState = 0;
			for (int i = 8; i > 0; i--) {
				if (STConfig.segatools.getIntValue("gpio", "dipsw"+i, 0) != 0) {
					DipswState |= 1;
				}
				DipswState <<= 1;
			}
		}

		public static void SetLedState(int index, bool on)
		{
			SetLedState(index, on, forceUpdate: false);
		}

		public static void SetLedState(int index, bool on, bool forceUpdate)
		{
			if (on)
				LedState |= 1 << index;
			else
				LedState &= ~(1 << index);
		}
	}
}
