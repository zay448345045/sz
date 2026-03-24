using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class AimeCampaignInfo
	{
		public sealed class TimeRange
		{
			public DateTime Begin => InnerUtil.MakeDateTime(BeginGetter(), DateTimeKind.Local);

			public DateTime End => InnerUtil.MakeDateTime(EndGetter(), DateTimeKind.Local);

			private Func<ulong> BeginGetter { get; set; }

			private Func<ulong> EndGetter { get; set; }

			internal TimeRange(Func<ulong> beginGetter, Func<ulong> endGetter)
			{
				BeginGetter = beginGetter;
				EndGetter = endGetter;
			}
		}

		public static readonly int MaxNameLength = 127;

		private IntPtr Pointer { get; set; }

		public uint Id => (uint) Api.dontcare_int((int) Pointer);

		public string Name => Api.dontcare_string("AimeCampaignInfo_NOTIMPL");

		public DateTime NoticeTime => InnerUtil.MakeDateTime((ulong) Api.dontcare_int(), DateTimeKind.Local);

		public TimeRange OpenTimeRange { get; private set; }

		public TimeRange RewardTimeRange { get; private set; }

		internal AimeCampaignInfo(IntPtr pointer)
		{
			Pointer = pointer;
			OpenTimeRange = new TimeRange(() => (ulong)Api.dontcare_int(), () => (ulong)Api.dontcare_int());
			RewardTimeRange = new TimeRange(() => (ulong)Api.dontcare_int(), () => (ulong)Api.dontcare_int());
		}
	}
}
