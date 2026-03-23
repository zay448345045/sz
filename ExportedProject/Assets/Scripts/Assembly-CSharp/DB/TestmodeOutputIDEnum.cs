namespace DB
{
	public static class TestmodeOutputIDEnum
	{
		private static readonly TestmodeOutputTableRecord[] records = new TestmodeOutputTableRecord[19]
		{
			new TestmodeOutputTableRecord(0, "Title0", "出力テスト", ""),
			new TestmodeOutputTableRecord(1, "Label00", "ボタンLED(1P)", ""),
			new TestmodeOutputTableRecord(2, "Label01", "ボディーLED(1P)", ""),
			new TestmodeOutputTableRecord(3, "Label02", "画面外周LED(1P)", ""),
			new TestmodeOutputTableRecord(4, "Label03", "サイドカバーLED(1P)", ""),
			new TestmodeOutputTableRecord(5, "Label04", "ビルボードLED(1P)", ""),
			new TestmodeOutputTableRecord(6, "Label05", "コードリーダーLED(1P)", ""),
			new TestmodeOutputTableRecord(7, "Label06", "ボタンLED(2P)", ""),
			new TestmodeOutputTableRecord(8, "Label07", "ボディーLED(2P)", ""),
			new TestmodeOutputTableRecord(9, "Label08", "画面外周LED(2P)", ""),
			new TestmodeOutputTableRecord(10, "Label09", "サイドカバーLED(2P)", ""),
			new TestmodeOutputTableRecord(11, "Label10", "ビルボードLED(2P)", ""),
			new TestmodeOutputTableRecord(12, "Label11", "コードリーダーLED(2P)", ""),
			new TestmodeOutputTableRecord(13, "Label12", "プレイヤーカメラRING LED", ""),
			new TestmodeOutputTableRecord(14, "Label13", "プレイヤーカメラREC LED", ""),
			new TestmodeOutputTableRecord(15, "Label14", "コインブロッカー", ""),
			new TestmodeOutputTableRecord(16, "Label15", "終了", ""),
			new TestmodeOutputTableRecord(17, "BlockerOn", "ON（コイン投入不可）", ""),
			new TestmodeOutputTableRecord(18, "BlockerOff", "OFF（コイン投入可）", "")
		};

		public static bool IsActive(this TestmodeOutputID self)
		{
			if (self >= TestmodeOutputID.Title0 && self < TestmodeOutputID.End)
			{
				return self != TestmodeOutputID.Title0;
			}
			return false;
		}

		public static bool IsValid(this TestmodeOutputID self)
		{
			if (self >= TestmodeOutputID.Title0)
			{
				return self < TestmodeOutputID.End;
			}
			return false;
		}

		public static void Clamp(this TestmodeOutputID self)
		{
			if (self < TestmodeOutputID.Title0)
			{
				self = TestmodeOutputID.Title0;
			}
			else if ((int)self >= GetEnd())
			{
				self = (TestmodeOutputID)GetEnd();
			}
		}

		public static int GetEnd(this TestmodeOutputID self)
		{
			return GetEnd();
		}

		public static TestmodeOutputID FindID(string enumName)
		{
			for (TestmodeOutputID testmodeOutputID = TestmodeOutputID.Title0; testmodeOutputID < TestmodeOutputID.End; testmodeOutputID++)
			{
				if (testmodeOutputID.GetEnumName() == enumName)
				{
					return testmodeOutputID;
				}
			}
			return TestmodeOutputID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this TestmodeOutputID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this TestmodeOutputID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this TestmodeOutputID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this TestmodeOutputID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}
	}
}
