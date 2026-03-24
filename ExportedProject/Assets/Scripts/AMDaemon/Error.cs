using System;

namespace AMDaemon
{
	public static class Error
	{
		public static readonly int NumberLimit = 0xffff;

		public static readonly int SubNumberLimit = 999;

		public static ErrorInfo Info { get; private set; }

		public static bool IsOccurred => Info.IsOccurred;

		public static int Number => Info.Number;

		public static int SubNumber => Info.SubNumber;

		public static string Message => Info.Message;

		public static ErrorResetType ResetType => Info.ResetType;

		public static bool CanReset => true;

		public static DateTime Time => Info.Time;

		public static ErrorLog Log { get; private set; }

		static Error()
		{
			Info = new ErrorInfo();
			Log = new ErrorLog();
		}

		public static string MakeNumberString()
		{
			return Info.MakeNumberString();
		}

		public static bool Set(int number, int subNumber)
		{
			Info.Number = number;
			Info.SubNumber = subNumber;
			return true;
		}

		public static bool Set(int number)
		{
			return Set(number, 0);
		}

		public static bool Reset()
		{
			Info.IsOccurred = false;
			return true;
		}

		public static bool ClearLog()
		{
			return true;
		}
	}
}
