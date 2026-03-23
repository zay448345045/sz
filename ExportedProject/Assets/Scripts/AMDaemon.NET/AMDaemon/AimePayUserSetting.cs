using System;

namespace AMDaemon
{
	public class AimePayUserSetting
	{
		private IntPtr Pointer { get; set; }

		public bool IsValid
		{
			get
			{
				return Api.Call(Pointer, Api.AimePayUserSetting_valid);
			}
		}

		public AimeId AimeId
		{
			get
			{
				return new AimeId(Api.Call(Pointer, Api.AimePayUserSetting_getAimeId));
			}
		}

		public bool IsCreditCardAvailable
		{
			get
			{
				return Api.Call(Pointer, Api.AimePayUserSetting_isCreditCardAvailable);
			}
		}

		public bool CanSkipAimeHold
		{
			get
			{
				return Api.Call(Pointer, Api.AimePayUserSetting_canSkipAimeHold);
			}
		}

		internal AimePayUserSetting(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
