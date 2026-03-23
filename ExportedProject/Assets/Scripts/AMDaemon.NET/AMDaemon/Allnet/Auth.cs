using System;
using System.Runtime.InteropServices;

namespace AMDaemon.Allnet
{
	public static class Auth
	{
		public static readonly int LocationNicknamePartCount;

		public static readonly int RegionNamePartCount;

		public static bool IsAvailable
		{
			get
			{
				return Api.allnet_Auth_isAvailable();
			}
		}

		public static bool IsGood
		{
			get
			{
				return Api.allnet_Auth_isGood();
			}
		}

		public static DateTime AuthTime
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.allnet_Auth_getAuthTime(), DateTimeKind.Local);
			}
		}

		public static bool IsDevelop
		{
			get
			{
				return Api.allnet_Auth_isDevelop();
			}
		}

		public static LineType LineType
		{
			get
			{
				return Api.allnet_Auth_getLineType();
			}
		}

		public static string GameServerUri
		{
			get
			{
				return Marshal.PtrToStringUni(Api.allnet_Auth_getGameServerUri());
			}
		}

		public static string GameServerHost
		{
			get
			{
				return Marshal.PtrToStringUni(Api.allnet_Auth_getGameServerHost());
			}
		}

		public static uint LocationId
		{
			get
			{
				return Api.allnet_Auth_getLocationId();
			}
		}

		public static string LocationName
		{
			get
			{
				return Marshal.PtrToStringUni(Api.allnet_Auth_getLocationName());
			}
		}

		public static LazyCollection<string> LocationNicknames { get; private set; }

		public static int RegionCode
		{
			get
			{
				return Api.allnet_Auth_getRegionCode();
			}
		}

		public static LazyCollection<string> RegionNames { get; private set; }

		public static string CountryCode
		{
			get
			{
				return Marshal.PtrToStringUni(Api.allnet_Auth_getCountryCode());
			}
		}

		static Auth()
		{
			LocationNicknamePartCount = Api.allnet_Auth_getLocationNicknamePartCount();
			RegionNamePartCount = Api.allnet_Auth_getRegionNamePartCount();
			LocationNicknames = new LazyCollection<string>(() => LocationNicknamePartCount, (int index) => Marshal.PtrToStringUni(Api.Call(index, Api.allnet_Auth_getLocationNickname)), false);
			RegionNames = new LazyCollection<string>(() => RegionNamePartCount, (int index) => Marshal.PtrToStringUni(Api.Call(index, Api.allnet_Auth_getRegionName)), false);
		}
	}
}
