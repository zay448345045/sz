using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using CSConsole = System.Console;

namespace AMDaemon
{
	public static class Network
	{
		public static bool IsAvailable => STConfig.am.network.enable;

		public static bool IsLanAvailable = false;

		public static bool IsLocationLanAvailable = false;

		public static bool IsWanAvailable = false;

		public static NetworkProperty Property { get; private set; }

		public static NetworkTestInfo PowerOnTestInfo { get; private set; }

		public static bool CanStartTest => !TestInfo.IsRunning && !PowerOnTestInfo.IsRunning;

		public static NetworkTestInfo TestInfo { get; private set; }

		static Network()
		{
			Property = new NetworkProperty();
			PowerOnTestInfo = new NetworkTestInfo();
			TestInfo = new NetworkTestInfo();
			new Thread((param) => IfUp(param as NetworkTestInfo)).Start(PowerOnTestInfo);
		}

		private static void IfUp(NetworkTestInfo info) {
			Property = new NetworkProperty();
			info.IsCompleted = false;
			info.IsRunning = true;
			info.status = new TestResult[(int)NetworkTestItem.MAX];
			bool isonline = false;
			IsLanAvailable = false;
			IsLocationLanAvailable = false;
			IsWanAvailable = false;

			if (STConfig.segatools.getIntValue("netenv", "enable", 0) != 0) {
				string subnet = STConfig.segatools.getValue("keychip", "subnet", "192.168.172.0");
				subnet = subnet.Substring(0, subnet.LastIndexOf('.')+1);
				Property.Address = subnet + STConfig.segatools.getValue("netenv", "addrSuffix", "11");
				Property.Gateway = subnet + STConfig.segatools.getValue("netenv", "routerSuffix", "254");
				Property.SubnetMask = "255.255.255.0";
				Property.IsDhcpEnabled = true;
				Property.PrimaryDns = "8.8.8.8";
				Property.SecondaryDns = "8.8.4.4";
				info.status[(int)NetworkTestItem.IpAddress] = TestResult.Good;
				info.status[(int)NetworkTestItem.Gateway] = TestResult.Good;
				info.status[(int)NetworkTestItem.LanDns] = TestResult.Good;
				info.status[(int)NetworkTestItem.Hops] = TestResult.Good;
				info.status[(int)NetworkTestItem.LineType] = TestResult.Good;
				IsLanAvailable = true;
				IsLocationLanAvailable = true;
				IsWanAvailable = true;
				isonline = true;
			} else {
				bool ipfound = false, gwfound = false;
				int dnscount = 0;
				NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
				foreach (NetworkInterface adapter in nics) {
					if (adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback)
						continue;
					if (!adapter.Supports(NetworkInterfaceComponent.IPv4))
						continue;
					if (adapter.OperationalStatus != OperationalStatus.Up)
						continue;
					var ifprops = adapter.GetIPProperties();

					foreach (var addr in ifprops.UnicastAddresses) {
						if (addr.Address.AddressFamily != AddressFamily.InterNetwork)
							continue;
						var comps = addr.Address.GetAddressBytes();
						if (comps[0] == 169 && comps[1] == 254)
							continue;

						Property.Address = addr.Address.ToString();
						Property.SubnetMask = addr.IPv4Mask.ToString();
						Property.IsDhcpEnabled = ifprops.GetIPv4Properties().IsDhcpEnabled;
						info.status[(int)NetworkTestItem.IpAddress] = TestResult.Good;
						IsLanAvailable = true;
						IsLocationLanAvailable = true;
						IsWanAvailable = true;
						CSConsole.WriteLine("AM IP:   " + Property.Address);
						ipfound = true;
						break;
					}
					if (!ipfound)
						continue;

					foreach (var gw in ifprops.GatewayAddresses) {
						if (gw.Address.AddressFamily != AddressFamily.InterNetwork)
							continue;
						Property.Gateway = gw.Address.ToString();
						CSConsole.WriteLine("AM GW:   " + Property.Gateway);
						gwfound = true;
						break;
					}
					info.status[(int)NetworkTestItem.Gateway] = gwfound ? TestResult.Good : TestResult.Bad;

					foreach (var dns in ifprops.DnsAddresses) {
						if (dns.AddressFamily != AddressFamily.InterNetwork)
							continue;
						if (dnscount == 0) {
							Property.PrimaryDns = dns.ToString();
							CSConsole.WriteLine("AM DNS1: " + Property.PrimaryDns);
						} else if (dnscount == 1) {
							Property.SecondaryDns = dns.ToString();
							CSConsole.WriteLine("AM DNS2: " + Property.SecondaryDns);
							break;
						}
						dnscount++;
					}

					// IF DNS does not seem to work on iOS. DNS doesn't matter anyways.
					if (dnscount == 0) {
						Property.PrimaryDns = "8.8.8.8";
						Property.SecondaryDns = "8.8.4.4";
						dnscount = 2;
					} else if (dnscount == 1) {
						Property.SecondaryDns = "1.1.1.1";
						dnscount = 2;
					}
					// info.status[(int)NetworkTestItem.LanDns] = dnscount > 0 ? TestResult.Good : TestResult.Bad;
					info.status[(int)NetworkTestItem.LanDns] = info.status[(int)NetworkTestItem.Gateway];
					break;
				}

				if (!ipfound) {
					info.status[(int)NetworkTestItem.Gateway] = TestResult.NA;
					info.status[(int)NetworkTestItem.LanDns] = TestResult.NA;
					info.status[(int)NetworkTestItem.Hops] = TestResult.NA;
					info.status[(int)NetworkTestItem.LineType] = TestResult.NA;
				} else {
					info.status[(int)NetworkTestItem.Hops] = TestResult.Good;
					info.status[(int)NetworkTestItem.LineType] = TestResult.Good;
					isonline = gwfound && dnscount > 0;
				}
			}

			if (isonline) {
				TestAuth(info);
			} else {
				info.status[(int)NetworkTestItem.IpAddress] = TestResult.Bad;
				info.status[(int)NetworkTestItem.AllnetAuth] = TestResult.NA;
				info.status[(int)NetworkTestItem.Aime] = TestResult.NA;
				EndTest(info);
			}
		}

