using System;
using System.Collections.Generic;

namespace AMDaemon
{
	static class IOHook
	{
		public struct UsbIOTopology {
			public int Nodes;
			public int[] Analogs;
			public int[] PWMs;
			public int[] Rotaries;
		};

		private static readonly Dictionary<string, long> Values;
		private static readonly Dictionary<string, long> Prevs;
		public static readonly UsbIOTopology UsbIO;

		static IOHook()
		{
			UsbIO = IOIO.ReportUSBIO();
			Values = new Dictionary<string, long>();
			IOIO.Setup(Values);
			Prevs = new Dictionary<string, long>(Values);
		}

		public static void Execute()
		{
			foreach (var entry in Values)
			{
				Prevs[entry.Key] = entry.Value;
			}
			IOIO.Loop(Values);
		}

		public static long Get(string unit, int index = 0)
		{
			try
			{
				return Values[index == 0 ? unit : unit + index];
			} catch (Exception)
			{
				return 0;
			}
		}

		public static long Prev(string unit, int index = 0)
		{
			try
			{
				return Prevs[index == 0 ? unit : unit + index];
			} catch(Exception)
			{
				return 0;
			}
		}

		public static long Max(string unit)
		{
			try
			{
				return Values[unit + "_max"];
			} catch(Exception)
			{
				return long.MaxValue;
			}
		}
		public static long Min(string unit)
		{
			try
			{
				return Values[unit + "_min"];
			} catch(Exception)
			{
				return 0;
			}
		}

		public static long Delta(string unit)
		{
			try
			{
				return Values[unit] - Prevs[unit];
			} catch(Exception)
			{
				return 0;
			}
		}

		public static long Xor(string unit)
		{
			try
			{
				return Values[unit] ^ Prevs[unit];
			} catch(Exception)
			{
				return 0;
			}
		}

		public static void Set(string unit, long value, int index = 0)
		{
			Values[index == 0 ? unit : unit + index] = value;
		}

		public static int ComponentCount(string unit)
		{
			if (Values.ContainsKey(unit))
				return 1;
			if (Values.ContainsKey(unit + "_count"))
				return (int)Values[unit];
			return 0;
		}
	}
}
