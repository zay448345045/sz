namespace DB
{
	public static class PartnerRoomTextIDEnum
	{
		private static readonly PartnerRoomTextTableRecord[] records = new PartnerRoomTextTableRecord[5]
		{
			new PartnerRoomTextTableRecord(0, "PresentNumber", "個"),
			new PartnerRoomTextTableRecord(1, "Give", "あげる！"),
			new PartnerRoomTextTableRecord(2, "UntilNextReward", "次の報酬ゲットまで"),
			new PartnerRoomTextTableRecord(3, "More", "あと"),
			new PartnerRoomTextTableRecord(4, "Possession", "所持数")
		};

		public static bool IsActive(this PartnerRoomTextID self)
		{
			if (self >= PartnerRoomTextID.PresentNumber && self < PartnerRoomTextID.End)
			{
				return self != PartnerRoomTextID.PresentNumber;
			}
			return false;
		}

		public static bool IsValid(this PartnerRoomTextID self)
		{
			if (self >= PartnerRoomTextID.PresentNumber)
			{
				return self < PartnerRoomTextID.End;
			}
			return false;
		}

		public static void Clamp(this PartnerRoomTextID self)
		{
			if (self < PartnerRoomTextID.PresentNumber)
			{
				self = PartnerRoomTextID.PresentNumber;
			}
			else if ((int)self >= GetEnd())
			{
				self = (PartnerRoomTextID)GetEnd();
			}
		}

		public static int GetEnd(this PartnerRoomTextID self)
		{
			return GetEnd();
		}

		public static PartnerRoomTextID FindID(string enumName)
		{
			for (PartnerRoomTextID partnerRoomTextID = PartnerRoomTextID.PresentNumber; partnerRoomTextID < PartnerRoomTextID.End; partnerRoomTextID++)
			{
				if (partnerRoomTextID.GetEnumName() == enumName)
				{
					return partnerRoomTextID;
				}
			}
			return PartnerRoomTextID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this PartnerRoomTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this PartnerRoomTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this PartnerRoomTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
