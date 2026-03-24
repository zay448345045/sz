using System;

namespace AMDaemon
{
	public sealed class SequenceBookkeeping
	{
		public static readonly int MaxTimeHistogramCount = 32;

		public uint NumberOfGames = 0;

		public TimeSpan TotalTime = TimeSpan.FromSeconds(0);

		public TimeSpan PlayTime => TimeSpan.FromSeconds(0);

		public TimeSpan AveragePlayTime => TimeSpan.FromSeconds(0);

		public TimeSpan LongestPlayTime => TimeSpan.FromSeconds(0);

		public TimeSpan ShortestPlayTime => TimeSpan.FromSeconds(0);

		public int TimeHistogramCount => TimeHistogram.Count;

		public LazyCollection<TimeHistogramItem> TimeHistogram { get; private set; }

		internal SequenceBookkeeping()
		{
			TimeHistogram = new LazyCollection<TimeHistogramItem>(() => 0, (int index) => new TimeHistogramItem(index), cacheEnabled: true);
		}
	}
}
