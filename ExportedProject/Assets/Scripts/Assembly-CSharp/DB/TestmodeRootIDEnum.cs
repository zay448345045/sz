namespace DB
{
	public static class TestmodeRootIDEnum
	{
		private static readonly TestmodeRootTableRecord[] records = new TestmodeRootTableRecord[26]
		{
			new TestmodeRootTableRecord(0, "Title0", "ゲームテストメニュー", ""),
			new TestmodeRootTableRecord(1, "Label00", "稼働状況", ""),
			new TestmodeRootTableRecord(2, "Label01", "入力テスト", ""),
			new TestmodeRootTableRecord(3, "Label02", "出力テスト", ""),
			new TestmodeRootTableRecord(4, "Label03", "モニターテスト", ""),
			new TestmodeRootTableRecord(5, "Label04", "タッチセンサテスト", ""),
			new TestmodeRootTableRecord(6, "Label05", "カメラテスト", ""),
			new TestmodeRootTableRecord(7, "Label06", "ゲーム設定", ""),
			new TestmodeRootTableRecord(8, "Label07", "ゲームシステム情報", ""),
			new TestmodeRootTableRecord(9, "Label08", "Aimeカードリーダーテスト", ""),
			new TestmodeRootTableRecord(10, "Label09", "閉店設定", ""),
			new TestmodeRootTableRecord(11, "Label10", "ネットワークテスト", ""),
			new TestmodeRootTableRecord(12, "Label11", "電子決済情報", ""),
			new TestmodeRootTableRecord(13, "Label12", "VFD表示テスト", ""),
			new TestmodeRootTableRecord(14, "Label13", "ALL.Net課金ログ", ""),
			new TestmodeRootTableRecord(15, "Label14", "ALL.Netダウンロード状況", ""),
			new TestmodeRootTableRecord(16, "Label15", "バックアップデータクリア", ""),
			new TestmodeRootTableRecord(17, "Label16", "システムテスト", ""),
			new TestmodeRootTableRecord(18, "Label17", "\u3000配信サーバー設定", ""),
			new TestmodeRootTableRecord(19, "Label18", "デバッグ：サウンドテスト", ""),
			new TestmodeRootTableRecord(20, "Label19", "デバッグ：Ini編集", ""),
			new TestmodeRootTableRecord(21, "Label20", "デバッグ：イベント設定", ""),
			new TestmodeRootTableRecord(22, "Label21", "デバッグ：LED調光", ""),
			new TestmodeRootTableRecord(23, "Label22", "終了", ""),
			new TestmodeRootTableRecord(24, "Deliver00", "サーバー", ""),
			new TestmodeRootTableRecord(25, "Deliver01", "クライアント", "")
		};

		public static bool IsActive(this TestmodeRootID self)
		{
			if (self >= TestmodeRootID.Title0 && self < TestmodeRootID.End)
			{
				return self != TestmodeRootID.Title0;
			}
			return false;
		}

		public static bool IsValid(this TestmodeRootID self)
		{
			if (self >= TestmodeRootID.Title0)
			{
				return self < TestmodeRootID.End;
			}
			return false;
		}

		public static void Clamp(this TestmodeRootID self)
		{
			if (self < TestmodeRootID.Title0)
			{
				self = TestmodeRootID.Title0;
			}
			else if ((int)self >= GetEnd())
			{
				self = (TestmodeRootID)GetEnd();
			}
		}

		public static int GetEnd(this TestmodeRootID self)
		{
			return GetEnd();
		}

		public static TestmodeRootID FindID(string enumName)
		{
			for (TestmodeRootID testmodeRootID = TestmodeRootID.Title0; testmodeRootID < TestmodeRootID.End; testmodeRootID++)
			{
				if (testmodeRootID.GetEnumName() == enumName)
				{
					return testmodeRootID;
				}
			}
			return TestmodeRootID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this TestmodeRootID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this TestmodeRootID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this TestmodeRootID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this TestmodeRootID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}
	}
}
