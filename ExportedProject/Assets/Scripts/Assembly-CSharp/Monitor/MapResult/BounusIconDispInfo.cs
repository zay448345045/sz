namespace Monitor.MapResult
{
	public class BounusIconDispInfo
	{
		public enum MiniIconType
		{
			MiniIconChara = 0,
			MiniIconMusic = 1,
			MiniIconMax = 2
		}

		public enum BigIconType
		{
			BigIconChara = 0,
			BigIconCenter = 1,
			BigIconEnd = 2,
			BigIconStack = 3,
			BigIconMax = 4
		}

		public enum BonusKind
		{
			BonusKindChara = 0,
			BonusKindCleaRank = 1,
			BonusKindPlayBonusMusic = 2,
			BonusKindOtomodachi = 3,
			BonusKindTrackNum = 4,
			BonusKindTicketGrade = 5,
			BonusKindMax = 6
		}

		public enum RankKind
		{
			RankKindNone = 0,
			RankKindFullSyncDX = 1,
			RankKindFullSyncDXPlus = 2,
			RankKindFullSync = 3,
			RankKindFullSyncPlus = 4,
			RankKindFullCombo = 5,
			RankKindFullComboPlus = 6,
			RankKindAllPerfect = 7,
			RankKindAllPerfectPlus = 8,
			RankKindSyncPlay = 9,
			RankKindTrialPlay = 10
		}

		public int ID;

		public MiniIconType miniIconType;

		public BigIconType bigIconType;

		public BonusKind bonusKind;

		public uint point;

		public uint addPoint;

		public BounusIconDispInfo()
		{
			ID = 0;
			miniIconType = MiniIconType.MiniIconChara;
			bigIconType = BigIconType.BigIconChara;
			bonusKind = BonusKind.BonusKindChara;
			point = 0u;
			addPoint = 0u;
		}
	}
}
