using System;
using System.Runtime.InteropServices;

namespace AMDaemon.Allnet
{
	public sealed class WiFiUnit
	{
		public static readonly int SerialLength = 20;

		public static readonly int MaxFirmVersionLength = 32;

		private IntPtr Pointer { get; set; }

		public bool IsCache => Api.dontcare_bool(false);

		public bool IsValid => Api.dontcare_bool(true);

		public bool IsAuthGood => Api.dontcare_bool(true);

		public string AuthGoodText => Api.dontcare_string("GOOD");

		public string Serial => Api.dontcare_string("12345123451234512345");

		public string FirmVersion => Api.dontcare_string("NotEmulated v0.0.0");

		public bool IsServerAlive => Api.dontcare_bool(true);

		public string ServerAliveText => Api.dontcare_string("ONLINE");

		public int AccessCount => Api.dontcare_int(3);

		public string MasterSerial => Api.dontcare_string("00000000000000000000");

		internal WiFiUnit(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
