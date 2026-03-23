using System;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class CanTargetProperty
	{
		private IntPtr Pointer { get; set; }

		public bool IsValid
		{
			get
			{
				return Api.Call(Pointer, Api.CanTargetProperty_valid);
			}
		}

		public CanTargetType Type
		{
			get
			{
				return Api.Call(Pointer, Api.CanTargetProperty_getType);
			}
		}

		public ushort Id
		{
			get
			{
				return Api.Call(Pointer, Api.CanTargetProperty_getId);
			}
		}

		public string Product
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.CanTargetProperty_getProduct));
			}
		}

		public string CustomChip
		{
			get
			{
				return Marshal.PtrToStringUni(Api.Call(Pointer, Api.CanTargetProperty_getCustomChip));
			}
		}

		public ushort FirmRevision
		{
			get
			{
				return Api.Call(Pointer, Api.CanTargetProperty_getFirmRevision);
			}
		}

		public ushort FirmSum
		{
			get
			{
				return Api.Call(Pointer, Api.CanTargetProperty_getFirmSum);
			}
		}

		internal CanTargetProperty(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
