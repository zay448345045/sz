using System;

[Serializable]
public class CriAtomConfig
{
	[Serializable]
	public class StandardVoicePoolConfig
	{
		public int memoryVoices = 16;

		public int streamingVoices = 8;
	}

	[Serializable]
	public class HcaMxVoicePoolConfig
	{
		public int memoryVoices;

		public int streamingVoices;
	}

	public enum LinuxOutput
	{
		Default = 0,
		PulseAudio = 1,
		ALSA = 2
	}

	[Serializable]
	public class AndroidLowLatencyStandardVoicePoolConfig
	{
		public int memoryVoices;

		public int streamingVoices;
	}

	[Serializable]
	public class VitaManaVoicePoolConfig
	{
		public int numberOfManaDecoders = 8;
	}

	[Serializable]
	public class VitaAtrac9VoicePoolConfig
	{
		public int memoryVoices;

		public int streamingVoices;
	}

	[Serializable]
	public class Ps4Atrac9VoicePoolConfig
	{
		public int memoryVoices;

		public int streamingVoices;
	}

	[Serializable]
	public class Ps4Audio3dConfig
	{
		[Serializable]
		public class VoicePoolConfig
		{
			public int memoryVoices;

			public int streamingVoices;
		}

		public bool useAudio3D;

		public VoicePoolConfig voicePoolConfig = new VoicePoolConfig();
	}

	[Serializable]
	public class WebGLWebAudioVoicePoolConfig
	{
		public int voices = 16;
	}

	public string acfFileName = "";

	public int maxVirtualVoices = 32;

	public int maxVoiceLimitGroups = 32;

	public int maxCategories = 32;

	public int maxSequenceEventsPerFrame = 2;

	public int maxBeatSyncCallbacksPerFrame = 1;

	public StandardVoicePoolConfig standardVoicePoolConfig = new StandardVoicePoolConfig();

	public HcaMxVoicePoolConfig hcaMxVoicePoolConfig = new HcaMxVoicePoolConfig();

	public int outputSamplingRate;

	public bool usesInGamePreview;

	public float serverFrequency = 60f;

	public int asrOutputChannels;

	public bool useRandomSeedWithTime;

	public int categoriesPerPlayback = 4;

	public int maxBuses = 8;

	public int maxParameterBlocks = 1024;

	public bool vrMode;

	public int pcBufferingTime;

	public LinuxOutput linuxOutput;

	public int iosBufferingTime = 50;

	public bool iosOverrideIPodMusic;

	public int androidBufferingTime = 133;

	public int androidStartBufferingTime = 100;

	public AndroidLowLatencyStandardVoicePoolConfig androidLowLatencyStandardVoicePoolConfig = new AndroidLowLatencyStandardVoicePoolConfig();

	public bool androidUsesAndroidFastMixer = true;

	public bool androidForceToUseAsrForDefaultPlayback = true;

	public VitaManaVoicePoolConfig vitaManaVoicePoolConfig = new VitaManaVoicePoolConfig();

	public VitaAtrac9VoicePoolConfig vitaAtrac9VoicePoolConfig = new VitaAtrac9VoicePoolConfig();

	public Ps4Atrac9VoicePoolConfig ps4Atrac9VoicePoolConfig = new Ps4Atrac9VoicePoolConfig();

	public Ps4Audio3dConfig ps4Audio3dConfig = new Ps4Audio3dConfig();

	public WebGLWebAudioVoicePoolConfig webglWebAudioVoicePoolConfig = new WebGLWebAudioVoicePoolConfig();
}
