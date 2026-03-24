namespace AMDaemon
{
	public static class LanInstall
	{
		public static bool IsAvailable => STConfig.am.lan_install.enable;

		public static bool IsClient => !IsServer;

		public static bool IsServer => STConfig.am.lan_install.server;

		public static bool IsExitNeeded = false;

		public static int ServerCount => 1;
	}
}