		private static void TestAuth(NetworkTestInfo info) {
			bool resolved = false;
			Allnet.Auth.DoAuthv1((bool success) => {
				info.status[(int)NetworkTestItem.AllnetAuth] = success ? TestResult.Good : TestResult.Bad;
				resolved = true;
				if (success) {
					TestAime(info);
				} else {
					info.status[(int)NetworkTestItem.Aime] = TestResult.NA;
					EndTest(info);
				}
			});
			Thread.Sleep(5000);
			if (!resolved) {
				info.status[(int)NetworkTestItem.AllnetAuth] = TestResult.Bad;
				info.status[(int)NetworkTestItem.Aime] = TestResult.NA;
				EndTest(info);
			}
		}

		private static void TestAime(NetworkTestInfo info) {
			bool resolved = false;
			AimeHello.GetCampaign((byte[] _) => {
				info.status[(int)NetworkTestItem.Aime] = TestResult.Good;
				EndTest(info);
				resolved = true;
			}, (Exception _) => {
				info.status[(int)NetworkTestItem.Aime] = TestResult.Bad;
				EndTest(info);
				resolved = true;
			});
			Thread.Sleep(5000);
			if (!resolved) {
				info.status[(int)NetworkTestItem.Aime] = TestResult.Bad;
				EndTest(info);
			}
		}

		private static void EndTest(NetworkTestInfo info) {
			info.status[(int)NetworkTestItem.EMoney] = TestResult.NA;
			info.status[(int)NetworkTestItem.AimePay] = TestResult.NA;
			info.IsCompleted = true;
			info.IsRunning = false;
		}

		public static bool StartTest()
		{
			if (!CanStartTest) {
				return false;
			}
			new Thread((param) => IfUp(param as NetworkTestInfo)).Start(TestInfo);
			return true;
		}
	}
}
