using System;

namespace Process.Entry.State
{
	public class ProcEnum<TEnum>
	{
		private TEnum _mode;

		private readonly Action _onSet;

		private readonly Action _onGet;

		public TEnum Mode
		{
			get
			{
				Action onGet = _onGet;
				if (onGet != null)
				{
					onGet();
				}
				return _mode;
			}
			set
			{
				Action onSet = _onSet;
				if (onSet != null)
				{
					onSet();
				}
				_mode = value;
			}
		}

		public ProcEnum(Action onSet, Action onGet = null)
		{
			_onSet = onSet;
			_onGet = onGet;
		}
	}
}
