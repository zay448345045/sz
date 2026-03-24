using System;

namespace AMDaemon
{
	[Serializable]
	public struct AccessCode : IEquatable<AccessCode>, IComparable<AccessCode>
	{
		// Logic of this module are inferred or decompiled from x64

		public static readonly int DigitCount = 20;

		public static readonly int Size = 10;

		public static readonly AccessCode Zero;

		public static readonly AccessCode Invalid;

		internal byte[] Values { get; private set; }

		internal byte[] ValuesRef => Values ?? Zero.Values;

		public bool IsValid => Validate(ValuesRef);

		public static bool Validate(byte[] values)
        {
			foreach (byte value in values)
			{
				if (value > 0x99 || (value & 0xf) > 0x9)
					return false;
			}
			return true;
		}

		static AccessCode()
		{
			Zero = MakeZero();
			Invalid = MakeZero();
			Utils.memset(Invalid.Values, 0xff);
		}

		internal static AccessCode MakeZero()
		{
			return new AccessCode(new byte[Size], directly: true);
		}

		public static bool CanMake(string src, string separator)
		{
			int count = 0;
			for (int i = 0; i < src.Length; i++)
            {
				if (src[i] >= '0' && src[i] <= '9')
					count++;
				else if (src[i] != separator[0])
					return false;
            }
			return count == Size * 2;
		}

		public static bool CanMake(string src)
		{
			return CanMake(src, null);
		}

		public static AccessCode Make(string src, string separator)
		{
			AccessCode result = MakeZero();
			int ptr = 0;
			for (int i = 0; i < src.Length; i++)
			{
				if (src[i] == separator[0])
					continue;
				int c = src[i] - '0';
				if ((ptr & 1) == 0)
                {
					result.Values[ptr >> 1] = (byte)(c << 4);
                } else
                {
					result.Values[ptr >> 1] |= (byte)c;
				}
				ptr++;
			}
			return result;
		}

		public static AccessCode Make(string src)
		{
			return Make(src, " ");
		}

		public AccessCode(byte[] values)
			: this(values, directly: false)
		{
		}

		private AccessCode(byte[] values, bool directly)
		{
			this = default;
			if (values == null)
			{
				throw new ArgumentNullException("values");
			}
			if (values.Length != Size)
			{
				throw new ArgumentException("The length of `values` is invalid.", "values");
			}
			Values = (directly ? values : ((byte[])values.Clone()));
		}

		public byte[] GetValues()
		{
			return (byte[])ValuesRef.Clone();
		}

		public int GetDigit(int digitIndex)
		{
			if (digitIndex > Size * 2)
				return 0;
			byte b = Values[digitIndex >> 1];
			if ((digitIndex & 1) == 0)
				return b >> 4;
			else
				return b & 0xf;
		}

		public bool Equals(AccessCode other)
		{
			return EqualsImpl(ValuesRef, other.ValuesRef);
		}

		public int CompareTo(AccessCode other)
		{
			if (LessImpl(ValuesRef, other.ValuesRef))
			{
				return -1;
			}
			if (LessImpl(other.ValuesRef, ValuesRef))
			{
				return 1;
			}
			return 0;
		}

		public string ToString(string separator)
		{
			string ret = "";
			for (int i = 0; i < Size/2; i++)
            {
				if (i != 0 && separator != null)
					ret += separator;
				ret += Values[i * 2] >> 4;
				ret += Values[i * 2] & 0xf;
				ret += Values[i * 2 + 1] >> 4;
				ret += Values[i * 2 + 1] & 0xf;
			}
			return ret;
		}

		public override bool Equals(object obj)
		{
			if (obj is AccessCode code)
			{
				return EqualsImpl(ValuesRef, code.ValuesRef);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return InnerUtil.MakeHashCode(ValuesRef);
		}

		public override string ToString()
		{
			return ToString(null);
		}

		public static bool operator ==(AccessCode l, AccessCode r)
		{
			return EqualsImpl(l.ValuesRef, r.ValuesRef);
		}

		public static bool operator !=(AccessCode l, AccessCode r)
		{
			return !EqualsImpl(l.ValuesRef, r.ValuesRef);
		}

		public static bool operator <(AccessCode l, AccessCode r)
		{
			return LessImpl(l.ValuesRef, r.ValuesRef);
		}

		public static bool operator >(AccessCode l, AccessCode r)
		{
			return LessImpl(r.ValuesRef, l.ValuesRef);
		}

		public static bool operator <=(AccessCode l, AccessCode r)
		{
			return !LessImpl(r.ValuesRef, l.ValuesRef);
		}

		public static bool operator >=(AccessCode l, AccessCode r)
		{
			return !LessImpl(l.ValuesRef, r.ValuesRef);
		}

		private static bool EqualsImpl(byte[] valuesL, byte[] valuesR)
		{
			return Utils.memcmp(valuesL, valuesR) == 0;
		}

		private static bool LessImpl(byte[] valuesL, byte[] valuesR)
		{
			return Utils.memcmp(valuesL, valuesR) < 0;
		}
	}
}
