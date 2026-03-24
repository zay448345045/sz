using System;

namespace AMDaemon
{
	public sealed class AimeErrorInfo : ErrorInfo
	{
		public AimeErrorId Id;

		public AimeErrorCategory Category;

		internal AimeErrorInfo(AimeErrorId id = AimeErrorId.None, AimeErrorCategory category = AimeErrorCategory.None)
			: base()
		{
			Id = id;
			Category = category;
		}
	}
}
