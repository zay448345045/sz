using UI;
using UnityEngine;
using UnityEngine.UI;

public class AwakeIcon : MonoBehaviour
{
	[SerializeField]
	private MultipleImage _baseImage;

	[SerializeField]
	[Header("星")]
	private Image _starObject;

	[SerializeField]
	private Animator _animator;

	[SerializeField]
	[Header("キャラセット用")]
	private InstantiateGenerator _starEffectGenerator;

	[SerializeField]
	private bool _isCharaSelectCenterChain;

	[SerializeField]
	[Header("覚醒星")]
	private Sprite _awakeingStarSprite;

	[SerializeField]
	[Header("カンスト星")]
	private Sprite _counterStopStarSprite;

	private bool _isStarActive;

	private Animator _starEffectAnimator;

	public void Prepare(int awakeNum, bool isActive)
	{
		if (_starEffectGenerator != null && _starEffectAnimator == null)
		{
			_starEffectAnimator = _starEffectGenerator.Instantiate<Animator>();
			Animator starEffectAnimator = _starEffectAnimator;
			if ((object)starEffectAnimator != null)
			{
				starEffectAnimator.gameObject.SetActive(false);
			}
		}
		Animator starEffectAnimator2 = _starEffectAnimator;
		if ((object)starEffectAnimator2 != null)
		{
			starEffectAnimator2.gameObject.SetActive(false);
		}
		_baseImage.ChangeSprite(awakeNum);
		SetStarType(false);
		SetVisible(isActive);
	}

	public void ChangeBaseImage(int awakeNum)
	{
		_baseImage.ChangeSprite(awakeNum);
	}

	public void AwakePrepare(int awakeNum, bool isActive)
	{
		_isCharaSelectCenterChain = false;
		if (_starEffectGenerator != null && _starEffectAnimator == null)
		{
			_starEffectAnimator = _starEffectGenerator.Instantiate<Animator>();
			Animator starEffectAnimator = _starEffectAnimator;
			if ((object)starEffectAnimator != null)
			{
				starEffectAnimator.gameObject.SetActive(false);
			}
		}
		_animator = base.gameObject.GetComponent<Animator>();
		Animator starEffectAnimator2 = _starEffectAnimator;
		if ((object)starEffectAnimator2 != null)
		{
			starEffectAnimator2.gameObject.SetActive(false);
		}
		_baseImage.ChangeSprite(awakeNum);
		SetStarType(false);
		SetVisible(isActive);
		if (!isActive)
		{
			HideStar();
		}
	}

	public void SetVisible(bool isActive)
	{
		_isStarActive = isActive;
		base.gameObject.SetActive(true);
		if (_starObject != null)
		{
			_starObject.gameObject.SetActive(true);
		}
		if (_isCharaSelectCenterChain)
		{
			_baseImage.gameObject.SetActive(true);
		}
		if (!isActive && _animator != null)
		{
			_animator.Play("Idle");
			return;
		}
		if (!isActive)
		{
			base.gameObject.SetActive(isActive);
			return;
		}
		if (_starObject != null)
		{
			_starObject.gameObject.SetActive(isActive);
		}
		if (_isCharaSelectCenterChain)
		{
			_baseImage.gameObject.SetActive(isActive);
		}
		if (_isCharaSelectCenterChain)
		{
			Animator starEffectAnimator = _starEffectAnimator;
			if ((object)starEffectAnimator != null && !starEffectAnimator.gameObject.activeSelf)
			{
				_starEffectAnimator.gameObject.SetActive(true);
			}
			Animator starEffectAnimator2 = _starEffectAnimator;
			if ((object)starEffectAnimator2 != null)
			{
				starEffectAnimator2.Play(Animator.StringToHash("GetStar_Eff"));
			}
		}
	}

	public void SetStarType(bool isCounterStop)
	{
		_starObject.sprite = (isCounterStop ? _counterStopStarSprite : _awakeingStarSprite);
	}

	public void OnCenterIn()
	{
		if (!_isStarActive || _starObject == null || !_starObject.gameObject.activeSelf)
		{
			return;
		}
		Animator starEffectAnimator = _starEffectAnimator;
		if ((object)starEffectAnimator != null && !starEffectAnimator.gameObject.activeSelf)
		{
			_starEffectAnimator.gameObject.SetActive(true);
		}
		Animator starEffectAnimator2 = _starEffectAnimator;
		if ((object)starEffectAnimator2 != null)
		{
			starEffectAnimator2.Play(Animator.StringToHash("GetStar_Eff"), 0, 0f);
		}
		if (null != _animator)
		{
			Animator animator = _animator;
			if ((object)animator != null)
			{
				animator.Play(Animator.StringToHash("GetStar"), 0, 0f);
			}
		}
	}

	public void OnCenterOut()
	{
	}

	public void HideStar()
	{
		Image starObject = _starObject;
		if ((object)starObject != null)
		{
			starObject.gameObject.SetActive(false);
		}
	}

	public void AwakeStar()
	{
		Animator starEffectAnimator = _starEffectAnimator;
		if ((object)starEffectAnimator != null)
		{
			starEffectAnimator.gameObject.SetActive(true);
		}
		Animator starEffectAnimator2 = _starEffectAnimator;
		if ((object)starEffectAnimator2 != null)
		{
			starEffectAnimator2.Play(Animator.StringToHash("GetStar_Eff"), 0, 0f);
		}
		Image starObject = _starObject;
		if ((object)starObject != null)
		{
			starObject.gameObject.SetActive(true);
		}
		Animator animator = _animator;
		if ((object)animator != null)
		{
			animator.Play(Animator.StringToHash("GetStar"), 0, 0f);
		}
	}
}
