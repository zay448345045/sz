namespace DB
{
	public static class OptionCateJudgeIDEnum
	{
		private static readonly OptionCateJudgeTableRecord[] records = new OptionCateJudgeTableRecord[9]
		{
			new OptionCateJudgeTableRecord(0, "DispCenter", "画面中央表示", "", "画面中央のインフォメーション表示を変更します", ""),
			new OptionCateJudgeTableRecord(1, "DispOutFrame", "外枠表示", "", "画面上部のインフォメーション表示を変更します", ""),
			new OptionCateJudgeTableRecord(2, "DispJudge", "判定表示", "", "ノーツを叩いた時に表示される判定の\n表示方法を変更します", ""),
			new OptionCateJudgeTableRecord(3, "DispJudgeTapPos", "タップ判定表示位置", "", "タッチノーツ以外の判定表示位置を変更します", ""),
			new OptionCateJudgeTableRecord(4, "DispJudgeTouchPos", "タッチ判定表示位置", "", "タッチノーツの判定表示位置を変更します", ""),
			new OptionCateJudgeTableRecord(5, "ChainDisp", "SYNC/VS表示", "", "２人以上でプレイしている時にSYNCカウントや達成率差分を表示します", ""),
			new OptionCateJudgeTableRecord(6, "SubMonitor_Achive", "上画面の達成率表示", "", "ゲーム中の上画面に表示される達成率の表示方法を設定します", ""),
			new OptionCateJudgeTableRecord(7, "RatingDisp", "レーティング・段位・クラス表示", "", "レーティング・段位・クラスの表示を変更できます", ""),
			new OptionCateJudgeTableRecord(8, "SubMonitor_Appeal", "お誘いアピール", "", "空いている上画面にコメントを表示します", "")
		};

		public static bool IsActive(this OptionCateJudgeID self)
		{
			if (self >= OptionCateJudgeID.DispCenter && self < OptionCateJudgeID.End)
			{
				return self != OptionCateJudgeID.DispCenter;
			}
			return false;
		}

		public static bool IsValid(this OptionCateJudgeID self)
		{
			if (self >= OptionCateJudgeID.DispCenter)
			{
				return self < OptionCateJudgeID.End;
			}
			return false;
		}

		public static void Clamp(this OptionCateJudgeID self)
		{
			if (self < OptionCateJudgeID.DispCenter)
			{
				self = OptionCateJudgeID.DispCenter;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionCateJudgeID)GetEnd();
			}
		}

		public static int GetEnd(this OptionCateJudgeID self)
		{
			return GetEnd();
		}

		public static OptionCateJudgeID FindID(string enumName)
		{
			for (OptionCateJudgeID optionCateJudgeID = OptionCateJudgeID.DispCenter; optionCateJudgeID < OptionCateJudgeID.End; optionCateJudgeID++)
			{
				if (optionCateJudgeID.GetEnumName() == enumName)
				{
					return optionCateJudgeID;
				}
			}
			return OptionCateJudgeID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionCateJudgeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionCateJudgeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this OptionCateJudgeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionCateJudgeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionCateJudgeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionCateJudgeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}
	}
}
