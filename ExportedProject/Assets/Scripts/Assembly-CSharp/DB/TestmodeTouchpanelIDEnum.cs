namespace DB
{
	public static class TestmodeTouchpanelIDEnum
	{
		private static readonly TestmodeTouchpanelTableRecord[] records = new TestmodeTouchpanelTableRecord[4]
		{
			new TestmodeTouchpanelTableRecord(0, "Title0", "タッチセンサテスト", ""),
			new TestmodeTouchpanelTableRecord(1, "Label00", "1Pタッチセンサ", ""),
			new TestmodeTouchpanelTableRecord(2, "Label01", "2Pタッチセンサ", ""),
			new TestmodeTouchpanelTableRecord(3, "Label02", "終了", "")
		};

		public static bool IsActive(this TestmodeTouchpanelID self)
		{
			if (self >= TestmodeTouchpanelID.Title0 && self < TestmodeTouchpanelID.End)
			{
				return self != TestmodeTouchpanelID.Title0;
			}
			return false;
		}

		public static bool IsValid(this TestmodeTouchpanelID self)
		{
			if (self >= TestmodeTouchpanelID.Title0)
			{
				return self < TestmodeTouchpanelID.End;
			}
			return false;
		}

		public static void Clamp(this TestmodeTouchpanelID self)
		{
			if (self < TestmodeTouchpanelID.Title0)
			{
				self = TestmodeTouchpanelID.Title0;
			}
			else if ((int)self >= GetEnd())
			{
				self = (TestmodeTouchpanelID)GetEnd();
			}
		}

		public static int GetEnd(this TestmodeTouchpanelID self)
		{
			return GetEnd();
		}

		public static TestmodeTouchpanelID FindID(string enumName)
		{
			for (TestmodeTouchpanelID testmodeTouchpanelID = TestmodeTouchpanelID.Title0; testmodeTouchpanelID < TestmodeTouchpanelID.End; testmodeTouchpanelID++)
			{
				if (testmodeTouchpanelID.GetEnumName() == enumName)
				{
					return testmodeTouchpanelID;
				}
			}
			return TestmodeTouchpanelID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this TestmodeTouchpanelID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this TestmodeTouchpanelID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this TestmodeTouchpanelID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this TestmodeTouchpanelID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}
	}
}
