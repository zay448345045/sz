using System.Collections.Generic;
using UnityEngine;

public class FestaAdvertiseSubController : MonoBehaviour
{
	public enum AnimState
	{
		Loop = 0,
		Max = 1
	}

	public enum SubInfoType
	{
		OpenFesta = 0,
		JackingGauge = 1,
		JackingSide = 2,
		Max = 3
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	[SerializeField]
	private List<GameObject> subInfoObjList = new List<GameObject>();

	private void Awake()
	{
		animHashList.Add(AnimDefine.AnimLoopHash);
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.Loop && (int)animState < animHashList.Count)
		{
			if (!animator.gameObject.activeSelf)
			{
				animator.gameObject.SetActive(true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void ChangeSubInfo(SubInfoType type)
	{
		if (subInfoObjList.Count >= 3)
		{
			for (int i = 0; i < 3; i++)
			{
				subInfoObjList[i].SetActive(i == (int)type);
			}
		}
	}
}
