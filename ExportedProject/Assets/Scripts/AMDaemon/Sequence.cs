using System;

namespace AMDaemon
{
	public static class Sequence
	{
		private static readonly PlayBeginParam DefaultPlayBeginParam;

		private static readonly PlayContinueParam DefaultPlayContinueParam;

		private static readonly PlayEndParam DefaultPlayEndParam;

		public static SequenceBookkeeping Bookkeeping { get; private set; }

		public static int PlayerCount => Core.PlayerCount;

		public static int PlayerMap = 0;

		public static uint[] PlayerIds;

		public static PlayAccountingTiming PlayAccountingTiming = PlayAccountingTiming.Normal;

		public static bool IsPlayingAny => !IsTest && PlayerMap == 0;

		public static bool IsTest = false;

		static Sequence()
		{
			DefaultPlayBeginParam = new PlayBeginParam();
			DefaultPlayContinueParam = new PlayContinueParam();
			DefaultPlayEndParam = new PlayEndParam();
			Bookkeeping = new SequenceBookkeeping();
			PlayerIds = new uint[Core.PlayerCount];
		}

		public static bool ClearBackup()
		{
			return true;
		}

		public static bool BeginPlay(int playerIndex)
		{
			return BeginPlay(playerIndex, DefaultPlayBeginParam);
		}

		public static bool BeginPlay(int playerIndex, PlayBeginParam param)
		{
			return BeginPlay(playerIndex, param, out _);
		}

		public static bool BeginPlay(int playerIndex, PlayBeginParam param, out PlayErrorId errorId)
		{
			errorId = PlayErrorId.None;
			if (param == null)
			{
				throw new ArgumentNullException("param");
			}
			PlayerMap |= 1 << playerIndex;
			PlayerIds[playerIndex] = param.AimeId.Value;
			return true;
		}

		public static bool ContinuePlay(int playerIndex)
		{
			return ContinuePlay(playerIndex, DefaultPlayContinueParam);
		}

		public static bool ContinuePlay(int playerIndex, PlayContinueParam param)
		{
            return ContinuePlay(playerIndex, param, out _);
		}

		public static bool ContinuePlay(int playerIndex, PlayContinueParam param, out PlayErrorId errorId)
		{
			errorId = PlayErrorId.None;
			if (param == null)
			{
				throw new ArgumentNullException("param");
			}
			return true;
		}

		public static bool EndPlay(int playerIndex)
		{
			return EndPlay(playerIndex, DefaultPlayEndParam);
		}

		public static bool EndPlay(int playerIndex, PlayEndParam param)
		{
            return EndPlay(playerIndex, param, out _);
		}

		public static bool EndPlay(int playerIndex, PlayEndParam param, out PlayErrorId errorId)
		{
			errorId = PlayErrorId.None;
			if (param == null)
			{
				throw new ArgumentNullException("param");
			}
			PlayerMap &= ~(1 << playerIndex);
			return true;
		}

		public static bool IsPlaying(int playerIndex)
		{
			return (PlayerMap & (1 << playerIndex)) != 0;
		}

		public static bool IsAccountingPlaying(int playerIndex)
		{
			return (PlayerMap & (1 << playerIndex)) != 0;
		}

		public static AimeId GetPlayingAimeId(int playerIndex)
		{
			return new AimeId(PlayerIds[playerIndex]);
		}

		public static bool BeginTest()
		{
			IsTest = true;
			PlayerMap = 0;
			return true;
		}

		public static bool EndTest()
		{
			IsTest = false;
			PlayerMap = 0;
			return true;
		}
	}
}
