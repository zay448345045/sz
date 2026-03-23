using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public static class Core
	{
		internal delegate void ExecuteEventHandler();

		public static string LibraryVersion
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Core_getLibraryVersion());
			}
		}

		public static bool IsReady
		{
			get
			{
				return Api.Core_isReady();
			}
		}

		public static bool IsExited
		{
			get
			{
				return Api.Core_isExited();
			}
		}

		public static int PlayerCount
		{
			get
			{
				return Api.Core_getPlayerCount();
			}
		}

		public static Action<DaemonException> ExceptionHook { get; set; }

		public static string Language
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Core_getLanguage());
			}
		}

		public static RequestState LastPreloadState { get; private set; }

		internal static event ExecuteEventHandler PreExecute;

		internal static event ExecuteEventHandler PostExecute;

		static Core()
		{
			ExceptionHook = null;
		}

		public static void Execute()
		{
			if (Core.PreExecute != null)
			{
				Core.PreExecute();
			}
			Api.CallAction(Api.Core_execute);
			if (Core.PostExecute != null)
			{
				Core.PostExecute();
			}
		}

		public static void Kill()
		{
			Kill(NextProcess.Auto);
		}

		public static void Kill(NextProcess nextProcess)
		{
			Api.CallAction(nextProcess, Api.Core_kill);
		}

		public static bool ChangeLanguage(string language)
		{
			return Api.Call(language, Api.Core_changeLanguage);
		}

		public static void Reboot()
		{
			Api.CallAction(Api.Core_reboot);
		}

		public static bool PreloadDataSection()
		{
			IntPtr intPtr = Api.Call(Api.Core_preloadDataSection);
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			LastPreloadState = RequestState.ReplaceOrCreate(LastPreloadState, intPtr);
			return true;
		}
	}
}
