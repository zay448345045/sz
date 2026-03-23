namespace DB
{
	public static class AddFriendTextIDEnum
	{
		private static readonly AddFriendTextTableRecord[] records = new AddFriendTextTableRecord[3]
		{
			new AddFriendTextTableRecord(0, "FriendInfo", "{0}とフレンドになりますか？"),
			new AddFriendTextTableRecord(1, "AddFriend", "{0}とフレンドになりました"),
			new AddFriendTextTableRecord(2, "AddFriendCaution", "※ライバル登録が可能な場合は自動でライバル登録を行います")
		};

		public static bool IsActive(this AddFriendTextID self)
		{
			if (self >= AddFriendTextID.FriendInfo && self < AddFriendTextID.End)
			{
				return self != AddFriendTextID.FriendInfo;
			}
			return false;
		}

		public static bool IsValid(this AddFriendTextID self)
		{
			if (self >= AddFriendTextID.FriendInfo)
			{
				return self < AddFriendTextID.End;
			}
			return false;
		}

		public static void Clamp(this AddFriendTextID self)
		{
			if (self < AddFriendTextID.FriendInfo)
			{
				self = AddFriendTextID.FriendInfo;
			}
			else if ((int)self >= GetEnd())
			{
				self = (AddFriendTextID)GetEnd();
			}
		}

		public static int GetEnd(this AddFriendTextID self)
		{
			return GetEnd();
		}

		public static AddFriendTextID FindID(string enumName)
		{
			for (AddFriendTextID addFriendTextID = AddFriendTextID.FriendInfo; addFriendTextID < AddFriendTextID.End; addFriendTextID++)
			{
				if (addFriendTextID.GetEnumName() == enumName)
				{
					return addFriendTextID;
				}
			}
			return AddFriendTextID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this AddFriendTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this AddFriendTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this AddFriendTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
