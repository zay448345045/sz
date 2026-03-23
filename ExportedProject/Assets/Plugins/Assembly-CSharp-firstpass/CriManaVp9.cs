using System;
using System.Runtime.InteropServices;

public static class CriManaVp9
{
	private const string scriptVersionString = "1.00.02";

	private const int scriptVersionNumber = 16777728;

	public const string cri_mana_vp9_name = "cri_mana_vpx";

	public static bool SupportCurrentPlatform()
	{
		return true;
	}

	public static void SetupVp9Decoder()
	{
		IntPtr alloc_func = criWareUnity_GetAllocateFunc();
		IntPtr free_func = criWareUnity_GetDeallocateFunc();
		IntPtr usr_obj = criManaUnity_GetAllocatorManager();
		criVvp9_SetUserAllocator(alloc_func, free_func, usr_obj);
		IntPtr codec_if = criVvp9_GetInterface();
		IntPtr codecalpha_if = criVvp9_GetAlphaInterface();
		criMvPly_AttachCodecInterface(9, codec_if, codecalpha_if);
	}

	[DllImport("cri_ware_unity")]
	private static extern IntPtr criWareUnity_GetAllocateFunc();

	[DllImport("cri_ware_unity")]
	private static extern IntPtr criWareUnity_GetDeallocateFunc();

	[DllImport("cri_ware_unity")]
	private static extern IntPtr criManaUnity_GetAllocatorManager();

	[DllImport("cri_ware_unity")]
	private static extern void criMvPly_AttachCodecInterface(int codec_type, IntPtr codec_if, IntPtr codecalpha_if);

	[DllImport("cri_mana_vpx")]
	private static extern void criVvp9_SetUserAllocator(IntPtr alloc_func, IntPtr free_func, IntPtr usr_obj);

	[DllImport("cri_mana_vpx")]
	private static extern IntPtr criVvp9_GetInterface();

	[DllImport("cri_mana_vpx")]
	private static extern IntPtr criVvp9_GetAlphaInterface();
}
