using AMDaemon.Allnet;
using DB;
using MAI2.Util;

namespace Manager.Achieve
{
	public class AchieveTrackData
	{
		public int MusicId;

		public PlayComboflagID ComboType;

		public int PlayerNum;

		public MusicClearrankID Rank;

		public uint ComboNum;

		public uint ChainNum;

		public PlaySyncflagID SyncType;

		public MusicDifficultyID Difficulty;

		public int EquipTitle;

		public int EquipPlate;

		public int EquipIcon;

		public int EquipFrame;

		public int[] CharaSlot;

		public int Satellite;

		public uint MissNum;

		public OptionNotespeedID NoteSpeed;

		public OptionTouchspeedID TouchSpeed;

		public OptionSlidespeedID SlideSpeed;

		public OptionMirrorID MirrorMode;

		public uint Rating;

		public uint GradeRating;

		public uint MusicRating;

		public uint VsRank;

		public UdemaeID ClassID;

		public ulong OtomodatiID;

		public bool OtomodatiVsWin;

		public bool TrackSkip;

		public DeluxcorerankrateID Deluxcorerankrate;

		public int CategoryIndex;

		public int[] allEquipTitles;

		public int PartnerId;

		public OptionMoviebrightnessID MoviebrightnessId;

		public int[] otherPlayerCharaSlot;

		public int PlayRegionId;

		public static AchieveTrackData Create(int index)
		{
			int[] array = new int[4];
			int[] array2 = new int[5];
			for (int i = 0; i < 4; i++)
			{
				int num = i;
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				array[num] = ((userData != null) ? userData.Detail.EquipTitleID : (-1));
			}
			GameManager.TargetID targetID = ((index == 0) ? GameManager.TargetID.Right : GameManager.TargetID.Left);
			UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData((long)targetID);
			for (int j = 0; j < 5; j++)
			{
				array2[j] = ((userData2 != null) ? userData2.Detail.CharaSlot[j] : (-1));
			}
			UserData userData3 = Singleton<UserDataManager>.Instance.GetUserData(index);
			GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(index);
			GameScoreList ghostScore = Singleton<GamePlayManager>.Instance.GetGhostScore();
			int regionCode = Auth.RegionCode;
			return new AchieveTrackData
			{
				MusicId = gameScore.SessionInfo.musicId,
				ComboType = gameScore.ComboType,
				PlayerNum = Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutTrial(),
				Rank = GameManager.GetClearRank(gameScore.Achivement, false),
				ComboNum = gameScore.Combo,
				ChainNum = gameScore.Chain,
				SyncType = gameScore.SyncType,
				Difficulty = (MusicDifficultyID)gameScore.SessionInfo.difficulty,
				EquipTitle = userData3.Detail.EquipTitleID,
				EquipPlate = userData3.Detail.EquipPlateID,
				EquipIcon = userData3.Detail.EquipIconID,
				EquipFrame = userData3.Detail.EquipFrameID,
				CharaSlot = userData3.Detail.CharaSlot,
				Satellite = index,
				MissNum = gameScore.MissNum,
				NoteSpeed = gameScore.UserOption.GetNoteSpeed,
				TouchSpeed = gameScore.UserOption.GetTouchSpeed,
				SlideSpeed = gameScore.UserOption.SlideSpeed,
				MirrorMode = gameScore.UserOption.MirrorMode,
				Rating = userData3.Detail.Rating,
				GradeRating = userData3.Detail.GradeRating,
				MusicRating = userData3.Detail.MusicRating,
				VsRank = gameScore.VsRank,
				ClassID = userData3.RatingList.Udemae.ClassID,
				OtomodatiID = ((ghostScore == null) ? 0 : (ghostScore.IsNpc() ? ghostScore.UserID : 0)),
				OtomodatiVsWin = Singleton<GamePlayManager>.Instance.IsMapNpcWin(index),
				TrackSkip = gameScore.IsTrackSkip,
				Deluxcorerankrate = GameManager.GetDeluxcoreRank((int)(gameScore.DxScore * 100 / gameScore.TheoryDxScore)),
				CategoryIndex = gameScore.SelectCategoryID,
				allEquipTitles = array,
				PartnerId = userData3.Detail.EquipPartnerID,
				MoviebrightnessId = gameScore.UserOption.Brightness,
				otherPlayerCharaSlot = array2,
				PlayRegionId = regionCode
			};
		}
	}
}
