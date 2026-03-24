namespace AMDaemon
{
	public static class Jvs
	{
		// Jvs no longer present on ALLS. No value to try to support at all
		public static bool IsAvailable => false;

		public static int NodeCount => Api.dontcare_int(0);

		public static LazyCollection<JvsNode> Nodes { get; private set; }

		static Jvs()
		{
			Nodes = new LazyCollection<JvsNode>(() => 0, (int index) => new JvsNode(Api.dontcare_ptr()), cacheEnabled: true);
		}
	}
}
