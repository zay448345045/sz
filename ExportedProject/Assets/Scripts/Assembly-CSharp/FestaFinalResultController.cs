using System.Collections.Generic;
using DB;
using TMPro;
using UnityEngine;

public class FestaFinalResultController : MonoBehaviour
{
	public enum AnimState
	{
		InOutWinWindow = 0,
		InWinFestaSide = 1,
		InLoseFestaSide = 2,
		OutWinFestaSide = 3,
		OutLoseFestaSide = 4,
		Max = 5
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	[SerializeField]
	private TextMeshProUGUI title;

	[SerializeField]
	private TextMeshProUGUI theme;

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("InOutWinWindow"));
		animHashList.Add(Animator.StringToHash("InWinFestaSide"));
		animHashList.Add(Animator.StringToHash("InLoseFestaSide"));
		animHashList.Add(Animator.StringToHash("OutWinFestaSide"));
		animHashList.Add(Animator.StringToHash("OutLoseFestaSide"));
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.InOutWinWindow && (int)animState < animHashList.Count)
		{
			if (!animator.gameObject.activeSelf)
			{
				animator.gameObject.SetActive(true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void SetTitle(int num)
	{
		string text = string.Format(CirclefestaID.SeasonTitle.GetName(), num.ToString());
		title.SetText(text);
	}

	public void SetTheme(string text)
	{
		theme.SetText(text);
	}
}
