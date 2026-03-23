using System;
using System.Runtime.InteropServices;

public static class CriAtomExCategory
{
	public enum ReactType
	{
		Ducker = 0,
		AisacModulationTrigger = 1
	}

	public enum ReactDuckerTargetType
	{
		Volume = 0,
		AisacControlValue = 1
	}

	public enum ReactDuckerCurveType
	{
		Linear = 0,
		Square = 1,
		SquareReverse = 2,
		SCurve = 3,
		FlatAtHalf = 4
	}

	public struct ReactFadeParameter
	{
		public ReactDuckerCurveType curveType;

		public float curveStrength;

		public ushort fadeTimeMs;
	}

	public enum ReactHoldType
	{
		WhilePlaying = 0,
		FixedTime = 1
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct ReactDuckerParameter
	{
		public struct Volume
		{
			public float level;
		}

		public struct AisacControl
		{
			public ushort id;

			public float value;
		}

		[StructLayout(LayoutKind.Explicit)]
		public struct Target
		{
			[FieldOffset(0)]
			public Volume volume;

			[FieldOffset(0)]
			public AisacControl aisacControl;
		}

		[FieldOffset(0)]
		public Target target;

		[FieldOffset(8)]
		public ReactDuckerTargetType targetType;

		[FieldOffset(12)]
		public ReactFadeParameter entry;

		[FieldOffset(24)]
		public ReactFadeParameter exit;

		[FieldOffset(36)]
		public ReactHoldType holdType;

		[FieldOffset(40)]
		public ushort holdTimeMs;
	}

	public struct ReactAisacModulationParameter
	{
		public bool enableDecrementAisacModulationKey;

		public uint decrementAisacModulationKey;

		public bool enableIncrementAisacModulationKey;

		public uint incrementAisacModulationKey;
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct ReactParameter
	{
		[StructLayout(LayoutKind.Explicit)]
		public struct Parameter
		{
			[FieldOffset(0)]
			public ReactDuckerParameter ducker;

			[FieldOffset(0)]
			public ReactAisacModulationParameter aisacModulation;
		}

		[FieldOffset(0)]
		public Parameter parameter;

		[FieldOffset(44)]
		public ReactType type;

		[FieldOffset(48)]
		public bool enablePausingCue;
	}

	public static void SetVolume(string name, float volume)
	{
		criAtomExCategory_SetVolumeByName(name, volume);
	}

	public static void SetVolume(int id, float volume)
	{
		criAtomExCategory_SetVolumeById(id, volume);
	}

	public static float GetVolume(string name)
	{
		return criAtomExCategory_GetVolumeByName(name);
	}

	public static float GetVolume(int id)
	{
		return criAtomExCategory_GetVolumeById(id);
	}

	public static void Mute(string name, bool mute)
	{
		criAtomExCategory_MuteByName(name, mute);
	}

	public static void Mute(int id, bool mute)
	{
		criAtomExCategory_MuteById(id, mute);
	}

	public static bool IsMuted(string name)
	{
		return criAtomExCategory_IsMutedByName(name);
	}

	public static bool IsMuted(int id)
	{
		return criAtomExCategory_IsMutedById(id);
	}

	public static void Solo(string name, bool solo, float muteVolume)
	{
		criAtomExCategory_SoloByName(name, solo, muteVolume);
	}

	public static void Solo(int id, bool solo, float muteVolume)
	{
		criAtomExCategory_SoloById(id, solo, muteVolume);
	}

	public static bool IsSoloed(string name)
	{
		return criAtomExCategory_IsSoloedByName(name);
	}

	public static bool IsSoloed(int id)
	{
		return criAtomExCategory_IsSoloedById(id);
	}

	public static void Pause(string name, bool pause)
	{
		criAtomExCategory_PauseByName(name, pause);
	}

	public static void Pause(int id, bool pause)
	{
		criAtomExCategory_PauseById(id, pause);
	}

	public static bool IsPaused(string name)
	{
		return criAtomExCategory_IsPausedByName(name);
	}

