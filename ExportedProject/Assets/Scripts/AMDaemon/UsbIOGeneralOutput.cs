using System;

namespace AMDaemon
{
	public sealed class UsbIOGeneralOutput
	{
		public static readonly int MaxBitCount = 64;

		private readonly string UnitName;

		public RequestState LastState => RequestState.Succeeded;

		public BitSet CurrentBits => new BitSet(MaxBitCount, (ulong)Value);

		public long Value => IOHook.Get(UnitName);

		internal UsbIOGeneralOutput(int node)
		{
			UnitName = "usb" + node + "_gpout";
		}

		public bool SetBits(ulong bits)
		{
			return SetBits(bits, forceUpdate: false);
		}

		public bool SetBits(ulong bits, bool forceUpdate)
		{
			IOHook.Set(UnitName, (long)bits);
			return true;
		}

		public bool SetBits(BitSet bits)
		{
			return SetBits(bits, forceUpdate: false);
		}

		public bool SetBits(BitSet bits, bool forceUpdate)
		{
			return SetBits(bits.Value, forceUpdate);
		}

		public bool ResetBits()
		{
			return ResetBits(forceUpdate: false);
		}

		public bool ResetBits(bool forceUpdate)
		{
			IOHook.Set(UnitName, 0);
			return true;
		}

		public bool SetBit(int bitIndex, bool on)
		{
			return SetBit(bitIndex, on, forceUpdate: false);
		}

		public bool SetBit(int bitIndex, bool on, bool forceUpdate)
		{
			long value = Value;
			if (on)
				value |= (1L << bitIndex);
			else
				value &= ~(1L << bitIndex);
			SetBits((ulong)value, forceUpdate);
			return true;
		}
	}
}
