using System;

namespace AMDaemon
{
	public sealed class OutputUnit
	{
		internal String UnitName { get; private set; }

		internal OutputUnit(String name)
		{
			UnitName = name;
		}

		public bool IsExists(OutputId id)
		{
			return IOHook.ComponentCount(UnitName + "_" + id.Value) > 0;
		}

		public void SetValue(OutputId id, long value, bool forceUpdate)
		{
			IOHook.Set(UnitName + "_" + id.Value, value);
		}

		public void SetValue(OutputId id, long value)
		{
			SetValue(id, value, forceUpdate: false);
		}

		public long GetCurrentValue(OutputId id)
		{
			return IOHook.Get(UnitName + "_" + id.Value);
		}

		public long GetMinValue(OutputId id)
		{
			return IOHook.Min(UnitName + "_" + id.Value);
		}

		public long GetMaxValue(OutputId id)
		{
			return IOHook.Max(UnitName + "_" + id.Value);
		}

		public SwitchOutput GetSwitch(OutputId id)
		{
			return new SwitchOutput(this, id);
		}

		public AnalogOutput GetAnalog(OutputId id, double minValue, double maxValue)
		{
			return new AnalogOutput(this, id, minValue, maxValue);
		}

		public AnalogOutput GetAnalog(OutputId id, double maxValue)
		{
			return new AnalogOutput(this, id, maxValue);
		}

		public AnalogOutput GetAnalog(OutputId id)
		{
			return new AnalogOutput(this, id);
		}
	}
}
