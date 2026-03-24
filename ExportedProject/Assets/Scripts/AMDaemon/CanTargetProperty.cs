using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class CanTargetProperty
	{
		private IntPtr Pointer { get; set; }

		public bool IsValid => Api.dontcare_bool(false);

		public CanTargetType Type => (CanTargetType) Api.dontcare_int();

		public ushort Id => (ushort) Api.dontcare_int();

		public string Product => Api.dontcare_string("CanTargetPropertyProduct_NOTIMPL");

		public string CustomChip => Api.dontcare_string("CanTargetPropertyCustomChip_NOTIMPL");

		public ushort FirmRevision => (ushort) Api.dontcare_int();

		public ushort FirmSum => (ushort) Api.dontcare_int();

		internal CanTargetProperty(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
