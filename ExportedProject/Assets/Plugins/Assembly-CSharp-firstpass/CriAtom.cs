using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using AOT;
using UnityEngine;

[AddComponentMenu("CRIWARE/CRI Atom")]
public class CriAtom : CriMonoBehaviour
{
	public string acfFile = "";

	private bool acfIsLoading;

	public CriAtomCueSheet[] cueSheets = new CriAtomCueSheet[0];

	public string dspBusSetting = "";

	public bool dontDestroyOnLoad;

	private static CriAtomExSequencer.EventCbFunc eventUserCbFunc;

	private static CriAtomExBeatSync.CbFunc beatsyncUserCbFunc;

	public bool dontRemoveExistsCueSheet;

	private static CriAtom instance { get; set; }

	public static bool CueSheetsAreLoading
	{
		get
		{
			if (instance == null)
			{
				return false;
			}
			CriAtomCueSheet[] array = instance.cueSheets;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].IsLoading)
				{
					return true;
				}
			}
			return false;
		}
	}

	public static void AttachDspBusSetting(string settingName)
	{
		instance.dspBusSetting = settingName;
		if (!string.IsNullOrEmpty(settingName))
		{
			CriAtomEx.AttachDspBusSetting(settingName);
		}
		else
		{
			CriAtomEx.DetachDspBusSetting();
		}
	}

	public static void DetachDspBusSetting()
	{
		instance.dspBusSetting = "";
		CriAtomEx.DetachDspBusSetting();
	}

	public static CriAtomCueSheet GetCueSheet(string name)
	{
		return instance.GetCueSheetInternal(name);
	}

	public static CriAtomCueSheet AddCueSheet(string name, string acbFile, string awbFile, CriFsBinder binder = null)
	{
		CriAtomCueSheet criAtomCueSheet = instance.AddCueSheetInternal(name, acbFile, awbFile, binder);
		if (Application.isPlaying)
		{
			criAtomCueSheet.acb = instance.LoadAcbFile(binder, acbFile, awbFile);
		}
		return criAtomCueSheet;
	}

	public static CriAtomCueSheet AddCueSheetAsync(string name, string acbFile, string awbFile, CriFsBinder binder = null, bool loadAwbOnMemory = false)
	{
		CriAtomCueSheet criAtomCueSheet = instance.AddCueSheetInternal(name, acbFile, awbFile, binder);
		if (Application.isPlaying)
		{
			instance.LoadAcbFileAsync(criAtomCueSheet, binder, acbFile, awbFile, loadAwbOnMemory);
		}
		return criAtomCueSheet;
	}

	public static CriAtomCueSheet AddCueSheet(string name, byte[] acbData, string awbFile, CriFsBinder awbBinder = null)
	{
		CriAtomCueSheet criAtomCueSheet = instance.AddCueSheetInternal(name, "", awbFile, awbBinder);
		if (Application.isPlaying)
		{
			criAtomCueSheet.acb = instance.LoadAcbData(acbData, awbBinder, awbFile);
		}
		return criAtomCueSheet;
	}

	public static CriAtomCueSheet AddCueSheetAsync(string name, byte[] acbData, string awbFile, CriFsBinder awbBinder = null, bool loadAwbOnMemory = false)
	{
		CriAtomCueSheet criAtomCueSheet = instance.AddCueSheetInternal(name, "", awbFile, awbBinder);
		if (Application.isPlaying)
		{
			instance.LoadAcbDataAsync(criAtomCueSheet, acbData, awbBinder, awbFile, loadAwbOnMemory);
		}
		return criAtomCueSheet;
	}

	public static void RemoveCueSheet(string name)
	{
		if (!(instance == null))
		{
			instance.RemoveCueSheetInternal(name);
		}
	}

	public static CriAtomExAcb GetAcb(string cueSheetName)
	{
		CriAtomCueSheet[] array = instance.cueSheets;
		foreach (CriAtomCueSheet criAtomCueSheet in array)
		{
			if (cueSheetName == criAtomCueSheet.name)
			{
				return criAtomCueSheet.acb;
			}
		}
		Debug.LogWarning(cueSheetName + " is not loaded.");
		return null;
	}

	public static void SetCategoryVolume(string name, float volume)
	{
		CriAtomExCategory.SetVolume(name, volume);
	}

	public static void SetCategoryVolume(int id, float volume)
	{
		CriAtomExCategory.SetVolume(id, volume);
	}

	public static float GetCategoryVolume(string name)
	{
		return CriAtomExCategory.GetVolume(name);
	}

	public static float GetCategoryVolume(int id)
	{
		return CriAtomExCategory.GetVolume(id);
	}

	public static void SetBusAnalyzer(string busName, bool sw)
	{
		if (sw)
		{
			CriAtomExAsr.AttachBusAnalyzer(busName, 50, 1000);
		}
		else
		{
			CriAtomExAsr.DetachBusAnalyzer(busName);
		}
	}

	public static void SetBusAnalyzer(bool sw)
	{
		if (sw)
		{
			CriAtomExAsr.AttachBusAnalyzer(50, 1000);
		}
		else
		{
			CriAtomExAsr.DetachBusAnalyzer();
		}
	}

	public static CriAtomExAsr.BusAnalyzerInfo GetBusAnalyzerInfo(string busName)
	{
		CriAtomExAsr.BusAnalyzerInfo info;
		CriAtomExAsr.GetBusAnalyzerInfo(busName, out info);
		return info;
	}

	[Obsolete("Use CriAtom.GetBusAnalyzerInfo(string busName)")]
	public static CriAtomExAsr.BusAnalyzerInfo GetBusAnalyzerInfo(int busId)
	{
		CriAtomExAsr.BusAnalyzerInfo info;
		CriAtomExAsr.GetBusAnalyzerInfo(busId, out info);
		return info;
	}

	public void Setup()
	{
		if (instance != null && instance != this)
		{
			GameObject obj = instance.gameObject;
			instance.Shutdown();
			CriAtomEx.UnregisterAcf();
			UnityEngine.Object.Destroy(obj);
		}
		instance = this;
		CriAtomPlugin.InitializeLibrary();
		if (!string.IsNullOrEmpty(acfFile))
		{
			string acfPath = Path.Combine(CriWare.streamingAssetsPath, acfFile);
			CriAtomEx.RegisterAcf(null, acfPath);
		}
		if (!string.IsNullOrEmpty(dspBusSetting))
		{
			AttachDspBusSetting(dspBusSetting);
		}
		CriAtomCueSheet[] array = cueSheets;
		foreach (CriAtomCueSheet criAtomCueSheet in array)
		{
			criAtomCueSheet.acb = LoadAcbFile(null, criAtomCueSheet.acbFile, criAtomCueSheet.awbFile);
		}
		if (dontDestroyOnLoad)
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	public void Shutdown()
	{
		CriAtomCueSheet[] array = cueSheets;
		foreach (CriAtomCueSheet criAtomCueSheet in array)
		{
			if (criAtomCueSheet.acb != null)
			{
				criAtomCueSheet.acb.Dispose();
				criAtomCueSheet.acb = null;
			}
		}
		CriAtomPlugin.FinalizeLibrary();
		if (instance == this)
		{
			instance = null;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if (!(instance != null) || !(instance != this))
		{
			return;
		}
		if (instance.acfFile != acfFile)
		{
			GameObject obj = instance.gameObject;
			instance.Shutdown();
			CriAtomEx.UnregisterAcf();
			UnityEngine.Object.Destroy(obj);
			return;
		}
		if (instance.dspBusSetting != dspBusSetting)
		{
			AttachDspBusSetting(dspBusSetting);
		}
		instance.MargeCueSheet(cueSheets, dontRemoveExistsCueSheet);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void OnEnable()
	{
		if (!(instance != null))
		{
			Setup();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (!(this != instance))
		{
			Shutdown();
		}
	}

	public override void CriInternalUpdate()
	{
		CriAtomPlugin.CRIWARE6ED0E9C8();
		CriAtomPlugin.CRIWARED81F3597();
	}

	public override void CriInternalLateUpdate()
	{
	}

	public CriAtomCueSheet GetCueSheetInternal(string name)
	{
		for (int i = 0; i < cueSheets.Length; i++)
		{
			CriAtomCueSheet criAtomCueSheet = cueSheets[i];
			if (criAtomCueSheet.name == name)
			{
				return criAtomCueSheet;
			}
		}
		return null;
	}

	public CriAtomCueSheet AddCueSheetInternal(string name, string acbFile, string awbFile, CriFsBinder binder)
	{
		CriAtomCueSheet[] array = new CriAtomCueSheet[cueSheets.Length + 1];
		cueSheets.CopyTo(array, 0);
		cueSheets = array;
		CriAtomCueSheet criAtomCueSheet = new CriAtomCueSheet();
		cueSheets[cueSheets.Length - 1] = criAtomCueSheet;
		if (string.IsNullOrEmpty(name))
		{
			criAtomCueSheet.name = Path.GetFileNameWithoutExtension(acbFile);
		}
		else
		{
			criAtomCueSheet.name = name;
		}
		criAtomCueSheet.acbFile = acbFile;
		criAtomCueSheet.awbFile = awbFile;
		return criAtomCueSheet;
	}

	public void RemoveCueSheetInternal(string name)
	{
		int num = -1;
		for (int i = 0; i < cueSheets.Length; i++)
		{
			if (name == cueSheets[i].name)
			{
				num = i;
			}
		}
		if (num >= 0)
		{
			CriAtomCueSheet criAtomCueSheet = cueSheets[num];
			if (criAtomCueSheet.acb != null)
			{
				criAtomCueSheet.acb.Dispose();
				criAtomCueSheet.acb = null;
			}
			CriAtomCueSheet[] destinationArray = new CriAtomCueSheet[cueSheets.Length - 1];
			Array.Copy(cueSheets, 0, destinationArray, 0, num);
			Array.Copy(cueSheets, num + 1, destinationArray, num, cueSheets.Length - num - 1);
			cueSheets = destinationArray;
		}
	}

	private void MargeCueSheet(CriAtomCueSheet[] newCueSheets, bool newDontRemoveExistsCueSheet)
	{
		if (!newDontRemoveExistsCueSheet)
		{
			int i = 0;
			while (i < cueSheets.Length)
			{
				if (Array.FindIndex(newCueSheets, (CriAtomCueSheet sheet) => sheet.name == cueSheets[i].name) < 0)
				{
					RemoveCueSheet(cueSheets[i].name);
				}
				else
				{
					i++;
				}
			}
		}
		foreach (CriAtomCueSheet criAtomCueSheet in newCueSheets)
		{
			if (GetCueSheetInternal(criAtomCueSheet.name) == null)
			{
				AddCueSheet(null, criAtomCueSheet.acbFile, criAtomCueSheet.awbFile);
			}
		}
	}

	private CriAtomExAcb LoadAcbFile(CriFsBinder binder, string acbFile, string awbFile)
	{
		if (string.IsNullOrEmpty(acbFile))
		{
			return null;
		}
		string text = acbFile;
		if (binder == null && CriWare.IsStreamingAssetsPath(text))
		{
			text = Path.Combine(CriWare.streamingAssetsPath, text);
		}
		string text2 = awbFile;
		if (!string.IsNullOrEmpty(text2) && binder == null && CriWare.IsStreamingAssetsPath(text2))
		{
			text2 = Path.Combine(CriWare.streamingAssetsPath, text2);
		}
		return CriAtomExAcb.LoadAcbFile(binder, text, text2);
	}

	private CriAtomExAcb LoadAcbData(byte[] acbData, CriFsBinder binder, string awbFile)
	{
		if (acbData == null)
		{
			return null;
		}
		string text = awbFile;
		if (!string.IsNullOrEmpty(text) && binder == null && CriWare.IsStreamingAssetsPath(text))
		{
			text = Path.Combine(CriWare.streamingAssetsPath, text);
		}
		return CriAtomExAcb.LoadAcbData(acbData, binder, text);
	}

	private void LoadAcbFileAsync(CriAtomCueSheet cueSheet, CriFsBinder binder, string acbFile, string awbFile, bool loadAwbOnMemory)
	{
		if (!string.IsNullOrEmpty(acbFile))
		{
			StartCoroutine(LoadAcbFileCoroutine(cueSheet, binder, acbFile, awbFile, loadAwbOnMemory));
		}
	}

	private IEnumerator LoadAcbFileCoroutine(CriAtomCueSheet cueSheet, CriFsBinder binder, string acbPath, string awbPath, bool loadAwbOnMemory)
	{
		cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Loading;
		if (binder == null && CriWare.IsStreamingAssetsPath(acbPath))
		{
			acbPath = Path.Combine(CriWare.streamingAssetsPath, acbPath);
		}
		if (!string.IsNullOrEmpty(awbPath) && binder == null && CriWare.IsStreamingAssetsPath(awbPath))
		{
			awbPath = Path.Combine(CriWare.streamingAssetsPath, awbPath);
		}
		while (acfIsLoading)
		{
			yield return null;
		}
		using (CriAtomExAcbLoader asyncLoader = CriAtomExAcbLoader.LoadAcbFileAsync(binder, acbPath, awbPath, loadAwbOnMemory))
		{
			if (asyncLoader == null)
			{
				cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Error;
				yield break;
			}
			while (true)
			{
				switch (cueSheet.loaderStatus = asyncLoader.GetStatus())
				{
				case CriAtomExAcbLoader.Status.Error:
					break;
				case CriAtomExAcbLoader.Status.Complete:
					cueSheet.acb = asyncLoader.MoveAcb();
					break;
				default:
					yield return null;
					continue;
				}
				break;
			}
		}
	}

	private void LoadAcbDataAsync(CriAtomCueSheet cueSheet, byte[] acbData, CriFsBinder awbBinder, string awbFile, bool loadAwbOnMemory)
	{
		StartCoroutine(LoadAcbDataCoroutine(cueSheet, acbData, awbBinder, awbFile, loadAwbOnMemory));
	}

	private IEnumerator LoadAcbDataCoroutine(CriAtomCueSheet cueSheet, byte[] acbData, CriFsBinder awbBinder, string awbPath, bool loadAwbOnMemory)
	{
		cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Loading;
		if (!string.IsNullOrEmpty(awbPath) && awbBinder == null && CriWare.IsStreamingAssetsPath(awbPath))
		{
			awbPath = Path.Combine(CriWare.streamingAssetsPath, awbPath);
		}
		while (acfIsLoading)
		{
			yield return null;
		}
		using (CriAtomExAcbLoader asyncLoader = CriAtomExAcbLoader.LoadAcbDataAsync(acbData, awbBinder, awbPath, loadAwbOnMemory))
		{
			if (asyncLoader == null)
			{
				cueSheet.loaderStatus = CriAtomExAcbLoader.Status.Error;
				yield break;
			}
			while (true)
			{
				switch (cueSheet.loaderStatus = asyncLoader.GetStatus())
				{
				case CriAtomExAcbLoader.Status.Error:
					break;
				case CriAtomExAcbLoader.Status.Complete:
					cueSheet.acb = asyncLoader.MoveAcb();
					break;
				default:
					yield return null;
					continue;
				}
				break;
			}
		}
	}

	[MonoPInvokeCallback(typeof(CriAtomExSequencer.EventCbFunc))]
	public static void SequenceEventCallbackFromNative(string eventString)
	{
		if (eventUserCbFunc != null)
		{
			eventUserCbFunc(eventString);
		}
	}

	[MonoPInvokeCallback(typeof(CriAtomExBeatSync.CbFunc))]
	public static void BeatSyncCallbackFromNative(ref CriAtomExBeatSync.Info info)
	{
		if (beatsyncUserCbFunc != null)
		{
			beatsyncUserCbFunc(ref info);
		}
	}

	public static void SetEventCallback(CriAtomExSequencer.EventCbFunc func, string separator)
	{
		IntPtr cbfunc = IntPtr.Zero;
		eventUserCbFunc = func;
		if (func != null)
		{
			cbfunc = Marshal.GetFunctionPointerForDelegate<CriAtomExSequencer.EventCbFunc>(SequenceEventCallbackFromNative);
		}
		CriAtomPlugin.CRIWAREB7275AD5(cbfunc, separator);
	}

	public static void SetBeatSyncCallback(CriAtomExBeatSync.CbFunc func)
	{
		IntPtr cbfunc = IntPtr.Zero;
		beatsyncUserCbFunc = func;
		if (func != null)
		{
			cbfunc = Marshal.GetFunctionPointerForDelegate<CriAtomExBeatSync.CbFunc>(BeatSyncCallbackFromNative);
		}
		CriAtomPlugin.CRIWARE488451A3(cbfunc);
	}
}
