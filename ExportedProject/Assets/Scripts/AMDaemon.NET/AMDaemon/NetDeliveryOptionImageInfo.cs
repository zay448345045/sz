using System;

namespace AMDaemon
{
	public sealed class NetDeliveryOptionImageInfo
	{
		private IntPtr Pointer { get; set; }

		public NetDeliveryStatus Status
		{
			get
			{
				return Api.NetDeliveryOptionImageInfo_status_get(Pointer);
			}
		}

		public NetDeliveryProgress Progress
		{
			get
			{
				return new NetDeliveryProgress(Api.NetDeliveryOptionImageInfo_progress_get(Pointer));
			}
		}

		public NetDeliveryProgress OptionalProgress
		{
			get
			{
				return new NetDeliveryProgress(Api.NetDeliveryOptionImageInfo_optionalProgress_get(Pointer));
			}
		}

		public NetDeliveryProgress TotalProgress
		{
			get
			{
				return new NetDeliveryProgress(Api.Call(Pointer, Api.NetDeliveryOptionImageInfo_calcTotalProgress));
			}
		}

		internal NetDeliveryOptionImageInfo(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
