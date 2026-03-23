namespace AMDaemon
{
	public static class Network
	{
		public static bool IsAvailable
		{
			get
			{
				return Api.Network_isAvailable();
			}
		}

		public static bool IsLanAvailable
		{
			get
			{
				return Api.Network_isLanAvailable();
			}
		}

		public static bool IsLocationLanAvailable
		{
			get
			{
				return Api.Network_isLocationLanAvailable();
			}
		}

		public static bool IsWanAvailable
		{
			get
			{
				return Api.Network_isWanAvailable();
			}
		}

		public static NetworkProperty Property { get; private set; }

		public static NetworkTestInfo PowerOnTestInfo { get; private set; }

		public static bool CanStartTest
		{
			get
			{
				return Api.Network_canStartTest();
			}
		}

		public static NetworkTestInfo TestInfo { get; private set; }

		static Network()
		{
			Property = new NetworkProperty(Api.Network_getProperty());
			PowerOnTestInfo = new NetworkTestInfo(Api.Network_getPowerOnTestInfo());
			TestInfo = new NetworkTestInfo(Api.Network_getTestInfo());
		}

		public static bool StartTest()
		{
			return Api.Call(Api.Network_startTest);
		}
	}
}
