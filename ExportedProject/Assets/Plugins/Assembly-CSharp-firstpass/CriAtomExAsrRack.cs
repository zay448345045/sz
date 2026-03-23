using System;
using System.Runtime.InteropServices;

public class CriAtomExAsrRack : CriDisposable
{
	public struct Config
	{
		public float serverFrequency;

		public int numBuses;

		public int outputChannels;

		public int outputSamplingRate;

		public CriAtomEx.SoundRendererType soundRendererType;

		public int outputRackId;

		public IntPtr context;
	}

	public struct PlatformConfig
	{
		public byte reserved;
	}

	public static int defaultRackId;

	private int _rackId = -1;

	public int rackId
	{
		get
		{
			return _rackId;
		}
	}

	public static Config defaultConfig
	{
		get
		{
			Config result = default(Config);
			result.serverFrequency = 60f;
			result.numBuses = 8;
			result.soundRendererType = CriAtomEx.SoundRendererType.Native;
			result.outputRackId = 0;
			result.context = IntPtr.Zero;
			result.outputChannels = 6;
			result.outputSamplingRate = 48000;
			return result;
		}
	}

	public CriAtomExAsrRack(Config config, PlatformConfig platformConfig)
	{
		_rackId = CRIWARE04B3A4F8(ref config, ref platformConfig);
		if (config.context != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(config.context);
		}
		if (_rackId == -1)
		{
			throw new Exception("CriAtomExAsrRack() failed.");
		}
		CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
	}

	public override void Dispose()
	{
		CriDisposableObjectManager.Unregister(this);
		if (_rackId != -1)
		{
			criAtomExAsrRack_Destroy(_rackId);
			_rackId = -1;
		}
		GC.SuppressFinalize(this);
	}

	~CriAtomExAsrRack()
	{
		Dispose();
	}

	[DllImport("cri_ware_unity")]
	private static extern int CRIWARE04B3A4F8([In] ref Config config, [In] ref PlatformConfig platformConfig);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExAsrRack_Destroy(int rackId);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExAsrRack_AttachDspBusSetting(int rackId, string setting, IntPtr work, int workSize);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExAsrRack_DetachDspBusSetting(int rackId);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExAsrRack_ApplyDspBusSnapshot(int rackId, string snapshotName, int timeMs);
}
