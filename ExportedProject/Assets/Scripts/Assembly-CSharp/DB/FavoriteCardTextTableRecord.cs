namespace DB
{
	public class FavoriteCardTextTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public FavoriteCardTextTableRecord()
		{
		}

		public FavoriteCardTextTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
