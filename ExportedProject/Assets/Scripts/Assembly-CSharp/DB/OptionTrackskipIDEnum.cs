namespace DB
{
	public static class OptionTrackskipIDEnum
	{
		private static readonly OptionTrackskipTableRecord[] records = new OptionTrackskipTableRecord[12]
		{
			new OptionTrackskipTableRecord(0, "Off", "OFF", "", "トラックスキップを使用しません", "", "UI_OPT_B_05_01", 1),
			new OptionTrackskipTableRecord(1, "Push", "ボタン長押し", "", "左右の4つのボタンを長押しすることで\nスキップします", "", "UI_OPT_B_05_02", 0),
			new OptionTrackskipTableRecord(2, "AutoS", "オート/S", "", "ランクSに到達できなくなる失点をした\nタイミングでスキップされます", "", "UI_OPT_B_05_03", 0),
			new OptionTrackskipTableRecord(3, "AutoSS", "オート/SS", "", "ランクSSに到達できなくなる失点をした\nタイミングでスキップされます", "", "UI_OPT_B_05_04", 0),
			new OptionTrackskipTableRecord(4, "AutoSSS", "オート/SSS", "", "ランクSSSに到達できなくなる失点をした\nタイミングでスキップされます", "", "UI_OPT_B_05_05", 0),
			new OptionTrackskipTableRecord(5, "AutoBest", "オート/自己ベスト", "", "自己ベストに到達できなくなる失点をした\nタイミングでスキップされます", "", "UI_OPT_B_05_06", 0),
			new OptionTrackskipTableRecord(6, "AutoRivalScore", "オート/ライバルスコア", "", "ライバルスコアに到達できなくなる失点をしたタイミングでスキップされます", "", "UI_OPT_B_05_12", 0),
			new OptionTrackskipTableRecord(7, "AutoLife300", "ライフ/300", "", "GREAT以下でライフが1減少\nライフ0で終了\n", "", "UI_OPT_B_05_07", 0),
			new OptionTrackskipTableRecord(8, "AutoLife100", "ライフ/100", "", "GREAT以下でライフが1減少\nライフ0で終了\n", "", "UI_OPT_B_05_08", 0),
			new OptionTrackskipTableRecord(9, "AutoLife50", "ライフ/50", "", "GREAT以下でライフが1減少\nライフ0で終了\n", "", "UI_OPT_B_05_09", 0),
			new OptionTrackskipTableRecord(10, "AutoLife10", "ライフ/10", "", "GREAT以下でライフが1減少\nライフ0で終了\n", "", "UI_OPT_B_05_10", 0),
			new OptionTrackskipTableRecord(11, "AutoLife1", "ライフ/1", "", "GREAT以下でライフが1減少\nライフ0で終了\n", "", "UI_OPT_B_05_11", 0)
		};

		public static bool IsActive(this OptionTrackskipID self)
		{
			if (self >= OptionTrackskipID.Off && self < OptionTrackskipID.End)
			{
				return self != OptionTrackskipID.Off;
			}
			return false;
		}

		public static bool IsValid(this OptionTrackskipID self)
		{
			if (self >= OptionTrackskipID.Off)
			{
				return self < OptionTrackskipID.End;
			}
			return false;
		}

		public static void Clamp(this OptionTrackskipID self)
		{
			if (self < OptionTrackskipID.Off)
			{
				self = OptionTrackskipID.Off;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionTrackskipID)GetEnd();
			}
		}

		public static int GetEnd(this OptionTrackskipID self)
		{
			return GetEnd();
		}

		public static OptionTrackskipID FindID(string enumName)
		{
			for (OptionTrackskipID optionTrackskipID = OptionTrackskipID.Off; optionTrackskipID < OptionTrackskipID.End; optionTrackskipID++)
			{
				if (optionTrackskipID.GetEnumName() == enumName)
				{
					return optionTrackskipID;
				}
			}
			return OptionTrackskipID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionTrackskipID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionTrackskipID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this OptionTrackskipID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionTrackskipID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionTrackskipID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionTrackskipID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetFilePath(this OptionTrackskipID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}

		public static bool IsDefault(this OptionTrackskipID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].isDefault;
			}
			return false;
		}
	}
}
