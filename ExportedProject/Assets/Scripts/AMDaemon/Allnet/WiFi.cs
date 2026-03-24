using System;

namespace AMDaemon.Allnet
{
	public static class WiFi
	{
		public static readonly int MaxUnitCount = 10;

		public static bool IsAvailable => false;

		public static int UnitCount => Api.dontcare_int(0);

		public static LazyCollection<WiFiUnit> Units { get; private set; }

		public static bool IsUnitCacheSaved => Api.dontcare_bool(true);

		static WiFi()
		{
			Units = new LazyCollection<WiFiUnit>(() => 0, (int index) => new WiFiUnit(Api.dontcare_ptr()), cacheEnabled: true);
		}

		public static void SaveUnitCache()
		{
			Api.dontcare_void();
		}

		public static void ClearUnitCache()
		{
			Api.dontcare_void();
		}
	}
}
