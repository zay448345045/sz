namespace Comio.BD15070_4
{
	public class Def
	{
		public enum LedIndex
		{
			Button1 = 0,
			Button2 = 1,
			Button3 = 2,
			Button4 = 3,
			Button5 = 4,
			Button6 = 5,
			Button7 = 6,
			Button8 = 7,
			Body = 8,
			Circle = 9,
			Side = 10,
			End = 11
		}

		public const byte NodeId = 17;

		public const byte LedCtrlUnitMax = 11;

		public const ushort LedCtrlIntervalMin = 33;

		public const int BaudRate = 115200;

		public const int SendTimeoutDef = 180;

		public const byte ColorElementMax = 3;
	}
}
