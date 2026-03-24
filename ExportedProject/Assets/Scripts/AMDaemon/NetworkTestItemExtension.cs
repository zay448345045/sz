using System.Runtime.InteropServices;

namespace AMDaemon
{
	public static class NetworkTestItemExtension
	{
		public static readonly string[] itemTexts = new string[9] {
			"IP Address",
			"GATEWAY",
			"DNS(LAN)",
			"HOPS",
			"LINE TYPE",
			"ALL.Net AUTHENTICATION",
			"Aime",
			"E-MONEY",
			"AimePay"
		};
		public static string ToText(this NetworkTestItem item)
		{
			return itemTexts[(int)item];
		}
	}
}
