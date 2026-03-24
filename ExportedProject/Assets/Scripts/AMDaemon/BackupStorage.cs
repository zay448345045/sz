using System;
using System.IO;
using MaiPath = MAI2System.Path;

namespace AMDaemon
{
	static class BackupStorage
	{
		// To be implemented per platform

		static private FileStream IStream = null;
		static private FileStream OStream = null;

		public static Stream OpenReadStream(string gameId)
		{
			if (IStream != null)
			{
				IStream.Seek(0, SeekOrigin.Begin);
			} else
			{
				IStream = File.OpenRead(MaiPath.AmfsMount + gameId + "_nvram.bin");
			}
			return IStream;
		}

		public static void CloseReadStream()
		{
			if (IStream != null)
			{
				IStream.Close();
				IStream = null;
			}
		}

		public static Stream OpenWriteStream(string gameId)
		{
			if (OStream != null)
			{
				OStream.Close();
			}
			OStream = new FileStream(MaiPath.AmfsMount + gameId + "_nvram.bin", FileMode.Create, FileAccess.Write);
			return OStream;
		}

		public static void CloseWriteStream()
		{
			if (OStream != null)
			{
				OStream.Close();
				OStream = null;
			}
		}
	}
}
