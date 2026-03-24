using System;

namespace AMDaemon
{
	public sealed class JvsRotaryInput
	{
		public int ChannelCount => Values.Count;

		public LazyCollection<ushort> Values { get; private set; }

		internal JvsRotaryInput(IntPtr pointer)
		{
			Values = new LazyCollection<ushort>(() => 0, (int index) => (ushort) Api.dontcare_int(), cacheEnabled: false);
		}
	}
}
