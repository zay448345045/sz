using System;
using System.Runtime.InteropServices;
using AOT;
using UnityEngine;

[AddComponentMenu("CRIWARE/Error Handler")]
public class CriWareErrorHandler : CriMonoBehaviour
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate void ErrorCallbackFunc(string errmsg);

	public bool enableDebugPrintOnTerminal;

	public bool enableForceCrashOnError;

	public bool dontDestroyOnLoad = true;

	private static int initializationCount;

	public static string errorMessage { get; set; }

	protected override void Awake()
	{
		initializationCount++;
		if (initializationCount != 1)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		base.Awake();
		CRIWARE9E7A5F99();
		CRIWAREE3C232C9(enableForceCrashOnError);
		CRIWARE6872EBF9(enableDebugPrintOnTerminal);
		criWareUnity_SetErrorCallback(ErrorCallbackFromNative);
		if (dontDestroyOnLoad)
		{
			UnityEngine.Object.DontDestroyOnLoad(base.transform.gameObject);
		}
	}

	private void OnEnable()
	{
		criWareUnity_SetErrorCallback(ErrorCallbackFromNative);
	}

	private void OnDisable()
	{
		criWareUnity_SetErrorCallback(null);
	}

	private void Start()
	{
	}

	public override void CriInternalUpdate()
	{
		OutputErrorMessage();
	}

	public override void CriInternalLateUpdate()
	{
	}

	protected override void OnDestroy()
	{
		initializationCount--;
		if (initializationCount == 0)
		{
			base.OnDestroy();
			criWareUnity_SetErrorCallback(null);
			CRIWAREA00567D1();
		}
	}

	private static void OutputErrorMessage()
	{
		IntPtr intPtr = CRIWAREAA6E64CF();
		if (!(intPtr == IntPtr.Zero))
		{
			string text = Marshal.PtrToStringAnsi(intPtr);
			if (text != string.Empty)
			{
				OutputLog(text);
				CRIWARE24B8FE60();
			}
			if (errorMessage == null)
			{
				errorMessage = text.Substring(0);
			}
		}
	}

	private static void OutputLog(string errmsg)
	{
		if (errmsg != null)
		{
			if (errmsg.StartsWith("E"))
			{
				Debug.LogError("[CRIWARE] Error:" + errmsg);
			}
			else if (errmsg.StartsWith("W"))
			{
				Debug.LogWarning("[CRIWARE] Warning:" + errmsg);
			}
			else
			{
				Debug.Log("[CRIWARE]" + errmsg);
			}
		}
	}

	[MonoPInvokeCallback(typeof(ErrorCallbackFunc))]
	private static void ErrorCallbackFromNative(string errmsg)
	{
		OutputLog(errmsg);
	}

	[DllImport("cri_ware_unity")]
	private static extern void CRIWARE9E7A5F99();

	[DllImport("cri_ware_unity")]
	private static extern void CRIWAREA00567D1();

	[DllImport("cri_ware_unity")]
	private static extern IntPtr CRIWAREAA6E64CF();

	[DllImport("cri_ware_unity")]
	private static extern void CRIWARE24B8FE60();

	[DllImport("cri_ware_unity")]
	private static extern void CRIWARE6872EBF9(bool sw);

	[DllImport("cri_ware_unity")]
	private static extern void CRIWAREE3C232C9(bool sw);

	[DllImport("cri_ware_unity")]
	private static extern void criWareUnity_SetErrorCallback(ErrorCallbackFunc callback);
}
