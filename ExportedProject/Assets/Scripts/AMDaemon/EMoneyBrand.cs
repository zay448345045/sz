using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class EMoneyBrand
	{
		public static readonly int MaxNameLength = 16;

		private IntPtr Pointer { get; set; }

		public EMoneyBrandId Id => (EMoneyBrandId)Api.dontcare_int();

		public string Name => Api.dontcare_string("EMoneyBrandName_NOTIMPL");

		public string IconFilePath => Api.dontcare_string("EMoneyBrandIcon_NOTIMPL");

		public bool HasBalance => Api.dontcare_bool(false);

		internal EMoneyBrand(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
