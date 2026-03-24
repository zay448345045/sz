namespace AMDaemon
{
	public static class Input
	{
		public static InputUnit System { get; private set; }

		public static int PlayerCount => Players.Count;
		public static LazyCollection<InputUnit> Players { get; private set; }

		static Input()
		{
			System = new InputUnit("system");
			Players = new LazyCollection<InputUnit>(() => Core.PlayerCount, (int index) => new InputUnit(string.Format("player{0}", index)), cacheEnabled: true);
		}
	}
}
