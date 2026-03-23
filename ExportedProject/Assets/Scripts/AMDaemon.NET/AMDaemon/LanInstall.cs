namespace AMDaemon
{
	public static class LanInstall
	{
		public static bool IsAvailable
		{
			get
			{
				return Api.LanInstall_isAvailable();
			}
		}

		public static bool IsClient
		{
			get
			{
				return Api.LanInstall_isClient();
			}
		}

		public static bool IsServer
		{
			get
			{
				return Api.LanInstall_isServer();
			}
		}

		public static bool IsExitNeeded
		{
			get
			{
				return Api.LanInstall_isExitNeeded();
			}
		}

		public static int ServerCount
		{
			get
			{
				return Api.LanInstall_getServerCount();
			}
		}
	}
}
