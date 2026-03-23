using System;

namespace AMDaemon
{
	public sealed class NetDeliveryTimeInfo
	{
		private IntPtr Pointer { get; set; }

		public DateTime Order
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.NetDeliveryTimeInfo_order_get(Pointer), DateTimeKind.Local);
			}
		}

		public DateTime Release
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.NetDeliveryTimeInfo_release_get(Pointer), DateTimeKind.Local);
			}
		}

		public bool IsExistsImage
		{
			get
			{
				return Api.Call(Pointer, Api.NetDeliveryTimeInfo_existsImage);
			}
		}

		internal NetDeliveryTimeInfo(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
