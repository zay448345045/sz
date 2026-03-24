using System.Runtime.InteropServices;

namespace AMDaemon
{
	public static class System
	{
		public static readonly int GameIdLength = 4;

		public static SerialId BoardId;

		public static RegionCode RegionCode;

		public static SerialId KeychipId;

		public static uint ModelType = 1;

		public static string GameId;

		public static bool IsDevelop = false;

		public static LazyCollection<Resolution> Resolutions { get; private set; }

		public static string AppRootPath => MAI2System.Path.AmfsMount;

		static System()
		{
			BoardId = new SerialId(STConfig.segatools.getValue("keychip", "platformId", "ACA2-99A00000206"));
			KeychipId = new SerialId(STConfig.segatools.getValue("keychip", "id", "A01E-99A00000206"));
			GameId = STConfig.segatools.getValue("keychip", "gameId", "SDEZ");
			RegionCode = (RegionCode) STConfig.segatools.getIntValue("keychip", "region", (int)RegionCode.Japan);
			Resolutions = new LazyCollection<Resolution>(() => STConfig.am.video.monitor.Length, (int index) => new Resolution(index), cacheEnabled: true);
		}
	}
}
