using System;
using System.Reflection;
using System.Runtime.InteropServices;
using CriMana.Detail;
using UnityEngine;
using UnityEngine.Rendering;

public class CriManaPlugin
{
	private static int initializationCount = 0;

	private static bool isConfigured = false;

	private static bool enabledMultithreadedRendering = false;

	public static int renderingEventOffset = 1129775104;

	public static bool isInitialized
	{
		get
		{
			return initializationCount > 0;
		}
	}

	public static bool isMultithreadedRenderingEnabled
	{
		get
		{
			return enabledMultithreadedRendering;
		}
	}

	public static void SetConfigParameters(bool graphicsMultiThreaded, int num_decoders, int max_num_of_entries)
	{
		GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
		enabledMultithreadedRendering = graphicsMultiThreaded;
		CriWare.criWareUnity_SetRenderingEventOffsetForMana(renderingEventOffset);
		CRIWAREBBD8C621((int)graphicsDeviceType, enabledMultithreadedRendering, num_decoders, max_num_of_entries);
		isConfigured = true;
	}

	private static void SetupVp9()
	{
		Type type = Type.GetType("CriManaVp9");
		if (type == null)
		{
			return;
		}
		MethodInfo method = type.GetMethod("SupportCurrentPlatform");
		if (method == null)
		{
			Debug.LogError("[CRIWARE] ERROR: CriManaVp9.SupportCurrentPlatform method is not found.");
			return;
		}
		if (!(bool)method.Invoke(null, null))
		{
			Debug.LogError("[CRIWARE] ERROR: current platform is not supported VP9.");
			return;
		}
		MethodInfo method2 = type.GetMethod("SetupVp9Decoder");
		if (method2 == null)
		{
			Debug.LogError("[CRIWARE] ERROR: CriManaVp9.SetupVp9Decoder method is not found.");
		}
		else
		{
			method2.Invoke(null, null);
		}
	}

	[Obsolete("Use CriWareVITA.EnableH264Playback and CriWareVITA.SetH264DecoderMaxSize instead.")]
	public static void SetConfigAdditonalParameters_VITA(bool use_h264_playback, int width, int height)
	{
	}

	public static void SetConfigAdditonalParameters_PC(bool use_h264_playback)
	{
		CRIWAREA28E36F5(use_h264_playback);
	}

	public static void SetConfigAdditonalParameters_ANDROID(bool use_h264_playback)
	{
	}

	public static void SetConfigAdditonalParameters_WEBGL(string webworkerPath, uint heapSize)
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
				Debug.Log("[CRIWARE] Mana initialization parameters are not configured. Initializes Mana by default parameters.");
			}
			CriFsPlugin.InitializeLibrary();
			CriAtomPlugin.InitializeLibrary();
			SetupVp9();
			CRIWAREA52DC80F();
			AutoResisterRendererResourceFactories.InvokeAutoRegister();
		}
	}

	public static bool IsLibraryInitialized()
	{
		return CRIWAREBB847967();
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
			CriDisposableObjectManager.CallOnModuleFinalization(CriDisposableObjectManager.ModuleType.Mana);
			CRIWARE3466830B();
			RendererResourceFactory.DisposeAllFactories();
			CriAtomPlugin.FinalizeLibrary();
			CriFsPlugin.FinalizeLibrary();
		}
	}

	public static void SetDecodeThreadPriorityAndroidExperimental(int prio)
	{
	}

	public static bool ShouldSampleRed(GraphicsDeviceType type, IntPtr tex_ptr)
	{
		return false;
	}

	public static void Lock()
	{
		CRIWARE1A8362EB();
	}

	public static void Unlock()
	{
		CRIWARE1AFDC46B();
	}

	[DllImport("cri_ware_unity")]
	private static extern void CRIWAREBBD8C621(int graphics_api, bool graphics_multi_threaded, int num_decoders, int num_of_max_entries);

	[DllImport("cri_ware_unity")]
	private static extern void CRIWAREA52DC80F();

	[DllImport("cri_ware_unity")]
	public static extern bool CRIWAREBB847967();

	[DllImport("cri_ware_unity")]
	private static extern void CRIWARE3466830B();

	[DllImport("cri_ware_unity")]
	public static extern void CRIWARED125A570(bool flag);

	[DllImport("cri_ware_unity")]
	public static extern void CRIWARE1A8362EB();

	[DllImport("cri_ware_unity")]
	public static extern void CRIWARE1AFDC46B();

	[DllImport("cri_ware_unity")]
	public static extern void criMana_UseStreamerManager(bool flag);

	[DllImport("cri_ware_unity")]
	public static extern bool criMana_IsStreamerManagerUsed();

	[DllImport("cri_ware_unity")]
	public static extern uint CRIWARE49F2A268();

	[DllImport("cri_ware_unity")]
	public static extern void CRIWAREA28E36F5(bool enable);
}
