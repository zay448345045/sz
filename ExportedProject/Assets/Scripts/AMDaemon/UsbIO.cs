namespace AMDaemon
{
	public static class UsbIO
	{
		// Temporarily not implement due to no usage in Sinmai

		public static bool IsAvailable => true;

		public static int NodeCount => Nodes.Count;

		public static LazyCollection<UsbIONode> Nodes { get; private set; }

		static UsbIO()
		{
			Nodes = new LazyCollection<UsbIONode>(() => IOHook.UsbIO.Nodes, (int index) => new UsbIONode(index), cacheEnabled: true);
		}
	}
}
