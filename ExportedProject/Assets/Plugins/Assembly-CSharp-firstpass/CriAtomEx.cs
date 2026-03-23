using System;
using System.Runtime.InteropServices;

public static class CriAtomEx
{
	public enum CharacterEncoding
	{
		Utf8 = 0,
		Sjis = 1
	}

	public enum SoundRendererType
	{
		Default = 0,
		Native = 1,
		Asr = 2,
		Hw1 = 1,
		Hw2 = 9
	}

	public enum VoiceAllocationMethod
	{
		Once = 0,
		Retry = 1
	}

	public enum BiquadFilterType
	{
		Off = 0,
		LowPass = 1,
		HighPass = 2,
		Notch = 3,
		LowShelf = 4,
		HighShelf = 5,
		Peaking = 6
	}

	public enum ResumeMode
	{
		AllPlayback = 0,
		PausedPlayback = 1,
		PreparedPlayback = 2
	}

	public enum PanType
	{
		Pan3d = 0,
		Pos3d = 1,
		Auto = 2
	}

	public enum VoiceControlMethod
	{
		PreferLast = 0,
		PreferFirst = 1
	}

	public enum Parameter
	{
		Volume = 0,
		Pitch = 1,
		Pan3dAngle = 2,
		Pan3dDistance = 3,
		Pan3dVolume = 4,
		BusSendLevel0 = 9,
		BusSendLevel1 = 10,
		BusSendLevel2 = 11,
		BusSendLevel3 = 12,
		BusSendLevel4 = 13,
		BusSendLevel5 = 14,
		BusSendLevel6 = 15,
		BusSendLevel7 = 16,
		BandPassFilterCofLow = 17,
		BandPassFilterCofHigh = 18,
		BiquadFilterType = 19,
		BiquadFilterFreq = 20,
		BiquadFIlterQ = 21,
		BiquadFilterGain = 22,
		EnvelopeAttackTime = 23,
		EnvelopeHoldTime = 24,
		EnvelopeDecayTime = 25,
		EnvelopeReleaseTime = 26,
		EnvelopeSustainLevel = 27,
		StartTime = 28,
		Priority = 31
	}

	public enum Speaker
	{
		FrontLeft = 0,
		FrontRight = 1,
		FrontCenter = 2,
		LowFrequency = 3,
		SurroundLeft = 4,
		SurroundRight = 5,
		SurroundBackLeft = 6,
		SurroundBackRight = 7
	}

	public enum Format : uint
	{
		ADX = 1u,
		HCA = 3u,
		HCA_MX = 4u,
		WAVE = 5u,
		RAW_PCM = 6u
	}

	public struct FormatInfo
	{
		public Format format;

		public int samplingRate;

		public long numSamples;

		public long loopOffset;

		public long loopLength;

		public int numChannels;

		public uint reserved;
	}

	public struct AisacControlInfo
	{
		[MarshalAs(UnmanagedType.LPStr)]
		public readonly string name;

		public uint id;

