using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

namespace AMDaemon
{
	static class UDebug
	{

		private static StreamWriter file;
		public static void WriteLine(string m)
		{
            if (file == null)
            {
                file = new StreamWriter(MAI2System.Path.ErrorLogPath + "amdaemon.net.log");
                file.AutoFlush = true;
            }
			file.WriteLine(m);
		}
	}
}
