namespace AMDaemon
{
	public static class Input
	{
		public static InputUnit System { get; private set; }

		public static int PlayerCount
		{
			get
			{
				return Players.Count;
			}
		}

		public static LazyCollection<InputUnit> Players { get; private set; }

		static Input()
		{
			System = new InputUnit(Api.Input_getSystem());
			Players = new LazyCollection<InputUnit>(Api.Input_getPlayerCount, (int index) => new InputUnit(Api.Call(index, Api.Input_getPlayer)), true);
		}
	}
}