	public static bool IsPaused(int id)
	{
		return criAtomExCategory_IsPausedById(id);
	}

	public static void SetAisacControl(string name, string controlName, float value)
	{
		criAtomExCategory_SetAisacControlByName(name, controlName, value);
	}

	[Obsolete("Use CriAtomExCategory.SetAisacControl")]
	public static void SetAisac(string name, string controlName, float value)
	{
		SetAisacControl(name, controlName, value);
	}

	public static void SetAisacControl(int id, int controlId, float value)
	{
		criAtomExCategory_SetAisacControlById(id, (ushort)controlId, value);
	}

	[Obsolete("Use CriAtomExCategory.SetAisacControl")]
	public static void SetAisac(int id, int controlId, float value)
	{
		SetAisacControl(id, controlId, value);
	}

	public static void SetReactParameter(string name, ReactParameter parameter)
	{
		criAtomExCategory_SetReactParameter(name, ref parameter);
	}

	public static bool GetReactParameter(string name, out ReactParameter parameter)
	{
		return criAtomExCategory_GetReactParameter(name, out parameter);
	}

	public static bool GetAttachedAisacInfoById(uint id, int aisacAttachedIndex, out CriAtomEx.AisacInfo aisacInfo)
	{
		using (CriStructMemory<CriAtomEx.AisacInfo> criStructMemory = new CriStructMemory<CriAtomEx.AisacInfo>())
		{
			bool num = criAtomExCategory_GetAttachedAisacInfoById(id, aisacAttachedIndex, criStructMemory.ptr);
			if (num)
			{
				aisacInfo = new CriAtomEx.AisacInfo(criStructMemory.bytes, 0);
			}
			else
			{
				aisacInfo = default(CriAtomEx.AisacInfo);
			}
			return num;
		}
	}

	public static bool GetAttachedAisacInfoByName(string name, int aisacAttachedIndex, out CriAtomEx.AisacInfo aisacInfo)
	{
		using (CriStructMemory<CriAtomEx.AisacInfo> criStructMemory = new CriStructMemory<CriAtomEx.AisacInfo>())
		{
			bool num = criAtomExCategory_GetAttachedAisacInfoByName(name, aisacAttachedIndex, criStructMemory.ptr);
			if (num)
			{
				aisacInfo = new CriAtomEx.AisacInfo(criStructMemory.bytes, 0);
			}
			else
			{
				aisacInfo = default(CriAtomEx.AisacInfo);
			}
			return num;
		}
	}

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExCategory_SetVolumeByName(string name, float volume);

	[DllImport("cri_ware_unity")]
	private static extern float criAtomExCategory_GetVolumeByName(string name);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExCategory_SetVolumeById(int id, float volume);

	[DllImport("cri_ware_unity")]
	private static extern float criAtomExCategory_GetVolumeById(int id);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExCategory_MuteById(int id, bool mute);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExCategory_IsMutedById(int id);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExCategory_MuteByName(string name, bool mute);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExCategory_IsMutedByName(string name);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExCategory_SoloById(int id, bool solo, float volume);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExCategory_IsSoloedById(int id);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExCategory_SoloByName(string name, bool solo, float volume);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExCategory_IsSoloedByName(string name);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExCategory_PauseById(int id, bool pause);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExCategory_IsPausedById(int id);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExCategory_PauseByName(string name, bool pause);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExCategory_IsPausedByName(string name);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExCategory_SetAisacControlById(int id, ushort controlId, float value);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExCategory_SetAisacControlByName(string name, string controlName, float value);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExCategory_SetReactParameter(string react_name, ref ReactParameter parameter);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExCategory_GetReactParameter(string react_name, out ReactParameter parameter);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExCategory_GetAttachedAisacInfoById(uint id, int aisacAttachedIndex, IntPtr aisacInfo);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExCategory_GetAttachedAisacInfoByName(string name, int aisacAttachedIndex, IntPtr aisacInfo);
}
