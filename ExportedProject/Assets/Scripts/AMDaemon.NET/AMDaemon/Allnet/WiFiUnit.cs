using System;
using System.Runtime.InteropServices;

namespace AMDaemon.Allnet
{
	public sealed class WiFiUnit
	{
		private IntPtr Pointer { get; set; }

		public bool IsCache
		{
			get
			{
				return Api.Call(Pointer, Api.allnet_WiFiUnit_isCache);
			}
		}

		public bool IsValid
		{
			get
			{
				return Api.Call(Pointer, Api.allnet_WiFiUnit_valid);
			}
		}

		public bool IsAuthGood
		{
			get
			{
				return Api.Call(Pointer, Api.allnet_WiFiUnit_isAuthGood);
			}
		}

		public string AuthGoodText
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.allnet_WiFiUnit_getAuthGoodText));
			}
		}

		public string Serial
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.allnet_WiFiUnit_getSerial));
			}
		}

		public string FirmVersion
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.allnet_WiFiUnit_getFirmVersion));
			}
		}

		public bool IsServerAlive
		{
			get
			{
				return Api.Call(Pointer, Api.allnet_WiFiUnit_isServerAlive);
			}
		}

		public string ServerAliveText
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.allnet_WiFiUnit_getServerAliveText));
			}
		}

		public int AccessCount
		{
			get
			{
				return Api.Call(Pointer, Api.allnet_WiFiUnit_getAccessCount);
			}
		}

		public string MasterSerial
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.allnet_WiFiUnit_getMasterSerial));
			}
		}

		internal WiFiUnit(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