		public AisacControlInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex)));
				id = BitConverter.ToUInt32(data, startIndex + 4);
			}
			else
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex)));
				id = BitConverter.ToUInt32(data, startIndex + 8);
			}
		}
	}

	public struct CuePos3dInfo
	{
		public float coneInsideAngle;

		public float coneOutsideAngle;

		public float minAttenuationDistance;

		public float maxAttenuationDistance;

		public float sourceRadius;

		public float interiorDistance;

		public float dopplerFactor;

		public ushort distanceAisacControl;

		public ushort listenerBaseAngleAisacControl;

		public ushort sourceBaseAngleAisacControl;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		public ushort[] reserved;

		public CuePos3dInfo(byte[] data, int startIndex)
		{
			coneInsideAngle = BitConverter.ToSingle(data, startIndex);
			coneOutsideAngle = BitConverter.ToSingle(data, startIndex + 4);
			minAttenuationDistance = BitConverter.ToSingle(data, startIndex + 8);
			maxAttenuationDistance = BitConverter.ToSingle(data, startIndex + 12);
			sourceRadius = BitConverter.ToSingle(data, startIndex + 16);
			interiorDistance = BitConverter.ToSingle(data, startIndex + 20);
			dopplerFactor = BitConverter.ToSingle(data, startIndex + 24);
			distanceAisacControl = BitConverter.ToUInt16(data, startIndex + 28);
			listenerBaseAngleAisacControl = BitConverter.ToUInt16(data, startIndex + 30);
			sourceBaseAngleAisacControl = BitConverter.ToUInt16(data, startIndex + 32);
			reserved = new ushort[1];
			for (int i = 0; i < 1; i++)
			{
				reserved[i] = BitConverter.ToUInt16(data, startIndex + 34 + 2 * i);
			}
		}
	}

	public struct GameVariableInfo
	{
		[MarshalAs(UnmanagedType.LPStr)]
		public readonly string name;

		public uint id;

		public float gameValue;

		public GameVariableInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex)));
				id = BitConverter.ToUInt32(data, startIndex + 4);
				gameValue = BitConverter.ToSingle(data, startIndex + 8);
			}
			else
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex)));
				id = BitConverter.ToUInt32(data, startIndex + 8);
				gameValue = BitConverter.ToSingle(data, startIndex + 12);
			}
		}

		public GameVariableInfo(string name, uint id, float gameValue)
		{
			this.name = name;
			this.id = id;
			this.gameValue = gameValue;
		}
	}

	public enum CueType
	{
		Polyphonic = 0,
		Sequential = 1,
		Shuffle = 2,
		Random = 3,
		RandomNoRepeat = 4,
		SwitchGameVariable = 5,
		ComboSequential = 6,
		SwitchSelector = 7,
		TrackTransitionBySelector = 8
	}

	public struct CueInfo
	{
		public int id;

		public CueType type;

		[MarshalAs(UnmanagedType.LPStr)]
		public readonly string name;

		[MarshalAs(UnmanagedType.LPStr)]
		public readonly string userData;

		public long length;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public ushort[] categories;

		public short numLimits;

		public ushort numBlocks;

		public ushort numTracks;

		public ushort numRelatedWaveForms;

		public byte priority;

		public byte headerVisibility;

		public byte ignore_player_parameter;

		public byte probability;

		public CuePos3dInfo pos3dInfo;

		public GameVariableInfo gameVariableInfo;

		public CueInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				id = BitConverter.ToInt32(data, startIndex);
				type = (CueType)BitConverter.ToInt32(data, startIndex + 4);
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 8)));
				userData = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 12)));
				length = BitConverter.ToInt64(data, startIndex + 16);
				categories = new ushort[16];
				for (int i = 0; i < 16; i++)
				{
					categories[i] = BitConverter.ToUInt16(data, startIndex + 24 + 2 * i);
				}
				numLimits = BitConverter.ToInt16(data, startIndex + 56);
				numBlocks = BitConverter.ToUInt16(data, startIndex + 58);
				numTracks = BitConverter.ToUInt16(data, startIndex + 60);
				numRelatedWaveForms = BitConverter.ToUInt16(data, startIndex + 62);
				priority = data[startIndex + 64];
				headerVisibility = data[startIndex + 65];
				ignore_player_parameter = data[startIndex + 66];
				probability = data[startIndex + 67];
				pos3dInfo = new CuePos3dInfo(data, startIndex + 68);
				gameVariableInfo = new GameVariableInfo(data, startIndex + 104);
			}
			else
			{
				id = BitConverter.ToInt32(data, startIndex);
				type = (CueType)BitConverter.ToInt32(data, startIndex + 4);
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 8)));
				userData = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 16)));
				length = BitConverter.ToInt64(data, startIndex + 24);
				categories = new ushort[16];
				for (int j = 0; j < 16; j++)
				{
					categories[j] = BitConverter.ToUInt16(data, startIndex + 32 + 2 * j);
				}
				numLimits = BitConverter.ToInt16(data, startIndex + 64);
				numBlocks = BitConverter.ToUInt16(data, startIndex + 66);
				numTracks = BitConverter.ToUInt16(data, startIndex + 68);
				numRelatedWaveForms = BitConverter.ToUInt16(data, startIndex + 70);
				priority = data[startIndex + 72];
				headerVisibility = data[startIndex + 73];
				ignore_player_parameter = data[startIndex + 74];
				probability = data[startIndex + 75];
				pos3dInfo = new CuePos3dInfo(data, startIndex + 76);
				gameVariableInfo = new GameVariableInfo(data, startIndex + 112);
			}
		}
	}

	public struct WaveformInfo
	{
		public int waveId;

		public uint format;

		public int samplingRate;

		public int numChannels;

		public long numSamples;

		public bool streamingFlag;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		public uint[] reserved;

		public WaveformInfo(byte[] data, int startIndex)
		{
			waveId = BitConverter.ToInt32(data, startIndex);
			format = BitConverter.ToUInt32(data, startIndex + 4);
			samplingRate = BitConverter.ToInt32(data, startIndex + 8);
			numChannels = BitConverter.ToInt32(data, startIndex + 12);
			numSamples = BitConverter.ToInt64(data, startIndex + 16);
			streamingFlag = BitConverter.ToInt32(data, startIndex + 24) != 0;
			reserved = new uint[1];
			for (int i = 0; i < 1; i++)
			{
				reserved[i] = BitConverter.ToUInt32(data, startIndex + 28 + 4 * i);
			}
		}
	}

	public struct AisacInfo
	{
		[MarshalAs(UnmanagedType.LPStr)]
		public readonly string name;

		public bool defaultControlFlag;

		public float defaultControlValue;

		public uint controlId;

		[MarshalAs(UnmanagedType.LPStr)]
		public readonly string controlName;

		public AisacInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex)));
				defaultControlFlag = BitConverter.ToInt32(data, startIndex + 4) != 0;
				defaultControlValue = BitConverter.ToSingle(data, startIndex + 8);
				controlId = BitConverter.ToUInt32(data, startIndex + 12);
				controlName = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 16)));
			}
			else
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex)));
				defaultControlFlag = BitConverter.ToInt32(data, startIndex + 8) != 0;
				defaultControlValue = BitConverter.ToSingle(data, startIndex + 12);
				controlId = BitConverter.ToUInt32(data, startIndex + 16);
				controlName = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 20)));
			}
		}
	}

	public struct PerformanceInfo
	{
		public uint serverProcessCount;

		public uint lastServerTime;

		public uint maxServerTime;

		public uint averageServerTime;

		public uint lastServerInterval;

		public uint maxServerInterval;

		public uint averageServerInterval;
	}

	public struct ResourceUsage
	{
		public uint useCount;

		public uint limit;
	}

	public const uint InvalidAisacControlId = 65535u;

	public static void RegisterAcf(CriFsBinder binder, string acfPath)
	{
		criAtomEx_RegisterAcfFile((binder != null) ? binder.nativeHandle : IntPtr.Zero, acfPath, IntPtr.Zero, 0);
	}

	public static void RegisterAcf(byte[] acfData)
	{
		criAtomEx_RegisterAcfData(acfData, acfData.Length, IntPtr.Zero, 0);
	}

	public static void UnregisterAcf()
	{
		criAtomEx_UnregisterAcf();
	}

	public static void AttachDspBusSetting(string settingName)
	{
		criAtomEx_AttachDspBusSetting(settingName, IntPtr.Zero, 0);
	}

	public static void DetachDspBusSetting()
	{
		criAtomEx_DetachDspBusSetting();
	}

	public static void ApplyDspBusSnapshot(string snapshot_name, int time_ms)
	{
		criAtomEx_ApplyDspBusSnapshot(snapshot_name, time_ms);
	}

	public static int GetNumGameVariables()
	{
		return criAtomEx_GetNumGameVariables();
	}

	public static bool GetGameVariableInfo(ushort index, out GameVariableInfo info)
	{
		using (CriStructMemory<GameVariableInfo> criStructMemory = new CriStructMemory<GameVariableInfo>())
		{
			bool result = criAtomEx_GetGameVariableInfo(index, criStructMemory.ptr);
			info = new GameVariableInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static float GetGameVariable(uint game_variable_id)
	{
		return criAtomEx_GetGameVariableById(game_variable_id);
	}

	public static float GetGameVariable(string game_variable_name)
	{
		return criAtomEx_GetGameVariableByName(game_variable_name);
	}

	public static void SetGameVariable(uint game_variable_id, float game_variable_value)
	{
		criAtomEx_SetGameVariableById(game_variable_id, game_variable_value);
	}

	public static void SetGameVariable(string game_variable_name, float game_variable_value)
	{
		criAtomEx_SetGameVariableByName(game_variable_name, game_variable_value);
	}

	public static void SetRandomSeed(uint seed)
	{
		criAtomEx_SetRandomSeed(seed);
	}

	public static void ResetPerformanceMonitor()
	{
		criAtom_ResetPerformanceMonitor();
	}

	public static void GetPerformanceInfo(out PerformanceInfo info)
	{
		criAtom_GetPerformanceInfo(out info);
	}

	public static void SetGlobalLabelToSelectorByIndex(ushort selector_index, ushort label_index)
	{
		criAtomExAcf_SetGlobalLabelToSelectorByIndex(selector_index, label_index);
	}

	public static void SetGlobalLabelToSelectorByName(string selector_name, string label_name)
	{
		criAtomExAcf_SetGlobalLabelToSelectorByName(selector_name, label_name);
	}

	public static void SetOutputVolume_VITA(float volume)
	{
	}

	public static bool IsBgmPortAcquired_VITA()
	{
		return true;
	}

	public static bool IsSoundStopped_IOS()
	{
		return false;
	}

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomEx_RegisterAcfFile(IntPtr binder, string path, IntPtr work, int workSize);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx_RegisterAcfData(byte[] acfData, int acfDataSize, IntPtr work, int workSize);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx_UnregisterAcf();

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx_AttachDspBusSetting(string settingName, IntPtr work, int workSize);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx_DetachDspBusSetting();

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx_ApplyDspBusSnapshot(string snapshot_name, int time_ms);

	[DllImport("cri_ware_unity")]
	private static extern int criAtomEx_GetNumGameVariables();

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomEx_GetGameVariableInfo(ushort index, IntPtr game_variable_info);

	[DllImport("cri_ware_unity")]
	private static extern float criAtomEx_GetGameVariableById(uint game_variable_id);

	[DllImport("cri_ware_unity")]
	private static extern float criAtomEx_GetGameVariableByName(string game_variable_name);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx_SetGameVariableById(uint game_variable_id, float game_variable_value);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx_SetGameVariableByName(string game_variable_name, float game_variable_value);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx_SetRandomSeed(uint seed);

	[DllImport("cri_ware_unity")]
	private static extern void criAtom_ResetPerformanceMonitor();

	[DllImport("cri_ware_unity")]
	private static extern void criAtom_GetPerformanceInfo(out PerformanceInfo info);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExAcf_SetGlobalLabelToSelectorByIndex(ushort selector_index, ushort label_index);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExAcf_SetGlobalLabelToSelectorByName(string selector_name, string label_name);
}
