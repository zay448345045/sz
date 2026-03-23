using System;
using System.IO;
using System.Runtime.InteropServices;
using AOT;

public static class CriWareDecrypter
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate ulong CallbackFromNativeDelegate(IntPtr ptr1);

	private static ulong temporalStorage;

	public static bool Initialize(CriWareDecrypterConfig config)
	{
		return Initialize(config.key, config.authenticationFile, config.enableAtomDecryption, config.enableManaDecryption);
	}

	public static bool Initialize(string key, string authenticationFile, bool enableAtomDecryption, bool enableManaDecryption)
	{
		if (!CriFsPlugin.IsLibraryInitialized())
		{
			return false;
		}
		if (!CriWare.CheckBinaryVersionCompatibility())
		{
			return false;
		}
		ulong num = ((key.Length == 0) ? 0 : Convert.ToUInt64(key));
		string text = authenticationFile;
		if (CriWare.IsStreamingAssetsPath(text))
		{
			text = Path.Combine(CriWare.streamingAssetsPath, text);
		}
		temporalStorage = num ^ 0xD47EB533AEF7E5L;
		CRIWARE3A537A62(enableAtomDecryption, enableManaDecryption, CallbackFromNative, IntPtr.Zero);
		temporalStorage = 0uL;
		return true;
	}

	[MonoPInvokeCallback(typeof(CallbackFromNativeDelegate))]
	private static ulong CallbackFromNative(IntPtr ptr1)
	{
		return temporalStorage;
	}

	[DllImport("cri_ware_unity")]
	public static extern int CRIWARE3A537A62(bool enable_atom_decryption, bool enable_mana_decryption, CallbackFromNativeDelegate func, IntPtr obj);
}
