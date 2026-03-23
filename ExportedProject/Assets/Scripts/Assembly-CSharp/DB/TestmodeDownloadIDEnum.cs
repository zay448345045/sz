namespace DB
{
	public static class TestmodeDownloadIDEnum
	{
		private static readonly TestmodeDownloadTableRecord[] records = new TestmodeDownloadTableRecord[13]
		{
			new TestmodeDownloadTableRecord(0, "Title0", "ALL.Netダウンロード状況", ""),
			new TestmodeDownloadTableRecord(1, "Label00", "ALL.Netの認証状態", ""),
			new TestmodeDownloadTableRecord(2, "Label01", "現在のソフトウェアバージョン", ""),
			new TestmodeDownloadTableRecord(3, "Label02", "アプリケーションダウンロード状況", ""),
			new TestmodeDownloadTableRecord(4, "Label03", "ダウンロード中ソフトウェアバージョン", ""),
			new TestmodeDownloadTableRecord(5, "Label04", "ダウンロード進捗", ""),
			new TestmodeDownloadTableRecord(6, "Label05", "ダウンロード開始日時", ""),
			new TestmodeDownloadTableRecord(7, "Label06", "リリース日時", ""),
			new TestmodeDownloadTableRecord(8, "Label07", "データダウンロード状況", ""),
			new TestmodeDownloadTableRecord(9, "Label08", "ダウンロード進捗", ""),
			new TestmodeDownloadTableRecord(10, "Label09", "ダウンロード開始日時", ""),
			new TestmodeDownloadTableRecord(11, "Label10", "リリース日時", ""),
			new TestmodeDownloadTableRecord(12, "Label11", "サーバー時刻", "")
		};

		public static bool IsActive(this TestmodeDownloadID self)
		{
			if (self >= TestmodeDownloadID.Title0 && self < TestmodeDownloadID.End)
			{
				return self != TestmodeDownloadID.Title0;
			}
			return false;
		}

		public static bool IsValid(this TestmodeDownloadID self)
		{
			if (self >= TestmodeDownloadID.Title0)
			{
				return self < TestmodeDownloadID.End;
			}
			return false;
		}

		public static void Clamp(this TestmodeDownloadID self)
		{
			if (self < TestmodeDownloadID.Title0)
			{
				self = TestmodeDownloadID.Title0;
			}
			else if ((int)self >= GetEnd())
			{
				self = (TestmodeDownloadID)GetEnd();
			}
		}

		public static int GetEnd(this TestmodeDownloadID self)
		{
			return GetEnd();
		}

		public static TestmodeDownloadID FindID(string enumName)
		{
			for (TestmodeDownloadID testmodeDownloadID = TestmodeDownloadID.Title0; testmodeDownloadID < TestmodeDownloadID.End; testmodeDownloadID++)
			{
				if (testmodeDownloadID.GetEnumName() == enumName)
				{
					return testmodeDownloadID;
				}
			}
			return TestmodeDownloadID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this TestmodeDownloadID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this TestmodeDownloadID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this TestmodeDownloadID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this TestmodeDownloadID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}
	}
}
