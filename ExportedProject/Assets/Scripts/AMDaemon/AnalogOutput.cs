using System;

namespace AMDaemon
{
	public struct AnalogOutput
	{
		internal string UnitName;

		public bool IsValid => Unit != null;

		public OutputUnit Unit { get; private set; }

		public OutputId Id { get; private set; }

		internal double Norm;

		public double MinValue { get; private set; }

		public double MaxValue { get; private set; }

		public double CurrentValue => IOHook.Get(UnitName) / Norm + MinValue;

		public AnalogOutput(OutputUnit unit, OutputId id, double minValue = 0.0, double maxValue = 1.0)
		{
			this = default;
			Unit = unit ?? throw new ArgumentNullException("unit");
			Id = id ?? throw new ArgumentNullException("id");
			UnitName = Unit + "_" + Id.Value;
			MinValue = minValue;
			MaxValue = maxValue;
			Norm = long.MaxValue / (MaxValue - MinValue);
		}

		public void SetValue(double value, bool forceUpdate)
		{
			long snorm = (long)((value-MinValue) * Norm);
			IOHook.Set(UnitName, snorm);
		}

		public void SetValue(double value)
		{
			SetValue(value, forceUpdate: false);
		}
	}
}
