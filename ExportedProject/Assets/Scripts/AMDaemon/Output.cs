namespace AMDaemon
{
	public static class Output
	{
		public static OutputUnit System { get; private set; }

		public static int PlayerCount => Players.Count;

		public static LazyCollection<OutputUnit> Players { get; private set; }

		static Output()
		{
			System = new OutputUnit("system");
			Players = new LazyCollection<OutputUnit>(() => Core.PlayerCount, (int index) => new OutputUnit(string.Format("player{0}", index)), cacheEnabled: true);
		}
	}
}
