using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[AddComponentMenu("CRIWARE/Library Initializer")]
public class CriWareInitializer : CriMonoBehaviour
{
	public bool initializesFileSystem = true;

	public CriFsConfig fileSystemConfig = new CriFsConfig();

	public bool initializesAtom = true;

	public CriAtomConfig atomConfig = new CriAtomConfig();

	public bool initializesMana = true;

	public CriManaConfig manaConfig = new CriManaConfig();

	public bool useDecrypter;

	public CriWareDecrypterConfig decrypterConfig = new CriWareDecrypterConfig();

	public bool dontInitializeOnAwake;

	public bool dontDestroyOnLoad;

	private static int initializationCount;

	protected override void Awake()
	{
		CriWare.CheckBinaryVersionCompatibility();
		if (!dontInitializeOnAwake)
		{
			base.Awake();
			Initialize();
		}
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	public override void CriInternalUpdate()
	{
	}

	public override void CriInternalLateUpdate()
	{
	}

	public void Initialize()
	{
		initializationCount++;
		if (initializationCount != 1)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		if ((CriFsPlugin.IsLibraryInitialized() && CriAtomPlugin.IsLibraryInitialized() && CriManaPlugin.IsLibraryInitialized()) || (CriFsPlugin.IsLibraryInitialized() && CriAtomPlugin.IsLibraryInitialized() && !CriManaPlugin.IsLibraryInitialized()) || (CriFsPlugin.IsLibraryInitialized() && !CriAtomPlugin.IsLibraryInitialized() && !CriManaPlugin.IsLibraryInitialized()))
		{
			if (initializesMana)
			{
				CriManaPlugin.FinalizeLibrary();
			}
			if (initializesAtom)
			{
				while (CriAtomExLatencyEstimator.GetCurrentInfo().status != CriAtomExLatencyEstimator.Status.Stop)
				{
					CriAtomExLatencyEstimator.FinalizeModule();
				}
				CriAtomPlugin.FinalizeLibrary();
			}
			if (initializesFileSystem)
			{
				CriFsPlugin.FinalizeLibrary();
			}
		}
		if (initializesFileSystem)
		{
			InitializeFileSystem(fileSystemConfig);
		}
		if (initializesMana)
		{
			CriManaPlugin.SetConfigAdditonalParameters_PC(manaConfig.pcH264PlaybackConfig.useH264Playback);
		}
		if (initializesAtom)
		{
			InitializeAtom(atomConfig);
		}
		if (initializesMana)
		{
			InitializeMana(manaConfig);
		}
		if (useDecrypter)
		{
			CriWareDecrypter.Initialize(decrypterConfig);
		}
		else
		{
			CriWareDecrypter.Initialize("0", "", false, false);
		}
		if (dontDestroyOnLoad)
		{
			UnityEngine.Object.DontDestroyOnLoad(base.transform.gameObject);
			UnityEngine.Object.DontDestroyOnLoad(CriWare.managerObject);
		}
	}

	public void Shutdown()
	{
		initializationCount--;
		if (initializationCount != 0)
		{
			initializationCount = ((initializationCount >= 0) ? initializationCount : 0);
			return;
		}
		if (initializesMana)
		{
			CriManaPlugin.FinalizeLibrary();
		}
		if (initializesAtom)
		{
			while (CriAtomExLatencyEstimator.GetCurrentInfo().status != CriAtomExLatencyEstimator.Status.Stop)
			{
				CriAtomExLatencyEstimator.FinalizeModule();
			}
			CriAtomPlugin.FinalizeLibrary();
		}
		if (initializesFileSystem)
		{
			CriFsPlugin.FinalizeLibrary();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Shutdown();
	}

	public static bool IsInitialized()
	{
		if (initializationCount > 0)
		{
			return true;
		}
		CriWare.CheckBinaryVersionCompatibility();
		return false;
	}

	public static void AddAudioEffectInterface(IntPtr effect_interface)
	{
		List<IntPtr> effect_interface_list = null;
		if (CriAtomPlugin.GetAudioEffectInterfaceList(out effect_interface_list))
		{
			effect_interface_list.Add(effect_interface);
		}
	}

	public static bool InitializeFileSystem(CriFsConfig config)
	{
		if (!CriFsPlugin.IsLibraryInitialized())
		{
			CriFsPlugin.SetConfigParameters(config.numberOfLoaders, config.numberOfBinders, config.numberOfInstallers, config.installBufferSize * 1024, config.maxPath, config.minimizeFileDescriptorUsage, config.enableCrcCheck);
			if (config.androidDeviceReadBitrate == 0)
			{
				config.androidDeviceReadBitrate = 50000000;
			}
			CriFsPlugin.SetConfigAdditionalParameters_ANDROID(config.androidDeviceReadBitrate);
			CriFsPlugin.InitializeLibrary();
			if (config.userAgentString.Length != 0)
			{
				CriFsUtility.SetUserAgentString(config.userAgentString);
			}
			return true;
		}
		return false;
	}

	public static bool InitializeAtom(CriAtomConfig config)
	{
		if (!CriAtomPlugin.IsLibraryInitialized())
		{
			CriAtomPlugin.SetConfigParameters(Math.Max(config.maxVirtualVoices, CriAtomPlugin.GetRequiredMaxVirtualVoices(config)), config.maxVoiceLimitGroups, config.maxCategories, config.maxSequenceEventsPerFrame, config.maxBeatSyncCallbacksPerFrame, config.standardVoicePoolConfig.memoryVoices, config.standardVoicePoolConfig.streamingVoices, config.hcaMxVoicePoolConfig.memoryVoices, config.hcaMxVoicePoolConfig.streamingVoices, config.outputSamplingRate, config.asrOutputChannels, config.usesInGamePreview, config.serverFrequency, config.maxParameterBlocks, config.categoriesPerPlayback, config.maxBuses, config.vrMode);
			CriAtomPlugin.SetConfigAdditionalParameters_PC(config.pcBufferingTime);
			CriAtomPlugin.SetConfigAdditionalParameters_LINUX(config.linuxOutput);
			CriAtomPlugin.SetConfigAdditionalParameters_IOS((uint)Math.Max(config.iosBufferingTime, 16), config.iosOverrideIPodMusic);
			if (config.androidBufferingTime == 0)
			{
				config.androidBufferingTime = (int)(4000.0 / (double)config.serverFrequency);
			}
			if (config.androidStartBufferingTime == 0)
			{
				config.androidStartBufferingTime = (int)(3000.0 / (double)config.serverFrequency);
			}
			CriAtomPlugin.SetConfigAdditionalParameters_ANDROID(config.androidLowLatencyStandardVoicePoolConfig.memoryVoices, config.androidLowLatencyStandardVoicePoolConfig.streamingVoices, config.androidBufferingTime, config.androidStartBufferingTime, config.androidUsesAndroidFastMixer);
			CriAtomPlugin.SetConfigAdditionalParameters_VITA(config.vitaAtrac9VoicePoolConfig.memoryVoices, config.vitaAtrac9VoicePoolConfig.streamingVoices, config.vitaManaVoicePoolConfig.numberOfManaDecoders);
			config.ps4Audio3dConfig.useAudio3D |= config.vrMode;
			CriAtomPlugin.SetConfigAdditionalParameters_PS4(config.ps4Atrac9VoicePoolConfig.memoryVoices, config.ps4Atrac9VoicePoolConfig.streamingVoices, config.ps4Audio3dConfig.useAudio3D, config.ps4Audio3dConfig.voicePoolConfig.memoryVoices, config.ps4Audio3dConfig.voicePoolConfig.streamingVoices);
			CriAtomPlugin.SetConfigAdditionalParameters_WEBGL(config.webglWebAudioVoicePoolConfig.voices);
			CriAtomPlugin.InitializeLibrary();
			if (config.useRandomSeedWithTime)
			{
				CriAtomEx.SetRandomSeed((uint)DateTime.Now.Ticks);
			}
			if (config.acfFileName.Length != 0)
			{
				string text = config.acfFileName;
				if (CriWare.IsStreamingAssetsPath(text))
				{
					text = Path.Combine(CriWare.streamingAssetsPath, text);
				}
				CriAtomEx.RegisterAcf(null, text);
			}
			return true;
		}
		return false;
	}

	public static bool InitializeMana(CriManaConfig config)
	{
		if (!CriManaPlugin.IsLibraryInitialized())
		{
			CriManaPlugin.SetConfigParameters(config.graphicsMultiThreaded, config.numberOfDecoders, config.numberOfMaxEntries);
			CriManaPlugin.SetConfigAdditonalParameters_ANDROID(true);
			if (!CriAtomPlugin.IsLibraryInitialized())
			{
				CriManaPlugin.SetConfigAdditonalParameters_PC(config.pcH264PlaybackConfig.useH264Playback);
			}
			CriManaPlugin.InitializeLibrary();
			if (QualitySettings.activeColorSpace == ColorSpace.Linear)
			{
				Shader.EnableKeyword("CRI_LINEAR_COLORSPACE");
			}
			return true;
		}
		return false;
	}

	[Obsolete("Use CriWareDecypter.Initialize")]
	public static bool InitializeDecrypter(CriWareDecrypterConfig config)
	{
		return CriWareDecrypter.Initialize(config);
	}
}
