using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class CriAtomEx3dSource : CriDisposable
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

	public CriAtomEx3dSource()
	{
		Config config = default(Config);
		handle = criAtomEx3dSource_Create(ref config, IntPtr.Zero, 0);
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
			criAtomEx3dSource_Destroy(handle);
			handle = IntPtr.Zero;
		}
		if (disposing)
		{
			GC.SuppressFinalize(this);
		}
	}

	public void Update()
	{
		criAtomEx3dSource_Update(handle);
	}

	public void ResetParameters()
	{
		criAtomEx3dSource_ResetParameters(handle);
	}

	public void SetPosition(float x, float y, float z)
	{
		CriAtomExVector position = default(CriAtomExVector);
		position.x = x;
		position.y = y;
		position.z = z;
		criAtomEx3dSource_SetPosition(handle, ref position);
	}

	public void SetVelocity(float x, float y, float z)
	{
		CriAtomExVector velocity = default(CriAtomExVector);
		velocity.x = x;
		velocity.y = y;
		velocity.z = z;
		criAtomEx3dSource_SetVelocity(handle, ref velocity);
	}

	public void SetOrientation(Vector3 front, Vector3 top)
	{
		CriAtomExVector front2 = default(CriAtomExVector);
		front2.x = front.x;
		front2.y = front.y;
		front2.z = front.z;
		CriAtomExVector top2 = default(CriAtomExVector);
		top2.x = top.x;
		top2.y = top.y;
		top2.z = top.z;
		criAtomEx3dSource_SetOrientation(handle, ref front2, ref top2);
	}

	public void SetConeOrientation(float x, float y, float z)
	{
		CriAtomExVector cone_orient = default(CriAtomExVector);
		cone_orient.x = x;
		cone_orient.y = y;
		cone_orient.z = z;
		criAtomEx3dSource_SetConeOrientation(handle, ref cone_orient);
	}

	public void SetConeParameter(float insideAngle, float outsideAngle, float outsideVolume)
	{
		criAtomEx3dSource_SetConeParameter(handle, insideAngle, outsideAngle, outsideVolume);
	}

	public void SetMinMaxDistance(float minDistance, float maxDistance)
	{
		criAtomEx3dSource_SetMinMaxAttenuationDistance(handle, minDistance, maxDistance);
	}

	public void SetInteriorPanField(float sourceRadius, float interiorDistance)
	{
		criAtomEx3dSource_SetInteriorPanField(handle, sourceRadius, interiorDistance);
	}

	public void SetDopplerFactor(float dopplerFactor)
	{
		criAtomEx3dSource_SetDopplerFactor(handle, dopplerFactor);
	}

	public void SetVolume(float volume)
	{
		criAtomEx3dSource_SetVolume(handle, volume);
	}

	public void SetMaxAngleAisacDelta(float maxDelta)
	{
		criAtomEx3dSource_SetMaxAngleAisacDelta(handle, maxDelta);
	}

	public void SetAttenuationDistanceSetting(bool flag)
	{
		criAtomEx3dSource_SetAttenuationDistanceSetting(handle, flag);
	}

	public bool GetAttenuationDistanceSetting()
	{
		return criAtomEx3dSource_GetAttenuationDistanceSetting(handle);
	}

	~CriAtomEx3dSource()
	{
		Dispose(false);
	}

	[DllImport("cri_ware_unity")]
	private static extern IntPtr criAtomEx3dSource_Create(ref Config config, IntPtr work, int work_size);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_Destroy(IntPtr ex_3d_source);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_Update(IntPtr ex_3d_source);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_ResetParameters(IntPtr ex_3d_source);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_SetPosition(IntPtr ex_3d_source, ref CriAtomExVector position);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_SetVelocity(IntPtr ex_3d_source, ref CriAtomExVector velocity);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_SetOrientation(IntPtr ex_3d_source, ref CriAtomExVector front, ref CriAtomExVector top);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_SetConeOrientation(IntPtr ex_3d_source, ref CriAtomExVector cone_orient);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_SetConeParameter(IntPtr ex_3d_source, float inside_angle, float outside_angle, float outside_volume);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_SetMinMaxAttenuationDistance(IntPtr ex_3d_source, float min_distance, float max_distance);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_SetInteriorPanField(IntPtr ex_3d_source, float source_radius, float interior_distance);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_SetDopplerFactor(IntPtr ex_3d_source, float doppler_factor);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_SetVolume(IntPtr ex_3d_source, float volume);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_SetMaxAngleAisacDelta(IntPtr ex_3d_source, float max_delta);

	[DllImport("cri_ware_unity")]
	private static extern void criAtomEx3dSource_SetAttenuationDistanceSetting(IntPtr ex_3d_source, bool flag);

	[DllImport("cri_ware_unity")]
	private static extern bool criAtomEx3dSource_GetAttenuationDistanceSetting(IntPtr ex_3d_source);
}
