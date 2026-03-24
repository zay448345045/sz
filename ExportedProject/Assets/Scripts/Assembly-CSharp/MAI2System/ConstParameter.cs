// using System.Runtime.CompilerServices;
using DB;
using Mai2.Voice_000001;
using Manager;
using UnityEngine;

namespace MAI2System
{
	public static class ConstParameter
	{
		public enum ErrorID
		{
			None = 0,
			CameraNotFill = 3100,
			CodeReader_InitializeFailed = 3101,
			PhotoCamera_NotFound = 3102,
			GroupRole_DuplicateParent = 3201,
			TouchPanel_Left_OpenError = 3300,
			TouchPanel_Left_InitError = 3301,
			TouchPanel_Right_OpenError = 3302,
			TouchPanel_Right_InitError = 3303,
			GraphicBoard_RenderError = 912,
			AimeConnectError = 6501,
			AimeFiruUpdateError = 6506
		}

		public enum ScoreKind
		{
			Standard = 0,
			Deluxe = 1,
			Max = 2
		}

		public enum ResultOfUnlockUtageJudgement
		{
			Lock = 0,
			UnlockBySelf = 1,
			UnlockWithHelp = 2,
			Unlocked = 3,
			Max = 4
		}

		public const float ScreenOneWidth = 1080f;

		public const float ScreenWidth = 2160f;

		public const float ScreenHeight = 1920f;

		public static readonly Vector2 ScreenSize = new Vector2(2160f, 1920f);

		public const long GuestUserIDBase = 281474976710657L;

		public const long ItemKindConvert = 10000000000L;

		public static int PresentKindConvert = 1000000;

		public const uint GameID = 5915972u;

		public const string GameIDStr = "SDEZ";

		public static string DllHashDev = "652a8ccc6d9f97bfa59893f7b34b18ac01ce57241b057e84e742e4507a1349e6";

		public static string DllHash = "e87a9f35a806937cb5ee257c0415462c600cea5b4f333e450feb5a390156fd66";

		public const uint CardVersionID = 12u;

		public const uint NowGameVersion = 26500u;

		public const uint AdjustGameVersion = 500u;

		public const bool MajorVersion = false;

		public const int DxGameVersionNumberDiff = 500;

		private const int MasterUnlockVersionIdDiff = 4;

		public const int MasterUnlockVersion = 24500;

		public const int MaxCardRequestCount = 50;

		public const int MaxCharacterRequestCount = 50;

		public const int MaxMusicRequestCount = 50;

		public static readonly Vector2Int PhotoSize = new Vector2Int(1056, 594);

		public const int PhotoQuality = 100;

		public const int GamePhotoJpgQuality = 100;

		public const int IconJpgQuality = 50;

		public const long LongMusicProhibitedTime = 120000L;

		public const int MaxFavoriteCount = 30;

		public const int MaxRivalScoreCount = 3;

		public static readonly string TestString_Good = CommonMessageID.SystemGood.GetName();

		public static readonly string TestString_Bad = CommonMessageID.SystemBad.GetName();

		public static readonly string TestString_Check = CommonMessageID.SystemCheck.GetName();

		public static readonly string TestString_NA = CommonMessageID.SystemNa.GetName();

		public static readonly string TestString_Warn = CommonMessageID.SystemWarn.GetName();

		public const string AnimIdleName = "Idle";

		public const string AnimInName = "In";

		public const string AnimLoopName = "Loop";

		public const string AnimOutName = "Out";

		public const int Login_Error = -1;

		public const int Login_None = 0;

		public const int Login_Success = 1;

		public const int MusicIdEx_NewTutorial = 0;

		public const int MusicIdEx_BasicTutorial = 1;

		public const int MusicIdEx_WaitConnect = 2;

		public const int MusicIdEx_Random = 3;

		public const int MusicIdEx_End = 7;

		public const int DxRatingActivity = 1000;

		public const int ScoreBaseID = 0;

		public const int ScoreConstNum = 10000;

		public const int DxScoreBaseID = 10000;

		public const int StrongScoreBaseID = 20000;

		public const int EndScoreBaseID = 30000;

		public const int UtageScoreBaseID = 100000;

		public const int UtageDifficultyId = 10;

		public const int UtageSelectorColorID = 9;

		public const int DefaultCharaID = 101;

		public const int HoldCourseIdMax = 10;

