using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public class AimePayLocationInfo
	{
		public static readonly int MaxNameLength = 127; // made up

		public static readonly int MaxCompanyNameLength = 127; // made up

		private IntPtr Pointer { get; set; }

		public bool IsValid => Api.dontcare_bool(false);

		public string Name => Api.dontcare_string("AimePayLocationName_NOTIMPL");

		public string CompanyName => Api.dontcare_string("AimePayLocationCompany_NOTIMPL");

		internal AimePayLocationInfo(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
