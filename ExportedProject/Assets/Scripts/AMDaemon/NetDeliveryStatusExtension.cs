using System.Runtime.InteropServices;

namespace AMDaemon
{
	public static class NetDeliveryStatusExtension
	{
		public static readonly string[] StatusTexts = new string[8] {
			"Unknown",
			"Error",
			"NotStart",
			"Download",
			"Complete",
			"UpdateReady",
			"UpToDate",
			"Retry"
		};

		public static string ToText(this NetDeliveryStatus status)
		{
			return StatusTexts[(int) status];
		}

		public static string ToJapaneseText(this NetDeliveryStatus status)
		{
			return StatusTexts[(int) status];
		}
	}
}
