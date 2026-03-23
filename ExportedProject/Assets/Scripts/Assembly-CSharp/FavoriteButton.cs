using Fx;
using Mai2.Mai2Cue;
using Manager;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class FavoriteButton : CommonButtonObject
{
	[SerializeField]
	private Image _baseImage;

	[SerializeField]
	private Image _mainImage;

	[SerializeField]
	private Shadow _shadow;

	[SerializeField]
	private Image _bShadowImage;

	[SerializeField]
	private Image _aBaseShadowImage;

	[SerializeField]
	[Header("シンボルスプライト")]
	private Sprite[] _symbolSprites;

	[SerializeField]
	[Header("AType")]
	private Sprite[] _typeASprites;

	[SerializeField]
	[Header("BType")]
	private Sprite[] _typeBSprites;

	[SerializeField]
	[Header("ShadowEffectColor")]
	private Color[] _effectColors;

	public void Initialize(int monitorIndex)
	{
		MonitorIndex = monitorIndex;
	}

	public void ChangeString(bool isFavorite)
	{
		if (isFavorite)
		{
			SetSymbol(_symbolSprites[0], false);
			Image baseImage = _baseImage;
			Sprite sprite = (_bShadowImage.sprite = _typeBSprites[0]);
			Sprite sprite3 = sprite;
			baseImage.sprite = sprite3;
			Image mainImage = _mainImage;
			sprite = (_aBaseShadowImage.sprite = _typeASprites[0]);
			sprite3 = sprite;
			mainImage.sprite = sprite3;
			_shadow.effectColor = _effectColors[0];
		}
		else
		{
			SetSymbol(_symbolSprites[1], false);
			Image baseImage2 = _baseImage;
			Sprite sprite = (_bShadowImage.sprite = _typeBSprites[1]);
			Sprite sprite6 = sprite;
			baseImage2.sprite = sprite6;
			Image mainImage2 = _mainImage;
			sprite = (_aBaseShadowImage.sprite = _typeASprites[1]);
			sprite6 = sprite;
			mainImage2.sprite = sprite6;
			_shadow.effectColor = _effectColors[1];
		}
	}

	public void ImmediateChangeString(bool isFavorite)
	{
		if (isFavorite)
		{
			SetSymbolSprite(_symbolSprites[0], false);
			Image baseImage = _baseImage;
			Sprite sprite = (_bShadowImage.sprite = _typeBSprites[0]);
			Sprite sprite3 = sprite;
			baseImage.sprite = sprite3;
			Image mainImage = _mainImage;
			sprite = (_aBaseShadowImage.sprite = _typeASprites[0]);
			sprite3 = sprite;
			mainImage.sprite = sprite3;
			_shadow.effectColor = _effectColors[0];
		}
		else
		{
			SetSymbolSprite(_symbolSprites[1], false);
			Image baseImage2 = _baseImage;
			Sprite sprite = (_bShadowImage.sprite = _typeBSprites[1]);
			Sprite sprite6 = sprite;
			baseImage2.sprite = sprite6;
			Image mainImage2 = _mainImage;
			sprite = (_aBaseShadowImage.sprite = _typeASprites[1]);
			sprite6 = sprite;
			mainImage2.sprite = sprite6;
			_shadow.effectColor = _effectColors[1];
		}
	}

	public override void SetSymbol(Sprite synbolSprite, bool isFlip)
	{
		SetSymbolSprite(synbolSprite, isFlip);
		IsButtonVisible = true;
		if (base.gameObject.activeInHierarchy && IsButtonVisible)
		{
			ButtonAnimator.SetTrigger("In");
		}
	}

	public override void Pressed()
	{
		if (base.gameObject.activeInHierarchy)
		{
			ButtonAnimator.SetTrigger("Pressed");
			SoundManager.PlaySE(Cue.SE_SYS_CURSOR, MonitorIndex);
			FX_Controler particleControler = ParticleControler;
			if ((object)particleControler != null)
			{
				particleControler.SetTransform(EffectTransform.position);
			}
			FX_Controler particleControler2 = ParticleControler;
			if ((object)particleControler2 != null)
			{
				particleControler2.Play();
			}
		}
	}

	public StateAnimController GetBehaviour()
	{
		Animator buttonAnimator = ButtonAnimator;
		if ((object)buttonAnimator == null)
		{
			return null;
		}
		return buttonAnimator.GetBehaviour<StateAnimController>();
	}
}
