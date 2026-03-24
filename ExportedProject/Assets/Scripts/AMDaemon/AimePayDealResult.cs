using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public class AimePayDealResult
	{
		public static readonly int MaxErrorCodeLength = 18;

		public static readonly int MaxItemIdLength = 13;

		public bool IsValid => Api.dontcare_bool(false);

		public AimePayDealResultStatus Status => (AimePayDealResultStatus) Api.dontcare_int();

		public DateTime Time => InnerUtil.MakeDateTime((ulong) Api.dontcare_int(0), DateTimeKind.Local);

		public string ErrorCode => Api.dontcare_string("AimePayDealResultErrno_NOTIMPL");

		public AccessCode AccessCode
		{
			get
			{
				Api.dontcare_void();
				AccessCode result = AccessCode.MakeZero();
				Utils.memset(result.Values, 0xff);
				return result;
			}
		}

		public string ItemId => Api.dontcare_string("AimePayDealResultItem_NOTIMPL");

		public uint ItemCount => (uint)Api.dontcare_int(0);

		public int Amount => Api.dontcare_int(0);

		public ulong ReceiptId => (ulong)Api.dontcare_int(0);

		internal AimePayDealResult(IntPtr pointer)
		{
		}
	}
}
