using System.Runtime.InteropServices;

namespace AMDaemon.Abaas
{
	public static class Log
	{
		public static readonly int MaxErrorMessageUtf8Size = 65535;

		public static bool IsAvailable => false;

		public static string RootPath => Api.dontcare_string("");

		public static bool IsServerAlive => Api.dontcare_bool(true);

		public static bool IsUploading => Api.dontcare_bool(false);

		public static int UploadingFileCount => Api.dontcare_int(0);

		public static bool PutErrorMessage(string message)
		{
			return Api.dontcare_bool(true);
		}
	}
}
