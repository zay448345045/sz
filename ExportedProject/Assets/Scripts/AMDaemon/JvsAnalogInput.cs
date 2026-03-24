using System;

namespace AMDaemon
{
	public sealed class JvsAnalogInput
	{
		private IntPtr Pointer { get; set; }

		public int ValidBitCount => Api.dontcare_int(0);

		public int ChannelCount => Api.dontcare_int(0);

		public LazyCollection<ushort> Values { get; private set; }

		internal JvsAnalogInput(IntPtr pointer)
		{
			Pointer = pointer;
			Values = new LazyCollection<ushort>(() => 0, (int index) => (ushort) Api.dontcare_int(), cacheEnabled: false);
		}
	}
}
