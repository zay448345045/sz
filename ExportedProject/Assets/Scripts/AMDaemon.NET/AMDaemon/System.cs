using System.Runtime.InteropServices;

namespace AMDaemon
{
	public static class System
	{
		public static SerialId BoardId { get; private set; }

		public static RegionCode RegionCode
		{
			get
			{
				return Api.System_getRegionCode();
			}
		}

		public static SerialId KeychipId { get; private set; }

		public static uint ModelType
		{
			get
			{
				return Api.System_getModelType();
			}
		}

		public static string GameId
		{
			get
			{
				return Marshal.PtrToStringUni(Api.System_getGameId());
			}
		}

		public static bool IsDevelop
		{
			get
			{
				return Api.System_isDevelop();
			}
		}

		public static LazyCollection<Resolution> Resolutions { get; private set; }

		public static string AppRootPath
		{
			get
			{
				return Marshal.PtrToStringUni(Api.System_getAppRootPath());
			}
		}

		static System()
		{
			BoardId = new SerialId(Api.System_getBoardId());
			KeychipId = new SerialId(Api.System_getKeychipId());
			Resolutions = new LazyCollection<Resolution>(() => 2, (int index) => new Resolution(Api.Call(index, Api.System_getResolution)), true);
		}
	}
}
