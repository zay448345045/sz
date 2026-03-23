namespace DB
{
	public static class RateStarIDEnum
	{
		private static readonly RateStarTableRecord[] records = new RateStarTableRecord[12]
		{
			new RateStarTableRecord(0, "Gold1Star01", "金星1", 0, 14000),
			new RateStarTableRecord(1, "Gold1Star02", "金星2", 1, 14250),
			new RateStarTableRecord(2, "Platinum1Star01", "白金星1", 0, 14500),
			new RateStarTableRecord(3, "Platinum1Star02", "白金星2", 1, 14750),
			new RateStarTableRecord(4, "Rainbow1Star01", "虹星1", 0, 15000),
			new RateStarTableRecord(5, "Rainbow1Star02", "虹星2", 1, 15250),
			new RateStarTableRecord(6, "Rainbow1Star03", "虹星3", 2, 15500),
			new RateStarTableRecord(7, "Rainbow1Star04", "虹星4", 3, 15750),
			new RateStarTableRecord(8, "Rainbow2Star01", "虹極星1", 0, 16000),
			new RateStarTableRecord(9, "Rainbow2Star02", "虹極星2", 1, 16250),
			new RateStarTableRecord(10, "Rainbow2Star03", "虹極星3", 2, 16500),
			new RateStarTableRecord(11, "Rainbow2Star04", "虹極星4", 3, 16750)
		};

		public static bool IsActive(this RateStarID self)
		{
			if (self >= RateStarID.Gold1Star01 && self < RateStarID.End)
			{
				return self != RateStarID.Gold1Star01;
			}
			return false;
		}

		public static bool IsValid(this RateStarID self)
		{
			if (self >= RateStarID.Gold1Star01)
			{
				return self < RateStarID.End;
			}
			return false;
		}

		public static void Clamp(this RateStarID self)
		{
			if (self < RateStarID.Gold1Star01)
			{
				self = RateStarID.Gold1Star01;
			}
			else if ((int)self >= GetEnd())
			{
				self = (RateStarID)GetEnd();
			}
		}

		public static int GetEnd(this RateStarID self)
		{
			return GetEnd();
		}

		public static RateStarID FindID(string enumName)
		{
			for (RateStarID rateStarID = RateStarID.Gold1Star01; rateStarID < RateStarID.End; rateStarID++)
			{
				if (rateStarID.GetEnumName() == enumName)
				{
					return rateStarID;
				}
			}
			return RateStarID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this RateStarID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this RateStarID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this RateStarID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static int GetStarID(this RateStarID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].StarID;
			}
			return 0;
		}

		public static int GetRating(this RateStarID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Rating;
			}
			return 0;
		}
	}
}
