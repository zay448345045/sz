using System;

namespace AMDaemon
{
	public sealed class SequenceBookkeeping
	{
		public static readonly int MaxTimeHistogramCount = Api.SequenceBookkeeping_MaxTimeHistogramCount_get();

		private IntPtr Pointer { get; set; }

		public uint NumberOfGames
		{
			get
			{
				return Api.SequenceBookkeeping_numberOfGames_get(Pointer);
			}
		}

		public TimeSpan TotalTime
		{
			get
			{
				return TimeSpan.FromSeconds(Api.SequenceBookkeeping_totalTime_get(Pointer));
			}
		}

		public TimeSpan PlayTime
		{
			get
			{
				return TimeSpan.FromSeconds(Api.SequenceBookkeeping_playTime_get(Pointer));
			}
		}

		public TimeSpan AveragePlayTime
		{
			get
			{
				return TimeSpan.FromSeconds(Api.SequenceBookkeeping_averagePlayTime_get(Pointer));
			}
		}

		public TimeSpan LongestPlayTime
		{
			get
			{
				return TimeSpan.FromSeconds(Api.SequenceBookkeeping_longestPlayTime_get(Pointer));
			}
		}

		public TimeSpan ShortestPlayTime
		{
			get
			{
				return TimeSpan.FromSeconds(Api.SequenceBookkeeping_shortestPlayTime_get(Pointer));
			}
		}

		public int TimeHistogramCount
		{
			get
			{
				return TimeHistogram.Count;
			}
		}

		public LazyCollection<TimeHistogramItem> TimeHistogram { get; private set; }

		internal SequenceBookkeeping(IntPtr pointer)
		{
			Pointer = pointer;
			TimeHistogram = new LazyCollection<TimeHistogramItem>(() => Api.SequenceBookkeeping_timeHistogramCount_get(pointer), (int index) => new TimeHistogramItem(Api.Call(pointer, index, Api.SequenceBookkeeping_timeHistogram_get)), true);
		}
	}
}
