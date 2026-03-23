using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public class AimePayLocationInfo
	{
		private IntPtr Pointer { get; set; }

		public bool IsValid
		{
			get
			{
				return Api.Call(Pointer, Api.AimePayLocationInfo_valid);
			}
		}

		public string Name
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.AimePayLocationInfo_getName));
			}
		}

		public string CompanyName
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.AimePayLocationInfo_getCompanyName));
			}
		}

		internal AimePayLocationInfo(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
