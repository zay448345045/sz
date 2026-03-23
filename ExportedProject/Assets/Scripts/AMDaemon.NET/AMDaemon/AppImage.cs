using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public static class AppImage
	{
		public static Version CurrentVersion
		{
			get
			{
				return new Version(Api.AppImage_getCurrentVersion());
			}
		}

		public static DateTime CreationTime
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.AppImage_getCreationTime(), DateTimeKind.Local);
			}
		}

		public static int OptionCount
		{
			get
			{
				return OptionInfos.Count;
			}
		}

		public static LazyCollection<OptionImageInfo> OptionInfos { get; private set; }

		public static string OptionMountRootPath
		{
			get
			{
				return Marshal.PtrToStringUni(Api.AppImage_getOptionMountRootPath());
			}
		}

		static AppImage()
		{
			OptionInfos = new LazyCollection<OptionImageInfo>(Api.AppImage_getOptionCount, (int index) => new OptionImageInfo(Api.Call(index, Api.AppImage_getOptionInfo)), true);
		}

		public static OptionImageInfo FindOptionInfo(string optionName)
		{
			foreach (OptionImageInfo optionInfo in OptionInfos)
			{
				if (optionInfo.Name == optionName)
				{
					return optionInfo;
				}
			}
			return null;
		}

		public static bool ExistsOption(string optionName)
		{
			return Api.Call(optionName, Api.AppImage_existsOption);
		}

		public static string MakeOptionMountPath(string optionName)
		{
			return Marshal.PtrToStringUni(Api.Call(optionName, Api.AppImage_makeOptionMountPath));
		}
	}
}
