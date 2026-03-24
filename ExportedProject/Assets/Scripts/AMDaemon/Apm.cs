namespace AMDaemon
{
	public static class Apm
	{
		public static ApmGameExitReason LastGameExitReason = ApmGameExitReason.Game; // made up

		public static bool StartGame(Version appVersion, string gameId, bool withAime)
		{
			return true;
		}

		public static bool ExitGame(bool test)
		{
			return true;
		}

		public static bool ExitGame()
		{
			return ExitGame(test: false);
		}
	}
}