		public const MusicDifficultyID NormalDifficultyMax = MusicDifficultyID.ReMaster;

		public const int BorderOfRatingToUnlockUtage = 10000;

		public const int RatingBorder_NationalData = 10000;

		public const int GenreBaseUp = 1000;

		public const int TournamentBaseUp = 10000;

		public const int CategorySortColumn = 1000;

		public const int MinPartnerCloseness = 0;

		public const int MaxPartnerCloseness = 99999;

		public const int MaxIntimateItemNum = 9999;

		public const int ShopItemRemainingHideNum = 9999;

		public const int ShopNetCardId = -1;

		public const int ShopPartnerRoomCardId = -2;

		public const int IntimateItemId = 10001;

		public const int MaxMileNum = 99999;

		public const MusicDifficultyID KaleidxScopeDifficultyMax = MusicDifficultyID.Master;

		public const int MaxMapStockNum = 999000;

		public const Cue CommonDialogVoice = Cue.VO_000228;

		public const int RhythmTestMusicID = 854;

		public const int RhythmTestMusicDifficulty = 3;

		public const OptionDispjudgeID RhythmTestDispJudgeType = OptionDispjudgeID.Type2A;

		public static readonly string SymboleChar_End = CharlistSymboleID.SymboleChar_End.GetName();

		public static readonly string SymboleChar_Space = CharlistSymboleID.SymboleChar_Space.GetName();

		// [CompilerGenerated]
		private static readonly string _003CKaleidxScopeMovieFileName01_003Ek__BackingField = "KALEID_BG_240412";

		// [CompilerGenerated]
		private static readonly string _003CKaleidxScopeMovieFileName02_003Ek__BackingField = "KALEID_BG_BK";

		// [CompilerGenerated]
		private static readonly string _003CKaleidxScopeMovieFileName03_003Ek__BackingField = "KALEID_WT_BK";

		// [CompilerGenerated]
		private static readonly string _003CKaleidxScopeMovieFileName04_003Ek__BackingField = "KALEID_BK_WT";

		// [CompilerGenerated]
		private static readonly string _003CKaleidxScopeMovieLastBossReMAS_003Ek__BackingField = "KALEID_MV_REMAS";

		// [CompilerGenerated]
		private static readonly string _003CKaleidxScopeMovieLastBoss_003Ek__BackingField = "KALEID_MV_MAS";

		// [CompilerGenerated]
		private static readonly string _003CKaleidxScopeSoundLastBossReMAS_003Ek__BackingField = "KALEID_MV_REMAS";

		// [CompilerGenerated]
		private static readonly string _003CKaleidxScopeSoundLastBoss_003Ek__BackingField = "KALEID_MV_MAS";

		public static string KaleidxScopeMovieFileName01
		{
			// [CompilerGenerated]
			get
			{
				return _003CKaleidxScopeMovieFileName01_003Ek__BackingField;
			}
		}

		public static string KaleidxScopeMovieFileName02
		{
			// [CompilerGenerated]
			get
			{
				return _003CKaleidxScopeMovieFileName02_003Ek__BackingField;
			}
		}

		public static string KaleidxScopeMovieFileName03
		{
			// [CompilerGenerated]
			get
			{
				return _003CKaleidxScopeMovieFileName03_003Ek__BackingField;
			}
		}

		public static string KaleidxScopeMovieFileName04
		{
			// [CompilerGenerated]
			get
			{
				return _003CKaleidxScopeMovieFileName04_003Ek__BackingField;
			}
		}

		public static string KaleidxScopeMovieLastBossReMAS
		{
			// [CompilerGenerated]
			get
			{
				return _003CKaleidxScopeMovieLastBossReMAS_003Ek__BackingField;
			}
		}

		public static string KaleidxScopeMovieLastBoss
		{
			// [CompilerGenerated]
			get
			{
				return _003CKaleidxScopeMovieLastBoss_003Ek__BackingField;
			}
		}

		public static string KaleidxScopeSoundLastBossReMAS
		{
			// [CompilerGenerated]
			get
			{
				return _003CKaleidxScopeSoundLastBossReMAS_003Ek__BackingField;
			}
		}

		public static string KaleidxScopeSoundLastBoss
		{
			// [CompilerGenerated]
			get
			{
				return _003CKaleidxScopeSoundLastBoss_003Ek__BackingField;
			}
		}
	}
}
