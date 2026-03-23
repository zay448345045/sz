using System;

namespace AMDaemon
{
	public sealed class AimeUnit
	{
		private IntPtr Pointer { get; set; }

		public bool CanStart
		{
			get
			{
				return Api.Call(Pointer, Api.AimeUnit_canStart);
			}
		}

		public bool IsBusy
		{
			get
			{
				return Api.Call(Pointer, Api.AimeUnit_isBusy);
			}
		}

		public AimeCommand BusyCommand
		{
			get
			{
				return Api.Call(Pointer, Api.AimeUnit_getBusyCommand);
			}
		}

		public bool HasConfirm
		{
			get
			{
				return Api.Call(Pointer, Api.AimeUnit_hasConfirm);
			}
		}

		public AimeConfirm Confirm
		{
			get
			{
				return Api.Call(Pointer, Api.AimeUnit_getConfirm);
			}
		}

		public bool HasResult
		{
			get
			{
				return Api.Call(Pointer, Api.AimeUnit_hasResult);
			}
		}

		public AimeResult Result { get; private set; }

		public bool HasError
		{
			get
			{
				return Api.Call(Pointer, Api.AimeUnit_hasError);
			}
		}

		public AimeErrorInfo ErrorInfo { get; private set; }

		public AimeLedStatus LedStatus
		{
			get
			{
				return Api.Call(Pointer, Api.AimeUnit_getLedStatus);
			}
		}

		internal AimeUnit(IntPtr pointer)
		{
			Pointer = pointer;
			Result = new AimeResult(Api.Call(pointer, Api.AimeUnit_getResult));
			ErrorInfo = new AimeErrorInfo(Api.Call(pointer, Api.AimeUnit_getErrorInfo));
		}

		public bool Start(AimeCommand command)
		{
			return Api.Call(Pointer, command, Api.AimeUnit_start);
		}

		public bool Cancel()
		{
			return Api.Call(Pointer, Api.AimeUnit_cancel);
		}

		public bool AcceptConfirm()
		{
			return Api.Call(Pointer, Api.AimeUnit_acceptConfirm);
		}

		public bool SetLedStatus(AimeLedStatus status)
		{
			return Api.Call(Pointer, status, Api.AimeUnit_setLedStatus);
		}

		public bool SetLed(bool onR, bool onG, bool onB)
		{
			return Api.Call(() => Api.AimeUnit_setLed(Pointer, onR, onG, onB));
		}
	}
}
