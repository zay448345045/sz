using System;
using System.Runtime.InteropServices;

public class CriAtomExWaveVoicePool : CriAtomExVoicePool
{
	public CriAtomExWaveVoicePool(int numVoices, int maxChannels, int maxSamplingRate, bool streamingFlag, uint identifier = 0u)
	{
		_identifier = identifier;
		_numVoices = numVoices;
		_maxChannels = maxChannels;
		_maxSamplingRate = maxSamplingRate;
		VoicePoolConfig config = new VoicePoolConfig
		{
			identifier = identifier,
			numVoices = numVoices,
			playerConfig = 
			{
				maxChannels = maxChannels,
				maxSamplingRate = maxSamplingRate,
				streamingFlag = streamingFlag,
				soundRendererType = 2,
				decodeLatency = 0
			}
		};
		_handle = criAtomExVoicePool_AllocateWaveVoicePool(ref config, IntPtr.Zero, 0);
		if (_handle == IntPtr.Zero)
		{
			throw new Exception("CriAtomExWaveVoicePool() failed.");
		}
		CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
	}

	[DllImport("cri_ware_unity")]
	private static extern IntPtr criAtomExVoicePool_AllocateWaveVoicePool(ref VoicePoolConfig config, IntPtr work, int work_size);
}
