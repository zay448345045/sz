namespace DB
{
	public static class ResultTextIDEnum
	{
		private static readonly ResultTextTableRecord[] records = new ResultTextTableRecord[1]
		{
			new ResultTextTableRecord(0, "RivalScoreTitleText", "ライバル達成率")
		};

		public static bool IsActive(this ResultTextID self)
		{
			if (self >= ResultTextID.RivalScoreTitleText && self < ResultTextID.End)
			{
				return self != ResultTextID.RivalScoreTitleText;
			}
			return false;
		}

		public static bool IsValid(this ResultTextID self)
		{
			if (self >= ResultTextID.RivalScoreTitleText)
			{
				return self < ResultTextID.End;
			}
			return false;
		}

		public static void Clamp(this ResultTextID self)
		{
			if (self < ResultTextID.RivalScoreTitleText)
			{
				self = ResultTextID.RivalScoreTitleText;
			}
			else if ((int)self >= GetEnd())
			{
				self = (ResultTextID)GetEnd();
			}
		}

		public static int GetEnd(this ResultTextID self)
		{
			return GetEnd();
		}

		public static ResultTextID FindID(string enumName)
		{
			for (ResultTextID resultTextID = ResultTextID.RivalScoreTitleText; resultTextID < ResultTextID.End; resultTextID++)
			{
				if (resultTextID.GetEnumName() == enumName)
				{
					return resultTextID;
				}
			}
			return ResultTextID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this ResultTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this ResultTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this ResultTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
