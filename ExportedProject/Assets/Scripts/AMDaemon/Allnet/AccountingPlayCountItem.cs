using System;
using System.Runtime.InteropServices;

namespace AMDaemon.Allnet
{
	public sealed class AccountingPlayCountItem
	{
		private IntPtr Pointer { get; set; }

		public bool IsValid => Api.dontcare_bool(false);

		public DateTime Month => InnerUtil.MakeDateTime((ulong)Api.dontcare_int(0), DateTimeKind.Local);

		public int Count => Api.dontcare_int(0);

		internal AccountingPlayCountItem(IntPtr pointer)
		{
			Pointer = pointer;
		}

		public string ToString(int countWidth)
		{
			Api.dontcare_void();
			return "DUMMY AccountingPlayCountItem";
		}

		public override string ToString()
		{
			return ToString(5);
		}
	}
}
