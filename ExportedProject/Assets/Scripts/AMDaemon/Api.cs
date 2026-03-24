using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using AMDaemon.Allnet;

namespace AMDaemon
{
	internal static class Api
	{
		public delegate TResult RefFunc<TRef, TResult>(ref TRef arg);

		public delegate void RefAction<TRef>(ref TRef arg);

		static Api()
		{
			// Core_setExceptionHook_register();
		}

		public static TResult Call<TResult>(Func<TResult> func)
		{
			try
			{
				return func();
			}
			finally
			{
				CheckException();
			}
		}

		public static TResult Call<T, TResult>(T arg, Func<T, TResult> func)
		{
			try
			{
				return func(arg);
			}
			finally
			{
				CheckException();
			}
		}

		public static TResult Call<T1, T2, TResult>(T1 arg1, T2 arg2, Func<T1, T2, TResult> func)
		{
			try
			{
				return func(arg1, arg2);
			}
			finally
			{
				CheckException();
			}
		}

		public static TResult Call<TRef, TResult>(ref TRef arg, RefFunc<TRef, TResult> func)
		{
			try
			{
				return func(ref arg);
			}
			finally
			{
				CheckException();
			}
		}

		public static void CallAction(Action action)
		{
			try
			{
				action();
			}
			finally
			{
				CheckException();
			}
		}

		public static void CallAction<T>(T arg, Action<T> action)
		{
			try
			{
				action(arg);
			}
			finally
			{
				CheckException();
			}
		}

		public static void CallAction<T1, T2>(T1 arg1, T2 arg2, Action<T1, T2> action)
		{
			try
			{
				action(arg1, arg2);
			}
			finally
			{
				CheckException();
			}
		}

		public static void CallAction<TRef>(ref TRef arg, RefAction<TRef> action)
		{
			try
			{
				action(ref arg);
			}
			finally
			{
				CheckException();
			}
		}

		private static void CheckException()
		{
			/*
			int num = Core_setExceptionHook_count();
			if (num <= 0)
			{
				return;
			}
			try
			{
				if (Core.ExceptionHook == null)
				{
					throw new DaemonException(Core_setExceptionHook_check());
				}
				DaemonException[] array = new DaemonException[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = new DaemonException(Core_setExceptionHook_check());
					Core_setExceptionHook_done(all: false);
				}
				DaemonException[] array2 = array;
				foreach (DaemonException obj in array2)
				{
					Core.ExceptionHook(obj);
				}
			}
			finally
			{
				Core_setExceptionHook_done(all: true);
			}
			*/
		}

		// Dummy Handlers
		public static void dontcare_void(string caller = null)
		{
			if (caller == null)
			{
				StackTrace st = new StackTrace();
				int i = 1;
				do
				{
					caller = st.GetFrame(i).GetMethod().Name;
					i++;
				} while (caller.Contains("dontcare"));
			}
			// UDebug.WriteLine(caller + " is a don't care.");
			// Debugger.Break();
		}

		public static IntPtr dontcare_ptr(IntPtr hint = default, string caller = null)
		{
			dontcare_void(caller);
			return hint;
		}

		public static int dontcare_int(int hint = 0, string caller = null)
		{
			dontcare_void(caller);
			return hint;
		}

		public static float dontcare_float(float hint = 0F, string caller = null)
		{
			dontcare_void(caller);
			return hint;
		}

		public static bool dontcare_bool(bool hint = false, string caller = null)
		{
			dontcare_void(caller);
			return hint;
		}

		public static string dontcare_string(string hint = "", string caller = null)
		{
			dontcare_void(caller);
			return hint;
		}

		// Original Imports
		[Obsolete]
		public static IntPtr Core_getLibraryVersion() { return dontcare_ptr(); }

		[Obsolete]
		public static void Core_execute() { dontcare_void(); }

		[Obsolete]
		public static bool Core_isReady() { return dontcare_bool(); }

		[Obsolete]
		public static void Core_kill(NextProcess nextProcess) { dontcare_void(); }

		[Obsolete]
		public static bool Core_isExited() { return dontcare_bool(); }

		[Obsolete]
		public static int Core_getPlayerCount() { return dontcare_int(); }

		[Obsolete]
		public static void Core_setExceptionHook_register() { dontcare_void(); }

		[Obsolete]
		public static int Core_setExceptionHook_count() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr Core_setExceptionHook_check() { return dontcare_ptr(); }

		[Obsolete]
		public static void Core_setExceptionHook_done(bool all) { dontcare_void(); }

		[Obsolete]
		public static void Core_resetExceptionHook() { dontcare_void(); }

		[Obsolete]
		public static IntPtr Core_getLanguage() { return dontcare_ptr(); }

		[Obsolete]
		public static bool Core_changeLanguage(string language) { return dontcare_bool(); }

		[Obsolete]
		public static void Core_reboot() { dontcare_void(); }

		[Obsolete]
		public static IntPtr Core_preloadDataSection() { return dontcare_ptr(); }

		[Obsolete]
		public static int abaas_Log_MaxErrorMessageUtf8Size_get() { return dontcare_int(); }

		[Obsolete]
		public static bool abaas_Log_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr abaas_Log_getRootPath() { return dontcare_ptr(); }

		[Obsolete]
		public static bool abaas_Log_isServerAlive() { return dontcare_bool(); }

		[Obsolete]
		public static bool abaas_Log_isUploading() { return dontcare_bool(); }

		[Obsolete]
		public static int abaas_Log_getUploadingFileCount() { return dontcare_int(); }

		[Obsolete]
		public static bool abaas_Log_putErrorMessage(string message) { return dontcare_bool(); }

		[Obsolete]
		public static bool Aime_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static bool Aime_isFirmUpdating() { return dontcare_bool(); }

		[Obsolete]
		public static float Aime_getFirmUpdateProgress() { return dontcare_float(); }

		[Obsolete]
		public static bool Aime_isDBAlive() { return dontcare_bool(); }

