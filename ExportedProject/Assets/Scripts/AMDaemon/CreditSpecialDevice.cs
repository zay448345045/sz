using System;

namespace AMDaemon
{
	public sealed class CreditSpecialDevice
	{
		// Coin blocker

		public bool IsAvailable => true;

		public bool IsLockoutOn = false;

		public bool Lockout(bool on)
		{
			IsLockoutOn = on;
			return true;
		}
	}
}
