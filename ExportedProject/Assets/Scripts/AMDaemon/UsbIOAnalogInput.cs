using System;

namespace AMDaemon
{
	public sealed class UsbIOAnalogInput
	{
		public int ValidBitCount => 16;

		public int ChannelCount => Values.Count;

		public LazyCollection<ushort> Values { get; private set; }

		internal UsbIOAnalogInput(int node)
		{
			Values = new LazyCollection<ushort>(() => IOHook.UsbIO.Analogs[node], (int index) => (ushort)IOHook.Get("usb" + node + "_analog" + index), cacheEnabled: false);
		}
	}
}
