namespace DB
{
	public static class OptionCateSoundIDEnum
	{
		private static readonly OptionCateSoundTableRecord[] records = new OptionCateSoundTableRecord[14]
		{
			new OptionCateSoundTableRecord(0, "Ans_Vol", "アンサーボリューム", "", "ノーツを叩く正しいタイミングで\n鳴る音の音量を設定します", ""),
			new OptionCateSoundTableRecord(1, "Tap_SuccessSe", "タップ成功音", "", "タップ成功時の効果音を切り替えます", ""),
			new OptionCateSoundTableRecord(2, "Tap_Judge", "ノーツ判定サウンド", "", "ノーツをどの判定で\n効果音を鳴らすか設定します", ""),
			new OptionCateSoundTableRecord(3, "Tap_Vol", "ノーツ判定ボリューム", "", "タップ・ホールドノーツの判定音量を設定します", ""),
			new OptionCateSoundTableRecord(4, "Break_Se", "ブレイク判定サウンド", "", "ブレイク判定の判定効果音を切り替えます", ""),
			new OptionCateSoundTableRecord(5, "Break_Vol", "ブレイク判定ボリューム", "", "ブレイクノーツの音量を設定します", ""),
			new OptionCateSoundTableRecord(6, "Ex_Se", "EX判定サウンド", "", "EXノーツの判定効果音を切り替えます", ""),
			new OptionCateSoundTableRecord(7, "Ex_Vol", "EX判定ボリューム", "", "EXノーツの判定音量を設定します", ""),
			new OptionCateSoundTableRecord(8, "Slide_Se", "スライドサウンド", "", "スライドの効果音を切り替えます", ""),
			new OptionCateSoundTableRecord(9, "Slide_Vol", "スライドボリューム", "", "スライドの音量を設定します", ""),
			new OptionCateSoundTableRecord(10, "BreakSlide_Vol", "ブレイクスライドボリューム", "", "ブレイクスライドの音量を設定します", ""),
			new OptionCateSoundTableRecord(11, "Touch_Vol", "タッチ判定ボリューム", "", "タッチ・タッチホールドノーツの判定音量を設定します", ""),
			new OptionCateSoundTableRecord(12, "TouchHold_Vol", "タッチエフェクトボリューム", "", "タッチノーツのエフェクトの音量を設定します", ""),
			new OptionCateSoundTableRecord(13, "DamageSe_Vol", "ダメージサウンドボリューム", "", "ダメージ時に鳴る効果音の音量を設定します", "")
		};

		public static bool IsActive(this OptionCateSoundID self)
		{
			if (self >= OptionCateSoundID.Ans_Vol && self < OptionCateSoundID.End)
			{
				return self != OptionCateSoundID.Ans_Vol;
			}
			return false;
		}

		public static bool IsValid(this OptionCateSoundID self)
		{
			if (self >= OptionCateSoundID.Ans_Vol)
			{
				return self < OptionCateSoundID.End;
			}
			return false;
		}

		public static void Clamp(this OptionCateSoundID self)
		{
			if (self < OptionCateSoundID.Ans_Vol)
			{
				self = OptionCateSoundID.Ans_Vol;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionCateSoundID)GetEnd();
			}
		}

		public static int GetEnd(this OptionCateSoundID self)
		{
			return GetEnd();
		}

		public static OptionCateSoundID FindID(string enumName)
		{
			for (OptionCateSoundID optionCateSoundID = OptionCateSoundID.Ans_Vol; optionCateSoundID < OptionCateSoundID.End; optionCateSoundID++)
			{
				if (optionCateSoundID.GetEnumName() == enumName)
				{
					return optionCateSoundID;
				}
			}
			return OptionCateSoundID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}
	}
}
