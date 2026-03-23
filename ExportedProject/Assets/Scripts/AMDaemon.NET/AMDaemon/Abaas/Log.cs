using System.Runtime.InteropServices;

namespace AMDaemon.Abaas
{
	public static class Log
	{
		public static bool IsAvailable
		{
			get
			{
				return Api.abaas_Log_isAvailable();
			}
		}

		public static string RootPath
		{
			get
			{
				return Marshal.PtrToStringUni(Api.abaas_Log_getRootPath());
			}
		}

		public static bool IsServerAlive
		{
			get
			{
				return Api.abaas_Log_isServerAlive();
			}
		}

		public static bool IsUploading
		{
			get
			{
				return Api.abaas_Log_isUploading();
			}
		}

		public static int UploadingFileCount
		{
			get
			{
				return Api.abaas_Log_getUploadingFileCount();
			}
		}

		public static bool PutErrorMessage(string message)
		{
			return Api.Call(message, Api.abaas_Log_putErrorMessage);
		}
	}
}
