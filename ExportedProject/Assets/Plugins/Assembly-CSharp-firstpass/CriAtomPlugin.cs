using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;
using UnityEngine;

public static class CriAtomPlugin
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate ulong CallbackFromNativeDelegate(IntPtr ptr1);

	private static int initializationCount = 0;

	private static List<IntPtr> effectInterfaceList = null;

	private static bool isConfigured = false;

	private static float timeSinceStartup = Time.realtimeSinceStartup;

	private static CriWare.CpuUsage cpuUsage;

	private static int CRIATOMUNITY_PARAMETER_ID_LOOP_COUNT = 0;

	private static ushort CRIATOMPARAMETER2_ID_INVALID = ushort.MaxValue;

	private static ulong temporalStorage = 0uL;

	public static bool isInitialized
	{
		get
		{
			return initializationCount > 0;
		}
	}

	public static void Log(string log)
	{
	}

	public static bool GetAudioEffectInterfaceList(out List<IntPtr> effect_interface_list)
	{
		if (IsLibraryInitialized())
		{
			effect_interface_list = null;
			return false;
		}
		if (effectInterfaceList == null)
		{
			effectInterfaceList = new List<IntPtr>();
		}
		effect_interface_list = effectInterfaceList;
		return true;
	}

	private static IntPtr GetSpatializerCoreInterfaceFromAtomOculusAudioBridge()
	{
		Type type = Type.GetType("CriAtomOculusAudio");
		if (type == null)
		{
			Debug.LogError("[CRIWARE] ERROR: Cri Atom Oculus Audio Bridge Plugin is not imported.");
		}
		else
		{
			MethodInfo method = type.GetMethod("SupportCurrentPlatform");
			if (method == null)
			{
				Debug.LogError("[CRIWARE] ERROR: CriAtomOculusAudio.SupportCurrentPlatform method is not found.");
				return IntPtr.Zero;
			}
			if ((bool)method.Invoke(null, null))
			{
				MethodInfo method2 = type.GetMethod("GetSpatializerCoreInterface");
				if (method2 == null)
				{
					Debug.LogError("[CRIWARE] ERROR: CriAtomOculusAudio.GetSpatializerCoreInterface method is not found.");
					return IntPtr.Zero;
				}
				return (IntPtr)method2.Invoke(null, null);
			}
		}
		return IntPtr.Zero;
	}

	public static void SetConfigParameters(int max_virtual_voices, int max_voice_limit_groups, int max_categories, int max_sequence_events_per_frame, int max_beatsync_callbacks_per_frame, int num_standard_memory_voices, int num_standard_streaming_voices, int num_hca_mx_memory_voices, int num_hca_mx_streaming_voices, int output_sampling_rate, int num_asr_output_channels, bool uses_in_game_preview, float server_frequency, int max_parameter_blocks, int categories_per_playback, int num_buses, bool vr_mode)
	{
		IntPtr spatializer_core_interface = IntPtr.Zero;
		if (vr_mode)
		{
			spatializer_core_interface = GetSpatializerCoreInterfaceFromAtomOculusAudioBridge();
		}
		CRIWARECF844BF2(max_virtual_voices, max_voice_limit_groups, max_categories, max_sequence_events_per_frame, max_beatsync_callbacks_per_frame, num_standard_memory_voices, num_standard_streaming_voices, num_hca_mx_memory_voices, num_hca_mx_streaming_voices, output_sampling_rate, num_asr_output_channels, uses_in_game_preview, server_frequency, max_parameter_blocks, categories_per_playback, num_buses, vr_mode, spatializer_core_interface);
		isConfigured = true;
	}

	public static void SetConfigAdditionalParameters_PC(long buffering_time_pc)
	{
		CRIWAREA488071D(buffering_time_pc);
	}

	public static void SetConfigAdditionalParameters_LINUX(CriAtomConfig.LinuxOutput output)
	{
		CRIWARED5F9F6BA((int)output);
	}

	public static void SetConfigAdditionalParameters_IOS(uint buffering_time_ios, bool override_ipod_music_ios)
	{
		CRIWARED811A639(buffering_time_ios, override_ipod_music_ios);
	}

	public static void SetConfigAdditionalParameters_ANDROID(int num_low_delay_memory_voices, int num_low_delay_streaming_voices, int sound_buffering_time, int sound_start_buffering_time, bool use_fast_mixer)
	{
		CRIWAREA5BB5FA6(num_low_delay_memory_voices, num_low_delay_streaming_voices, sound_buffering_time, sound_start_buffering_time, use_fast_mixer);
	}

	public static void SetConfigAdditionalParameters_VITA(int num_atrac9_memory_voices, int num_atrac9_streaming_voices, int num_mana_decoders)
	{
	}

	public static void SetConfigAdditionalParameters_PS4(int num_atrac9_memory_voices, int num_atrac9_streaming_voices, bool use_audio3d, int num_audio3d_memory_voices, int num_audio3d_streaming_voices)
	{
	}

	public static void SetConfigAdditionalParameters_WEBGL(int num_webaudio_voices)
	{
	}

	public static void SetMaxSamplingRateForStandardVoicePool(int sampling_rate_for_memory, int sampling_rate_for_streaming)
	{
		CRIWARE88FC8CD0(sampling_rate_for_memory, sampling_rate_for_streaming);
	}

	public static int GetRequiredMaxVirtualVoices(CriAtomConfig atomConfig)
	{
		return 0 + atomConfig.standardVoicePoolConfig.memoryVoices + atomConfig.standardVoicePoolConfig.streamingVoices + atomConfig.hcaMxVoicePoolConfig.memoryVoices + atomConfig.hcaMxVoicePoolConfig.streamingVoices;
	}

	public static void InitializeLibrary()
	{
		initializationCount++;
		if (initializationCount != 1)
		{
			return;
		}
		if (IsLibraryInitialized())
		{
			FinalizeLibrary();
			initializationCount = 1;
		}
		if (!isConfigured)
		{
			Debug.Log("[CRIWARE] Atom initialization parameters are not configured. Initializes Atom by default parameters.");
		}
		CriFsPlugin.InitializeLibrary();
		CRIWAREA4B00AC3();
		if (effectInterfaceList != null)
		{
			for (int i = 0; i < effectInterfaceList.Count; i++)
			{
				CriAtomExAsr.RegisterEffectInterface(effectInterfaceList[i]);
			}
		}
		CriAtomServer.CreateInstance();
		CriAtomListener.CreateSharedNativeListener();
	}

	public static bool IsLibraryInitialized()
	{
		return CRIWARE3F266E57();
	}

	public static void FinalizeLibrary()
	{
		initializationCount--;
		if (initializationCount < 0)
		{
			initializationCount = 0;
			if (!IsLibraryInitialized())
			{
				return;
			}
		}
		if (initializationCount == 0)
		{
			CriAtomListener.DestroySharedNativeListener();
			CriAtomServer.DestroyInstance();
			CriDisposableObjectManager.CallOnModuleFinalization(CriDisposableObjectManager.ModuleType.Atom);
			if (effectInterfaceList != null)
			{
				effectInterfaceList.Clear();
				effectInterfaceList = null;
			}
			CRIWARED210699A();
			CriFsPlugin.FinalizeLibrary();
		}
	}

	public static void Pause(bool pause)
	{
		if (isInitialized)
		{
			CRIWAREBEE6E504(pause);
		}
	}

	public static CriWare.CpuUsage GetCpuUsage()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup - timeSinceStartup > 1f)
		{
			CriAtomEx.PerformanceInfo info;
			CriAtomEx.GetPerformanceInfo(out info);
			cpuUsage.last = (float)info.lastServerTime * 100f / (float)info.averageServerInterval;
			cpuUsage.average = (float)info.averageServerTime * 100f / (float)info.averageServerInterval;
			cpuUsage.peak = (float)info.maxServerTime * 100f / (float)info.averageServerInterval;
			CriAtomEx.ResetPerformanceMonitor();
			timeSinceStartup = realtimeSinceStartup;
		}
		return cpuUsage;
	}

	public static ushort GetLoopCountParameterId()
	{
		ushort num = CRIWARECA140BA3(CRIATOMUNITY_PARAMETER_ID_LOOP_COUNT);
		if (num == CRIATOMPARAMETER2_ID_INVALID)
		{
			throw new Exception("GetNativeParameterId failed.");
		}
		return num;
	}

	public static void DecryptAcb(IntPtr acb_hn, ulong key, ulong nonce)
	{
		temporalStorage = key ^ 0x17D207B5350050L;
		CRIWARE86280B26(acb_hn, CallbackFromNative, IntPtr.Zero);
		temporalStorage = 0uL;
	}

	[MonoPInvokeCallback(typeof(CallbackFromNativeDelegate))]
	private static ulong CallbackFromNative(IntPtr ptr1)
	{
		return temporalStorage;
	}

	[DllImport("cri_ware_unity")]
	private static extern void CRIWARECF844BF2(int max_virtual_voices, int max_voice_limit_groups, int max_categories, int max_sequence_events_per_frame, int max_beatsync_callbacks_per_frame, int num_standard_memory_voices, int num_standard_streaming_voices, int num_hca_mx_memory_voices, int num_hca_mx_streaming_voices, int output_sampling_rate, int num_asr_output_channels, bool uses_in_game_preview, float server_frequency, int max_parameter_blocks, int categories_per_playback, int num_buses, bool use_ambisonics, IntPtr spatializer_core_interface);

	[DllImport("cri_ware_unity")]
	private static extern void CRIWAREA488071D(long buffering_time_pc);

	[DllImport("cri_ware_unity")]
	private static extern void CRIWARED5F9F6BA(int output);

	[DllImport("cri_ware_unity")]
	private static extern void CRIWARED811A639(uint buffering_time_ios, bool override_ipod_music_ios);

	[DllImport("cri_ware_unity")]
	private static extern void CRIWAREA5BB5FA6(int num_low_delay_memory_voices, int num_low_delay_streaming_voices, int sound_buffering_time, int sound_start_buffering_time, bool apply_hw_property);

	[DllImport("cri_ware_unity")]
	private static extern void CRIWAREA4B00AC3();

	[DllImport("cri_ware_unity")]
	public static extern bool CRIWARE3F266E57();

	[DllImport("cri_ware_unity")]
	private static extern void CRIWARED210699A();

	[DllImport("cri_ware_unity")]
	private static extern void CRIWAREBEE6E504(bool pause);

	[DllImport("cri_ware_unity")]
	public static extern uint CRIWARE9A240609();

	[DllImport("cri_ware_unity")]
	public static extern void CRIWAREC7716020(int code);

	[DllImport("cri_ware_unity")]
	public static extern void CRIWAREB7275AD5(IntPtr cbfunc, string separator_string);

	[DllImport("cri_ware_unity")]
	public static extern void CRIWARE6ED0E9C8();

	[DllImport("cri_ware_unity")]
	public static extern void CRIWARE488451A3(IntPtr cbfunc);

	[DllImport("cri_ware_unity")]
	public static extern void CRIWARED81F3597();

	[DllImport("cri_ware_unity")]
	private static extern void CRIWARE88FC8CD0(int sampling_rate_for_memory, int sampling_rate_for_streaming);

	[DllImport("cri_ware_unity")]
	public static extern void CRIWARE4E36730F();

	[DllImport("cri_ware_unity")]
	public static extern void CRIWAREF498208E();

	[DllImport("cri_ware_unity")]
	public static extern void CRIWARE86280B26(IntPtr acb_hn, CallbackFromNativeDelegate func, IntPtr obj);

	[DllImport("cri_ware_unity")]
	public static extern ushort CRIWARECA140BA3(int id);
}
