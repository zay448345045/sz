using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CircleChallengeGaugeController : MonoBehaviour
{
	[SerializeField]
	private RectTransform gaugeBarRectTrans;

	[SerializeField]
	private Image completeImage;

	[SerializeField]
	private TextMeshProUGUI achievementText;

	[SerializeField]
	[Header("ゲージの最大幅")]
	private float gaugeMaxWidth;

	public void SetGauge(float achievement, float completeAchievement)
	{
		SetGaugeBar(achievement, completeAchievement);
		SetAchievementText((int)achievement);
		SetCompleteVisable(achievement, completeAchievement);
	}

	private void SetGaugeBar(float achievement, float completeAchievement)
	{
		float value = 0f;
		if (completeAchievement > 0f)
		{
			value = achievement / completeAchievement;
		}
		value = Mathf.Clamp(value, 0f, 1f);
		float x = value * gaugeMaxWidth;
		Vector2 sizeDelta = gaugeBarRectTrans.sizeDelta;
		sizeDelta.x = x;
		gaugeBarRectTrans.sizeDelta = sizeDelta;
	}

	private void SetAchievementText(int achievement)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(achievement);
		stringBuilder.Append('%');
		achievementText.SetText(stringBuilder.ToString());
	}

	private void SetCompleteVisable(float achievement, float completeAchievement)
	{
		bool active = achievement >= completeAchievement;
		completeImage.gameObject.SetActive(active);
	}
}
