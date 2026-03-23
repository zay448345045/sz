using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("CRIWARE/CriManaMovieControllerForUI")]
public class CriManaMovieControllerForUI : CriManaMovieMaterial
{
	public Graphic target;

	public bool useOriginalMaterial;

	private Material originalMaterial;

	protected override void Start()
	{
		base.Start();
		if (target == null)
		{
			target = base.gameObject.GetComponent<Graphic>();
		}
		if (target == null)
		{
			Debug.LogError("[CRIWARE] Missing render target for the Mana Controller component: Please add a renderer to the GameObject or specify the target manually.");
			Object.Destroy(this);
			return;
		}
		originalMaterial = target.materialForRendering;
		if (!useOriginalMaterial)
		{
			target.enabled = false;
		}
	}

	public override void CriInternalUpdate()
	{
		base.CriInternalUpdate();
		if (renderMode == RenderMode.OnVisibility && !base.HaveRendererOwner && target != null && target.IsActive())
		{
			base.player.OnWillRenderObject(this);
		}
	}

	protected override void OnDestroy()
	{
		if (target != null)
		{
			target.material = originalMaterial;
			if (!useOriginalMaterial)
			{
				target.enabled = false;
			}
		}
		originalMaterial = null;
		base.OnDestroy();
	}

	protected override void OnMaterialAvailableChanged()
	{
		if (base.isMaterialAvailable)
		{
			target.material = base.material;
			target.enabled = true;
			return;
		}
		target.material = originalMaterial;
		if (!useOriginalMaterial)
		{
			target.enabled = false;
		}
	}
}
