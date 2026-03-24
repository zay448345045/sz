using System;

namespace AMDaemon
{
	public sealed class UsbIOUniqueOutput
	{
		// WTF is this

		public static readonly int MaxDataSize = 62;

		private readonly byte[][] currentCaches = new byte[256][];

		private IntPtr Pointer { get; set; }

		public RequestState LastState { get; private set; }

		internal UsbIOUniqueOutput(IntPtr pointer)
		{
			Pointer = pointer;
			LastState = null;
		}

		public bool IsSupported(byte command)
		{
			return Api.dontcare_bool(false);
		}

		public bool Set(byte command, byte[] data, int dataSize)
		{
			/*
			IntPtr intPtr = Api.Call(() => Api.UsbIOUniqueOutput_set(Pointer, command, data, dataSize));
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			LastState = RequestState.ReplaceOrCreate(LastState, 0);
			*/
			Api.dontcare_void();
			return true;
		}

		public bool Set(byte command, byte[] data)
		{
			return Set(command, data, (data != null) ? data.Length : 0);
		}

		public bool Set(byte command)
		{
			return Set(command, null, 0);
		}

		public byte[] GetCurrent(byte command)
		{
			/*
			byte[] cache = currentCaches[command];
			if (cache == null)
			{
				cache = new byte[MaxDataSize];
				currentCaches[command] = cache;
			}
			Api.Call(() => Api.UsbIOUniqueOutput_getCurrent(Pointer, command, cache, cache.Length
			return cache;
			*/
			Api.dontcare_void();
			return null;
		}
	}
}
