using System.Runtime.InteropServices;

namespace AMDaemon
{
	public static class TestResultExtension
	{
		private static readonly string[] Desc = new string[] {
			"",
			"N/A",
			"GOOD",
            "BAD"
		};

		public static string ToText(this TestResult result)
		{
			return Desc[(int)result];
		}
	}
}
