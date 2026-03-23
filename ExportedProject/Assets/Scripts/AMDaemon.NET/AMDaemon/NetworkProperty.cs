using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class NetworkProperty
	{
		private IntPtr Pointer { get; set; }

		public bool IsValid
		{
			get
			{
				return Api.Call(Pointer, Api.NetworkProperty_valid);
			}
		}

		public bool IsDhcpEnabled
		{
			get
			{
				return Api.Call(Pointer, Api.NetworkProperty_isDhcpEnabled);
			}
		}

		public string Address
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.NetworkProperty_getAddress));
			}
		}

		public string SubnetMask
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.NetworkProperty_getSubnetMask));
			}
		}

		public string Gateway
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.NetworkProperty_getGateway));
			}
		}

		public string PrimaryDns
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.NetworkProperty_getPrimaryDns));
			}
		}

		public string SecondaryDns
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.NetworkProperty_getSecondaryDns));
			}
		}

		internal NetworkProperty(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
