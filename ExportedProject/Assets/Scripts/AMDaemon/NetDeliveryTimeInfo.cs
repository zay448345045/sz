using System;

namespace AMDaemon
{
	public sealed class NetDeliveryTimeInfo
	{
		public DateTime Order = DateTime.Now;

		public DateTime Release = DateTime.Now;

		public bool IsExistsImage = true;
	}
}
