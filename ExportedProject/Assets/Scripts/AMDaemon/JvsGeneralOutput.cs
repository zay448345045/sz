using System;

namespace AMDaemon
{
	public sealed class JvsGeneralOutput
	{
		public static readonly int MaxBitCount = 64;

		private IntPtr Pointer { get; set; }

		public BitSet CurrentBits => new BitSet(MaxBitCount, (ulong)Api.dontcare_int(0));

		internal JvsGeneralOutput(IntPtr pointer)
		{
			Pointer = pointer;
		}

		public void SetBits(ulong bits)
		{
			SetBits(bits, forceUpdate: false);
		}

		public void SetBits(ulong bits, bool forceUpdate)
		{
		}

		public void SetBits(BitSet bits)
		{
			SetBits(bits, forceUpdate: false);
		}

		public void SetBits(BitSet bits, bool forceUpdate)
		{
			SetBits(bits.Value, forceUpdate);
		}

		public void ResetBits()
		{
			ResetBits(forceUpdate: false);
		}

		public void ResetBits(bool forceUpdate)
		{
		}

		public void SetBit(int bitIndex, bool on)
		{
			SetBit(bitIndex, on, forceUpdate: false);
		}

		public void SetBit(int bitIndex, bool on, bool forceUpdate)
		{
		}
	}
}
