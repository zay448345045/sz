using System;
using System.Collections.Generic;

namespace AMDaemon
{
	[Serializable]
	public struct Resolution : IEquatable<Resolution>
	{
		public int Width { get; private set; }

		public int Height { get; private set; }

		internal Resolution(int idx)
		{
			this = default;
			Width = STConfig.am.video.monitor[idx].width;
			Height = STConfig.am.video.monitor[idx].height;
		}

		public bool Equals(Resolution other)
		{
			if (Width == other.Width)
			{
				return Height == other.Height;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is Resolution resolution)
			{
				return Equals(resolution);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return Width + Height * 65536;
		}

		public override string ToString()
		{
			return Width + "x" + Height;
		}

		public static bool operator ==(Resolution l, Resolution r)
		{
			return EqualityComparer<Resolution>.Default.Equals(l, r);
		}

		public static bool operator !=(Resolution l, Resolution r)
		{
			return !(l == r);
		}
	}
}
