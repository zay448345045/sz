using System;

namespace AMDaemon
{
	public static class Error
	{
		public static readonly int NumberLimit;

		public static readonly int SubNumberLimit;

		public static ErrorInfo Info { get; private set; }

		public static bool IsOccurred
		{
			get
			{
				return Info.IsOccurred;
			}
		}

		public static int Number
		{
			get
			{
				return Info.Number;
			}
		}

		public static int SubNumber
		{
			get
			{
				return Info.SubNumber;
			}
		}

		public static string Message
		{
			get
			{
				return Info.Message;
			}
		}

		public static ErrorResetType ResetType
		{
			get
			{
				return Info.ResetType;
			}
		}

		public static bool CanReset
		{
			get
			{
				return Api.Error_canReset();
			}
		}

		public static DateTime Time
		{
			get
			{
				return Info.Time;
			}
		}

		public static ErrorLog Log { get; private set; }

		static Error()
		{
			NumberLimit = Api.ErrorNumberLimit_get();
			SubNumberLimit = Api.ErrorSubNumberLimit_get();
			Info = new ErrorInfo(Api.Error_getInfo());
			Log = new ErrorLog(Api.Error_getLog());
		}

		public static string MakeNumberString()
		{
			return Info.MakeNumberString();
		}

		public static bool Set(int number, int subNumber)
		{
			return Api.Call(number, subNumber, Api.Error_set);
		}

		public static bool Set(int number)
		{
			return Set(number, 0);
		}

		public static bool Reset()
		{
			return Api.Call(Api.Error_reset);
		}

		public static bool ClearLog()
		{
			return Api.Call(Api.Error_clearLog);
		}
	}
}
