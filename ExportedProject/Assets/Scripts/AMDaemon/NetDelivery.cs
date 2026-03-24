namespace AMDaemon
{
	public static class NetDelivery
	{
		public static bool IsAvailable => STConfig.am.net_delivery.enable;

		public static bool IsExitNeeded = false;

		public static bool IsExistsApp = true;

		public static NetDeliveryTimeInfo AppTimeInfo { get; private set; }

		public static NetDeliveryAppImageInfo AppImageInfo { get; private set; }

		public static bool IsExistsOption;

		public static NetDeliveryTimeInfo OptionTimeInfo { get; private set; }

		public static NetDeliveryOptionImageInfo OptionImageInfo { get; private set; }

		static NetDelivery()
		{
			IsExistsOption = false;
			AppTimeInfo = new NetDeliveryTimeInfo();
			AppImageInfo = new NetDeliveryAppImageInfo();
			OptionTimeInfo = new NetDeliveryTimeInfo();
			OptionImageInfo = new NetDeliveryOptionImageInfo();
		}
	}
}
