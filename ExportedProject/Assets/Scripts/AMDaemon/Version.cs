using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	[Serializable]
	public struct Version : IEquatable<Version>, IComparable<Version>
	{
		public static readonly uint MajorLimit = 0xffff;

		public static readonly uint MinorLimit = 0xff;

		public static readonly uint PatchLimit = 0xff;

		public static readonly Version Zero = new Version(0);

		public uint Value { get; private set; }

		public uint Major => Value >> 16;

		public uint Minor => (Value >> 8) & 0xff;

		public uint Patch => Value & 0xff;

		public static bool CanMake(uint major, uint minor, uint patch)
		{
			return major <= 0xffff && minor <= 0xff && patch <= 0xff;
		}

		public static Version Make(uint major, uint minor, uint patch)
		{
			uint v = (major << 16) | (minor << 8) | patch;
			return new Version(v);
		}

		public static bool CanMake(string src)
		{
			string[] comps = src.Split('.');
			if (comps.Length != 3)
				return false;
			if (!UInt32.TryParse(comps[0], out uint major))
				return false;
			if (!UInt32.TryParse(comps[1], out uint minor))
				return false;
			if (!UInt32.TryParse(comps[2], out uint patch))
				return false;
			return CanMake(major, minor, patch);
		}

		public static Version Make(string src)
		{
			string[] comps = src.Split('.');
			uint major = UInt32.Parse(comps[0]);
			uint minor = UInt32.Parse(comps[1]);
			uint patch = UInt32.Parse(comps[2]);
			return Make(major, minor, patch);
		}

		internal Version(uint value)
		{
			this = default;
			Value = value;
		}

		public bool Equals(Version other)
		{
			return Value == other.Value;
		}

		public int CompareTo(Version other)
		{
			return Value.CompareTo(other.Value);
		}

		public string ToString(bool withoutPatch)
		{
			if (withoutPatch) {
				return string.Format("{0}.{1}", Major, Minor);
			} else {
				return string.Format("{0}.{1}.{2}", Major, Minor, Patch);
			}
		}

		public override bool Equals(object obj)
		{
			if (obj is Version version)
			{
				return Equals(version);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Value.GetHashCode();
		}

		public override string ToString()
		{
			return ToString(withoutPatch: false);
		}

		public static bool operator ==(Version l, Version r)
		{
			return l.Value == r.Value;
		}

		public static bool operator !=(Version l, Version r)
		{
			return l.Value != r.Value;
		}

		public static bool operator <(Version l, Version r)
		{
			return l.Value < r.Value;
		}

		public static bool operator >(Version l, Version r)
		{
			return l.Value > r.Value;
		}

		public static bool operator <=(Version l, Version r)
		{
			return l.Value <= r.Value;
		}

		public static bool operator >=(Version l, Version r)
		{
			return l.Value >= r.Value;
		}
	}
}
