using System;

namespace AMDaemon
{
	public struct AnalogInput
	{
		internal string UnitName;

		public bool IsValid => Unit != null;

		public InputUnit Unit { get; private set; }

		public InputId Id { get; private set; }

		internal double Norm;

		public double MinValue { get; private set; }

		public double MaxValue { get; private set; }

		public double Resolution { get; private set; }

		public double Value => IOHook.Get(UnitName) / Norm + MinValue;

		public double Delta => IOHook.Delta(UnitName) / Norm + MinValue;

		public AnalogInput(InputUnit unit, InputId id, double minValue = 0.0, double maxValue = 1.0)
		{
			this = default;
			Unit = unit ?? throw new ArgumentNullException("unit");
			Id = id ?? throw new ArgumentNullException("id");
			UnitName = Unit + "_" + Id.Value;
			MinValue = minValue;
			MaxValue = maxValue;
			Norm = long.MaxValue / (MaxValue - MinValue);
		}
	}
}
