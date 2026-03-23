namespace DB
{
	public static class TestmodeCloseIDEnum
	{
		private static readonly TestmodeCloseTableRecord[] records = new TestmodeCloseTableRecord[23]
		{
			new TestmodeCloseTableRecord(0, "Title0", "閉店設定", ""),
			new TestmodeCloseTableRecord(1, "Label00", "スケジュール種別", ""),
			new TestmodeCloseTableRecord(2, "Label01", "時", ""),
			new TestmodeCloseTableRecord(3, "Label02", "分", ""),
			new TestmodeCloseTableRecord(4, "Label03", "（日）時", ""),
			new TestmodeCloseTableRecord(5, "Label04", "\u3000\u3000\u3000分", ""),
			new TestmodeCloseTableRecord(6, "Label05", "（月）時", ""),
			new TestmodeCloseTableRecord(7, "Label06", "\u3000\u3000\u3000分", ""),
			new TestmodeCloseTableRecord(8, "Label07", "（火）時", ""),
			new TestmodeCloseTableRecord(9, "Label08", "\u3000\u3000\u3000分", ""),
			new TestmodeCloseTableRecord(10, "Label09", "（水）時", ""),
			new TestmodeCloseTableRecord(11, "Label10", "\u3000\u3000\u3000分", ""),
			new TestmodeCloseTableRecord(12, "Label11", "（木）時", ""),
			new TestmodeCloseTableRecord(13, "Label12", "\u3000\u3000\u3000分", ""),
			new TestmodeCloseTableRecord(14, "Label13", "（金）時", ""),
			new TestmodeCloseTableRecord(15, "Label14", "\u3000\u3000\u3000分", ""),
			new TestmodeCloseTableRecord(16, "Label15", "（土）時", ""),
			new TestmodeCloseTableRecord(17, "Label16", "\u3000\u3000\u3000分", ""),
			new TestmodeCloseTableRecord(18, "Label17", "初期設定に戻す", ""),
			new TestmodeCloseTableRecord(19, "Label18", "終了", ""),
			new TestmodeCloseTableRecord(20, "Label00_00", "毎日", ""),
			new TestmodeCloseTableRecord(21, "Label00_01", "曜日別", ""),
			new TestmodeCloseTableRecord(22, "AllTime", "全時刻", "")
		};

		public static bool IsActive(this TestmodeCloseID self)
		{
			if (self >= TestmodeCloseID.Title0 && self < TestmodeCloseID.End)
			{
				return self != TestmodeCloseID.Title0;
			}
			return false;
		}

		public static bool IsValid(this TestmodeCloseID self)
		{
			if (self >= TestmodeCloseID.Title0)
			{
				return self < TestmodeCloseID.End;
			}
			return false;
		}

		public static void Clamp(this TestmodeCloseID self)
		{
			if (self < TestmodeCloseID.Title0)
			{
				self = TestmodeCloseID.Title0;
			}
			else if ((int)self >= GetEnd())
			{
				self = (TestmodeCloseID)GetEnd();
			}
		}

		public static int GetEnd(this TestmodeCloseID self)
		{
			return GetEnd();
		}

		public static TestmodeCloseID FindID(string enumName)
		{
			for (TestmodeCloseID testmodeCloseID = TestmodeCloseID.Title0; testmodeCloseID < TestmodeCloseID.End; testmodeCloseID++)
			{
				if (testmodeCloseID.GetEnumName() == enumName)
				{
					return testmodeCloseID;
				}
			}
			return TestmodeCloseID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this TestmodeCloseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this TestmodeCloseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this TestmodeCloseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this TestmodeCloseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}
	}
}
