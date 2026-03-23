using System;

namespace ZXing.QrCode.Internal
{
	public sealed class Mode
	{
		public static readonly Mode TERMINATOR;

		public static readonly Mode NUMERIC;

		public static readonly Mode ALPHANUMERIC;

		public static readonly Mode STRUCTURED_APPEND;

		public static readonly Mode BYTE;

		public static readonly Mode ECI;

		public static readonly Mode KANJI;

		public static readonly Mode FNC1_FIRST_POSITION;

		public static readonly Mode FNC1_SECOND_POSITION;

		public static readonly Mode HANZI;

		private readonly int[] characterCountBitsForVersions;

		private readonly int bits;

		private readonly string name;

		public string Name
		{
			get
			{
				return name;
			}
		}

		public int Bits
		{
			get
			{
				return bits;
			}
		}

		private Mode(int[] characterCountBitsForVersions, int bits, string name)
		{
			this.characterCountBitsForVersions = characterCountBitsForVersions;
			this.bits = bits;
			this.name = name;
		}

		public static Mode forBits(int bits)
		{
			switch (bits)
			{
			case 0:
				return TERMINATOR;
			case 1:
				return NUMERIC;
			case 2:
				return ALPHANUMERIC;
			case 3:
				return STRUCTURED_APPEND;
			case 4:
				return BYTE;
			case 5:
				return FNC1_FIRST_POSITION;
			case 7:
				return ECI;
			case 8:
				return KANJI;
			case 9:
				return FNC1_SECOND_POSITION;
			case 13:
				return HANZI;
			default:
				throw new ArgumentException();
			}
		}

		public int getCharacterCountBits(Version version)
		{
			if (characterCountBitsForVersions == null)
			{
				throw new ArgumentException("Character count doesn't apply to this mode");
			}
			int versionNumber = version.VersionNumber;
			int num = ((versionNumber > 9) ? ((versionNumber <= 26) ? 1 : 2) : 0);
			return characterCountBitsForVersions[num];
		}

		public override string ToString()
		{
			return name;
		}

		static Mode()
		{
			int[] array = new int[3];
			TERMINATOR = new Mode(array, 0, "TERMINATOR");
			NUMERIC = new Mode(new int[3] { 10, 12, 14 }, 1, "NUMERIC");
			ALPHANUMERIC = new Mode(new int[3] { 9, 11, 13 }, 2, "ALPHANUMERIC");
			int[] array2 = new int[3];
			STRUCTURED_APPEND = new Mode(array2, 3, "STRUCTURED_APPEND");
			BYTE = new Mode(new int[3] { 8, 16, 16 }, 4, "BYTE");
			ECI = new Mode(null, 7, "ECI");
			KANJI = new Mode(new int[3] { 8, 10, 12 }, 8, "KANJI");
			FNC1_FIRST_POSITION = new Mode(null, 5, "FNC1_FIRST_POSITION");
			FNC1_SECOND_POSITION = new Mode(null, 9, "FNC1_SECOND_POSITION");
			HANZI = new Mode(new int[3] { 8, 10, 12 }, 13, "HANZI");
		}
	}
}
