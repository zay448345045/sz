using System;

namespace AMDaemon
{
	public sealed class NetDeliveryAppImageInfo
	{
		private IntPtr Pointer { get; set; }

		public NetDeliveryStatus Status
		{
			get
			{
				return Api.NetDeliveryAppImageInfo_status_get(Pointer);
			}
		}

		public NetDeliveryProgress Progress
		{
			get
			{
				return new NetDeliveryProgress(Api.NetDeliveryAppImageInfo_progress_get(Pointer));
			}
		}

		public Version Version
		{
			get
			{
				return new Version(Api.NetDeliveryAppImageInfo_version_get(Pointer));
			}
		}

		public DateTime CreationTime
		{
			get
			{
				return InnerUtil.MakeDateTime(Api.NetDeliveryAppImageInfo_creationTime_get(Pointer), DateTimeKind.Local);
			}
		}

		internal NetDeliveryAppImageInfo(IntPtr pointer)
		{
			Pointer = pointer;
		}
	}
}
