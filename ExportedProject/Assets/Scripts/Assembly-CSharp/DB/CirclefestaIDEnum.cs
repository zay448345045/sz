namespace DB
{
	public static class CirclefestaIDEnum
	{
		private static readonly CirclefestaTableRecord[] records = new CirclefestaTableRecord[23]
		{
			new CirclefestaTableRecord(0, "SeasonTitle", "シーズン{0}"),
			new CirclefestaTableRecord(1, "GetFestaPoint", "獲得ポイント"),
			new CirclefestaTableRecord(2, "FestaPointUnit", "FESTA POINT"),
			new CirclefestaTableRecord(3, "PersonalTotalPoint", "個人トータルポイント"),
			new CirclefestaTableRecord(4, "UserTotalFestaPoint", "{0}<size=-8> </size><color=#074198>FP</color>"),
			new CirclefestaTableRecord(5, "FestaBonus", "×{0}"),
			new CirclefestaTableRecord(6, "PlayResultCircleDataTitle", "あなたのサークル"),
			new CirclefestaTableRecord(7, "PlayResultUpdateDate", "最終更新日時\u3000{0}"),
			new CirclefestaTableRecord(8, "PlayResultRankInPlaceText", "チーム内順位"),
			new CirclefestaTableRecord(9, "PlayResultRankInPlaceNum", "{0}<size=-8> </size><size=-4>位</size>"),
			new CirclefestaTableRecord(10, "TotalFestaPointInPlaceText", "トータルポイント"),
			new CirclefestaTableRecord(11, "TotalFestaPointInPlaceNum", "{0}<size=-8> </size><size=-4>FP</size>"),
			new CirclefestaTableRecord(12, "PlayResultRewardPoint", "{0}<color=#074198><size=-8>FP</color></size>"),
			new CirclefestaTableRecord(13, "PointIconNumPoint", "{0}<size=-17>\u3000</size><size=-8>FP</size>"),
			new CirclefestaTableRecord(14, "PointIconNumBonus", "×{0}"),
			new CirclefestaTableRecord(15, "FinalResultRankInPlace", "{0}<size=-10> </size><color=#074198><size=-6>位</size></color>"),
			new CirclefestaTableRecord(16, "FinalResultTitle", "最終結果リザルト"),
			new CirclefestaTableRecord(17, "FinalResultRankTitle", "所属サークルの貢献ランキング"),
			new CirclefestaTableRecord(18, "FinalRateFestaSideRate", "{0}<size=-25> </size><size=-15>%</size>"),
			new CirclefestaTableRecord(19, "MusicSelectFestaTitle01", "あなたのサークルは"),
			new CirclefestaTableRecord(20, "MusicSelectFestaTitle02", "に参加中!"),
			new CirclefestaTableRecord(21, "FestaSideNameDrawText", "なし"),
			new CirclefestaTableRecord(22, "FestaResultTitle", "フェスタリザルト")
		};

		public static bool IsActive(this CirclefestaID self)
		{
			if (self >= CirclefestaID.SeasonTitle && self < CirclefestaID.End)
			{
				return self != CirclefestaID.SeasonTitle;
			}
			return false;
		}

		public static bool IsValid(this CirclefestaID self)
		{
			if (self >= CirclefestaID.SeasonTitle)
			{
				return self < CirclefestaID.End;
			}
			return false;
		}

		public static void Clamp(this CirclefestaID self)
		{
			if (self < CirclefestaID.SeasonTitle)
			{
				self = CirclefestaID.SeasonTitle;
			}
			else if ((int)self >= GetEnd())
			{
				self = (CirclefestaID)GetEnd();
			}
		}

		public static int GetEnd(this CirclefestaID self)
		{
			return GetEnd();
		}

		public static CirclefestaID FindID(string enumName)
		{
			for (CirclefestaID circlefestaID = CirclefestaID.SeasonTitle; circlefestaID < CirclefestaID.End; circlefestaID++)
			{
				if (circlefestaID.GetEnumName() == enumName)
				{
					return circlefestaID;
				}
			}
			return CirclefestaID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this CirclefestaID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this CirclefestaID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this CirclefestaID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
