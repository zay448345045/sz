namespace Comio.BD15070_4
{
	public static class ErrorNoEnum
	{
		private static readonly ErrorNoTableRecord[] Records = new ErrorNoTableRecord[8]
		{
			new ErrorNoTableRecord(0, "None", false),
			new ErrorNoTableRecord(0, "ComTimeout", false),
			new ErrorNoTableRecord(0, "SumError", false),
			new ErrorNoTableRecord(0, "ComResponse_ParamError", false),
			new ErrorNoTableRecord(0, "ComResponse_Invalid", false),
			new ErrorNoTableRecord(0, "FirmError", true),
			new ErrorNoTableRecord(0, "FirmVersionError", true),
			new ErrorNoTableRecord(0, "EEPRomWriteError", false)
		};

		public static bool IsValid(this ErrorNo self)
		{
			if (self >= ErrorNo.Begin)
			{
				return self < ErrorNo.End;
			}
			return false;
		}

		public static string GetString(this ErrorNo self)
		{
			if (self.IsValid())
			{
				return Records[(int)self].String;
			}
			return "";
		}

		public static bool IsNeedFirmUpdate(this ErrorNo self)
		{
			if (self.IsValid())
			{
				return Records[(int)self].IsNeedFirmUpdate;
			}
			return false;
		}
	}
}
