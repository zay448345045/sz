using System;

namespace AMDaemon
{
	public sealed class RequestState
	{
		public static RequestState Initial => new RequestState(0);
		public static RequestState Sent => new RequestState(1);
		public static RequestState Done => new RequestState(2);
		public static RequestState Succeeded => new RequestState(3);

		private int Value = 0;

		public bool IsSent => Value >= 1;
		public bool IsDone => Value >= 2;
		public bool IsSucceeded => Value >= 3;

		internal RequestState(int value = 0)
		{
			Value = value;
		}

		internal static RequestState ReplaceOrCreate(RequestState src, int value)
		{
			if (src == null)
			{
				return new RequestState(value);
			} else {
				src.Value = value;
				return src;
			}
		}
	}
}
