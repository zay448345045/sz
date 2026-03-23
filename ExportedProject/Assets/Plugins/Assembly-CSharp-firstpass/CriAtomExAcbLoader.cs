using System;
using System.Runtime.InteropServices;

public class CriAtomExAcbLoader : CriDisposable
{
	public enum Status
	{
		Stop = 0,
		Loading = 1,
		Complete = 2,
		Error = 3
	}

	private struct LoaderConfig
	{
		public bool shouldLoadAwbOnMemory;
	}

	private IntPtr handle = IntPtr.Zero;

	private byte[] data;

	public static CriAtomExAcbLoader LoadAcbFileAsync(CriFsBinder binder, string acbPath, string awbPath, bool loadAwbOnMemory = false)
	{
		if (!CriWare.CheckBinaryVersionCompatibility())
		{
			return null;
		}
		IntPtr intPtr = ((binder != null) ? binder.nativeHandle : IntPtr.Zero);
		LoaderConfig config = new LoaderConfig
		{
			shouldLoadAwbOnMemory = loadAwbOnMemory
		};
		IntPtr intPtr2 = criAtomExAcbLoader_Create(ref config);
		if (intPtr2 == IntPtr.Zero)
		{
			return null;
		}
		if (!criAtomExAcbLoader_LoadAcbFileAsync(intPtr2, intPtr, acbPath, intPtr, awbPath))
		{
			return null;
		}
		return new CriAtomExAcbLoader(intPtr2, null);
	}

	public static CriAtomExAcbLoader LoadAcbDataAsync(byte[] acbData, CriFsBinder awbBinder, string awbPath, bool loadAwbOnMemory = false)
	{
		if (!CriWare.CheckBinaryVersionCompatibility())
		{
			return null;
		}
		IntPtr awb_binder = ((awbBinder != null) ? awbBinder.nativeHandle : IntPtr.Zero);
		LoaderConfig config = new LoaderConfig
		{
			shouldLoadAwbOnMemory = loadAwbOnMemory
		};
		IntPtr intPtr = criAtomExAcbLoader_Create(ref config);
		if (intPtr == IntPtr.Zero)
		{
			return null;
		}
		if (!criAtomExAcbLoader_LoadAcbDataAsync(intPtr, acbData, acbData.Length, awb_binder, awbPath))
		{
			return null;
		}
		return new CriAtomExAcbLoader(intPtr, acbData);
	}

	public Status GetStatus()
	{
		return criAtomExAcbLoader_GetStatus(handle);
	}

	public CriAtomExAcb MoveAcb()
	{
		IntPtr intPtr = criAtomExAcbLoader_MoveAcbHandle(handle);
		if (intPtr != IntPtr.Zero)
		{
			CriAtomExAcb result = new CriAtomExAcb(intPtr, data);
			data = null;
			return result;
		}
		return null;
	}

	public override void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		CriDisposableObjectManager.Unregister(this);
		if (handle != IntPtr.Zero)
		{
			criAtomExAcbLoader_Destroy(handle);
			handle = IntPtr.Zero;
		}
		if (disposing)
		{
			data = null;
		}
	}

	private CriAtomExAcbLoader(IntPtr handle, byte[] data)
	{
		this.handle = handle;
		this.data = data;
		CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
	}

	~CriAtomExAcbLoader()
	{
		Dispose(false);
	}

	[DllImport("cri_ware_unity")]
	private static extern IntPtr criAtomExAcbLoader_Create([In] ref LoaderConfig config);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomExAcbLoader_Destroy(IntPtr acb_loader);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcbLoader_LoadAcbFileAsync(IntPtr acb_loader, IntPtr acb_binder, string acb_path, IntPtr awb_binder, string awb_path);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcbLoader_LoadAcbDataAsync(IntPtr acb_loader, byte[] acb_data, int acb_size, IntPtr awb_binder, string awb_path);

	[DllImport("cri_ware_unity")]
	private static extern Status criAtomExAcbLoader_GetStatus(IntPtr acb_loader);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomExAcbLoader_WaitForCompletion(IntPtr acb_loader);

	[DllImport("cri_ware_unity")]
	private static extern IntPtr criAtomExAcbLoader_MoveAcbHandle(IntPtr acb_loader);
}
