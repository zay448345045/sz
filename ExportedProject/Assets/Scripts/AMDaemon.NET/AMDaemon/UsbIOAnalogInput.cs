using System;

namespace AMDaemon
{
	public sealed class UsbIOAnalogInput
	{
		private IntPtr Pointer { get; set; }

		public int ValidBitCount
		{
			get
			{
				return Api.Call(Pointer, Api.UsbIOAnalogInput_getValidBitCount);
			}
		}

		public int ChannelCount
		{
			get
			{
				return Values.Count;
			}
		}

		public LazyCollection<ushort> Values { get; private set; }

		internal UsbIOAnalogInput(IntPtr pointer)
		{
			Pointer = pointer;
			Values = new LazyCollection<ushort>(() => Api.Call(pointer, Api.UsbIOAnalogInput_getChannelCount), (int index) => Api.Call(pointer, index, Api.UsbIOAnalogInput_getValue), false);
		}
	}
}
