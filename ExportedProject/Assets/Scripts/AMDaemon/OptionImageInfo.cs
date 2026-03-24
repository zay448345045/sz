using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class OptionImageInfo
	{
		public static readonly int NameLength = 4; // guessed

		public int Index { get; private set; }

		public DateTime CreationTime = DateTime.Now;

		public string Name {get; private set; }

		internal OptionImageInfo(int index)
		{
			Index = index;
		}
	}
}
