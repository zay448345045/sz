using System;
using System.Runtime.InteropServices;

public class CriAtomExAcf
{
	public struct AcfDspSettingInfo
	{
		[MarshalAs(UnmanagedType.LPStr)]
		public string name;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public ushort[] busIndexes;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public ushort[] extendBusIndexes;

		public ushort snapshotStartIndex;

		public byte numBuses;

		public byte numExtendBuses;

		public ushort numSnapshots;

		public ushort snapshotWorkSize;

		public AcfDspSettingInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex)));
				busIndexes = new ushort[64];
				for (int i = 0; i < 64; i++)
				{
					busIndexes[i] = BitConverter.ToUInt16(data, startIndex + 4 + 2 * i);
				}
				extendBusIndexes = new ushort[64];
				for (int j = 0; j < 64; j++)
				{
					extendBusIndexes[j] = BitConverter.ToUInt16(data, startIndex + 132 + 2 * j);
				}
				snapshotStartIndex = BitConverter.ToUInt16(data, startIndex + 260);
				numBuses = data[startIndex + 262];
				numExtendBuses = data[startIndex + 263];
				numSnapshots = BitConverter.ToUInt16(data, startIndex + 264);
				snapshotWorkSize = BitConverter.ToUInt16(data, startIndex + 266);
			}
			else
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex)));
				busIndexes = new ushort[64];
				for (int k = 0; k < 64; k++)
				{
					busIndexes[k] = BitConverter.ToUInt16(data, startIndex + 8 + 2 * k);
				}
				extendBusIndexes = new ushort[64];
				for (int l = 0; l < 64; l++)
				{
					extendBusIndexes[l] = BitConverter.ToUInt16(data, startIndex + 136 + 2 * l);
				}
				snapshotStartIndex = BitConverter.ToUInt16(data, startIndex + 264);
				numBuses = data[startIndex + 265];
				numExtendBuses = data[startIndex + 266];
				numSnapshots = BitConverter.ToUInt16(data, startIndex + 268);
				snapshotWorkSize = BitConverter.ToUInt16(data, startIndex + 270);
			}
		}
	}

	public struct AcfDspSettingSnapshotInfo
	{
		[MarshalAs(UnmanagedType.LPStr)]
		public string name;

		public byte numBuses;

		public byte numExtendBuses;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public byte[] reserved;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public ushort[] busIndexes;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public ushort[] extendBusIndexes;

		public AcfDspSettingSnapshotInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex)));
				numBuses = data[startIndex + 4];
				numExtendBuses = data[startIndex + 5];
				reserved = new byte[2];
				for (int i = 0; i < 2; i++)
				{
					reserved[i] = data[startIndex + 6 + i];
				}
				busIndexes = new ushort[64];
				for (int j = 0; j < 64; j++)
				{
					busIndexes[j] = BitConverter.ToUInt16(data, startIndex + 8 + 2 * j);
				}
				extendBusIndexes = new ushort[64];
				for (int k = 0; k < 64; k++)
				{
					extendBusIndexes[k] = BitConverter.ToUInt16(data, startIndex + 136 + 2 * k);
				}
			}
			else
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex)));
				numBuses = data[startIndex + 8];
				numExtendBuses = data[startIndex + 9];
				reserved = new byte[2];
				for (int l = 0; l < 2; l++)
				{
					reserved[l] = data[startIndex + 10 + l];
				}
				busIndexes = new ushort[64];
				for (int m = 0; m < 64; m++)
				{
					busIndexes[m] = BitConverter.ToUInt16(data, startIndex + 12 + 2 * m);
				}
				extendBusIndexes = new ushort[64];
				for (int n = 0; n < 64; n++)
				{
					extendBusIndexes[n] = BitConverter.ToUInt16(data, startIndex + 140 + 2 * n);
				}
			}
		}
	}

	public struct AcfDspBusInfo
	{
		[MarshalAs(UnmanagedType.LPStr)]
		public string name;

		public float volume;

		public float pan3dVolume;

		public float pan3dAngle;

		public float pan3dDistance;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public ushort[] fxIndexes;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
		public ushort[] busLinkIndexes;

		public ushort busNo;

		public byte numFxes;

		public byte numBusLinks;

		public AcfDspBusInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex)));
				volume = BitConverter.ToSingle(data, startIndex + 4);
				pan3dVolume = BitConverter.ToSingle(data, startIndex + 8);
				pan3dAngle = BitConverter.ToSingle(data, startIndex + 12);
				pan3dDistance = BitConverter.ToSingle(data, startIndex + 16);
				fxIndexes = new ushort[8];
				for (int i = 0; i < 8; i++)
				{
					fxIndexes[i] = BitConverter.ToUInt16(data, startIndex + 20 + 2 * i);
				}
				busLinkIndexes = new ushort[64];
				for (int j = 0; j < 64; j++)
				{
					busLinkIndexes[j] = BitConverter.ToUInt16(data, startIndex + 36 + 2 * j);
				}
				busNo = BitConverter.ToUInt16(data, startIndex + 164);
				numFxes = data[startIndex + 165];
				numBusLinks = data[startIndex + 166];
			}
			else
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex)));
				volume = BitConverter.ToSingle(data, startIndex + 8);
				pan3dVolume = BitConverter.ToSingle(data, startIndex + 12);
				pan3dAngle = BitConverter.ToSingle(data, startIndex + 16);
				pan3dDistance = BitConverter.ToSingle(data, startIndex + 20);
				fxIndexes = new ushort[8];
				for (int k = 0; k < 8; k++)
				{
					fxIndexes[k] = BitConverter.ToUInt16(data, startIndex + 24 + 2 * k);
				}
				busLinkIndexes = new ushort[64];
				for (int l = 0; l < 64; l++)
				{
					busLinkIndexes[l] = BitConverter.ToUInt16(data, startIndex + 40 + 2 * l);
				}
				busNo = BitConverter.ToUInt16(data, startIndex + 168);
				numFxes = data[startIndex + 169];
				numBusLinks = data[startIndex + 170];
			}
		}
	}

	public enum AcfDspBusLinkType : uint
	{
		preVolume = 0u,
		postVolume = 1u,
		postPan = 2u
	}

	public struct AcfDspBusLinkInfo
	{
		public AcfDspBusLinkType type;

		public float sendLevel;

		public ushort busNo;

		public ushort busId;

		public AcfDspBusLinkInfo(byte[] data, int startIndex)
		{
			type = (AcfDspBusLinkType)Enum.ToObject(typeof(AcfDspBusLinkType), BitConverter.ToUInt32(data, startIndex));
			sendLevel = BitConverter.ToSingle(data, startIndex + 4);
			busNo = BitConverter.ToUInt16(data, startIndex + 8);
			busId = BitConverter.ToUInt16(data, startIndex + 10);
		}
	}

	public struct CategoryInfo
	{
		public uint groupNo;

		public uint id;

		[MarshalAs(UnmanagedType.LPStr)]
		public string name;

		public uint numCueLimits;

		public float volume;

		public CategoryInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				groupNo = BitConverter.ToUInt16(data, startIndex);
				id = BitConverter.ToUInt16(data, startIndex + 4);
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 8)));
				numCueLimits = BitConverter.ToUInt16(data, startIndex + 12);
				volume = BitConverter.ToSingle(data, startIndex + 16);
			}
			else
			{
				groupNo = BitConverter.ToUInt16(data, startIndex);
				id = BitConverter.ToUInt16(data, startIndex + 4);
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 8)));
				numCueLimits = BitConverter.ToUInt16(data, startIndex + 16);
				volume = BitConverter.ToSingle(data, startIndex + 20);
			}
		}
	}

	public enum AcfAisacType : uint
	{
		normal = 0u,
		autoModulation = 1u
	}

	public struct GlobalAisacInfo
	{
		[MarshalAs(UnmanagedType.LPStr)]
		public string name;

		public ushort index;

		public ushort numGraphs;

		public AcfAisacType type;

		public float randomRange;

		public ushort controlId;

		public ushort dummy;

		public GlobalAisacInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex)));
				index = BitConverter.ToUInt16(data, startIndex + 4);
				numGraphs = BitConverter.ToUInt16(data, startIndex + 6);
				type = (AcfAisacType)Enum.ToObject(typeof(AcfAisacType), BitConverter.ToUInt32(data, startIndex + 8));
				randomRange = BitConverter.ToSingle(data, startIndex + 12);
				controlId = BitConverter.ToUInt16(data, startIndex + 16);
				dummy = BitConverter.ToUInt16(data, startIndex + 18);
			}
			else
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex)));
				index = BitConverter.ToUInt16(data, startIndex + 8);
				numGraphs = BitConverter.ToUInt16(data, startIndex + 10);
				type = (AcfAisacType)Enum.ToObject(typeof(AcfAisacType), BitConverter.ToUInt32(data, startIndex + 12));
				randomRange = BitConverter.ToSingle(data, startIndex + 16);
				controlId = BitConverter.ToUInt16(data, startIndex + 20);
				dummy = BitConverter.ToUInt16(data, startIndex + 22);
			}
		}
	}

	public enum AisacGraphType : uint
	{
		none = 0u,
		volume = 1u,
		pitch = 2u,
		bandpassHigh = 3u,
		bandpassLow = 4u,
		biquadFreq = 5u,
		biquadQ = 6u,
		busSend0 = 7u,
		busSend1 = 8u,
		busSend2 = 9u,
		busSend3 = 10u,
		busSend4 = 11u,
		busSend5 = 12u,
		busSend6 = 13u,
		busSend7 = 14u,
		pan3dAngel = 15u,
		pan3dVolume = 16u,
		pan3dInteriorDistance = 17u,
		pan3dCenter = 18u,
		pan3dLfe = 19u,
		aisac0 = 20u,
		aisac1 = 21u,
		aisac2 = 22u,
		aisac3 = 23u,
		aisac4 = 24u,
		aisac5 = 25u,
		aisac6 = 26u,
		aisac7 = 27u,
		aisac8 = 28u,
		aisac9 = 29u,
		aisac10 = 30u,
		aisac11 = 31u,
		aisac12 = 32u,
		aisac13 = 33u,
		aisac14 = 34u,
		aisac15 = 35u,
		priority = 36u,
		preDelayTime = 37u,
		biquadGain = 38u,
		pan3dMixdownCenter = 39u,
		pan3dMixdownLfe = 40u,
		egAttack = 41u,
		egRelease = 42u,
		playbackRatio = 43u,
		drySendL = 44u,
		drySendR = 45u,
		drySendCenter = 46u,
		drySendLfe = 47u,
		drySendSl = 48u,
		drySendSr = 49u,
		drySendEx1 = 50u,
		drySendEx2 = 51u,
		panSpread = 52u
	}

	public struct AisacGraphInfo
	{
		public AisacGraphType type;

		public AisacGraphInfo(byte[] data, int startIndex)
		{
			type = (AisacGraphType)Enum.ToObject(typeof(AisacGraphType), BitConverter.ToUInt32(data, startIndex));
		}
	}

	public enum CharacterEncoding : uint
	{
		utf8 = 0u,
		sjis = 1u
	}

	public struct AcfInfo
	{
		[MarshalAs(UnmanagedType.LPStr)]
		public string name;

		public uint size;

		public uint version;

		public CharacterEncoding characterEncoding;

		public int numDspSettings;

		public int numCategories;

		public int numCategoriesPerPlayback;

		public int numReacts;

		public int numAisacControls;

		public int numGlobalAisacs;

		public int numGameVariables;

		public int maxBusesOfDspBusSettings;

		public int numBuses;

		public int numVoiceLimitGroups;

		public AcfInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex)));
				size = BitConverter.ToUInt32(data, startIndex + 4);
				version = BitConverter.ToUInt32(data, startIndex + 8);
				characterEncoding = (CharacterEncoding)Enum.ToObject(typeof(CharacterEncoding), BitConverter.ToUInt32(data, startIndex + 12));
				numDspSettings = BitConverter.ToInt32(data, startIndex + 16);
				numCategories = BitConverter.ToInt32(data, startIndex + 20);
				numCategoriesPerPlayback = BitConverter.ToInt32(data, startIndex + 24);
				numReacts = BitConverter.ToInt32(data, startIndex + 28);
				numAisacControls = BitConverter.ToInt32(data, startIndex + 32);
				numGlobalAisacs = BitConverter.ToInt32(data, startIndex + 36);
				numGameVariables = BitConverter.ToInt32(data, startIndex + 40);
				maxBusesOfDspBusSettings = BitConverter.ToInt32(data, startIndex + 44);
				numBuses = BitConverter.ToInt32(data, startIndex + 48);
				numVoiceLimitGroups = BitConverter.ToInt32(data, startIndex + 52);
			}
			else
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex)));
				size = BitConverter.ToUInt32(data, startIndex + 8);
				version = BitConverter.ToUInt32(data, startIndex + 12);
				characterEncoding = (CharacterEncoding)Enum.ToObject(typeof(CharacterEncoding), BitConverter.ToUInt32(data, startIndex + 16));
				numDspSettings = BitConverter.ToInt32(data, startIndex + 20);
				numCategories = BitConverter.ToInt32(data, startIndex + 24);
				numCategoriesPerPlayback = BitConverter.ToInt32(data, startIndex + 28);
				numReacts = BitConverter.ToInt32(data, startIndex + 32);
				numAisacControls = BitConverter.ToInt32(data, startIndex + 36);
				numGlobalAisacs = BitConverter.ToInt32(data, startIndex + 40);
				numGameVariables = BitConverter.ToInt32(data, startIndex + 44);
				maxBusesOfDspBusSettings = BitConverter.ToInt32(data, startIndex + 48);
				numBuses = BitConverter.ToInt32(data, startIndex + 52);
				numVoiceLimitGroups = BitConverter.ToInt32(data, startIndex + 56);
			}
		}
	}

	public struct SelectorInfo
	{
		[MarshalAs(UnmanagedType.LPStr)]
		public string name;

		public ushort index;

		public ushort numLabels;

		public ushort globalLabelIndex;

		public SelectorInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex)));
				index = BitConverter.ToUInt16(data, startIndex + 4);
				numLabels = BitConverter.ToUInt16(data, startIndex + 6);
				globalLabelIndex = BitConverter.ToUInt16(data, startIndex + 8);
			}
			else
			{
				name = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex)));
				index = BitConverter.ToUInt16(data, startIndex + 8);
				numLabels = BitConverter.ToUInt16(data, startIndex + 10);
				globalLabelIndex = BitConverter.ToUInt16(data, startIndex + 12);
			}
		}
	}

	public struct SelectorLabelInfo
	{
		[MarshalAs(UnmanagedType.LPStr)]
		public string selectorName;

		[MarshalAs(UnmanagedType.LPStr)]
		public string labelName;

		public SelectorLabelInfo(byte[] data, int startIndex)
		{
			if (IntPtr.Size == 4)
			{
				selectorName = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex)));
				labelName = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt32(data, startIndex + 4)));
			}
			else
			{
				selectorName = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex)));
				labelName = Marshal.PtrToStringAnsi(new IntPtr(BitConverter.ToInt64(data, startIndex + 8)));
			}
		}
	}

	public static int GetNumAisacControls()
	{
		return criAtomExAcf_GetNumAisacControls();
	}

	public static bool GetAisacControlInfo(ushort index, out CriAtomEx.AisacControlInfo info)
	{
		using (CriStructMemory<CriAtomEx.AisacControlInfo> criStructMemory = new CriStructMemory<CriAtomEx.AisacControlInfo>())
		{
			bool result = criAtomExAcf_GetAisacControlInfo(index, criStructMemory.ptr);
			info = new CriAtomEx.AisacControlInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static int GetNumDspSettings()
	{
		return criAtomExAcf_GetNumDspSettings();
	}

	public static bool GetDspSettingInformation(string name, out AcfDspSettingInfo info)
	{
		using (CriStructMemory<AcfDspSettingInfo> criStructMemory = new CriStructMemory<AcfDspSettingInfo>())
		{
			bool result = criAtomExAcf_GetDspSettingInformation(name, criStructMemory.ptr);
			info = new AcfDspSettingInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static bool GetDspSettingSnapshotInformation(ushort index, out AcfDspSettingSnapshotInfo info)
	{
		using (CriStructMemory<AcfDspSettingSnapshotInfo> criStructMemory = new CriStructMemory<AcfDspSettingSnapshotInfo>())
		{
			bool result = criAtomExAcf_GetDspSettingSnapshotInformation(index, criStructMemory.ptr);
			info = new AcfDspSettingSnapshotInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static bool GetDspBusInformation(ushort index, out AcfDspBusInfo info)
	{
		using (CriStructMemory<AcfDspBusInfo> criStructMemory = new CriStructMemory<AcfDspBusInfo>())
		{
			bool result = criAtomExAcf_GetDspBusInformation(index, criStructMemory.ptr);
			info = new AcfDspBusInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static bool GetDspBusLinkInformation(ushort index, out AcfDspBusLinkInfo info)
	{
		using (CriStructMemory<AcfDspBusLinkInfo> criStructMemory = new CriStructMemory<AcfDspBusLinkInfo>())
		{
			bool result = criAtomExAcf_GetDspBusLinkInformation(index, criStructMemory.ptr);
			info = new AcfDspBusLinkInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static int GetNumCategories()
	{
		return criAtomExAcf_GetNumCategories();
	}

	public static int GetNumCategoriesPerPlayback()
	{
		return criAtomExAcf_GetNumCategoriesPerPlayback();
	}

	public static bool GetCategoryInfoByIndex(ushort index, out CategoryInfo info)
	{
		using (CriStructMemory<CategoryInfo> criStructMemory = new CriStructMemory<CategoryInfo>())
		{
			bool result = criAtomExAcf_GetCategoryInfo(index, criStructMemory.ptr);
			info = new CategoryInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static bool GetCategoryInfoByName(string name, out CategoryInfo info)
	{
		using (CriStructMemory<CategoryInfo> criStructMemory = new CriStructMemory<CategoryInfo>())
		{
			bool result = criAtomExAcf_GetCategoryInfoByName(name, criStructMemory.ptr);
			info = new CategoryInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static bool GetCategoryInfoById(uint id, out CategoryInfo info)
	{
		using (CriStructMemory<CategoryInfo> criStructMemory = new CriStructMemory<CategoryInfo>())
		{
			bool result = criAtomExAcf_GetCategoryInfoById(id, criStructMemory.ptr);
			info = new CategoryInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static int GetNumGlobalAisacs()
	{
		return criAtomExAcf_GetNumGlobalAisacs();
	}

	public static bool GetGlobalAisacInfoByIndex(ushort index, out GlobalAisacInfo info)
	{
		using (CriStructMemory<GlobalAisacInfo> criStructMemory = new CriStructMemory<GlobalAisacInfo>())
		{
			bool result = criAtomExAcf_GetGlobalAisacInfo(index, criStructMemory.ptr);
			info = new GlobalAisacInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static bool GetGlobalAisacInfoByName(string name, out GlobalAisacInfo info)
	{
		using (CriStructMemory<GlobalAisacInfo> criStructMemory = new CriStructMemory<GlobalAisacInfo>())
		{
			bool result = criAtomExAcf_GetGlobalAisacInfoByName(name, criStructMemory.ptr);
			info = new GlobalAisacInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static bool GetGlobalAisacGraphInfo(GlobalAisacInfo aisacInfo, ushort graphIndex, out AisacGraphInfo graphInfo)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GlobalAisacInfo)));
		Marshal.StructureToPtr(aisacInfo, intPtr, false);
		using (CriStructMemory<AisacGraphInfo> criStructMemory = new CriStructMemory<AisacGraphInfo>())
		{
			bool result = criAtomExAcf_GetGlobalAisacGraphInfo(intPtr, graphIndex, criStructMemory.ptr);
			graphInfo = new AisacGraphInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static bool GetGlobalAisacValue(GlobalAisacInfo aisacInfo, float control, AisacGraphType type, float value)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GlobalAisacInfo)));
		Marshal.StructureToPtr(aisacInfo, intPtr, false);
		return criAtomExAcf_GetGlobalAisacValue(intPtr, control, type, value);
	}

	public static bool GetAcfInfo(out AcfInfo acfInfo)
	{
		using (CriStructMemory<AcfInfo> criStructMemory = new CriStructMemory<AcfInfo>())
		{
			bool result = criAtomExAcf_GetAcfInfo(criStructMemory.ptr);
			acfInfo = new AcfInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static int GetNumSelectors()
	{
		return criAtomExAcf_GetNumSelectors();
	}

	public static bool GetSelectorInfoByIndex(ushort index, out SelectorInfo info)
	{
		using (CriStructMemory<SelectorInfo> criStructMemory = new CriStructMemory<SelectorInfo>())
		{
			bool result = criAtomExAcf_GetSelectorInfoByIndex(index, criStructMemory.ptr);
			info = new SelectorInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static bool GetSelectorInfoByName(string name, out SelectorInfo info)
	{
		using (CriStructMemory<SelectorInfo> criStructMemory = new CriStructMemory<SelectorInfo>())
		{
			bool result = criAtomExAcf_GetSelectorInfoByName(name, criStructMemory.ptr);
			info = new SelectorInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static bool GetSelectorLabelInfo(SelectorInfo selectorInfo, ushort labelIndex, out SelectorLabelInfo info)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(SelectorInfo)));
		Marshal.StructureToPtr(selectorInfo, intPtr, false);
		using (CriStructMemory<SelectorLabelInfo> criStructMemory = new CriStructMemory<SelectorLabelInfo>())
		{
			bool result = criAtomExAcf_GetSelectorLabelInfo(intPtr, labelIndex, criStructMemory.ptr);
			info = new SelectorLabelInfo(criStructMemory.bytes, 0);
			return result;
		}
	}

	public static int GetNumBuses()
	{
		return criAtomExAcf_GetNumBuses();
	}

	public static int GetMaxBusesOfDspBusSettings()
	{
		return criAtomExAcf_GetMaxBusesOfDspBusSettings();
	}

	public static string FindBusName(string busName)
	{
		return criAtomExAcf_FindBusName(busName);
	}

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetNumAisacControls();

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetAisacControlInfo(ushort index, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern uint criAtomExAcf_GetAisacControlIdByName(string name);

	[DllImport("cri_ware_unity")]
	private static extern string criAtomExAcf_GetAisacControlNameById(uint id);

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetNumDspSettings();

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetNumDspSettingsFromAcfData(IntPtr acf_data, int acf_data_size);

	[DllImport("cri_ware_unity")]
	private static extern string criAtomExAcf_GetDspSettingNameByIndex(ushort index);

	[DllImport("cri_ware_unity")]
	private static extern string criAtomExAcf_GetDspSettingNameByIndexFromAcfData(IntPtr acf_data, int acf_data_size, ushort index);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetDspSettingInformation(string name, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetDspSettingSnapshotInformation(ushort index, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetDspBusInformation(ushort index, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetDspFxType(ushort index);

	[DllImport("cri_ware_unity")]
	private static extern string criAtomExAcf_GetDspFxName(ushort index);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetDspFxParameters(ushort index, IntPtr parameters, int size);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetDspBusLinkInformation(ushort index, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetNumCategoriesFromAcfData(IntPtr acf_data, int acf_data_size);

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetNumCategories();

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetNumCategoriesPerPlaybackFromAcfData(IntPtr acf_data, int acf_data_size);

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetNumCategoriesPerPlayback();

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetCategoryInfo(ushort index, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetCategoryInfoByName(string name, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetCategoryInfoById(uint id, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetNumGlobalAisacs();

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetGlobalAisacInfo(ushort index, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetGlobalAisacInfoByName(string name, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetGlobalAisacGraphInfo(IntPtr aisac_info, ushort graph_index, IntPtr graph_info);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetGlobalAisacValue(IntPtr aisac_info, float control, AisacGraphType type, float value);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetAcfInfo(IntPtr acf_info);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetAcfInfoFromAcfData(IntPtr acf_data, int acf_data_size, IntPtr acf_info);

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetNumSelectors();

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetSelectorInfoByIndex(ushort index, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetSelectorInfoByName(string name, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcf_GetSelectorLabelInfo(IntPtr selector_info, ushort label_index, IntPtr info);

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetNumBusesFromAcfData(IntPtr acf_data, int acf_data_size);

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetNumBuses();

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetMaxBusesOfDspBusSettingsFromAcfData(IntPtr acf_data, int acf_data_size);

	[DllImport("cri_ware_unity")]
	private static extern int criAtomExAcf_GetMaxBusesOfDspBusSettings();

	[DllImport("cri_ware_unity")]
	private static extern string criAtomExAcf_FindBusName(string bus_name);
}
