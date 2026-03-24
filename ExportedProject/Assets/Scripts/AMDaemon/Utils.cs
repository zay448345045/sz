using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AMDaemon
{
	static class Utils
	{
		public static int memcmp(byte[] a, byte[] b)
		{
			int len = Math.Min(a.Length, b.Length);
			for (int i = 0; i < len; i++)
			{
				if (a[i] != b[i])
					return a[i] - b[i];
			}
			return a.Length - b.Length;
		}

		public static void memset(byte[] dst, byte c)
		{
			for (int i = 0; i < dst.Length; i++)
				dst[i] = c;
		}

		private static readonly uint[] _lookup32 = CreateLookup32();

		private static uint[] CreateLookup32()
		{
			var result = new uint[256];
			for (int i = 0; i < 256; i++)
			{
				string s = i.ToString("X2");
				result[i] = ((uint)s[0]) | ((uint)s[1] << 16);
			}
			return result;
		}

		public static string bin2hex(byte[] bytes)
		{
			var result = new char[bytes.Length * 2];
			for (int i = 0; i < bytes.Length; i++)
			{
				uint val = _lookup32[bytes[i]];
				result[2 * i] = (char)val;
				result[2 * i + 1] = (char)(val >> 16);
			}
			return new string(result);
		}

		public static byte[] hex2bin(string hex)
		{
			var result = new byte[hex.Length >> 1];
			for (int i = 0; i < hex.Length; i+=2)
			{
				char c1 = hex[i], c2 = hex[i + 1];
				int b = 0;
				if (c1 >= '0' && c1 <= '9')
					b = c1 - '0';
				else if (c1 >= 'a' && c1 <= 'f')
					b = c1 - 'a' + 10;
				else if (c1 >= 'A' && c1 <= 'F')
					b = c1 - 'A' + 10;

				b <<= 4;
				if (c2 >= '0' && c2 <= '9')
					b |= c2 - '0';
				else if (c2 >= 'a' && c2 <= 'f')
					b |= c2 - 'a' + 10;
				else if (c2 >= 'A' && c2 <= 'F')
					b |= c2 - 'A' + 10;

				result[i >> 1] = (byte) b;
			}
			return result;
		}

	}
}
