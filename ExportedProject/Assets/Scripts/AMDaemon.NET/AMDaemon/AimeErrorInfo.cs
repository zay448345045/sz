using System;

namespace AMDaemon
{
	public sealed class AimeErrorInfo : ErrorInfo
	{
		private IntPtr Pointer { get; set; }

		public AimeErrorId Id
		{
			get
			{
				return Api.Call(Pointer, Api.AimeErrorInfo_getId);
			}
		}

		public AimeErrorCategory Category
		{
			get
			{
				return Api.Call(Pointer, Api.AimeErrorInfo_getCategory);
			}
		}

		internal AimeErrorInfo(IntPtr pointer)
			: base(Api.Call(pointer, Api.AimeErrorInfo_base))
		{
			Pointer = pointer;
		}
	}
}
