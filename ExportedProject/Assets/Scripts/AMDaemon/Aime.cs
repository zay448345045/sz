using System;
using System.Collections.Generic;

namespace AMDaemon
{
	public static class Aime
	{
		public static readonly int MaxCampaignCount = 3;

		public static readonly int CampaignCountLimit = MaxCampaignCount;

		public static bool IsAvailable => true;

		public static bool IsFirmUpdating = false;

		public static float FirmUpdateProgress = 0f;

		public static bool IsDBAlive => true;

		public static int UnitCount => Units.Count;

		public static List<AimeUnit> Units { get; private set; }

		public static RequestState LastSendLogState { get; private set; }

		public static LazyCollection<AimeCampaignInfo> CampaignInfos { get; private set; }

		static Aime()
		{
			// Units = new LazyCollection<AimeUnit>(() => STConfig.am.aime.unit.Length, (int index) => new AimeUnit(index), cacheEnabled: true);
			Units = new List<AimeUnit>();
			for (int i = 0; i < STConfig.am.aime.unit.Length; i++) {
				Units.Add(new AimeUnit(i));
			}
			CampaignInfos = new LazyCollection<AimeCampaignInfo>(() => 0, (int index) => new AimeCampaignInfo(Api.dontcare_ptr()), cacheEnabled: true);
		}

		public static void Execute() {
			foreach (AimeUnit unit in Units) {
				unit.Execute();
			}
		}

		public static bool SendLog(AimeId aimeId, AimeLogStatus status)
		{
			return SendLogWithCredit(aimeId, status, 0u, DateTime.UtcNow);
		}

		public static bool SendLog(AimeId aimeId, AimeLogStatus status, DateTime creationTime)
		{
			return SendLogWithCredit(aimeId, status, 0u, creationTime);
		}

		public static bool SendLog(AimeId aimeId, AimeLogStatus status, int gameCostIndex)
		{
			return SendLog(aimeId, status, gameCostIndex, 1, DateTime.UtcNow);
		}

		public static bool SendLog(AimeId aimeId, AimeLogStatus status, int gameCostIndex, int gameCostCount)
		{
			return SendLog(aimeId, status, gameCostIndex, gameCostCount, DateTime.UtcNow);
		}

		public static bool SendLog(AimeId aimeId, AimeLogStatus status, int gameCostIndex, int gameCostCount, DateTime creationTime)
		{
			/*
			IntPtr intPtr = Api.Call(() => Api.Aime_sendLog(aimeId.Value, status, gameCostIndex, gameCostCount, (ulong)creationTime.ToUniversalTime().Ticks / 10uL));
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			LastSendLogState = RequestState.ReplaceOrCreate(LastSendLogState, intPtr);
			*/
			LastSendLogState = RequestState.ReplaceOrCreate(LastSendLogState, 3);
			return true;
		}

		public static bool SendLogWithCredit(AimeId aimeId, AimeLogStatus status, uint credit)
		{
			return SendLogWithCredit(aimeId, status, credit, DateTime.UtcNow);
		}

		public static bool SendLogWithCredit(AimeId aimeId, AimeLogStatus status, uint credit, DateTime creationTime)
		{
			/*
			IntPtr intPtr = Api.Call(() => Api.Aime_sendLogWithCredit(aimeId.Value, status, credit, (ulong)creationTime.ToUniversalTime().Ticks / 10uL));
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			LastSendLogState = RequestState.ReplaceOrCreate(LastSendLogState, intPtr);
			*/
			LastSendLogState = RequestState.ReplaceOrCreate(LastSendLogState, 3);
			return true;
		}

		public static bool RequestCampaignProgress(AimeId aimeId)
		{
			return true;
		}

		public static RequestState GetLastRequestCampaignProgressState(AimeId aimeId)
		{
			/*
			IntPtr intPtr = Api.Call(aimeId.Value, Api.Aime_requestCampaignProgress_lastResult);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			if (RequestCampaignProgressAimeIdCache == aimeId)
			{
				RequestCampaignProgressStateCache = RequestState.ReplaceOrCreate(RequestCampaignProgressStateCache, intPtr);
			}
			else
			{
				RequestCampaignProgressAimeIdCache = aimeId;
				RequestCampaignProgressStateCache = new RequestState(intPtr);
			}
			return RequestCampaignProgressStateCache;
			*/
			return RequestState.Succeeded;
		}

		public static LazyCollection<AimeCampaignProgress> GetCampaignProgresses(AimeId aimeId)
		{
			return new LazyCollection<AimeCampaignProgress>(() => 0, (int index) => new AimeCampaignProgress(Api.dontcare_ptr()), cacheEnabled: false);
		}
	}
}
