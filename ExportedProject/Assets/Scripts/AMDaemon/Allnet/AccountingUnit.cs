using System;

namespace AMDaemon.Allnet
{
	public sealed class AccountingUnit
	{
		public static readonly int KindCodeLimit = 654;

		public static readonly int StatusCodeLimit = 654;

		public static readonly int ItemCountLimit = 654;

		public static readonly int QuantityLimit = 654;

		public static readonly int MaxGeneralIdLength = 654;

		private IntPtr Pointer { get; set; }

		public bool CanBeginPlay => Api.dontcare_bool(true);

		internal AccountingUnit(IntPtr pointer)
		{
			Pointer = pointer;
		}

		public AccountingHandle BeginPlay(int kindCode, int statusCode)
		{
			return new AccountingHandle((uint)Api.dontcare_int(1));
		}

		public bool EndPlay(AccountingHandle handle, int kindCode, int statusCode, int itemCount)
		{
			return Api.dontcare_bool(true);
		}

		public AccountingHandle ContinuePlay(AccountingHandle prevHandle, int prevKindCode, int prevStatusCode, int prevItemCount, int nextKindCode, int nextStatusCode)
		{
			return new AccountingHandle((uint)Api.dontcare_int(1));
		}

		public bool AccountItem(int kindCode, int statusCode, int itemCount)
		{
			return Api.dontcare_bool(true);
		}

		public bool PutQuantity(int kindCode, int quantity)
		{
			return Api.dontcare_bool(true);
		}

		public bool PutGeneralId(int kindCode, string generalId)
		{
			return Api.dontcare_bool(true);
		}
	}
}
