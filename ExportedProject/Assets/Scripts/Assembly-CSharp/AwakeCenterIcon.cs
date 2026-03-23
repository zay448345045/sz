using UI;
using UnityEngine;
using UnityEngine.UI;

public class AwakeCenterIcon : MonoBehaviour
{
	[SerializeField]
	[Header("Base")]
	private MultipleImage _baseImage;

	[SerializeField]
	[Header("覚醒ゲージ")]
	private Image _maskImage;

	[SerializeField]
	[Header("星")]
	private Image _starObj;

	[SerializeField]
	private Animator _animator;

	[SerializeField]
	[Header("星演出")]
	private InstantiateGenerator _starEffectGenerator;

	[SerializeField]
	[Header("覚醒時演出")]
	private InstantiateGenerator _awakeEffectGenerator;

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

	private Animator _awakeEffectAnimator;

	public void Prepare(int awakeNum, float gaugeAmount)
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
		if (_awakeEffectGenerator != null && _awakeEffectAnimator == null)
		{
			_awakeEffectAnimator = _awakeEffectGenerator.Instantiate<Animator>();
			Animator awakeEffectAnimator = _awakeEffectAnimator;
			if ((object)awakeEffectAnimator != null)
			{
				awakeEffectAnimator.gameObject.SetActive(false);
			}
		}
		_baseImage.ChangeSprite(awakeNum);
		SetGaugeAmount(gaugeAmount);
		SetVisibleStar(false);
	}

	public void ChangeBaseImage(int awakeNum)
	{
		_baseImage.ChangeSprite(awakeNum);
	}

	public void AwakePrepare(int awakeNum, float gaugeAmount)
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
		if (_awakeEffectGenerator != null && _awakeEffectAnimator == null)
		{
			_awakeEffectAnimator = _awakeEffectGenerator.Instantiate<Animator>();
			Animator awakeEffectAnimator = _awakeEffectAnimator;
			if ((object)awakeEffectAnimator != null)
			{
				awakeEffectAnimator.gameObject.SetActive(false);
			}
		}
		_animator = base.gameObject.GetComponent<Animator>();
		_baseImage.ChangeSprite(awakeNum);
		SetGaugeAmount(gaugeAmount);
		SetVisibleStar(false);
		HideStar();
	}

	public void SetGaugeAmount(float currentValue)
	{
		_maskImage.fillAmount = currentValue;
	}

	public void SetVisibleStar(bool isActive)
	{
		_isStarActive = isActive;
		_starObj.gameObject.SetActive(true);
		if (_isCharaSelectCenterChain)
		{
			_baseImage.gameObject.SetActive(true);
		}
		if (!isActive && _animator != null)
		{
			_animator.Play("Idle");
			return;
		}
		_starObj.gameObject.SetActive(isActive);
		if (isActive)
		{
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
		else
		{
			Animator starEffectAnimator3 = _starEffectAnimator;
			if ((object)starEffectAnimator3 != null)
			{
				starEffectAnimator3.gameObject.SetActive(false);
			}
		}
	}

	public void SetStarType(bool isCounterStop)
	{
		_starObj.sprite = (isCounterStop ? _counterStopStarSprite : _awakeingStarSprite);
	}

	public void AnimCenterSpark()
	{
		Animator awakeEffectAnimator = _awakeEffectAnimator;
		if ((object)awakeEffectAnimator != null)
		{
			awakeEffectAnimator.gameObject.SetActive(true);
		}
		Animator awakeEffectAnimator2 = _awakeEffectAnimator;
		if ((object)awakeEffectAnimator2 != null)
		{
			awakeEffectAnimator2.Play("SpartkStar_Eff");
		}
	}

	public void OnCenterIn()
	{
		if (!_isStarActive)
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
		Image starObj = _starObj;
		if ((object)starObj != null)
		{
			starObj.gameObject.SetActive(false);
		}
	}

	public void AwakeStar()
	{
		Animator starEffectAnimator = _starEffectAnimator;
		if ((object)starEffectAnimator != null && !starEffectAnimator.gameObject.activeSelf)
		{
			_starEffectAnimator.gameObject.SetActive(true);
		}
		Image starObj = _starObj;
		if ((object)starObj != null)
		{
			starObj.gameObject.SetActive(true);
		}
		Animator starEffectAnimator2 = _starEffectAnimator;
		if ((object)starEffectAnimator2 != null)
		{
			starEffectAnimator2.Play(Animator.StringToHash("GetStar_Eff"), 0, 0f);
		}
		Animator animator = _animator;
		if ((object)animator != null)
		{
			animator.Play(Animator.StringToHash("GetStar"), 0, 0f);
		}
	}

	public void AwakeStarDisp(float gaugeAmount)
	{
		SetGaugeAmount(gaugeAmount);
	}
}
