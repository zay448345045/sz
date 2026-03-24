using System;

namespace AMDaemon
{
	public sealed class NetDeliveryOptionImageInfo
	{
		public NetDeliveryStatus Status = NetDeliveryStatus.UpToDate;

		public NetDeliveryProgress Progress => new NetDeliveryProgress(1,1);

		public NetDeliveryProgress OptionalProgress => new NetDeliveryProgress(1,1);

		public NetDeliveryProgress TotalProgress => new NetDeliveryProgress(2,2);

	}
}
