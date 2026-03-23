using UnityEngine;

[AddComponentMenu("CRIWARE/CRI Atom Listener")]
public class CriAtomListener : CriMonoBehaviour
{
	public bool activateListenerOnEnable;

	private Vector3 lastPosition;

	public static CriAtomListener activeListener { get; private set; }

	public static CriAtomEx3dListener sharedNativeListener { get; private set; }

	public static void CreateSharedNativeListener()
	{
		if (sharedNativeListener == null)
		{
			sharedNativeListener = new CriAtomEx3dListener();
		}
	}

	public static void DestroySharedNativeListener()
	{
		if (sharedNativeListener != null)
		{
			sharedNativeListener.Dispose();
			sharedNativeListener = null;
		}
	}

	private void OnEnable()
	{
		if (activeListener == null || activateListenerOnEnable)
		{
			ActivateListener();
		}
	}

	private void OnDisable()
	{
		if (activeListener == this)
		{
			if (sharedNativeListener != null)
			{
				sharedNativeListener.ResetParameters();
				sharedNativeListener.Update();
			}
			activeListener = null;
		}
	}

	public override void CriInternalUpdate()
	{
	}

	public override void CriInternalLateUpdate()
	{
		if (!(activeListener != this))
		{
			Vector3 position = base.transform.position;
			Vector3 vector = (position - lastPosition) / Time.deltaTime;
			Vector3 forward = base.transform.forward;
			Vector3 up = base.transform.up;
			lastPosition = position;
			if (sharedNativeListener != null)
			{
				sharedNativeListener.SetPosition(position.x, position.y, position.z);
				sharedNativeListener.SetVelocity(vector.x, vector.y, vector.z);
				sharedNativeListener.SetOrientation(forward.x, forward.y, forward.z, up.x, up.y, up.z);
				sharedNativeListener.Update();
			}
		}
	}

	public void ActivateListener()
	{
		activeListener = this;
		Vector3 position = base.transform.position;
		Vector3 forward = base.transform.forward;
		Vector3 up = base.transform.up;
		lastPosition = position;
		if (sharedNativeListener != null)
		{
			sharedNativeListener.SetPosition(position.x, position.y, position.z);
			sharedNativeListener.SetVelocity(0f, 0f, 0f);
			sharedNativeListener.SetOrientation(forward.x, forward.y, forward.z, up.x, up.y, up.z);
			sharedNativeListener.Update();
		}
	}
}
