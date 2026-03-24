using System;

namespace AMDaemon
{
	public struct SwitchOutput
	{
		private readonly string UnitName;

		public bool IsValid => Unit != null;

		public OutputUnit Unit { get; private set; }

		public OutputId Id { get; private set; }

		public long Value => IOHook.Get(UnitName);

		public SwitchOutput(OutputUnit unit, OutputId id)
		{
			this = default;
			Unit = unit ?? throw new ArgumentNullException("unit");
			Id = id ?? throw new ArgumentNullException("id");
			UnitName = Unit.UnitName + "_" + Id.Value;
		}

		public void Set(int bitIndex, bool on, bool forceUpdate)
		{
			long value = Value;
			if (on)
				value |= (1L << bitIndex);
			else
				value &= ~(1L << bitIndex);
			IOHook.Set(UnitName, value);
		}

		public void Set(int bitIndex, bool on)
		{
			Set(bitIndex, on, forceUpdate: false);
		}

		public void Reset(int bitIndex, bool forceUpdate)
		{
			Set(bitIndex, false, forceUpdate);
		}

		public void Reset(int bitIndex)
		{
			Reset(bitIndex, forceUpdate: false);
		}

		public bool IsCurrentOn(int bitIndex)
		{
			return (Value & (1L << bitIndex)) != 0;
		}
	}
}
