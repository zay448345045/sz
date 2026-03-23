using Fx;
using Mai2.Mai2Cue;
using Manager;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class TabButton : CommonButtonObject
{
	[SerializeField]
	private Image _leftArrow;

	[SerializeField]
	private Image _rightArrow;

	public void Initialize(int monitorIndex)
	{
		MonitorIndex = monitorIndex;
		IsButtonVisible = true;
		if (base.gameObject.activeInHierarchy && IsButtonVisible)
		{
			ButtonAnimator.SetTrigger("In");
		}
	}

	public void UseRightArrow()
	{
		Image leftArrow = _leftArrow;
		if ((object)leftArrow != null)
		{
			leftArrow.gameObject.SetActive(false);
		}
		Image rightArrow = _rightArrow;
		if ((object)rightArrow != null)
		{
			rightArrow.gameObject.SetActive(true);
		}
	}

	public void UseLeftArrow()
	{
		Image leftArrow = _leftArrow;
		if ((object)leftArrow != null)
		{
			leftArrow.gameObject.SetActive(true);
		}
		Image rightArrow = _rightArrow;
		if ((object)rightArrow != null)
		{
			rightArrow.gameObject.SetActive(false);
		}
	}

	public override void Pressed()
	{
		if (base.gameObject.activeInHierarchy)
		{
			ButtonAnimator.SetTrigger("Pressed");
			SoundManager.PlaySE(Cue.SE_SYS_TAB, MonitorIndex);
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
}
