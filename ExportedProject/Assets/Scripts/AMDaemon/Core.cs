using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine;

namespace AMDaemon
{
	public static class Core
	{
		internal delegate void ExecuteEventHandler();

		public static readonly int MaxLanguageNameLength = 8; // made-up

		public static string LibraryVersion = "AMWithoutDaemon.NET v.1.0.0";

		public static bool IsReady => true;

		public static bool IsExited = false;

		public static int PlayerCount => STConfig.am.common.max_player;

		public static Action<DaemonException> ExceptionHook;

		public static string Language = "ja-JP";

		public static RequestState LastPreloadState = RequestState.Initial;

		internal static event ExecuteEventHandler PreExecute;

		internal static event ExecuteEventHandler PostExecute;

		static Core()
		{
			PreExecute = null;
			PostExecute = null;
			ExceptionHook = null;
		}

		public static void Execute()
		{
			PreExecute?.Invoke();

			IOHook.Execute();
			Aime.Execute();
			Backup.ExecuteSave();

			PostExecute?.Invoke();
		}

		public static void Kill()
		{
			Kill(NextProcess.Auto);
		}

		public static void Kill(NextProcess nextProcess)
		{
            UDebug.WriteLine("Kill has been requested due to " + nextProcess.ToString());
            UDebug.WriteLine(Environment.StackTrace);
			// Environment.Exit(0);
		}

		public static bool ChangeLanguage(string language)
		{
			Language = language;
			return true;
		}

		public static void Reboot()
		{
            Kill(NextProcess.Reboot);
		    // Application.Quit();
        }

		public static bool PreloadDataSection()
		{
			LastPreloadState = RequestState.ReplaceOrCreate(LastPreloadState, 3);
			return true;
		}
	}
}
