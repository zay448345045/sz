namespace AMDaemon
{
	public static class UsbDevice
	{
		public static bool IsReconnectBusy
		{
			get
			{
				return Api.UsbDevice_isReconnectBusy();
			}
		}

		public static UsbDeviceReconnectResult LastReconnectResult
		{
			get
			{
				return Api.UsbDevice_getLastReconnectResult();
			}
		}

		public static bool StartReconnect(ushort vendorId, ushort productId)
		{
			return Api.Call(vendorId, productId, Api.UsbDevice_startReconnect);
		}
	}
}
