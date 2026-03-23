using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public class ErrorInfo
	{
		private IntPtr Pointer { get; set; }

		public bool IsOccurred
		{
			get
			{
				return Api.Call(Pointer, Api.ErrorInfo_isOccurred);
			}
		}

		public int Number
		{
			get
			{
				return Api.Call(Pointer, Api.ErrorInfo_getNumber);
			}
		}

		public int SubNumber
		{
			get
			{
				return Api.Call(Pointer, Api.ErrorInfo_getSubNumber);
			}
		}

		public string Message
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.ErrorInfo_getMessage));
			}
		}

		public ErrorResetType ResetType
		{
			get
			{
				return Api.Call(Pointer, Api.ErrorInfo_getResetType);
			}
		}

		public DateTime Time
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.Call(Pointer, Api.ErrorInfo_getTime), DateTimeKind.Local);
			}
		}

		internal ErrorInfo(IntPtr pointer)
		{
			Pointer = pointer;
		}

		public string MakeNumberString()
		{
			return Marshal.PtrToStringUni(Api.Call(Pointer, Api.ErrorInfo_makeNumberString));
		}

		public override string ToString()
		{
			return Marshal.PtrToStringUni(Api.Call(Pointer, Api.ErrorInfo_toString));
		}
	}
}
