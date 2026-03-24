namespace AMDaemon
{
	public static class Can
	{
		// Not present in ALLS

		public static readonly int MaxPacketDataSize = 8;

		public static readonly byte MaxPacketPriority = 15;

		public static readonly byte DefaultPacketPriority = 15;

		public static bool IsAvailable => false;

		public static int PortCount => 0;

		public static LazyCollection<CanPort> Ports { get; private set; }

		static Can()
		{
			Ports = new LazyCollection<CanPort>(() => 0, (int index) => new CanPort(Api.dontcare_ptr()), cacheEnabled: true);
		}
	}
}
