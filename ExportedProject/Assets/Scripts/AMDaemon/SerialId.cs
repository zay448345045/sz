using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class SerialId : IEquatable<SerialId>
	{
		public static readonly int StandardLength = 16;

		public static readonly int ShortLength = 11;

		public string Value;

		public string ShortValue => Value.Substring(0,4)+Value.Substring(5,7);

		public bool IsEmpty => Value.Length > 0;

		internal SerialId(string id)
		{
			Value = id;
		}

		public bool Equals(SerialId other)
		{
			if (other != null)
			{
				return Value.Equals(other.Value);
			}
			return false;
		}

		public string ToString(bool useShort)
		{
			return useShort ? Value : ShortValue;
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as SerialId);
		}

		public override int GetHashCode()
		{
			return (Value + ShortValue).GetHashCode();
		}

		public override string ToString()
		{
			return Value;
		}

		public static bool operator ==(SerialId l, SerialId r)
		{
			return EqualityComparer<SerialId>.Default.Equals(l, r);
		}

		public static bool operator !=(SerialId l, SerialId r)
		{
			return !(l == r);
		}
	}
}
