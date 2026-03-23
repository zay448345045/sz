using System;
using System.Runtime.InteropServices;

namespace MAI2
{
	public class Win32
	{
		private enum RawInputDeviceType : uint
		{
			MOUSE = 0u,
			KEYBOARD = 1u,
			HID = 2u
		}

		private struct RAWINPUTDEVICELIST
		{
			public IntPtr hDevice;

			public RawInputDeviceType Type;
		}

		public static bool getRawInputDeviceCount(out int mouse, out int keyboard, out int hid)
		{
			mouse = 0;
			keyboard = 0;
			hid = 0;
			uint size = (uint)Marshal.SizeOf(typeof(RAWINPUTDEVICELIST));
			uint NumDevices = 0u;
			GetRawInputDeviceList(null, ref NumDevices, size);
			if (NumDevices == 0)
			{
				mouse = (keyboard = (hid = 0));
				return true;
			}
			RAWINPUTDEVICELIST[] array = new RAWINPUTDEVICELIST[NumDevices];
			uint rawInputDeviceList = GetRawInputDeviceList(array, ref NumDevices, size);
			for (uint num = 0u; num < rawInputDeviceList; num++)
			{
				switch (array[num].Type)
				{
				case RawInputDeviceType.MOUSE:
					mouse++;
					break;
				case RawInputDeviceType.KEYBOARD:
					keyboard++;
					break;
				case RawInputDeviceType.HID:
					hid++;
					break;
				}
			}
			return true;
		}

		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern uint GetRawInputDeviceList([In][Out] RAWINPUTDEVICELIST[] RawInputDeviceList, ref uint NumDevices, uint Size);
	}
}
