using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class OptionImageInfo
	{
		private IntPtr Pointer { get; set; }

		public DateTime CreationTime
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.OptionImageInfo_creationTime_get(Pointer), DateTimeKind.Local);
			}
		}

		public string Name
		{
			get
			{
				return Marshal.PtrToStringUni(Api.OptionImageInfo_name_get(Pointer));
			}
		}

		internal OptionImageInfo(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
