namespace DB
{
	public class RateStarTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public int StarID;

		public int Rating;

		public RateStarTableRecord()
		{
		}

		public RateStarTableRecord(int EnumValue, string EnumName, string Name, int StarID, int Rating)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
			this.StarID = StarID;
			this.Rating = Rating;
		}
	}
}
