using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class CriWare
{
	public struct CpuUsage
	{
		public float last;

		public float average;

		public float peak;
	}

	private const string scriptVersionString = "2.32.32";

	private const int scriptVersionNumber = 36844032;

	public const bool supportsCriFsInstaller = true;

	public const bool supportsCriFsWebInstaller = true;

	public const string pluginName = "cri_ware_unity";

	public const CallingConvention pluginCallingConvention = CallingConvention.Winapi;

	private static GameObject _managerObject;

	public static string streamingAssetsPath
	{
		get
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				return "";
			}
			return Application.streamingAssetsPath;
		}
	}

	public static string installTargetPath
	{
		get
		{
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				return Application.temporaryCachePath;
			}
			return Application.persistentDataPath;
		}
	}

	public static GameObject managerObject
	{
		get
		{
			if (_managerObject == null)
			{
				_managerObject = GameObject.Find("/CRIWARE");
				if (_managerObject == null)
				{
					_managerObject = new GameObject("CRIWARE");
				}
			}
			return _managerObject;
		}
	}

	public static bool IsStreamingAssetsPath(string path)
	{
		if (!Path.IsPathRooted(path))
		{
			return path.IndexOf(':') < 0;
		}
		return false;
	}

	public static string GetScriptVersionString()
	{
		return "2.32.32";
	}

	public static int GetScriptVersionNumber()
	{
		return 36844032;
	}

	public static int GetBinaryVersionNumber()
	{
		return CRIWARE85A17F35();
	}

	public static int GetRequiredBinaryVersionNumber()
	{
		return 36844032;
	}

	public static bool CheckBinaryVersionCompatibility()
	{
		if (GetBinaryVersionNumber() == GetRequiredBinaryVersionNumber())
		{
			return true;
		}
		Debug.LogError("CRI runtime library is not compatible. Confirm the version number.");
		return false;
	}

	public static uint GetFsMemoryUsage()
	{
		return CriFsPlugin.CRIWARE48587738();
	}

	public static uint GetAtomMemoryUsage()
	{
		return CriAtomPlugin.CRIWARE9A240609();
	}

	public static uint GetManaMemoryUsage()
	{
		return CriManaPlugin.CRIWARE49F2A268();
	}

	public static CpuUsage GetAtomCpuUsage()
	{
		return CriAtomPlugin.GetCpuUsage();
	}

	[DllImport("cri_ware_unity")]
	public static extern int CRIWARE85A17F35();

	[DllImport("cri_ware_unity")]
	public static extern void criWareUnity_SetRenderingEventOffsetForMana(int offset);
}
