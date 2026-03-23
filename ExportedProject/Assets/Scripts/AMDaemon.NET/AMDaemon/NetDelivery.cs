namespace AMDaemon
{
	public static class NetDelivery
	{
		public static bool IsAvailable
		{
			get
			{
				return Api.NetDelivery_isAvailable();
			}
		}

		public static bool IsExitNeeded
		{
			get
			{
				return Api.NetDelivery_isExitNeeded();
			}
		}

		public static bool IsExistsApp
		{
			get
			{
				return Api.NetDelivery_existsApp();
			}
		}

		public static NetDeliveryTimeInfo AppTimeInfo { get; private set; }

		public static NetDeliveryAppImageInfo AppImageInfo { get; private set; }

		public static bool IsExistsOption
		{
			get
			{
				return Api.NetDelivery_existsOption();
			}
		}

		public static NetDeliveryTimeInfo OptionTimeInfo { get; private set; }

		public static NetDeliveryOptionImageInfo OptionImageInfo { get; private set; }

		static NetDelivery()
		{
			AppTimeInfo = new NetDeliveryTimeInfo(Api.NetDelivery_getAppTimeInfo());
			AppImageInfo = new NetDeliveryAppImageInfo(Api.NetDelivery_getAppImageInfo());
			OptionTimeInfo = new NetDeliveryTimeInfo(Api.NetDelivery_getOptionTimeInfo());
			OptionImageInfo = new NetDeliveryOptionImageInfo(Api.NetDelivery_getOptionImageInfo());
		}
	}
}
