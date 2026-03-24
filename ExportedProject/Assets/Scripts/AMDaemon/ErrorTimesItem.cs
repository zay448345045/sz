using System;

namespace AMDaemon
{
	public sealed class ErrorTimesItem
	{
		public int Number;

		public int Times;

		public bool IsValid => true;

		internal ErrorTimesItem(int number = 0, int times = 0)
		{
			Number = number;
			Times = times;
		}
	}
}
