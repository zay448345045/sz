using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public class ErrorInfo
	{
		public bool IsOccurred = false;

		public int Number = 0;

		public int SubNumber = 0;

		public string Message = "OK";

		public ErrorResetType ResetType = ErrorResetType.Any;

		public DateTime Time = DateTime.Now;

		public string MakeNumberString()
		{
			if (SubNumber != 0)
				return String.Format("{0}-{1}", Number, SubNumber);
			else
				return String.Format("{0}", Number);
		}

		public override string ToString()
		{
			return "ERROR " + MakeNumberString();
		}
	}
}
