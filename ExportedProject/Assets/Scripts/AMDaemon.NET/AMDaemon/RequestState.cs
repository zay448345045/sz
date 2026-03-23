using System;

namespace AMDaemon
{
	public sealed class RequestState
	{
		private IntPtr Pointer { get; set; }

		public bool IsSent
		{
			get
			{
				return Api.Call(Pointer, Api.RequestState_isSent);
			}
		}

		public bool IsDone
		{
			get
			{
				return Api.Call(Pointer, Api.RequestState_isDone);
			}
		}

		public bool IsSucceeded
		{
			get
			{
				return Api.Call(Pointer, Api.RequestState_isSucceeded);
			}
		}

		internal RequestState(IntPtr pointer)
		{
			Pointer = pointer;
		}

		internal static RequestState ReplaceOrCreate(RequestState src, IntPtr pointer)
		{
			if (src == null)
			{
				return new RequestState(pointer);
			}
			src.Pointer = pointer;
			return src;
		}
	}
}
