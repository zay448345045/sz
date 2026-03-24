using System;
using System.Runtime.InteropServices;

// Option enumeration is actually broken, but sinmai only use OptionMountRootPath

namespace AMDaemon
{
	public static class AppImage
	{
		public static Version CurrentVersion = Version.Make("1.57.00"); // FIXME

		public static DateTime CreationTime = DateTime.Now;

		public static int OptionCount = 0;

		public static LazyCollection<OptionImageInfo> OptionInfos { get; private set; }

		public static string OptionMountRootPath => MAI2System.Path.OptionMount;

		static AppImage()
		{
			OptionInfos = new LazyCollection<OptionImageInfo>(() => OptionCount, (int index) => new OptionImageInfo(index), cacheEnabled: true);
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
			foreach (OptionImageInfo opt in OptionInfos) {
				if (optionName.Equals(opt.Name))
					return true;
			}
			return false;
		}

		public static string MakeOptionMountPath(string optionName)
		{
			return OptionMountRootPath + optionName;
		}
	}
}
