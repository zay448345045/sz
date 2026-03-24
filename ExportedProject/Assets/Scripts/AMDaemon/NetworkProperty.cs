using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class NetworkProperty
	{
		public bool IsValid = false;

		public bool IsDhcpEnabled = false;

		public string Address = "127.0.0.1";

		public string SubnetMask = "255.0.0.0";

		public string Gateway = "0.0.0.0";

		public string PrimaryDns = "8.8.8.8";

		public string SecondaryDns = "8.8.4.4";
	}
}
