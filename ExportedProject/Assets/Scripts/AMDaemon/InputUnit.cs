using System;

namespace AMDaemon
{
	public sealed class InputUnit
	{
		internal string UnitName;

		internal InputUnit(string name)
        {
			UnitName = name;
        }

		public bool IsExists(InputId id)
		{
			return IOHook.ComponentCount(UnitName + "_" + id.Value) != 0;
		}

		public long GetValue(InputId id)
		{
			return IOHook.Get(UnitName + "_" + id.Value);
		}

		public long GetDelta(InputId id)
		{
			return IOHook.Delta(UnitName + "_" + id.Value); ;
		}

		public long GetMinValue(InputId id)
		{
			return IOHook.Min(UnitName + "_" + id.Value);
		}

		public long GetMaxValue(InputId id)
		{
			return IOHook.Max(UnitName + "_" + id.Value);
		}

		public long GetDirectValue(InputId id)
		{
			return IOHook.Get(UnitName + "_" + id.Value);
		}

		public int GetSwitchFlipDelta(InputId id, bool toOn)
		{
			Api.dontcare_void("Not sure on GetFlipDelta");
			return (int)IOHook.Xor(UnitName + "_" + id.Value) * (toOn ? 1 : -1);
		}

		public SwitchInput GetSwitch(InputId id)
		{
			return new SwitchInput(this, id);
		}

		public AnalogInput GetAnalog(InputId id, double minValue, double maxValue)
		{
			return new AnalogInput(this, id, minValue, maxValue);
		}

		public AnalogInput GetAnalog(InputId id, double maxValue)
		{
			return new AnalogInput(this, id, maxValue);
		}

		public AnalogInput GetAnalog(InputId id)
		{
			return new AnalogInput(this, id);
		}
	}
}
