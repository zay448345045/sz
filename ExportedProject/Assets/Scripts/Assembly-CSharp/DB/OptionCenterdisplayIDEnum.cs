namespace DB
{
	public static class OptionCenterdisplayIDEnum
	{
		private static readonly OptionCenterdisplayTableRecord[] records = new OptionCenterdisplayTableRecord[12]
		{
			new OptionCenterdisplayTableRecord(0, "Off", "OFF", "", "画面中央に情報を表示しません", "", "UI_OPT_B_04_01", 0),
			new OptionCenterdisplayTableRecord(1, "Combo", "コンボ", "", "ミスせずに続けられた数が表示されます", "", "UI_OPT_B_04_02", 1),
			new OptionCenterdisplayTableRecord(2, "AchivePlus", "達成率(+タイプ)", "", "0％からスタートし、\n判定に応じて数字が増加します", "", "UI_OPT_B_04_03", 0),
			new OptionCenterdisplayTableRecord(3, "AchiveMinus1", "達成率(-タイプ)①", "", "100％からスタートし、\n判定に応じて数字が増減します", "", "UI_OPT_B_04_04", 0),
			new OptionCenterdisplayTableRecord(4, "AchiveMinus2", "達成率(-タイプ)②", "", "101%からスタートし、\n判定に応じてスコアが減少します。", "", "UI_OPT_B_04_10", 0),
			new OptionCenterdisplayTableRecord(5, "BoarderS", "ボーダー/S", "", "ランクSまでの残り達成率が表示され、\n判定によって減少します", "", "UI_OPT_B_04_06", 0),
			new OptionCenterdisplayTableRecord(6, "BoarderSS", "ボーダー/SS", "", "ランクSSまでの残り達成率が表示され、\n判定によって減少します", "", "UI_OPT_B_04_07", 0),
			new OptionCenterdisplayTableRecord(7, "BoarderSSS", "ボーダー/SSS", "", "ランクSSSまでの残り達成率が表示され、\n判定によって減少します", "", "UI_OPT_B_04_08", 0),
			new OptionCenterdisplayTableRecord(8, "BoarderBest", "ボーダー/自己ベスト", "", "自己ベストまでの残り達成率が表示され、\n判定によって減少します", "", "UI_OPT_B_04_09", 0),
			new OptionCenterdisplayTableRecord(9, "DeluxScore", "でらっくスコア(+タイプ)", "", "ゲーム中に取得したでらっくスコアが表示されます", "", "UI_OPT_B_04_05", 0),
			new OptionCenterdisplayTableRecord(10, "DeluxScoreMinus", "でらっくスコア(-タイプ)", "", "でらっくスコアの最大値が表示され、\n判定によって減少します", "", "UI_OPT_B_04_11", 0),
			new OptionCenterdisplayTableRecord(11, "DeluxScoreStar", "でらっくスコア(♦タイプ)", "", "", "", "UI_OPT_B_04_12", 0)
		};

		public static bool IsActive(this OptionCenterdisplayID self)
		{
			if (self >= OptionCenterdisplayID.Off && self < OptionCenterdisplayID.End)
			{
				return self != OptionCenterdisplayID.Off;
			}
			return false;
		}

		public static bool IsValid(this OptionCenterdisplayID self)
		{
			if (self >= OptionCenterdisplayID.Off)
			{
				return self < OptionCenterdisplayID.End;
			}
			return false;
		}

		public static void Clamp(this OptionCenterdisplayID self)
		{
			if (self < OptionCenterdisplayID.Off)
			{
				self = OptionCenterdisplayID.Off;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionCenterdisplayID)GetEnd();
			}
		}

		public static int GetEnd(this OptionCenterdisplayID self)
		{
			return GetEnd();
		}

		public static OptionCenterdisplayID FindID(string enumName)
		{
			for (OptionCenterdisplayID optionCenterdisplayID = OptionCenterdisplayID.Off; optionCenterdisplayID < OptionCenterdisplayID.End; optionCenterdisplayID++)
			{
				if (optionCenterdisplayID.GetEnumName() == enumName)
				{
					return optionCenterdisplayID;
				}
			}
			return OptionCenterdisplayID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionCenterdisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionCenterdisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this OptionCenterdisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionCenterdisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionCenterdisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionCenterdisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetFilePath(this OptionCenterdisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}

		public static bool IsDefault(this OptionCenterdisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].isDefault;
			}
			return false;
		}
	}
}