		[Obsolete]
		public static int Aime_getUnitCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr Aime_getUnit(int unitIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Aime_sendLog(uint aimeId, AimeLogStatus status, int gameCostIndex, int gameCostCount, ulong creationUtcTime) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Aime_sendLogWithCredit(uint aimeId, AimeLogStatus status, uint credit, ulong creationUtcTime) { return dontcare_ptr(); }

		[Obsolete]
		public static int Aime_MaxCampaignCount_get() { return dontcare_int(); }

		[Obsolete]
		public static int Aime_getCampaignInfoCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr Aime_getCampaignInfo(int index) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Aime_requestCampaignProgress(uint aimeId) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Aime_requestCampaignProgress_lastResult(uint aimeId) { return dontcare_ptr(); }

		[Obsolete]
		public static int Aime_getCampaignProgressCount(uint aimeId) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr Aime_getCampaignProgress(uint aimeId, int index) { return dontcare_ptr(); }

		[Obsolete]
		public static bool AimeUnit_canStart(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimeUnit_start(IntPtr unit, AimeCommand command) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimeUnit_cancel(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimeUnit_isBusy(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static AimeCommand AimeUnit_getBusyCommand(IntPtr unit) { return (AimeCommand) dontcare_int(); }

		[Obsolete]
		public static bool AimeUnit_hasConfirm(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static AimeConfirm AimeUnit_getConfirm(IntPtr unit) { return (AimeConfirm) dontcare_int(); }

		[Obsolete]
		public static bool AimeUnit_acceptConfirm(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimeUnit_hasResult(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr AimeUnit_getResult(IntPtr unit) { return dontcare_ptr(); }

		[Obsolete]
		public static bool AimeUnit_hasError(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr AimeUnit_getErrorInfo(IntPtr unit) { return dontcare_ptr(); }

		[Obsolete]
		public static AimeLedStatus AimeUnit_getLedStatus(IntPtr unit) { return (AimeLedStatus) dontcare_int(); }

		[Obsolete]
		public static bool AimeUnit_setLedStatus(IntPtr unit, AimeLedStatus status) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimeUnit_setLed(IntPtr unit, bool onR, bool onG, bool onB) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimeResult_valid(IntPtr result) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimeResult_isReaderDetected(IntPtr result) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr AimeResult_getHardVersion(IntPtr unit) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr AimeResult_getFirmVersion(IntPtr unit) { return dontcare_ptr(); }

		[Obsolete]
		public static void AimeResult_getOfflineId(IntPtr result, [In][Out]byte[] dest, int destSize) { dontcare_void(); }

		[Obsolete]
		public static bool AimeResult_isMobile(IntPtr result) { return dontcare_bool(); }

		[Obsolete]
		public static void AimeResult_getAccessCode(IntPtr result, [In][Out]byte[] dest, int destSize) { dontcare_void(); }

		[Obsolete]
		public static uint AimeResult_getAimeId(IntPtr result) { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool AimeResult_isSegaIdRegistered(IntPtr result) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr AimeResult_getSegaIdAuthKey(IntPtr result) { return dontcare_ptr(); }

		[Obsolete]
		public static int AimeResult_getRelatedAimeIdCount(IntPtr result) { return dontcare_int(); }

		[Obsolete]
		public static uint AimeResult_getRelatedAimeId(IntPtr result, int index) { return (uint) dontcare_int(); }

		[Obsolete]
		public static IntPtr AimeErrorInfo_base(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static AimeErrorId AimeErrorInfo_getId(IntPtr info) { return (AimeErrorId) dontcare_int(); }

		[Obsolete]
		public static AimeErrorCategory AimeErrorInfo_getCategory(IntPtr info) { return (AimeErrorCategory) dontcare_int(); }

		[Obsolete]
		public static int AimeOfflineId_Size_get() { return dontcare_int(); }

		[Obsolete]
		public static void AimeOfflineId_make_AccessCode(byte[] src, int srcSize, [In][Out]byte[] dest, int destSize) { dontcare_void(); }

		[Obsolete]
		public static void AimeOfflineId_make_FeliCaId(byte[] src, int srcSize, [In][Out]byte[] dest, int destSize) { dontcare_void(); }

		[Obsolete]
		public static bool AimeOfflineId_valid(byte[] src, int srcSize) { return dontcare_bool(); }

		[Obsolete]
		public static AimeOfflineIdType AimeOfflineId_getType(byte[] src, int srcSize) { return (AimeOfflineIdType) dontcare_int(); }

		[Obsolete]
		public static void AimeOfflineId_getData_accessCode_get(byte[] src, int srcSize, [In][Out]byte[] dest, int destSize) { dontcare_void(); }

		[Obsolete]
		public static void AimeOfflineId_getData_feliCaId_get(byte[] src, int srcSize, [In][Out]byte[] dest, int destSize) { dontcare_void(); }

		[Obsolete]
		public static IntPtr AimeOfflineId_toString(byte[] src, int srcSize) { return dontcare_ptr(); }

		[Obsolete]
		public static bool AimeOfflineId_operator_equals(byte[] srcL, int srcLSize, byte[] srcR, int srcRSize) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimeOfflineId_operator_less(byte[] srcL, int srcLSize, byte[] srcR, int srcRSize) { return dontcare_bool(); }

		[Obsolete]
		public static uint AimeId_makeInvalid() { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool AimeId_valid(uint id) { return dontcare_bool(); }

		[Obsolete]
		public static int AccessCode_DigitCount_get() { return dontcare_int(); }

		[Obsolete]
		public static int AccessCode_Size_get() { return dontcare_int(); }

		[Obsolete]
		public static bool AccessCode_canMake(string src, string separator) { return dontcare_bool(); }

		[Obsolete]
		public static void AccessCode_make(string src, string separator, [In][Out]byte[] dest, int destSize) { dontcare_void(); }

		[Obsolete]
		public static void AccessCode_makeInvalid([In][Out]byte[] dest, int destSize) { dontcare_void(); }

		[Obsolete]
		public static bool AccessCode_valid(byte[] src, int srcSize) { return dontcare_bool(); }

		[Obsolete]
		public static int AccessCode_getDigit(byte[] src, int srcSize, int digitIndex) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr AccessCode_toString(byte[] src, int srcSize, string separator) { return dontcare_ptr(); }

		[Obsolete]
		public static bool AccessCode_operator_equals(byte[] srcL, int srcLSize, byte[] srcR, int srcRSize) { return dontcare_bool(); }

		[Obsolete]
		public static bool AccessCode_operator_less(byte[] srcL, int srcLSize, byte[] srcR, int srcRSize) { return dontcare_bool(); }

		[Obsolete]
		public static int FeliCaId_Size_get() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr FeliCaId_toString(byte[] src, int srcSize) { return dontcare_ptr(); }

		[Obsolete]
		public static bool FeliCaId_operator_equals(byte[] srcL, int srcLSize, byte[] srcR, int srcRSize) { return dontcare_bool(); }

		[Obsolete]
		public static bool FeliCaId_operator_less(byte[] srcL, int srcLSize, byte[] srcR, int srcRSize) { return dontcare_bool(); }

		[Obsolete]
		public static int AimeCampaignInfo_MaxNameLength_get() { return dontcare_int(); }

		[Obsolete]
		public static uint AimeCampaignInfo_id_get(IntPtr info) { return (uint) dontcare_int(); }

		[Obsolete]
		public static IntPtr AimeCampaignInfo_name_get(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static ulong AimeCampaignInfo_noticeTime_get(IntPtr info) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static ulong AimeCampaignInfo_openTimeRange_begin_get(IntPtr info) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static ulong AimeCampaignInfo_openTimeRange_end_get(IntPtr info) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static ulong AimeCampaignInfo_rewardTimeRange_begin_get(IntPtr info) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static ulong AimeCampaignInfo_rewardTimeRange_end_get(IntPtr info) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static uint AimeCampaignProgress_id_get(IntPtr progress) { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool AimeCampaignProgress_entry_get(IntPtr progress) { return dontcare_bool(); }

		[Obsolete]
		public static uint AimeCampaignProgress_bits_get(IntPtr progress) { return (uint) dontcare_int(); }

		[Obsolete]
		public static AimeErrorCategory AimeErrorId_getCategory(AimeErrorId errorId) { return (AimeErrorCategory) dontcare_int(); }

		[Obsolete]
		public static int AimePay_MaxDealResultCount_get() { return dontcare_int(); }

		[Obsolete]
		public static int AimePay_MaxDealSummaryCount_get() { return dontcare_int(); }

		[Obsolete]
		public static bool AimePay_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePay_isActivated() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr AimePay_getActivatedLocationInfo() { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr AimePay_getCurrentLocationInfo() { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr AimePay_getOperation() { return dontcare_ptr(); }

		[Obsolete]
		public static int AimePay_getDealResultCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr AimePay_getDealResult(int index) { return dontcare_ptr(); }

		[Obsolete]
		public static int AimePay_getDealSummaryCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr AimePay_getDealSummary(int index) { return dontcare_ptr(); }

		[Obsolete]
		public static int AimePayLocationInfo_MaxNameLength_get() { return dontcare_int(); }

		[Obsolete]
		public static int AimePayLocationInfo_MaxCompanyNameLength_get() { return dontcare_int(); }

		[Obsolete]
		public static bool AimePayLocationInfo_valid(IntPtr info) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr AimePayLocationInfo_getName(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr AimePayLocationInfo_getCompanyName(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static int AimePayOperation_CheckInPinCodeLength_get() { return dontcare_int(); }

		[Obsolete]
		public static uint AimePayOperation_CoinLimit_get() { return (uint) dontcare_int(); }

		[Obsolete]
		public static int AimePayOperation_MaxItemIdLength_get() { return dontcare_int(); }

		[Obsolete]
		public static uint AimePayOperation_AmountCountLimit_get() { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool AimePayOperation_isDealAvailable(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_canOperateDeal(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_isBusy(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_isCancellable(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_cancel(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_hasConfirm(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static AimePayConfirm AimePayOperation_getConfirm(IntPtr operation) { return (AimePayConfirm) dontcare_int(); }

		[Obsolete]
		public static bool AimePayOperation_acceptConfirm(IntPtr operation, string param) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_isErrorOccurred(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr AimePayOperation_getUserSetting(IntPtr operation) { return dontcare_ptr(); }

		[Obsolete]
		public static bool AimePayOperation_hasDealResult(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr AimePayOperation_getDealResult(IntPtr operation) { return dontcare_ptr(); }

		[Obsolete]
		public static bool AimePayOperation_checkDisplay(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_activate(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_deactivate(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_requestUserSetting(IntPtr operation, uint aimeId) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_payToCoin(IntPtr operation, int playerIndex, uint aimeId, byte[] accessCode, int accessCodeSize, uint coin) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_canAddCoin(IntPtr operation, int playerIndex, uint coin) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayOperation_payAmount(IntPtr operation, uint aimeId, byte[] accessCode, int accessCodeSize, string itemId, uint count, long optionNumber) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayUserSetting_valid(IntPtr setting) { return dontcare_bool(); }

		[Obsolete]
		public static uint AimePayUserSetting_getAimeId(IntPtr setting) { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool AimePayUserSetting_isCreditCardAvailable(IntPtr setting) { return dontcare_bool(); }

		[Obsolete]
		public static bool AimePayUserSetting_canSkipAimeHold(IntPtr setting) { return dontcare_bool(); }

		[Obsolete]
		public static int AimePayDealResult_MaxErrorCodeLength_get() { return dontcare_int(); }

		[Obsolete]
		public static int AimePayDealResult_MaxItemIdLength_get() { return dontcare_int(); }

		[Obsolete]
		public static bool AimePayDealResult_valid(IntPtr result) { return dontcare_bool(); }

		[Obsolete]
		public static AimePayDealResultStatus AimePayDealResult_getStatus(IntPtr result) { return (AimePayDealResultStatus) dontcare_int(); }

		[Obsolete]
		public static ulong AimePayDealResult_getTime(IntPtr result) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static IntPtr AimePayDealResult_getErrorCode(IntPtr result) { return dontcare_ptr(); }

		[Obsolete]
		public static void AimePayDealResult_getAccessCode(IntPtr result, [In][Out]byte[] dest, int destSize) { dontcare_void(); }

		[Obsolete]
		public static IntPtr AimePayDealResult_getItemId(IntPtr result) { return dontcare_ptr(); }

		[Obsolete]
		public static uint AimePayDealResult_getItemCount(IntPtr result) { return (uint) dontcare_int(); }

		[Obsolete]
		public static int AimePayDealResult_getAmount(IntPtr result) { return dontcare_int(); }

		[Obsolete]
		public static ulong AimePayDealResult_getReceiptId(IntPtr result) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static ulong AimePayDealSummary_getDate(IntPtr summary) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static uint AimePayDealSummary_getAmount(IntPtr summary) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint AimePayDealSummary_getCount(IntPtr summary) { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool allnet_Accounting_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static AccountingMode allnet_Accounting_getMode() { return (AccountingMode) dontcare_int(); }

		[Obsolete]
		public static bool allnet_Accounting_isPlayable() { return dontcare_bool(); }

		[Obsolete]
		public static bool allnet_Accounting_isReporting() { return dontcare_bool(); }

		[Obsolete]
		public static long allnet_Accounting_getSpanUntilReport() { return (long) dontcare_int(); }

		[Obsolete]
		public static IntPtr allnet_Accounting_getPlayCountItem(AccountingPlayCountMonth month) { return dontcare_ptr(); }

		[Obsolete]
		public static ulong allnet_Accounting_getReportTime() { return (ulong) dontcare_int(); }

		[Obsolete]
		public static ulong allnet_Accounting_getBackgroundReportTime() { return (ulong) dontcare_int(); }

		[Obsolete]
		public static bool allnet_Accounting_isLogFull() { return dontcare_bool(); }

		[Obsolete]
		public static bool allnet_Accounting_isNearFullEnabled() { return dontcare_bool(); }

		[Obsolete]
		public static bool allnet_Accounting_setNearFullEnabled(bool enabled) { return dontcare_bool(); }

		[Obsolete]
		public static int allnet_Accounting_getPlayerCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr allnet_Accounting_getPlayer(int playerIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static int allnet_AccountingUnit_KindCodeLimit_get() { return dontcare_int(); }

		[Obsolete]
		public static int allnet_AccountingUnit_StatusCodeLimit_get() { return dontcare_int(); }

		[Obsolete]
		public static int allnet_AccountingUnit_ItemCountLimit_get() { return dontcare_int(); }

		[Obsolete]
		public static int allnet_AccountingUnit_QuantityLimit_get() { return dontcare_int(); }

		[Obsolete]
		public static int allnet_AccountingUnit_MaxGeneralIdLength_get() { return dontcare_int(); }

		[Obsolete]
		public static bool allnet_AccountingUnit_canBeginPlay(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static uint allnet_AccountingUnit_beginPlay(IntPtr unit, int kindCode, int statusCode) { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool allnet_AccountingUnit_endPlay(IntPtr unit, uint handle, int kindCode, int statusCode, int itemCount) { return dontcare_bool(); }

		[Obsolete]
		public static uint allnet_AccountingUnit_continuePlay(IntPtr unit, uint prevHandle, int prevKindCode, int prevStatusCode, int prevItemCount, int nextKindCode, int nextStatusCode) { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool allnet_AccountingUnit_accountItem(IntPtr unit, int kindCode, int statusCode, int itemCount) { return dontcare_bool(); }

		[Obsolete]
		public static bool allnet_AccountingUnit_putQuantity(IntPtr unit, int kindCode, int quantity) { return dontcare_bool(); }

		[Obsolete]
		public static bool allnet_AccountingUnit_putGeneralId(IntPtr unit, int kindCode, string generalId) { return dontcare_bool(); }

		[Obsolete]
		public static ulong allnet_AccountingPlayCountItem_month_get(IntPtr item) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static int allnet_AccountingPlayCountItem_count_get(IntPtr item) { return dontcare_int(); }

		[Obsolete]
		public static bool allnet_AccountingPlayCountItem_valid(IntPtr item) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr allnet_AccountingPlayCountItem_toString(IntPtr item, int countWidth) { return dontcare_ptr(); }

		[Obsolete]
		public static int allnet_Auth_MaxLocationNameLength_get() { return dontcare_int(); }

		[Obsolete]
		public static int allnet_Auth_LocationNicknamePartCount_get() { return dontcare_int(); }

		[Obsolete]
		public static int allnet_Auth_MaxLocationNicknamePartLength_get() { return dontcare_int(); }

		[Obsolete]
		public static int allnet_Auth_RegionNamePartCount_get() { return dontcare_int(); }

		[Obsolete]
		public static int allnet_Auth_MaxRegionNamePartLength_get() { return dontcare_int(); }

		[Obsolete]
		public static bool allnet_Auth_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static bool allnet_Auth_isGood() { return dontcare_bool(); }

		[Obsolete]
		public static ulong allnet_Auth_getAuthTime() { return (ulong) dontcare_int(); }

		[Obsolete]
		public static bool allnet_Auth_isDevelop() { return dontcare_bool(); }

		[Obsolete]
		public static LineType allnet_Auth_getLineType() { return (LineType) dontcare_int(); }

		[Obsolete]
		public static IntPtr allnet_Auth_getGameServerUri() { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr allnet_Auth_getGameServerHost() { return dontcare_ptr(); }

		[Obsolete]
		public static uint allnet_Auth_getLocationId() { return (uint) dontcare_int(); }

		[Obsolete]
		public static IntPtr allnet_Auth_getLocationName() { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr allnet_Auth_getLocationNickname(int partIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static int allnet_Auth_getRegionCode() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr allnet_Auth_getRegionName(int partIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr allnet_Auth_getCountryCode() { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr allnet_Auth_getAuthData() { return dontcare_ptr(); }

		[Obsolete]
		public static int allnet_WiFi_MaxUnitCount_get() { return dontcare_int(); }

		[Obsolete]
		public static bool allnet_WiFi_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static int allnet_WiFi_getUnitCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr allnet_WiFi_getUnit(int unitIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static void allnet_WiFi_saveUnitCache() { dontcare_void(); }

		[Obsolete]
		public static void allnet_WiFi_clearUnitCache() { dontcare_void(); }

		[Obsolete]
		public static bool allnet_WiFi_isUnitCacheSaved() { return dontcare_bool(); }

		[Obsolete]
		public static int allnet_WiFiUnit_SerialLength_get() { return dontcare_int(); }

		[Obsolete]
		public static int allnet_WiFiUnit_MaxFirmVersionLength_get() { return dontcare_int(); }

		[Obsolete]
		public static bool allnet_WiFiUnit_isCache(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static bool allnet_WiFiUnit_valid(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static bool allnet_WiFiUnit_isAuthGood(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr allnet_WiFiUnit_getAuthGoodText(IntPtr unit) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr allnet_WiFiUnit_getSerial(IntPtr unit) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr allnet_WiFiUnit_getFirmVersion(IntPtr unit) { return dontcare_ptr(); }

		[Obsolete]
		public static bool allnet_WiFiUnit_isServerAlive(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr allnet_WiFiUnit_getServerAliveText(IntPtr unit) { return dontcare_ptr(); }

		[Obsolete]
		public static int allnet_WiFiUnit_getAccessCount(IntPtr unit) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr allnet_WiFiUnit_getMasterSerial(IntPtr unit) { return dontcare_ptr(); }

		[Obsolete]
		public static bool Apm_startGame(uint appVersionValue, string gameId, bool withAime) { return dontcare_bool(); }

		[Obsolete]
		public static ApmGameExitReason Apm_getLastGameExitReason() { return (ApmGameExitReason) dontcare_int(); }

		[Obsolete]
		public static bool Apm_exitGame(bool test) { return dontcare_bool(); }

		[Obsolete]
		public static uint AppImage_getCurrentVersion() { return (uint) dontcare_int(); }

		[Obsolete]
		public static ulong AppImage_getCreationTime() { return (ulong) dontcare_int(); }

		[Obsolete]
		public static int AppImage_getOptionCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr AppImage_getOptionInfo(int index) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr AppImage_findOptionInfo(string optionName) { return dontcare_ptr(); }

		[Obsolete]
		public static bool AppImage_existsOption(string optionName) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr AppImage_getOptionMountRootPath() { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr AppImage_makeOptionMountPath(string optionName) { return dontcare_ptr(); }

		[Obsolete]
		public static int OptionImageInfo_NameLength_get() { return dontcare_int(); }

		[Obsolete]
		public static ulong OptionImageInfo_creationTime_get(IntPtr info) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static IntPtr OptionImageInfo_name_get(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static int Backup_MaxRecordCount_get() { return dontcare_int(); }

		[Obsolete]
		public static bool Backup_isAsync() { return dontcare_bool(); }

		[Obsolete]
		public static void Backup_setAsync(bool async) { dontcare_void(); }

		[Obsolete]
		public static bool Backup_isBusy() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr Backup_setupRecords(BackupRecord[] records, int count, string gameId) { return dontcare_ptr(); }

		[Obsolete]
		public static bool Backup_isSetupSucceeded() { return dontcare_bool(); }

		[Obsolete]
		public static int Backup_getRecordCount() { return dontcare_int(); }

		[Obsolete]
		public static BackupRecordStatus Backup_getRecordStatus(int recordIndex) { return (BackupRecordStatus) dontcare_int(); }

		[Obsolete]
		public static IntPtr Backup_saveRecord(int recordIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Backup_saveAllRecords() { return dontcare_ptr(); }

		[Obsolete]
		public static bool Backup_executeSave() { return dontcare_bool(); }

		[Obsolete]
		public static int BoardIO_DipSwitchCount_get() { return dontcare_int(); }

		[Obsolete]
		public static ushort BoardIO_getDipSwitchBits() { return (ushort) dontcare_int(); }

		[Obsolete]
		public static ushort BoardIO_getDipSwitchAppValue() { return (ushort) dontcare_int(); }

		[Obsolete]
		public static bool BoardIO_isDipSwitchOn(int index) { return dontcare_bool(); }

		[Obsolete]
		public static int BoardIO_PushSwitchCount_get() { return dontcare_int(); }

		[Obsolete]
		public static ushort BoardIO_getPushSwitchBits() { return (ushort) dontcare_int(); }

		[Obsolete]
		public static bool BoardIO_isPushSwitchOn(int index) { return dontcare_bool(); }

		[Obsolete]
		public static int BoardIO_LedCount_get() { return dontcare_int(); }

		[Obsolete]
		public static void BoardIO_setLedState(int index, bool on, bool forceUpdate) { dontcare_void(); }

		[Obsolete]
		public static ushort BoardIO_getCurrentLedStateBits() { return (ushort) dontcare_int(); }

		[Obsolete]
		public static bool BoardIO_isCurrentLedStateOn(int index) { return dontcare_bool(); }

		[Obsolete]
		public static bool Can_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static int Can_getPortCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr Can_getPort(int portIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static int CanPort_getTargetCount(IntPtr port) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr CanPort_getTarget(IntPtr port, int targetIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static int CanTarget_MaxDataSize_get() { return dontcare_int(); }

		[Obsolete]
		public static byte CanTarget_MaxPriority_get() { return (byte) dontcare_int(); }

		[Obsolete]
		public static byte CanTarget_DefaultPriority_get() { return (byte) dontcare_int(); }

		[Obsolete]
		public static byte CanTarget_ErrorReportCommand_get() { return (byte) dontcare_int(); }

		[Obsolete]
		public static IntPtr CanTarget_getProperty(IntPtr target) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr CanTarget_send(IntPtr target, byte command, byte[] data, int dataSize, byte priority) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr CanTarget_getAck(IntPtr target, byte command) { return dontcare_ptr(); }

		[Obsolete]
		public static bool CanTargetProperty_valid(IntPtr property) { return dontcare_bool(); }

		[Obsolete]
		public static CanTargetType CanTargetProperty_getType(IntPtr property) { return (CanTargetType) dontcare_int(); }

		[Obsolete]
		public static ushort CanTargetProperty_getId(IntPtr property) { return (ushort) dontcare_int(); }

		[Obsolete]
		public static IntPtr CanTargetProperty_getProduct(IntPtr property) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr CanTargetProperty_getCustomChip(IntPtr property) { return dontcare_ptr(); }

		[Obsolete]
		public static ushort CanTargetProperty_getFirmRevision(IntPtr property) { return (ushort) dontcare_int(); }

		[Obsolete]
		public static ushort CanTargetProperty_getFirmSum(IntPtr property) { return (ushort) dontcare_int(); }

		[Obsolete]
		public static bool CanAck_exists(IntPtr ack) { return dontcare_bool(); }

		[Obsolete]
		public static byte CanAck_getCommand(IntPtr ack) { return (byte) dontcare_int(); }

		[Obsolete]
		public static bool CanAck_isError(IntPtr ack) { return dontcare_bool(); }

		[Obsolete]
		public static CanErrorReport CanAck_getErrorReport(IntPtr ack) { return (CanErrorReport) dontcare_int(); }

		[Obsolete]
		public static int CanAck_getData(IntPtr ack, [In][Out]byte[] dest, int destSize) { return dontcare_int(); }

		[Obsolete]
		public static int CanAck_getDataSize(IntPtr ack) { return dontcare_int(); }

		[Obsolete]
		public static bool Credit_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static bool Credit_isCoinInIgnored() { return dontcare_bool(); }

		[Obsolete]
		public static bool Credit_setCoinInIgnored(bool ignored) { return dontcare_bool(); }

		[Obsolete]
		public static bool Credit_clearBackup() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr Credit_getBookkeeping() { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Credit_getConfig() { return dontcare_ptr(); }

		[Obsolete]
		public static void Credit_setCoinInHook_register() { dontcare_void(); }

		[Obsolete]
		public static bool Credit_setCoinInHook_check(out CreditSound sound, out IntPtr playerIndices, out int playerCount) {
			sound = (CreditSound)0;
			playerIndices = IntPtr.Zero;
			playerCount = 0;
			return dontcare_bool();
		}

		[Obsolete]
		public static void Credit_setCoinInHook_done() { dontcare_void(); }

		[Obsolete]
		public static void Credit_resetCoinInHook() { dontcare_void(); }

		[Obsolete]
		public static int Credit_getPlayerCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr Credit_getPlayer(int playerIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Credit_getSpecialDevice() { return dontcare_ptr(); }

		[Obsolete]
		public static int CreditBookkeeping_CoinChuteCount_get() { return dontcare_int(); }

		[Obsolete]
		public static uint CreditBookkeeping_coins_get(IntPtr bookkeeping, int coinChuteIndex) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditBookkeeping_totalCoin_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditBookkeeping_coinCredit_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditBookkeeping_serviceCredit_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditBookkeeping_eMoneyCoin_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditBookkeeping_eMoneyCredit_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditBookkeeping_totalCredit_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static int CreditConfig_MaxCoinChuteCount_get() { return dontcare_int(); }

		[Obsolete]
		public static int CreditConfig_MaxGameCostCount_get() { return dontcare_int(); }

		[Obsolete]
		public static bool CreditConfig_coinChuteCommon_get(IntPtr config) { return dontcare_bool(); }

		[Obsolete]
		public static bool CreditConfig_serviceCommon_get(IntPtr config) { return dontcare_bool(); }

		[Obsolete]
		public static bool CreditConfig_freePlay_get(IntPtr config) { return dontcare_bool(); }

		[Obsolete]
		public static uint CreditConfig_coinMultipliers_get(IntPtr config, int coinChuteIndex) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditConfig_bonusAdder_get(IntPtr config) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditConfig_coinToCredit_get(IntPtr config) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditConfig_gameCosts_get(IntPtr config, int gameCostIndex) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditConfig_coinAmount_get(IntPtr config) { return (uint) dontcare_int(); }

		[Obsolete]
		public static int CreditUnit_GameCostConfigCount_get() { return dontcare_int(); }

		[Obsolete]
		public static int CreditUnit_PayCountLimit_get() { return dontcare_int(); }

		[Obsolete]
		public static uint CreditUnit_getCredit(IntPtr unit) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditUnit_getRemain(IntPtr unit) { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool CreditUnit_isZero(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static uint CreditUnit_getAddableCoin(IntPtr unit) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint CreditUnit_getCoinToCredit(IntPtr unit) { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool CreditUnit_isFreePlay(IntPtr unit) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr CreditUnit_toString(IntPtr unit) { return dontcare_ptr(); }

		[Obsolete]
		public static uint CreditUnit_getGameCost(IntPtr unit, int gameCostIndex) { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool CreditUnit_isGameCostEnough(IntPtr unit, int gameCostIndex, int count) { return dontcare_bool(); }

		[Obsolete]
		public static bool CreditUnit_payGameCost(IntPtr unit, int gameCostIndex, int count) { return dontcare_bool(); }

		[Obsolete]
		public static bool CreditSpecialDevice_isAvailable(IntPtr device) { return dontcare_bool(); }

		[Obsolete]
		public static bool CreditSpecialDevice_isLockoutOn(IntPtr device) { return dontcare_bool(); }

		[Obsolete]
		public static bool CreditSpecialDevice_lockout(IntPtr device, bool on) { return dontcare_bool(); }

		[Obsolete]
		public static int EMoney_MaxTerminalIdLength_get() { return dontcare_int(); }

		[Obsolete]
		public static int EMoney_MaxTerminalSerialLength_get() { return dontcare_int(); }

		[Obsolete]
		public static int EMoney_MaxDealResultCount_get() { return dontcare_int(); }

		[Obsolete]
		public static bool EMoney_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static void EMoney_setSoundHook_register() { dontcare_void(); }

		[Obsolete]
		public static bool EMoney_setSoundHook_check(out IntPtr id, out IntPtr filePath) {
			id = IntPtr.Zero;
			filePath = IntPtr.Zero;
			return dontcare_bool();
		}

		[Obsolete]
		public static void EMoney_setSoundHook_done() { dontcare_void(); }

		[Obsolete]
		public static void EMoney_resetSoundHook() { dontcare_void(); }

		[Obsolete]
		public static bool EMoney_isServiceAlive() { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoney_isAuthCompleted() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr EMoney_getTerminalId() { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr EMoney_getTerminalSerial() { return dontcare_ptr(); }

		[Obsolete]
		public static bool EMoney_isBrandAvailable(EMoneyBrandId brandId, bool forBalance) { return dontcare_bool(); }

		[Obsolete]
		public static int EMoney_getAvailableBrandCount(bool forBalance) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr EMoney_getAvailableBrand(int index, bool forBalance) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr EMoney_getOperation() { return dontcare_ptr(); }

		[Obsolete]
		public static int EMoney_getDealResultCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr EMoney_getDealResult(int index) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr EMoney_getBrand(EMoneyBrandId brandId) { return dontcare_ptr(); }

		[Obsolete]
		public static int EMoneyBrand_MaxNameLength_get() { return dontcare_int(); }

		[Obsolete]
		public static EMoneyBrandId EMoneyBrand_getId(IntPtr brand) { return (EMoneyBrandId) dontcare_int(); }

		[Obsolete]
		public static IntPtr EMoneyBrand_getName(IntPtr brand) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr EMoneyBrand_getIconFilePath(IntPtr brand) { return dontcare_ptr(); }

		[Obsolete]
		public static bool EMoneyBrand_hasBalance(IntPtr brand) { return dontcare_bool(); }

		[Obsolete]
		public static uint EMoneyOperation_CoinLimit_get() { return (uint) dontcare_int(); }

		[Obsolete]
		public static int EMoneyOperation_MaxItemIdLength_get() { return dontcare_int(); }

		[Obsolete]
		public static uint EMoneyOperation_AmountCountLimit_get() { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool EMoneyOperation_isDealAvailable(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_canOperateDeal(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_isBusy(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_isCancellable(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_cancel(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_isHeldOver(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_isErrorOccurred(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_hasResult(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr EMoneyOperation_getResult(IntPtr operation) { return dontcare_ptr(); }

		[Obsolete]
		public static bool EMoneyOperation_checkDisplay(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_authTerminal(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_removeTerminal(IntPtr operation) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_requestBalance(IntPtr operation, EMoneyBrandId brandId) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_payToCoin(IntPtr operation, int playerIndex, EMoneyBrandId brandId, uint coin) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_canAddCoin(IntPtr operation, int playerIndex, uint coin) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_payAmount(IntPtr operation, EMoneyBrandId brandId, string itemId, int amount, uint count, bool hooking) { return dontcare_bool(); }

		[Obsolete]
		public static bool EMoneyOperation_payAmount_check() { return dontcare_bool(); }

		[Obsolete]
		public static void EMoneyOperation_payAmount_done() { dontcare_void(); }

		[Obsolete]
		public static int EMoneyResult_MaxDealNumberLength_get() { return dontcare_int(); }

		[Obsolete]
		public static int EMoneyResult_MaxCardNumberLength_get() { return dontcare_int(); }

		[Obsolete]
		public static bool EMoneyResult_valid(IntPtr result) { return dontcare_bool(); }

		[Obsolete]
		public static EMoneyResultStatus EMoneyResult_getStatus(IntPtr result) { return (EMoneyResultStatus) dontcare_int(); }

		[Obsolete]
		public static ulong EMoneyResult_getTime(IntPtr result) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static IntPtr EMoneyResult_getBrand(IntPtr result) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr EMoneyResult_getDealNumber(IntPtr result) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr EMoneyResult_getCardNumber(IntPtr result) { return dontcare_ptr(); }

		[Obsolete]
		public static int EMoneyResult_getAmount(IntPtr result) { return dontcare_int(); }

		[Obsolete]
		public static int EMoneyResult_getBalanceBefore(IntPtr result) { return dontcare_int(); }

		[Obsolete]
		public static int EMoneyResult_getBalanceAfter(IntPtr result) { return dontcare_int(); }

		[Obsolete]
		public static int EMoneyBrandIdCount_get() { return dontcare_int(); }

		[Obsolete]
		public static int Error_NumberLimit_get() { return dontcare_int(); }

		[Obsolete]
		public static int Error_SubNumberLimit_get() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr Error_getInfo() { return dontcare_ptr(); }

		[Obsolete]
		public static bool Error_canReset() { return dontcare_bool(); }

		[Obsolete]
		public static bool Error_set(int number, int subNumber) { return dontcare_bool(); }

		[Obsolete]
		public static bool Error_reset() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr Error_getLog() { return dontcare_ptr(); }

		[Obsolete]
		public static bool Error_clearLog() { return dontcare_bool(); }

		[Obsolete]
		public static int ErrorLog_MaxHistoryItemCount_get() { return dontcare_int(); }

		[Obsolete]
		public static int ErrorLog_MaxTimesItemCount_get() { return dontcare_int(); }

		[Obsolete]
		public static int ErrorLog_getHistoryItemCount(IntPtr log) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr ErrorLog_getHistoryItem(IntPtr log, int index) { return dontcare_ptr(); }

		[Obsolete]
		public static int ErrorLog_getTimesItemCount(IntPtr log) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr ErrorLog_getTimesItem(IntPtr log, int index) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr ErrorLog_findTimesItem(IntPtr log, int number) { return dontcare_ptr(); }

		[Obsolete]
		public static int ErrorLog_getSystemHistoryItemCount(IntPtr log) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr ErrorLog_getSystemHistoryItem(IntPtr log, int index) { return dontcare_ptr(); }

		[Obsolete]
		public static int ErrorTimesItem_number_get(IntPtr item) { return dontcare_int(); }

		[Obsolete]
		public static int ErrorTimesItem_times_get(IntPtr item) { return dontcare_int(); }

		[Obsolete]
		public static bool ErrorTimesItem_valid(IntPtr item) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr Input_getSystem() { return dontcare_ptr(); }

		[Obsolete]
		public static int Input_getPlayerCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr Input_getPlayer(int playerIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static int InputId_MaxLength_get() { return dontcare_int(); }

		[Obsolete]
		public static bool InputUnit_exists(IntPtr unit, string idValue) { return dontcare_bool(); }

		[Obsolete]
		public static long InputUnit_getValue(IntPtr unit, string idValue) { return (long) dontcare_int(); }

		[Obsolete]
		public static long InputUnit_getDelta(IntPtr unit, string idValue) { return (long) dontcare_int(); }

		[Obsolete]
		public static long InputUnit_getMinValue(IntPtr unit, string idValue) { return (long) dontcare_int(); }

		[Obsolete]
		public static long InputUnit_getMaxValue(IntPtr unit, string idValue) { return (long) dontcare_int(); }

		[Obsolete]
		public static long InputUnit_getDirectValue(IntPtr unit, string idValue) { return (long) dontcare_int(); }

		[Obsolete]
		public static int InputUnit_getSwitchFlipDelta(IntPtr unit, string idValue, bool toOn) { return dontcare_int(); }

		[Obsolete]
		public static bool SwitchInput_isOn(IntPtr unit, string idValue) { return dontcare_bool(); }

		[Obsolete]
		public static bool SwitchInput_isFlipNow(IntPtr unit, string idValue) { return dontcare_bool(); }

		[Obsolete]
		public static bool SwitchInput_isOnNow(IntPtr unit, string idValue) { return dontcare_bool(); }

		[Obsolete]
		public static bool SwitchInput_isOffNow(IntPtr unit, string idValue) { return dontcare_bool(); }

		[Obsolete]
		public static bool SwitchInput_hasFlipNow(IntPtr unit, string idValue) { return dontcare_bool(); }

		[Obsolete]
		public static bool SwitchInput_hasOnNow(IntPtr unit, string idValue) { return dontcare_bool(); }

		[Obsolete]
		public static bool SwitchInput_hasOffNow(IntPtr unit, string idValue) { return dontcare_bool(); }

		[Obsolete]
		public static int SwitchInput_getFlipDelta(IntPtr unit, string idValue, bool toOn) { return dontcare_int(); }

		[Obsolete]
		public static double AnalogInput_getValue(IntPtr unit, string idValue, double minValue, double maxValue) { return (double) dontcare_float(); }

		[Obsolete]
		public static double AnalogInput_getDelta(IntPtr unit, string idValue, double minValue, double maxValue) { return (double) dontcare_float(); }

		[Obsolete]
		public static bool Jvs_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static int Jvs_getNodeCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr Jvs_getNode(int nodeIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr JvsNode_getSwitchInput(IntPtr node) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr JvsNode_getAnalogInput(IntPtr node) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr JvsNode_getRotaryInput(IntPtr node) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr JvsNode_getGeneralOutput(IntPtr node) { return dontcare_ptr(); }

		[Obsolete]
		public static int JvsSwitchInput_MaxSystemBitCount_get() { return dontcare_int(); }

		[Obsolete]
		public static int JvsSwitchInput_MaxPlayerBitCount_get() { return dontcare_int(); }

		[Obsolete]
		public static ushort JvsSwitchInput_getSystemBits(IntPtr input) { return (ushort) dontcare_int(); }

		[Obsolete]
		public static bool JvsSwitchInput_isSystemOn(IntPtr input, int bitIndex) { return dontcare_bool(); }

		[Obsolete]
		public static byte JvsSwitchInput_getSystemFlipCount(IntPtr input, int bitIndex, bool toOn) { return (byte) dontcare_int(); }

		[Obsolete]
		public static int JvsSwitchInput_getPlayerCount(IntPtr input) { return dontcare_int(); }

		[Obsolete]
		public static ulong JvsSwitchInput_getPlayerBits(IntPtr input, int playerIndex) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static bool JvsSwitchInput_isPlayerOn(IntPtr input, int playerIndex, int bitIndex) { return dontcare_bool(); }

		[Obsolete]
		public static byte JvsSwitchInput_getPlayerFlipCount(IntPtr input, int playerIndex, int bitIndex, bool toOn) { return (byte) dontcare_int(); }

		[Obsolete]
		public static int JvsAnalogInput_getChannelCount(IntPtr input) { return dontcare_int(); }

		[Obsolete]
		public static int JvsAnalogInput_getValidBitCount(IntPtr input) { return dontcare_int(); }

		[Obsolete]
		public static ushort JvsAnalogInput_getValue(IntPtr input, int channelIndex) { return (ushort) dontcare_int(); }

		[Obsolete]
		public static int JvsRotaryInput_getChannelCount(IntPtr input) { return dontcare_int(); }

		[Obsolete]
		public static ushort JvsRotaryInput_getValue(IntPtr input, int channelIndex) { return (ushort) dontcare_int(); }

		[Obsolete]
		public static int JvsGeneralOutput_MaxBitCount_get() { return dontcare_int(); }

		[Obsolete]
		public static void JvsGeneralOutput_setBits(IntPtr output, ulong bits, bool forceUpdate) { dontcare_void(); }

		[Obsolete]
		public static void JvsGeneralOutput_resetBits(IntPtr output, bool forceUpdate) { dontcare_void(); }

		[Obsolete]
		public static void JvsGeneralOutput_setBit(IntPtr output, int bitIndex, bool on, bool forceUpdate) { dontcare_void(); }

		[Obsolete]
		public static ulong JvsGeneralOutput_getCurrentBits(IntPtr output) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static bool LanInstall_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static bool LanInstall_isClient() { return dontcare_bool(); }

		[Obsolete]
		public static bool LanInstall_isServer() { return dontcare_bool(); }

		[Obsolete]
		public static bool LanInstall_isExitNeeded() { return dontcare_bool(); }

		[Obsolete]
		public static int LanInstall_getServerCount() { return dontcare_int(); }

		[Obsolete]
		public static bool NetDelivery_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static bool NetDelivery_isExitNeeded() { return dontcare_bool(); }

		[Obsolete]
		public static bool NetDelivery_existsApp() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr NetDelivery_getAppTimeInfo() { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr NetDelivery_getAppImageInfo() { return dontcare_ptr(); }

		[Obsolete]
		public static bool NetDelivery_existsOption() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr NetDelivery_getOptionTimeInfo() { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr NetDelivery_getOptionImageInfo() { return dontcare_ptr(); }

		[Obsolete]
		public static ulong NetDeliveryTimeInfo_order_get(IntPtr info) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static ulong NetDeliveryTimeInfo_release_get(IntPtr info) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static bool NetDeliveryTimeInfo_existsImage(IntPtr info) { return dontcare_bool(); }

		[Obsolete]
		public static NetDeliveryStatus NetDeliveryAppImageInfo_status_get(IntPtr info) { return (NetDeliveryStatus) dontcare_int(); }

		[Obsolete]
		public static IntPtr NetDeliveryAppImageInfo_progress_get(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static uint NetDeliveryAppImageInfo_version_get(IntPtr info) { return (uint) dontcare_int(); }

		[Obsolete]
		public static ulong NetDeliveryAppImageInfo_creationTime_get(IntPtr info) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static NetDeliveryStatus NetDeliveryOptionImageInfo_status_get(IntPtr info) { return (NetDeliveryStatus) dontcare_int(); }

		[Obsolete]
		public static IntPtr NetDeliveryOptionImageInfo_progress_get(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr NetDeliveryOptionImageInfo_optionalProgress_get(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr NetDeliveryOptionImageInfo_calcTotalProgress(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static int NetDeliveryProgress_total_get(IntPtr progress) { return dontcare_int(); }

		[Obsolete]
		public static int NetDeliveryProgress_current_get(IntPtr progress) { return dontcare_int(); }

		[Obsolete]
		public static float NetDeliveryProgress_toPercentage(IntPtr progress) { return dontcare_float(); }

		[Obsolete]
		public static IntPtr NetDeliveryStatus_toString(NetDeliveryStatus status, bool japanese) { return dontcare_ptr(); }

		[Obsolete]
		public static bool Network_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static bool Network_isLanAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static bool Network_isLocationLanAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static bool Network_isWanAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr Network_getProperty() { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Network_getPowerOnTestInfo() { return dontcare_ptr(); }

		[Obsolete]
		public static bool Network_canStartTest() { return dontcare_bool(); }

		[Obsolete]
		public static bool Network_startTest() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr Network_getTestInfo() { return dontcare_ptr(); }

		[Obsolete]
		public static bool NetworkProperty_valid(IntPtr property) { return dontcare_bool(); }

		[Obsolete]
		public static bool NetworkProperty_isDhcpEnabled(IntPtr property) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr NetworkProperty_getAddress(IntPtr property) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr NetworkProperty_getSubnetMask(IntPtr property) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr NetworkProperty_getGateway(IntPtr property) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr NetworkProperty_getPrimaryDns(IntPtr property) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr NetworkProperty_getSecondaryDns(IntPtr property) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr NetworkTestInfo_getBusyStatusText(bool blink) { return dontcare_ptr(); }

		[Obsolete]
		public static bool NetworkTestInfo_isRunning(IntPtr info) { return dontcare_bool(); }

		[Obsolete]
		public static bool NetworkTestInfo_isCompleted(IntPtr info) { return dontcare_bool(); }

		[Obsolete]
		public static bool NetworkTestInfo_isAvailableItem(IntPtr info, NetworkTestItem item) { return dontcare_bool(); }

		[Obsolete]
		public static int NetworkTestInfo_getAvailableItemCount(IntPtr info) { return dontcare_int(); }

		[Obsolete]
		public static NetworkTestItem NetworkTestInfo_getAvailableItem(IntPtr info, int index) { return (NetworkTestItem) dontcare_int(); }

		[Obsolete]
		public static NetworkTestState NetworkTestInfo_getState(IntPtr info, NetworkTestItem item) { return (NetworkTestState) dontcare_int(); }

		[Obsolete]
		public static bool NetworkTestInfo_isBusy(IntPtr info, NetworkTestItem item) { return dontcare_bool(); }

		[Obsolete]
		public static bool NetworkTestInfo_isDone(IntPtr info, NetworkTestItem item) { return dontcare_bool(); }

		[Obsolete]
		public static TestResult NetworkTestInfo_getResult(IntPtr info, NetworkTestItem item) { return (TestResult) dontcare_int(); }

		[Obsolete]
		public static int NetworkTestInfo_getHops(IntPtr info) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr NetworkTestInfo_getStatusText(IntPtr info, NetworkTestItem item, bool blinkBusy) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr NetworkTestInfo_getErrorInfo(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr NetworkTestItem_toString(NetworkTestItem item) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Output_getSystem() { return dontcare_ptr(); }

		[Obsolete]
		public static int Output_getPlayerCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr Output_getPlayer(int playerIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static int OutputId_MaxLength_get() { return dontcare_int(); }

		[Obsolete]
		public static bool OutputUnit_exists(IntPtr unit, string idValue) { return dontcare_bool(); }

		[Obsolete]
		public static void OutputUnit_setValue(IntPtr unit, string idValue, long value, bool forceUpdate) { dontcare_void(); }

		[Obsolete]
		public static long OutputUnit_getCurrentValue(IntPtr unit, string idValue) { return (long) dontcare_int(); }

		[Obsolete]
		public static long OutputUnit_getMinValue(IntPtr unit, string idValue) { return (long) dontcare_int(); }

		[Obsolete]
		public static long OutputUnit_getMaxValue(IntPtr unit, string idValue) { return (long) dontcare_int(); }

		[Obsolete]
		public static void SwitchOutput_set(IntPtr unit, string idValue, int bitIndex, bool on, bool forceUpdate) { dontcare_void(); }

		[Obsolete]
		public static void SwitchOutput_reset(IntPtr unit, string idValue, int bitIndex, bool forceUpdate) { dontcare_void(); }

		[Obsolete]
		public static bool SwitchOutput_isCurrentOn(IntPtr unit, string idValue, int bitIndex) { return dontcare_bool(); }

		[Obsolete]
		public static void AnalogOutput_setValue(IntPtr unit, string idValue, double minValue, double maxValue, double value, bool forceUpdate) { dontcare_void(); }

		[Obsolete]
		public static double AnalogOutput_getCurrentValue(IntPtr unit, string idValue, double minValue, double maxValue) { return (double) dontcare_float(); }

		[Obsolete]
		public static bool Sequence_clearBackup() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr Sequence_getBookkeeping() { return dontcare_ptr(); }

		[Obsolete]
		public static int Sequence_getPlayerCount() { return dontcare_int(); }

		[Obsolete]
		public static PlayAccountingTiming Sequence_getPlayAccountingTiming() { return (PlayAccountingTiming) dontcare_int(); }

		[Obsolete]
		public static bool Sequence_beginPlay(int playerIndex, int gameCostIndex, int gameCostCount, bool accountingBeginValid, int accountingBeginKindCode, int accountingBeginStatusCode, bool accountingEndValid, int accountingEndKindCode, int accountingEndStatusCode, int accountingEndItemCount, uint aimeId, out PlayErrorId errorId) {
			errorId = (PlayErrorId)0;
			return dontcare_bool();
		}

		[Obsolete]
		public static bool Sequence_continuePlay(int playerIndex, int gameCostIndex, int gameCostCount, bool accountingBeginValid, int accountingBeginKindCode, int accountingBeginStatusCode, bool accountingEndValid, int accountingEndKindCode, int accountingEndStatusCode, int accountingEndItemCount, out PlayErrorId errorId) {
			errorId = (PlayErrorId)0;
			return dontcare_bool();
		}

		[Obsolete]
		public static bool Sequence_endPlay(int playerIndex, bool accountingBeginValid, int accountingBeginKindCode, int accountingBeginStatusCode, bool accountingEndValid, int accountingEndKindCode, int accountingEndStatusCode, int accountingEndItemCount, bool cancel, out PlayErrorId errorId) {
			errorId = (PlayErrorId)0;
			return dontcare_bool();
		}

		[Obsolete]
		public static bool Sequence_isPlaying(int playerIndex) { return dontcare_bool(); }

		[Obsolete]
		public static bool Sequence_isPlayingAny() { return dontcare_bool(); }

		[Obsolete]
		public static bool Sequence_isAccountingPlaying(int playerIndex) { return dontcare_bool(); }

		[Obsolete]
		public static uint Sequence_getPlayingAimeId(int playerIndex) { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool Sequence_beginTest() { return dontcare_bool(); }

		[Obsolete]
		public static bool Sequence_endTest() { return dontcare_bool(); }

		[Obsolete]
		public static bool Sequence_isTest() { return dontcare_bool(); }

		[Obsolete]
		public static int SequenceBookkeeping_MaxTimeHistogramCount_get() { return dontcare_int(); }

		[Obsolete]
		public static uint SequenceBookkeeping_numberOfGames_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint SequenceBookkeeping_totalTime_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint SequenceBookkeeping_playTime_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint SequenceBookkeeping_averagePlayTime_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint SequenceBookkeeping_longestPlayTime_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint SequenceBookkeeping_shortestPlayTime_get(IntPtr bookkeeping) { return (uint) dontcare_int(); }

		[Obsolete]
		public static int SequenceBookkeeping_timeHistogramCount_get(IntPtr bookkeeping) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr SequenceBookkeeping_timeHistogram_get(IntPtr bookkeeping, int timeHistogramIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static uint TimeHistogramItem_timeRangeMin_get(IntPtr item) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint TimeHistogramItem_timeRangeMax_get(IntPtr item) { return (uint) dontcare_int(); }

		[Obsolete]
		public static int TimeHistogramItem_count_get(IntPtr item) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr System_getBoardId() { return dontcare_ptr(); }

		[Obsolete]
		public static RegionCode System_getRegionCode() { return (RegionCode) dontcare_int(); }

		[Obsolete]
		public static IntPtr System_getKeychipId() { return dontcare_ptr(); }

		[Obsolete]
		public static uint System_getModelType() { return (uint) dontcare_int(); }

		[Obsolete]
		public static IntPtr System_getGameId() { return dontcare_ptr(); }

		[Obsolete]
		public static bool System_isDevelop() { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr System_getResolution(int monitorIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr System_getAppRootPath() { return dontcare_ptr(); }

		[Obsolete]
		public static int SerialId_StandardLength_get() { return dontcare_int(); }

		[Obsolete]
		public static int SerialId_ShortLength_get() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr SerialId_id_value(IntPtr serialId) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr SerialId_shortId_value(IntPtr serialId) { return dontcare_ptr(); }

		[Obsolete]
		public static bool SerialId_empty(IntPtr serialId) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr SerialId_toString(IntPtr serialId, bool useShort) { return dontcare_ptr(); }

		[Obsolete]
		public static bool SerialId_operator_equals(IntPtr serialIdL, IntPtr serialIdR) { return dontcare_bool(); }

		[Obsolete]
		public static int Resolution_width_get(IntPtr resolution) { return dontcare_int(); }

		[Obsolete]
		public static int Resolution_height_get(IntPtr resolution) { return dontcare_int(); }

		[Obsolete]
		public static bool UsbDevice_startReconnect(ushort vendorId, ushort productId) { return dontcare_bool(); }

		[Obsolete]
		public static bool UsbDevice_isReconnectBusy() { return dontcare_bool(); }

		[Obsolete]
		public static UsbDeviceReconnectResult UsbDevice_getLastReconnectResult() { return (UsbDeviceReconnectResult) dontcare_int(); }

		[Obsolete]
		public static bool UsbIO_isAvailable() { return dontcare_bool(); }

		[Obsolete]
		public static int UsbIO_getNodeCount() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr UsbIO_getNode(int nodeIndex) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr UsbIONode_getSwitchInput(IntPtr node) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr UsbIONode_getAnalogInput(IntPtr node) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr UsbIONode_getRotaryInput(IntPtr node) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr UsbIONode_getUniqueInput(IntPtr node) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr UsbIONode_getGeneralOutput(IntPtr node) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr UsbIONode_getPwmOutput(IntPtr node) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr UsbIONode_getUniqueOutput(IntPtr node) { return dontcare_ptr(); }

		[Obsolete]
		public static int UsbIOSwitchInput_MaxPlayerBitCount_get() { return dontcare_int(); }

		[Obsolete]
		public static bool UsbIOSwitchInput_isTestOn(IntPtr input) { return dontcare_bool(); }

		[Obsolete]
		public static byte UsbIOSwitchInput_getTestFlipCount(IntPtr input, bool toOn) { return (byte) dontcare_int(); }

		[Obsolete]
		public static bool UsbIOSwitchInput_isTiltOn(IntPtr input) { return dontcare_bool(); }

		[Obsolete]
		public static byte UsbIOSwitchInput_getTiltFlipCount(IntPtr input, bool toOn) { return (byte) dontcare_int(); }

		[Obsolete]
		public static int UsbIOSwitchInput_getPlayerCount(IntPtr input) { return dontcare_int(); }

		[Obsolete]
		public static ulong UsbIOSwitchInput_getPlayerBits(IntPtr input, int playerIndex) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static bool UsbIOSwitchInput_isPlayerOn(IntPtr input, int playerIndex, int bitIndex) { return dontcare_bool(); }

		[Obsolete]
		public static byte UsbIOSwitchInput_getPlayerFlipCount(IntPtr input, int playerIndex, int bitIndex, bool toOn) { return (byte) dontcare_int(); }

		[Obsolete]
		public static int UsbIOAnalogInput_getChannelCount(IntPtr input) { return dontcare_int(); }

		[Obsolete]
		public static int UsbIOAnalogInput_getValidBitCount(IntPtr input) { return dontcare_int(); }

		[Obsolete]
		public static ushort UsbIOAnalogInput_getValue(IntPtr input, int channelIndex) { return (ushort) dontcare_int(); }

		[Obsolete]
		public static int UsbIORotaryInput_getChannelCount(IntPtr input) { return dontcare_int(); }

		[Obsolete]
		public static ushort UsbIORotaryInput_getValue(IntPtr input, int channelIndex) { return (ushort) dontcare_int(); }

		[Obsolete]
		public static int UsbIOUniqueInput_RawDataSize_get() { return dontcare_int(); }

		[Obsolete]
		public static bool UsbIOUniqueInput_isSupported(IntPtr input, byte command) { return dontcare_bool(); }

		[Obsolete]
		public static int UsbIOUniqueInput_get(IntPtr input, byte command, [In][Out]byte[] dest, int destSize) { return dontcare_int(); }

		[Obsolete]
		public static int UsbIOUniqueInput_get_dataSize(IntPtr input, byte command) { return dontcare_int(); }

		[Obsolete]
		public static int UsbIOUniqueInput_getRaw(IntPtr input, [In][Out]byte[] dest, int destSize) { return dontcare_int(); }

		[Obsolete]
		public static int UsbIOGeneralOutput_MaxBitCount_get() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr UsbIOGeneralOutput_setBits(IntPtr output, ulong bits, bool forceUpdate) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr UsbIOGeneralOutput_resetBits(IntPtr output, bool forceUpdate) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr UsbIOGeneralOutput_setBit(IntPtr output, int bitIndex, bool on, bool forceUpdate) { return dontcare_ptr(); }

		[Obsolete]
		public static ulong UsbIOGeneralOutput_getCurrentBits(IntPtr output) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static int UsbIOPwmOutput_getSlotCount(IntPtr output) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr UsbIOPwmOutput_setDuties(IntPtr output, byte[] duties, int slotCount, bool forceUpdate) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr UsbIOPwmOutput_resetDuties(IntPtr output, bool forceUpdate) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr UsbIOPwmOutput_setDuty(IntPtr output, int slotIndex, byte duty, bool forceUpdate) { return dontcare_ptr(); }

		[Obsolete]
		public static int UsbIOPwmOutput_getCurrentDuties(IntPtr output, [In][Out]byte[] dest, int destSize) { return dontcare_int(); }

		[Obsolete]
		public static byte UsbIOPwmOutput_getCurrentDuty(IntPtr output, int slotIndex) { return (byte) dontcare_int(); }

		[Obsolete]
		public static int UsbIOUniqueOutput_MaxDataSize_get() { return dontcare_int(); }

		[Obsolete]
		public static bool UsbIOUniqueOutput_isSupported(IntPtr output, byte command) { return dontcare_bool(); }

		[Obsolete]
		public static IntPtr UsbIOUniqueOutput_set(IntPtr output, byte command, byte[] data, int dataSize) { return dontcare_ptr(); }

		[Obsolete]
		public static int UsbIOUniqueOutput_getCurrent(IntPtr output, byte command, [In][Out]byte[] dest, int destSize) { return dontcare_int(); }

		[Obsolete]
		public static ExceptionCategory Exception_getCategory(IntPtr ex) { return (ExceptionCategory) dontcare_int(); }

		[Obsolete]
		public static IntPtr Exception_getFile(IntPtr ex) { return dontcare_ptr(); }

		[Obsolete]
		public static int Exception_getLine(IntPtr ex) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr Exception_getFunction(IntPtr ex) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Exception_getMessage(IntPtr ex) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Exception_getStackTrace(IntPtr ex) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr Exception_toString(IntPtr ex, bool withoutStackTrace) { return dontcare_ptr(); }

		[Obsolete]
		public static bool ErrorInfo_isOccurred(IntPtr info) { return dontcare_bool(); }

		[Obsolete]
		public static int ErrorInfo_getNumber(IntPtr info) { return dontcare_int(); }

		[Obsolete]
		public static int ErrorInfo_getSubNumber(IntPtr info) { return dontcare_int(); }

		[Obsolete]
		public static IntPtr ErrorInfo_makeNumberString(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr ErrorInfo_getMessage(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static ErrorResetType ErrorInfo_getResetType(IntPtr info) { return (ErrorResetType) dontcare_int(); }

		[Obsolete]
		public static ulong ErrorInfo_getTime(IntPtr info) { return (ulong) dontcare_int(); }

		[Obsolete]
		public static IntPtr ErrorInfo_toString(IntPtr info) { return dontcare_ptr(); }

		[Obsolete]
		public static bool RequestState_isSent(IntPtr state) { return dontcare_bool(); }

		[Obsolete]
		public static bool RequestState_isDone(IntPtr state) { return dontcare_bool(); }

		[Obsolete]
		public static bool RequestState_isSucceeded(IntPtr state) { return dontcare_bool(); }

		[Obsolete]
		public static uint Version_PatchLimit_get() { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint Version_MinorLimit_get() { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint Version_MajorLimit_get() { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool Version_canMake_fromParts(uint major, uint minor, uint patch) { return dontcare_bool(); }

		[Obsolete]
		public static uint Version_make_fromParts(uint major, uint minor, uint patch) { return (uint) dontcare_int(); }

		[Obsolete]
		public static bool Version_canMake_fromString(string src) { return dontcare_bool(); }

		[Obsolete]
		public static uint Version_make_fromString(string src) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint Version_major(uint value) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint Version_minor(uint value) { return (uint) dontcare_int(); }

		[Obsolete]
		public static uint Version_patch(uint value) { return (uint) dontcare_int(); }

		[Obsolete]
		public static IntPtr Version_toString(uint value, bool withoutPatch) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr TestResult_toString(TestResult result) { return dontcare_ptr(); }

		[Obsolete]
		public static int MaxLanguageNameLength_get() { return dontcare_int(); }

		[Obsolete]
		public static int GameIdLength_get() { return dontcare_int(); }

		[Obsolete]
		public static IntPtr dump_dumpAll(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpProcess(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpCommon(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpAbaasLog(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpAime(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpAimePay(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpAllnetAuth(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpAllnetAccounting(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpAppImage(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpBackup(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpBoardIO(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpCan(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpCredit(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpEMoney(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpError(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpInput(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpJvs(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpLanInstall(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpNetDelivery(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpNetwork(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpOutput(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpSequence(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpSystem(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpUsbDevice(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static IntPtr dump_dumpUsbIO(int indent) { return dontcare_ptr(); }

		[Obsolete]
		public static int dump_getDumpBinarySize() { return dontcare_int(); }

		[Obsolete]
		public static void dump_dumpBinary([In][Out]byte[] dest, int destSize) { dontcare_void(); }

		[Obsolete]
		public static IntPtr dump_dumpAllFromBinary(byte[] src, int srcSize, int indent) { return dontcare_ptr(); }
	}
}
