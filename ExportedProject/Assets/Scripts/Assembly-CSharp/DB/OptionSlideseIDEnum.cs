namespace DB
{
	public static class OptionSlideseIDEnum
	{
		private static readonly OptionSlideseTableRecord[] records = new OptionSlideseTableRecord[50]
		{
			new OptionSlideseTableRecord(0, "Se1", "デフォルト", "DEFAULT", "", "", "SE_GAME_SLIDE_000001", 1, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(1, "Se2", "イヌ", "DOG", "", "", "SE_GAME_SLIDE_000002", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(2, "Se3", "ネコ", "CAT", "", "", "SE_GAME_SLIDE_000003", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(3, "Se4", "刀", "KATANA", "", "", "SE_GAME_SLIDE_000004", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(4, "Se10", "タンバリン", "Tambourine", "", "", "SE_GAME_SLIDE_000010", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(5, "Se12", "カブキ", "KABUKI", "", "", "SE_GAME_SLIDE_000012", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(6, "Se32", "カラテ", "", "", "", "SE_GAME_SLIDE_000032", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(7, "Se17", "CHUNITHM", "CHUNITHM", "", "", "SE_GAME_SLIDE_000017", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(8, "Se18", "オンゲキ", "ONGEKI", "", "", "SE_GAME_SLIDE_000018", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(9, "Se26", "でらっくま", "Delukkuma", "", "", "SE_GAME_SLIDE_000026", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(10, "Se31", "らいむっくま＆れもんっくま", "", "", "", "SE_GAME_SLIDE_000031", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(11, "Se27", "しゃま1", "Shama1", "", "", "SE_GAME_SLIDE_000027", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(12, "Se28", "しゃま2", "Shama2", "", "", "SE_GAME_SLIDE_000028", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(13, "Se29", "みるく1", "Milk1", "", "", "SE_GAME_SLIDE_000029", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(14, "Se30", "みるく2", "Milk2", "", "", "SE_GAME_SLIDE_000030", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(15, "Se33", "乙姫1", "", "", "", "SE_GAME_SLIDE_000033", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(16, "Se34", "乙姫2", "", "", "", "SE_GAME_SLIDE_000034", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(17, "Se22", "OTOHIME", "OTOHIME", "", "", "SE_GAME_SLIDE_000022", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(18, "Se35", "KAME", "", "", "", "SE_GAME_SLIDE_000035", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(19, "Se36", "TAI", "", "", "", "SE_GAME_SLIDE_000036", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(20, "Se19", "ラズ1", "Ras1", "", "", "SE_GAME_SLIDE_000019", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(21, "Se23", "ラズ2", "Ras1", "", "", "SE_GAME_SLIDE_000023", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(22, "Se20", "シフォン1", "Chiffon1", "", "", "SE_GAME_SLIDE_000020", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(23, "Se24", "シフォン2", "Chiffon2", "", "", "SE_GAME_SLIDE_000024", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(24, "Se21", "ソルト1", "Salt1", "", "", "SE_GAME_SLIDE_000021", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(25, "Se25", "ソルト2", "Salt2", "", "", "SE_GAME_SLIDE_000025", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(26, "Se9", "はっぴー", "Happy", "", "", "SE_GAME_SLIDE_000009", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(27, "Se8", "MI・TSU・YO・SHI", "MI･TSU･YO･SHI", "", "", "SE_GAME_SLIDE_000008", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(28, "Se16", "maimai SLIDE", "maimai SLIDE", "", "", "SE_GAME_SLIDE_000016", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(29, "Se37", "maimai SEGA VOICE", "", "", "", "SE_GAME_SLIDE_000037", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(30, "Se38", "maimai Ver.1.0", "", "", "", "SE_GAME_SLIDE_000038", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(31, "Se39", "洗濯祭2014 1日目", "", "", "", "SE_GAME_SLIDE_000039", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(32, "Se40", "洗濯祭2014 2日目", "", "", "", "SE_GAME_SLIDE_000040", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(33, "Se13", "SEGA", "SEGA", "", "", "SE_GAME_SLIDE_000013", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(34, "Se41", "セガサターン", "", "", "", "SE_GAME_SLIDE_000041", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(35, "Se11", "DARTSLIVE", "DARTSLIVE", "", "", "SE_GAME_SLIDE_000011", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(36, "Se15", "DIVA SOUND A", "DIVA SOUND A", "", "", "SE_GAME_SLIDE_000015", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(37, "Se42", "DIVA SOUND B", "", "", "", "SE_GAME_SLIDE_000042", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(38, "Se5", "ソニック（ダッシュ）", "SONIC(DASH)", "", "", "SE_GAME_SLIDE_000005", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(39, "Se6", "ソニック（ゲート）", "SONIC(GATE)", "", "", "SE_GAME_SLIDE_000006", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(40, "Se7", "PSO SOUND", "PSO SOUND", "", "", "SE_GAME_SLIDE_000007", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(41, "Se14", "ぷよぷよ", "PUYOPUYO", "", "", "SE_GAME_SLIDE_000014", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(42, "Se43", "サンバDEアミーゴ", "", "", "", "SE_GAME_SLIDE_000043", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(43, "Se44", "バーチャロン", "", "", "", "SE_GAME_SLIDE_000044", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(44, "Se45", "バーチャファイター", "", "", "", "SE_GAME_SLIDE_000045", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(45, "Se46", "JACKY", "", "", "", "SE_GAME_SLIDE_000046", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(46, "Se47", "An×An", "", "", "", "SE_GAME_SLIDE_000047", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(47, "Se48", "ラブラビッツ", "", "", "", "SE_GAME_SLIDE_000048", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(48, "Se49", "CODE OF JOKER", "", "", "", "SE_GAME_SLIDE_000049", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(49, "Se50", "H×T ソナー", "", "", "", "SE_GAME_SLIDE_000050", 0, "UI_OPT_E_24_01")
		};

		public static bool IsActive(this OptionSlideseID self)
		{
			if (self >= OptionSlideseID.Se1 && self < OptionSlideseID.End)
			{
				return self != OptionSlideseID.Se1;
			}
			return false;
		}

		public static bool IsValid(this OptionSlideseID self)
		{
			if (self >= OptionSlideseID.Se1)
			{
				return self < OptionSlideseID.End;
			}
			return false;
		}

		public static void Clamp(this OptionSlideseID self)
		{
			if (self < OptionSlideseID.Se1)
			{
				self = OptionSlideseID.Se1;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionSlideseID)GetEnd();
			}
		}

		public static int GetEnd(this OptionSlideseID self)
		{
			return GetEnd();
		}

		public static OptionSlideseID FindID(string enumName)
		{
			for (OptionSlideseID optionSlideseID = OptionSlideseID.Se1; optionSlideseID < OptionSlideseID.End; optionSlideseID++)
			{
				if (optionSlideseID.GetEnumName() == enumName)
				{
					return optionSlideseID;
				}
			}
			return OptionSlideseID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetSeEnum(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].SeEnum;
			}
			return "";
		}

		public static bool IsDefault(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].isDefault;
			}
			return false;
		}

		public static string GetFilePath(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}
	}
}
