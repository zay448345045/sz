using System;

namespace AMDaemon
{
	public sealed class UsbIORotaryInput
	{
		public int ChannelCount => Values.Count;

		public LazyCollection<ushort> Values { get; private set; }

		internal UsbIORotaryInput(int node)
		{
			Values = new LazyCollection<ushort>(() => IOHook.UsbIO.Rotaries[node], (int index) => (ushort)IOHook.Get("usb" + node + "_rotary" + index));
		}
	}
}
