using UnityEngine;

public class BGController : MonoBehaviour
{
	[SerializeField]
	private Canvas _bgCanvas;

	[SerializeField]
	private Animator _bpmAnim;

	public void Awake()
	{
		SetSorting(true, "BackGround");
	}

	public Canvas GetBGCanvas()
	{
		return _bgCanvas;
	}

	public Animator GetBPMAnim()
	{
		return _bpmAnim;
	}

	public void SetSorting(bool overrideSorting, string sortingLayerName = "Default", int sortingOrder = 0)
	{
		if (!(_bgCanvas == null))
		{
			_bgCanvas.overrideSorting = overrideSorting;
			_bgCanvas.sortingLayerName = sortingLayerName;
			_bgCanvas.sortingOrder = sortingOrder;
		}
	}
}
