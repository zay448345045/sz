namespace AMDaemon
{
	public static class BoardIO
	{
		public static readonly int DipSwitchCount = Api.BoardIO_DipSwitchCount_get();

		public static readonly int PushSwitchCount = Api.BoardIO_PushSwitchCount_get();

		public static readonly int LedCount = Api.BoardIO_BoardLedCount_get();

		public static BitSet DipSwitchBits
		{
			get
			{
				return new BitSet(DipSwitchCount, Api.BoardIO_getDipSwitchBits());
			}
		}

		public static int DipSwitchAppValue
		{
			get
			{
				return Api.BoardIO_getDipSwitchAppValue();
			}
		}

		public static BitSet PushSwitchBits
		{
			get
			{
				return new BitSet(PushSwitchCount, Api.BoardIO_getPushSwitchBits());
			}
		}

		public static BitSet CurrentLedStateBits
		{
			get
			{
				return new BitSet(LedCount, Api.BoardIO_getCurrentLedStateBits());
			}
		}

		public static void SetLedState(int index, bool on)
		{
			SetLedState(index, on, false);
		}

		public static void SetLedState(int index, bool on, bool forceUpdate)
		{
			Api.CallAction(delegate
			{
				Api.BoardIO_setLedState(index, on, forceUpdate);
			});
		}
	}
}
