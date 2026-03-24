using System;

namespace AMDaemon
{
	public sealed class CanPort
	{
		public int TargetCount => Api.dontcare_int(0);

		public LazyCollection<CanTarget> Targets { get; private set; }

		internal CanPort(IntPtr pointer)
		{
			Targets = new LazyCollection<CanTarget>(() => 0, (int index) => new CanTarget(Api.dontcare_ptr()), cacheEnabled: true);
		}
	}
}
