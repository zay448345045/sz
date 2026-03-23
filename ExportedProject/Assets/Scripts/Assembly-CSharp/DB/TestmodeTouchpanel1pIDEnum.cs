namespace DB
{
	public static class TestmodeTouchpanel1pIDEnum
	{
		private static readonly TestmodeTouchpanel1pTableRecord[] records = new TestmodeTouchpanel1pTableRecord[12]
		{
			new TestmodeTouchpanel1pTableRecord(0, "Title0", "1Pタッチセンサテスト", ""),
			new TestmodeTouchpanel1pTableRecord(1, "Label00", "現在の感度", ""),
			new TestmodeTouchpanel1pTableRecord(2, "Label01", "ステータス", ""),
			new TestmodeTouchpanel1pTableRecord(3, "Label02", "感度+", ""),
			new TestmodeTouchpanel1pTableRecord(4, "Label03", "感度-", ""),
			new TestmodeTouchpanel1pTableRecord(5, "Label04", "設定変更", ""),
			new TestmodeTouchpanel1pTableRecord(6, "Label05", "終了", ""),
			new TestmodeTouchpanel1pTableRecord(7, "Status0", "初期化中", ""),
			new TestmodeTouchpanel1pTableRecord(8, "Status1", "動作中", ""),
			new TestmodeTouchpanel1pTableRecord(9, "Status2", "設定中", ""),
			new TestmodeTouchpanel1pTableRecord(10, "Error0", "接続不可(タイムアウト)", ""),
			new TestmodeTouchpanel1pTableRecord(11, "Error1", "初期化失敗", "")
		};

		public static bool IsActive(this TestmodeTouchpanel1pID self)
		{
			if (self >= TestmodeTouchpanel1pID.Title0 && self < TestmodeTouchpanel1pID.End)
			{
				return self != TestmodeTouchpanel1pID.Title0;
			}
			return false;
		}

		public static bool IsValid(this TestmodeTouchpanel1pID self)
		{
			if (self >= TestmodeTouchpanel1pID.Title0)
			{
				return self < TestmodeTouchpanel1pID.End;
			}
			return false;
		}

		public static void Clamp(this TestmodeTouchpanel1pID self)
		{
			if (self < TestmodeTouchpanel1pID.Title0)
			{
				self = TestmodeTouchpanel1pID.Title0;
			}
			else if ((int)self >= GetEnd())
			{
				self = (TestmodeTouchpanel1pID)GetEnd();
			}
		}

		public static int GetEnd(this TestmodeTouchpanel1pID self)
		{
			return GetEnd();
		}

		public static TestmodeTouchpanel1pID FindID(string enumName)
		{
			for (TestmodeTouchpanel1pID testmodeTouchpanel1pID = TestmodeTouchpanel1pID.Title0; testmodeTouchpanel1pID < TestmodeTouchpanel1pID.End; testmodeTouchpanel1pID++)
			{
				if (testmodeTouchpanel1pID.GetEnumName() == enumName)
				{
					return testmodeTouchpanel1pID;
				}
			}
			return TestmodeTouchpanel1pID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this TestmodeTouchpanel1pID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this TestmodeTouchpanel1pID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this TestmodeTouchpanel1pID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this TestmodeTouchpanel1pID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}
	}
}
