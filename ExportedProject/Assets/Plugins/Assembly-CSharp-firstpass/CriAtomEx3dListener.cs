using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class CriAtomEx3dListener : CriDisposable
{
	public struct Config
	{
		public int reserved;
	}

	private struct CriAtomExVector
	{
		public float x;

		public float y;

		public float z;
	}

	private IntPtr handle = IntPtr.Zero;

	public IntPtr nativeHandle
	{
		get
		{
			return handle;
		}
	}

	public CriAtomEx3dListener()
	{
		Config config = default(Config);
		handle = criAtomEx3dListener_Create(ref config, IntPtr.Zero, 0);
		CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Atom);
	}

	public override void Dispose()
	{
		Dispose(true);
	}

	private void Dispose(bool disposing)
	{
		CriDisposableObjectManager.Unregister(this);
		if (handle != IntPtr.Zero)
		{
			criAtomEx3dListener_Destroy(handle);
			handle = IntPtr.Zero;
		}
		if (disposing)
		{
			GC.SuppressFinalize(this);
		}
	}

	public void Update()
	{
		criAtomEx3dListener_Update(handle);
	}

	public void ResetParameters()
	{
		criAtomEx3dListener_ResetParameters(handle);
	}

	public void SetPosition(float x, float y, float z)
	{
		CriAtomExVector position = default(CriAtomExVector);
		position.x = x;
		position.y = y;
		position.z = z;
		criAtomEx3dListener_SetPosition(handle, ref position);
	}

	public void SetVelocity(float x, float y, float z)
	{
		CriAtomExVector velocity = default(CriAtomExVector);
		velocity.x = x;
		velocity.y = y;
		velocity.z = z;
		criAtomEx3dListener_SetVelocity(handle, ref velocity);
	}

	public void SetOrientation(float fx, float fy, float fz, float ux, float uy, float uz)
	{
		CriAtomExVector front = default(CriAtomExVector);
		front.x = fx;
		front.y = fy;
		front.z = fz;
		CriAtomExVector top = default(CriAtomExVector);
		top.x = ux;
		top.y = uy;
		top.z = uz;
		criAtomEx3dListener_SetOrientation(handle, ref front, ref top);
	}

	[Obsolete("Use SetDopplerMultiplier instead")]
	public void SetDistanceFactor(float distanceFactor)
	{
		if (distanceFactor < 0f)
		{
			Debug.LogError("[CRIWARE] Invalid value for distanceFactor. Value >= 0f required.");
		}
		else if (distanceFactor == 0f)
		{
			criAtomEx3dListener_SetDopplerMultiplier(handle, 0f);
		}
		else
		{
			criAtomEx3dListener_SetDopplerMultiplier(handle, 1f / distanceFactor);
		}
	}

	public void SetDopplerMultiplier(float dopplerMultiplier)
	{
		if (dopplerMultiplier < 0f)
		{
			Debug.LogError("[CRIWARE] Invalid value for dopplerMultiplier. Value >= 0f required.");
		}
		else
		{
			criAtomEx3dListener_SetDopplerMultiplier(handle, dopplerMultiplier);
		}
	}

	public void SetFocusPoint(float x, float y, float z)
	{
		CriAtomExVector focus_point = default(CriAtomExVector);
		focus_point.x = x;
		focus_point.y = y;
		focus_point.z = z;
		criAtomEx3dListener_SetFocusPoint(handle, ref focus_point);
	}

	public void SetDistanceFocusLevel(float distanceFocusLevel)
	{
		criAtomEx3dListener_SetDistanceFocusLevel(handle, distanceFocusLevel);
	}

	public void SetDirectionFocusLevel(float directionFocusLevel)
	{
		criAtomEx3dListener_SetDirectionFocusLevel(handle, directionFocusLevel);
	}

	~CriAtomEx3dListener()
	{
		Dispose(false);
	}

	[DllImport("cri_ware_unity")]
	private static extern IntPtr criAtomEx3dListener_Create(ref Config config, IntPtr work, int work_size);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dListener_Destroy(IntPtr ex_3d_listener);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dListener_Update(IntPtr ex_3d_listener);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dListener_ResetParameters(IntPtr ex_3d_listener);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dListener_SetPosition(IntPtr ex_3d_listener, ref CriAtomExVector position);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dListener_SetVelocity(IntPtr ex_3d_listener, ref CriAtomExVector velocity);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dListener_SetOrientation(IntPtr ex_3d_listener, ref CriAtomExVector front, ref CriAtomExVector top);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dListener_SetDistanceFactor(IntPtr ex_3d_listener, float distance_factor);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dListener_SetDopplerMultiplier(IntPtr ex_3d_listener, float doppler_multiplier);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dListener_SetFocusPoint(IntPtr ex_3d_listener, ref CriAtomExVector focus_point);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dListener_SetDistanceFocusLevel(IntPtr ex_3d_listener, float distance_focus_level);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dListener_SetDirectionFocusLevel(IntPtr ex_3d_listener, float direction_focus_level);
}
