using UnityEngine;

public class SubBGController : MonoBehaviour
{
	[SerializeField]
	private GameObject _bgAnim;

	[SerializeField]
	private GameObject _bgSprite;

	private bool isAnimOn;

	public void Initialize(int monitorIndex, bool isActive)
	{
		isAnimOn = true;
	}

	public void SetViewAnimBG()
	{
		if (!isAnimOn)
		{
			_bgAnim.SetActive(true);
			_bgSprite.SetActive(false);
			isAnimOn = true;
		}
	}

	public void SetHideAnimBG()
	{
		if (isAnimOn)
		{
			_bgAnim.SetActive(false);
			_bgSprite.SetActive(true);
			isAnimOn = false;
		}
	}
}
