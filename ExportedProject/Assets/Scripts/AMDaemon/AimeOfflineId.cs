using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	[Serializable]
	public struct AimeOfflineId : IEquatable<AimeOfflineId>, IComparable<AimeOfflineId>
	{
		public static readonly int Size = 0x11;

		public static readonly AimeOfflineId Zero = MakeZero();

		internal byte[] Values { get; private set; }

		internal byte[] ValuesRef => Values ?? Zero.Values;

		public bool IsValid => Validate();

		private bool Validate()
        {
			if (Type == AimeOfflineIdType.AccessCode)
            {
				return AccessCode.Validate(Values);
			} else if (Type == AimeOfflineIdType.FeliCaId)
            {
				return true;
            }
			return false;
        }

		public AimeOfflineIdType Type => (AimeOfflineIdType)Values[0];

		internal static AimeOfflineId MakeZero()
		{
			return new AimeOfflineId(new byte[Size], directly: true);
		}

		public static AimeOfflineId Make(AccessCode accessCode)
		{
			AimeOfflineId result = MakeZero();
			result.Values[0] = (int)AimeOfflineIdType.AccessCode;
			accessCode.Values.CopyTo(result.Values, 1);
			return result;
		}

		public static AimeOfflineId Make(FeliCaId feliCaId)
		{
			AimeOfflineId result = MakeZero();
			result.Values[0] = (int)AimeOfflineIdType.FeliCaId;
			feliCaId.Values.CopyTo(result.Values, 1);
			return result;
		}

		public AimeOfflineId(byte[] values)
			: this(values, directly: false)
		{
		}

		private AimeOfflineId(byte[] values, bool directly)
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

		public AccessCode GetAccessCodeData()
		{
			AccessCode result = AccessCode.MakeZero();
			Array.Copy(Values, 1, result.Values, 0, result.Values.Length);
			return result;
		}

		public FeliCaId GetFeliCaIdData()
		{
			FeliCaId result = FeliCaId.MakeZero();
			Array.Copy(Values, 1, result.Values, 0, result.Values.Length);
			return result;
		}

		public bool Equals(AimeOfflineId other)
		{
			return EqualsImpl(ValuesRef, other.ValuesRef);
		}

		public int CompareTo(AimeOfflineId other)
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

		public override bool Equals(object obj)
		{
			if (obj is AimeOfflineId id)
			{
				return EqualsImpl(ValuesRef, id.ValuesRef);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return InnerUtil.MakeHashCode(ValuesRef);
		}

		public override string ToString()
		{
			return Utils.bin2hex(Values);
		}

		public static bool operator ==(AimeOfflineId l, AimeOfflineId r)
		{
			return EqualsImpl(l.ValuesRef, r.ValuesRef);
		}

		public static bool operator !=(AimeOfflineId l, AimeOfflineId r)
		{
			return !EqualsImpl(l.ValuesRef, r.ValuesRef);
		}

		public static bool operator <(AimeOfflineId l, AimeOfflineId r)
		{
			return LessImpl(l.ValuesRef, r.ValuesRef);
		}

		public static bool operator >(AimeOfflineId l, AimeOfflineId r)
		{
			return LessImpl(r.ValuesRef, l.ValuesRef);
		}

		public static bool operator <=(AimeOfflineId l, AimeOfflineId r)
		{
			return !LessImpl(r.ValuesRef, l.ValuesRef);
		}

		public static bool operator >=(AimeOfflineId l, AimeOfflineId r)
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
