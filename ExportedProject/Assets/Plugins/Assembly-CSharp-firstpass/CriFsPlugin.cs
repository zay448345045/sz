using System.Runtime.InteropServices;
using UnityEngine;

public static class CriFsPlugin
{
	private static int initializationCount = 0;

	private static bool isConfigured = false;

	public static int defaultInstallBufferSize = 4194304;

	public static int installBufferSize = defaultInstallBufferSize;

	public static bool isInitialized
	{
		get
		{
			return initializationCount > 0;
		}
	}

	public static void SetConfigParameters(int num_loaders, int num_binders, int num_installers, int argInstallBufferSize, int max_path, bool minimize_file_descriptor_usage, bool enable_crc_check)
	{
		CRIWAREB37DBD37(num_loaders, num_binders, num_installers, max_path, minimize_file_descriptor_usage, enable_crc_check);
		installBufferSize = argInstallBufferSize;
		isConfigured = true;
	}

	public static void SetConfigAdditionalParameters_ANDROID(int device_read_bps)
	{
	}

	public static void SetMemoryFileSystemThreadPriorityExperimentalAndroid(int prio)
	{
	}

	public static void SetDataDecompressionThreadPriorityExperimentalAndroid(int prio)
	{
	}

	public static void InitializeLibrary()
	{
		initializationCount++;
		if (initializationCount == 1)
		{
			if (IsLibraryInitialized())
			{
				FinalizeLibrary();
				initializationCount = 1;
			}
			if (!isConfigured)
			{
				Debug.Log("[CRIWARE] FileSystem initialization parameters are not configured. Initializes FileSystem by default parameters.");
			}
			CRIWARE5607FE7A();
		}
	}

	public static bool IsLibraryInitialized()
	{
		return CRIWAREB2EB8B5F();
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
			CriFsServer.DestroyInstance();
			installBufferSize = defaultInstallBufferSize;
			CriDisposableObjectManager.CallOnModuleFinalization(CriDisposableObjectManager.ModuleType.Fs);
			CRIWARE1692E4D8();
		}
	}

	[DllImport("cri_ware_unity")]
	private static extern void CRIWAREB37DBD37(int num_loaders, int num_binders, int num_installers, int max_path, bool minimize_file_descriptor_usage, bool enable_crc_check);

	[DllImport("cri_ware_unity")]
	private static extern void CRIWARE5607FE7A();

	[DllImport("cri_ware_unity")]
	public static extern bool CRIWAREB2EB8B5F();

	[DllImport("cri_ware_unity")]
	private static extern void CRIWARE1692E4D8();

	[DllImport("cri_ware_unity")]
	public static extern uint CRIWARE48587738();

	[DllImport("cri_ware_unity")]
	public static extern uint criFsLoader_GetRetryCount();

	[DllImport("cri_ware_unity")]
	public static extern int criFs_GetNumBinds(ref int cur, ref int max, ref int limit);

	[DllImport("cri_ware_unity")]
	public static extern int criFs_GetNumUsedLoaders(ref int cur, ref int max, ref int limit);

	[DllImport("cri_ware_unity")]
	public static extern int criFs_GetNumUsedInstallers(ref int cur, ref int max, ref int limit);
}
