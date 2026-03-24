using System;

namespace AMDaemon
{
	public class AimePayDealSummary
	{
		private IntPtr Pointer { get; set; }

		public DateTime Date => InnerUtil.MakeDateTime((ulong)Api.dontcare_int(0), DateTimeKind.Local);

		public uint Amount => (uint)Api.dontcare_int(0);

		public uint Count => (uint)Api.dontcare_int(0);

		internal AimePayDealSummary(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
