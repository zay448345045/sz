using System;

namespace AMDaemon
{
	public sealed class NetDeliveryAppImageInfo
	{
		public NetDeliveryStatus Status = NetDeliveryStatus.UpToDate;

		public NetDeliveryProgress Progress = new NetDeliveryProgress(100, 100);

		public Version Version = Version.Make("1.57.00"); // FIXME

		public DateTime CreationTime = DateTime.Now;
	}
}
