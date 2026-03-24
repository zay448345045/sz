using System;

namespace AMDaemon
{
	public class AimePayOperation
	{
		public static readonly int CheckInPinCodeLength = 4;

		public static readonly uint CoinLimit = 24; // Made up

		public static readonly int MaxItemIdLength = 13;

		public static readonly uint AmountCountLimit = 99999;

		public static readonly uint MaxAmountCount = AmountCountLimit;

		private IntPtr Pointer { get; set; }

		public bool IsDealAvailable => Api.dontcare_bool(false);

		public bool CanOperateDeal => Api.dontcare_bool(false);

		public bool IsBusy => Api.dontcare_bool(false);

		public bool IsCancellable => Api.dontcare_bool(false);

		public bool HasConfirm => Api.dontcare_bool(false);

		public AimePayConfirm Confirm => (AimePayConfirm) Api.dontcare_int();

		public bool IsErrorOccurred => Api.dontcare_bool(false);

		public AimePayUserSetting UserSetting { get; private set; }

		public bool HasDealResult => Api.dontcare_bool(false);

		public AimePayDealResult DealResult { get; private set; }

		internal AimePayOperation(IntPtr pointer)
		{
			Pointer = pointer;
			DealResult = new AimePayDealResult(Api.dontcare_ptr());
		}

		public bool Cancel()
		{
			Api.dontcare_void();
			return true;
		}

		public bool AcceptConfirm(string param)
		{
			Api.dontcare_void();
			return true;
		}

		public bool AcceptConfirm()
		{
			return AcceptConfirm(null);
		}

		public bool CheckDisplay()
		{
			Api.dontcare_void();
			return true;
		}

		public bool Activate()
		{
			Api.dontcare_void();
			return true;
		}

		public bool Deactivate()
		{
			Api.dontcare_void();
			return true;
		}

		public bool RequestUserSetting(AimeId aimeId)
		{
			Api.dontcare_void();
			return true;
		}

		public bool PayToCoin(int playerIndex, AimeId aimeId, AccessCode accessCode, uint coin)
		{
			Credit.InjectCoin(playerIndex, coin, "aimepay");
			return true;
		}

		public bool CanAddCoin(int playerIndex, uint coin)
		{
			return Credit.Players[playerIndex].AddableCoin >= coin;
		}

		public bool PayAmount(AimeId aimeId, AccessCode accessCode, string itemId, uint count, long optionNumber)
		{
			Api.dontcare_void();
			return true;
		}

		public bool PayAmount(AimeId aimeId, AccessCode accessCode, string itemId, uint count)
		{
			return PayAmount(aimeId, accessCode, itemId, count, 0L);
		}

		public bool PayAmount(AimeId aimeId, AccessCode accessCode, string itemId)
		{
			return PayAmount(aimeId, accessCode, itemId, 1u);
		}
	}
}
