namespace AMDaemon
{
	public static class AimeErrorIdExtension
	{
		private static readonly int[] err2cat = {0, 3, 3, 4, 1, 1, 1, 1, 2, 2, 2, 1, 4, 2, 1, 4, 2, 1, 1, 4, 4, 4, 4, 1, 1, 1, 1, 1, 1, 1, 3, 2};


		public static AimeErrorCategory GetCategory(this AimeErrorId errorId)
		{
			int errno = (int)errorId;
			if (errno > err2cat.Length)
            {
				return AimeErrorCategory.Unknown;
            }
			return (AimeErrorCategory) err2cat[errno];
		}
	}
}
