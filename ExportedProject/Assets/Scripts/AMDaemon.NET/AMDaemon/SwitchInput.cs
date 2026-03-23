using System;

namespace AMDaemon
{
	public struct SwitchInput
	{
		public bool IsValid
		{
			get
			{
				return Unit != null;
			}
		}

		public InputUnit Unit { get; private set; }

		public InputId Id { get; private set; }

		public bool IsOn
		{
			get
			{
				return Api.Call(ref this, delegate(ref SwitchInput self)
				{
					return Api.SwitchInput_isOn(self.Unit.Pointer, self.Id.Value);
				});
			}
		}

		public bool IsFlipNow
		{
			get
			{
				return Api.Call(ref this, delegate(ref SwitchInput self)
				{
					return Api.SwitchInput_isFlipNow(self.Unit.Pointer, self.Id.Value);
				});
			}
		}

		public bool IsOnNow
		{
			get
			{
				return Api.Call(ref this, delegate(ref SwitchInput self)
				{
					return Api.SwitchInput_isOnNow(self.Unit.Pointer, self.Id.Value);
				});
			}
		}

		public bool IsOffNow
		{
			get
			{
				return Api.Call(ref this, delegate(ref SwitchInput self)
				{
					return Api.SwitchInput_isOffNow(self.Unit.Pointer, self.Id.Value);
				});
			}
		}

		public bool HasFlipNow
		{
			get
			{
				return Api.Call(ref this, delegate(ref SwitchInput self)
				{
					return Api.SwitchInput_hasFlipNow(self.Unit.Pointer, self.Id.Value);
				});
			}
		}

		public bool HasOnNow
		{
			get
			{
				return Api.Call(ref this, delegate(ref SwitchInput self)
				{
					return Api.SwitchInput_hasOnNow(self.Unit.Pointer, self.Id.Value);
				});
			}
		}

		public bool HasOffNow
		{
			get
			{
				return Api.Call(ref this, delegate(ref SwitchInput self)
				{
					return Api.SwitchInput_hasOffNow(self.Unit.Pointer, self.Id.Value);
				});
			}
		}

		public SwitchInput(InputUnit unit, InputId id)
		{
			this = default(SwitchInput);
			if (unit == null)
			{
				throw new ArgumentNullException("unit");
			}
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			Unit = unit;
			Id = id;
		}

		public int GetFlipDelta(bool toOn)
		{
			return Api.Call(ref this, delegate(ref SwitchInput self)
			{
				return Api.SwitchInput_getFlipDelta(self.Unit.Pointer, self.Id.Value, toOn);
			});
		}
	}
}
