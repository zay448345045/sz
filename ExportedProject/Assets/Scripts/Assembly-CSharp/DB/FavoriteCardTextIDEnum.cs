namespace DB
{
	public static class FavoriteCardTextIDEnum
	{
		private static readonly FavoriteCardTextTableRecord[] records = new FavoriteCardTextTableRecord[4]
		{
			new FavoriteCardTextTableRecord(0, "FavoriteMusicNumText", "{0}<size=-28>\u3000</size><size=-8>/30曲</size><size=-17>\u3000</size>"),
			new FavoriteCardTextTableRecord(1, "RegisteredText", "登録済み"),
			new FavoriteCardTextTableRecord(2, "UnregisteredText", "未登録"),
			new FavoriteCardTextTableRecord(3, "AttentionText", "現在この機能は\n利用できません")
		};

		public static bool IsActive(this FavoriteCardTextID self)
		{
			if (self >= FavoriteCardTextID.FavoriteMusicNumText && self < FavoriteCardTextID.End)
			{
				return self != FavoriteCardTextID.FavoriteMusicNumText;
			}
			return false;
		}

		public static bool IsValid(this FavoriteCardTextID self)
		{
			if (self >= FavoriteCardTextID.FavoriteMusicNumText)
			{
				return self < FavoriteCardTextID.End;
			}
			return false;
		}

		public static void Clamp(this FavoriteCardTextID self)
		{
			if (self < FavoriteCardTextID.FavoriteMusicNumText)
			{
				self = FavoriteCardTextID.FavoriteMusicNumText;
			}
			else if ((int)self >= GetEnd())
			{
				self = (FavoriteCardTextID)GetEnd();
			}
		}

		public static int GetEnd(this FavoriteCardTextID self)
		{
			return GetEnd();
		}

		public static FavoriteCardTextID FindID(string enumName)
		{
			for (FavoriteCardTextID favoriteCardTextID = FavoriteCardTextID.FavoriteMusicNumText; favoriteCardTextID < FavoriteCardTextID.End; favoriteCardTextID++)
			{
				if (favoriteCardTextID.GetEnumName() == enumName)
				{
					return favoriteCardTextID;
				}
			}
			return FavoriteCardTextID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this FavoriteCardTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this FavoriteCardTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this FavoriteCardTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
