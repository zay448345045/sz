namespace DB
{
	public static class OptionCateGameIDEnum
	{
		private static readonly OptionCateGameTableRecord[] records = new OptionCateGameTableRecord[7]
		{
			new OptionCateGameTableRecord(0, "TrackSkip", "トラックスキップ", "", "プレイを中断してリザルトに進みます", ""),
			new OptionCateGameTableRecord(1, "Mirror", "ミラーモード", "", "ノーツ配置を左右や上下で入れ替えます", ""),
			new OptionCateGameTableRecord(2, "StarRotate", "スライドローテーション", "", "スライド操作の速さに合わせて☆を回転させます", ""),
			new OptionCateGameTableRecord(3, "AdjustTiming", "判定タイミング変更A", "", "リズム押しの人向け！\nタップがラインに重なるタイミングを調整します", ""),
			new OptionCateGameTableRecord(4, "JudgeTiming", "判定タイミング変更B", "", "目押しの人向け！\n判定のタイミングを調整します", ""),
			new OptionCateGameTableRecord(5, "Brightness", "ムービーの明るさ", "", "ゲーム中に流れる背景ムービーの明るさを調整します", ""),
			new OptionCateGameTableRecord(6, "TouchEffect", "リアクションエフェクト", "", "画面を触った時に表示されるエフェクトを変更します", "")
		};

		public static bool IsActive(this OptionCateGameID self)
		{
			if (self >= OptionCateGameID.TrackSkip && self < OptionCateGameID.End)
			{
				return self != OptionCateGameID.TrackSkip;
			}
			return false;
		}

		public static bool IsValid(this OptionCateGameID self)
		{
			if (self >= OptionCateGameID.TrackSkip)
			{
				return self < OptionCateGameID.End;
			}
			return false;
		}

		public static void Clamp(this OptionCateGameID self)
		{
			if (self < OptionCateGameID.TrackSkip)
			{
				self = OptionCateGameID.TrackSkip;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionCateGameID)GetEnd();
			}
		}

		public static int GetEnd(this OptionCateGameID self)
		{
			return GetEnd();
		}

		public static OptionCateGameID FindID(string enumName)
		{
			for (OptionCateGameID optionCateGameID = OptionCateGameID.TrackSkip; optionCateGameID < OptionCateGameID.End; optionCateGameID++)
			{
				if (optionCateGameID.GetEnumName() == enumName)
				{
					return optionCateGameID;
				}
			}
			return OptionCateGameID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionCateGameID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionCateGameID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this OptionCateGameID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionCateGameID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionCateGameID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionCateGameID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}
	}
}
