namespace DB
{
	public class ResultTextTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public ResultTextTableRecord()
		{
		}

		public ResultTextTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
