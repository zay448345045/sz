namespace AMDaemon
{
	public static class UsbDevice
	{
		public static bool IsReconnectBusy = false;

		public static UsbDeviceReconnectResult LastReconnectResult = UsbDeviceReconnectResult.Success;

		public static bool StartReconnect(ushort vendorId, ushort productId)
		{
			return true;
		}
	}
}
