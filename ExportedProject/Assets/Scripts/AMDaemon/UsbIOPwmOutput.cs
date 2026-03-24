using System;

namespace AMDaemon
{
	public sealed class UsbIOPwmOutput
	{
		private byte[] currentDutiesCache;

		private readonly string UnitName;

		public int SlotCount { get; private set; }

		public RequestState LastState => RequestState.Succeeded;

		internal UsbIOPwmOutput(int node)
		{
			UnitName = "usb" + node + "_pwm";
			SlotCount = IOHook.UsbIO.PWMs[node];
		}

		public bool SetDuties(byte[] duties, int slotCount)
		{
			return SetDuties(duties, slotCount, forceUpdate: false);
		}

		public bool SetDuties(byte[] duties)
		{
			return SetDuties(duties, forceUpdate: false);
		}

		public bool SetDuties(byte[] duties, int slotCount, bool forceUpdate)
		{
			for (int i = 0; i < slotCount; i++)
            {
				IOHook.Set(UnitName + i, duties[i]);
			}
			return true;
		}

		public bool SetDuties(byte[] duties, bool forceUpdate)
		{
			return SetDuties(duties, (duties != null) ? duties.Length : 0, forceUpdate);
		}

		public bool ResetDuties()
		{
			return ResetDuties(forceUpdate: false);
		}

		public bool ResetDuties(bool forceUpdate)
		{
			for (int i = 0; i < SlotCount; i++)
			{
				IOHook.Set(UnitName + i, 0);
			}
			return true;
		}

		public bool SetDuty(int slotIndex, byte duty)
		{
			return SetDuty(slotIndex, duty, forceUpdate: false);
		}

		public bool SetDuty(int slotIndex, byte duty, bool forceUpdate)
		{
			IOHook.Set(UnitName + slotIndex, (long)duty);
			return true;
		}

		public byte[] GetCurrentDuties()
		{
			byte[] duties = InnerUtil.ResizeArrayCache(ref currentDutiesCache, SlotCount);
			for (int i = 0; i < SlotCount; i++)
            {
				duties[i] = (byte)IOHook.Get(UnitName + i);
			}
			return duties;
		}

		public byte GetCurrentDuty(int slotIndex)
		{
			return (byte)IOHook.Get(UnitName + slotIndex);
		}
	}
}
