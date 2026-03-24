using System;

namespace AMDaemon
{
	public sealed class UsbIONode
	{
		public UsbIOSwitchInput SwitchInput { get; private set; }

		public UsbIOAnalogInput AnalogInput { get; private set; }

		public UsbIORotaryInput RotaryInput { get; private set; }

		public UsbIOUniqueInput UniqueInput { get; private set; }

		public UsbIOGeneralOutput GeneralOutput { get; private set; }

		public UsbIOPwmOutput PwmOutput { get; private set; }

		public UsbIOUniqueOutput UniqueOutput { get; private set; }

		internal UsbIONode(int index)
		{
			SwitchInput = new UsbIOSwitchInput(index);
			AnalogInput = new UsbIOAnalogInput(index);
			RotaryInput = new UsbIORotaryInput(index);
			UniqueInput = new UsbIOUniqueInput(IntPtr.Zero);
			GeneralOutput = new UsbIOGeneralOutput(index);
			PwmOutput = new UsbIOPwmOutput(index);
			UniqueOutput = new UsbIOUniqueOutput(IntPtr.Zero);
		}
	}
}
