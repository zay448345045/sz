namespace DB
{
	public static class TestmodeAccountingIDEnum
	{
		private static readonly TestmodeAccountingTableRecord[] records = new TestmodeAccountingTableRecord[13]
		{
			new TestmodeAccountingTableRecord(0, "Title0", "ALL.Net課金ログ", ""),
			new TestmodeAccountingTableRecord(1, "Label00", "アカウント種別", ""),
			new TestmodeAccountingTableRecord(2, "Label01", "アカウント状態", ""),
			new TestmodeAccountingTableRecord(3, "Label02", "プレイ履歴", ""),
			new TestmodeAccountingTableRecord(4, "Label03", "----/--", ""),
			new TestmodeAccountingTableRecord(5, "Label04", "----/--", ""),
			new TestmodeAccountingTableRecord(6, "Label05", "----/--", ""),
			new TestmodeAccountingTableRecord(7, "Label06", "締め処理情報", ""),
			new TestmodeAccountingTableRecord(8, "Label07", "\u3000締め処理情報１", ""),
			new TestmodeAccountingTableRecord(9, "Label08", "\u3000締め処理情報２", ""),
			new TestmodeAccountingTableRecord(10, "Label09", "", ""),
			new TestmodeAccountingTableRecord(11, "Label10", "ALL.Netシステム警告表示", ""),
			new TestmodeAccountingTableRecord(12, "Label11", "終了", "")
		};

		public static bool IsActive(this TestmodeAccountingID self)
		{
			if (self >= TestmodeAccountingID.Title0 && self < TestmodeAccountingID.End)
			{
				return self != TestmodeAccountingID.Title0;
			}
			return false;
		}

		public static bool IsValid(this TestmodeAccountingID self)
		{
			if (self >= TestmodeAccountingID.Title0)
			{
				return self < TestmodeAccountingID.End;
			}
			return false;
		}

		public static void Clamp(this TestmodeAccountingID self)
		{
			if (self < TestmodeAccountingID.Title0)
			{
				self = TestmodeAccountingID.Title0;
			}
			else if ((int)self >= GetEnd())
			{
				self = (TestmodeAccountingID)GetEnd();
			}
		}

		public static int GetEnd(this TestmodeAccountingID self)
		{
			return GetEnd();
		}

		public static TestmodeAccountingID FindID(string enumName)
		{
			for (TestmodeAccountingID testmodeAccountingID = TestmodeAccountingID.Title0; testmodeAccountingID < TestmodeAccountingID.End; testmodeAccountingID++)
			{
				if (testmodeAccountingID.GetEnumName() == enumName)
				{
					return testmodeAccountingID;
				}
			}
			return TestmodeAccountingID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this TestmodeAccountingID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this TestmodeAccountingID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this TestmodeAccountingID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this TestmodeAccountingID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}
	}
}
