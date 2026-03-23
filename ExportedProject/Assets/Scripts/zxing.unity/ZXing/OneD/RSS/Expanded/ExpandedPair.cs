namespace ZXing.OneD.RSS.Expanded
{
	internal sealed class ExpandedPair
	{
		internal bool MayBeLast { get; private set; }

		internal DataCharacter LeftChar { get; private set; }

		internal DataCharacter RightChar { get; private set; }

		internal FinderPattern FinderPattern { get; private set; }

		public bool MustBeLast
		{
			get
			{
				return RightChar == null;
			}
		}

		internal ExpandedPair(DataCharacter leftChar, DataCharacter rightChar, FinderPattern finderPattern, bool mayBeLast)
		{
			LeftChar = leftChar;
			RightChar = rightChar;
			FinderPattern = finderPattern;
			MayBeLast = mayBeLast;
		}

		public override string ToString()
		{
			return string.Concat("[ ", LeftChar, " , ", RightChar, " : ", (FinderPattern == null) ? "null" : FinderPattern.Value.ToString(), " ]");
		}

		public override bool Equals(object o)
		{
			if (!(o is ExpandedPair))
			{
				return false;
			}
			ExpandedPair expandedPair = (ExpandedPair)o;
			if (EqualsOrNull(LeftChar, expandedPair.LeftChar) && EqualsOrNull(RightChar, expandedPair.RightChar))
			{
				return EqualsOrNull(FinderPattern, expandedPair.FinderPattern);
			}
			return false;
		}

		private static bool EqualsOrNull(object o1, object o2)
		{
			if (o1 != null)
			{
				return o1.Equals(o2);
			}
			return o2 == null;
		}

		public override int GetHashCode()
		{
			return hashNotNull(LeftChar) ^ hashNotNull(RightChar) ^ hashNotNull(FinderPattern);
		}

		private static int hashNotNull(object o)
		{
			if (o != null)
			{
				return o.GetHashCode();
			}
			return 0;
		}
	}
}
