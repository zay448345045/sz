using UnityEngine;

public class TrialInfo : MonoBehaviour
{
	private Animator _anim;

	private bool _isView;

	public void Initialize()
	{
		base.gameObject.SetActive(false);
		_anim = base.gameObject.GetComponent<Animator>();
	}

	public void FadeIn()
	{
		if (!_isView)
		{
			base.gameObject.SetActive(true);
			_anim.Play("In");
			_isView = true;
		}
	}

	public void FadeOut()
	{
		if (_isView)
		{
			_anim.Play("Out");
			_isView = false;
		}
	}
}
