using System;

namespace AMDaemon
{
	public struct SwitchInput
	{
		private readonly string UnitName;

		public bool IsValid => Unit != null;

		public InputUnit Unit { get; private set; }

		public InputId Id { get; private set; }

		public bool IsOn => IOHook.Get(UnitName) != 0;

		public bool IsFlipNow => IOHook.Xor(UnitName) != 0;

		public bool IsOnNow => IsOn && IsFlipNow;

		public bool IsOffNow => !IsOn && IsFlipNow;

		public bool HasFlipNow => IsFlipNow;

		public bool HasOnNow => IsOnNow;

		public bool HasOffNow => IsOffNow;

		public SwitchInput(InputUnit unit, InputId id)
		{
			this = default;
			Unit = unit ?? throw new ArgumentNullException("unit");
			Id = id ?? throw new ArgumentNullException("id");
			UnitName = unit.UnitName + "_" + id.Value;
		}

		public int GetFlipDelta(bool toOn)
		{
			Api.dontcare_void("Not sure on GetFlipDelta");
			return (int)IOHook.Delta(UnitName) * (toOn ? 1 : -1);
		}
	}
}
