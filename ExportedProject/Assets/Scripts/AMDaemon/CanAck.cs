using System;

namespace AMDaemon
{
	public sealed class CanAck
	{
		public bool IsExists => Api.dontcare_bool(false);

		public byte Command => (byte) Api.dontcare_int();

		public bool IsError => Api.dontcare_bool(false);

		public CanErrorReport ErrorReport => (CanErrorReport)Api.dontcare_int();

		public int DataSize => Api.dontcare_int();

		public byte[] GetData()
		{
			Api.dontcare_void();
			return null;
		}
	}
}
