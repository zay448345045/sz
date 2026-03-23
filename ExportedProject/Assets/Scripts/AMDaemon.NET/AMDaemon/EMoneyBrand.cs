using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class EMoneyBrand
	{
		public static readonly int MaxNameLength = Api.MaxEMoneyBrandNameLength_get();

		private IntPtr Pointer { get; set; }

		public EMoneyBrandId Id
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyBrand_getId);
			}
		}

		public string Name
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.EMoneyBrand_getName));
			}
		}

		public string IconFilePath
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.EMoneyBrand_getIconFilePath));
			}
		}

		public bool HasBalance
		{
			get
			{
				return Api.Call(Pointer, Api.EMoneyBrand_hasBalance);
			}
		}

		internal EMoneyBrand(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
