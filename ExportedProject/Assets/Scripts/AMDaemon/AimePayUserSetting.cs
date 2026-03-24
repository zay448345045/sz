using System;

namespace AMDaemon
{
	public class AimePayUserSetting
	{
		private IntPtr Pointer { get; set; }

		public bool IsValid => Api.dontcare_bool(false);

		public AimeId AimeId => new AimeId((uint) Api.dontcare_int(-1));

		public bool IsCreditCardAvailable => Api.dontcare_bool(false);

		public bool CanSkipAimeHold => Api.dontcare_bool(true);

		internal AimePayUserSetting(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
