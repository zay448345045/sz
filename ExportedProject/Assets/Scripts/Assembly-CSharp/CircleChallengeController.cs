using UnityEngine;
using UnityEngine.UI;

public class CircleChallengeController : MonoBehaviour
{
	[SerializeField]
	private Image jacket;

	[SerializeField]
	private CustomTextScroll musicName;

	[SerializeField]
	private CircleChallengeGaugeController gaugeController;

	private void Update()
	{
		musicName.ViewUpdate();
	}

	public void SetData(Sprite smallJacket, string musicNameStr, float achievement, float completeAchievement)
	{
		jacket.sprite = smallJacket;
		musicName.SetData(musicNameStr);
		musicName.ResetPosition();
		gaugeController.SetGauge(achievement, completeAchievement);
	}

	public void SetVisable(bool visable)
	{
		base.gameObject.SetActive(visable);
	}
}
