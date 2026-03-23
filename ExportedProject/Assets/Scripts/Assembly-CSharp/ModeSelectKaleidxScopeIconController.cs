using System.Collections.Generic;
using UI;
using UnityEngine;

public class ModeSelectKaleidxScopeIconController : MonoBehaviour
{
	public enum IconType
	{
		None = 0,
		Discover = 1,
		Clear = 2
	}

	public enum SpriteType
	{
		Kaleidx_01 = 0,
		Kaleidx_02 = 1,
		Kaleidx_03 = 2,
		Kaleidx_04 = 3,
		Kaleidx_05 = 4,
		Kaleidx_06 = 5
	}

	[SerializeField]
	private List<GameObject> iconObjectList;

	[SerializeField]
	[Header("マルチプルイメージ")]
	private MultipleImage multipleImageDiscover;

	[SerializeField]
	private MultipleImage multipleImageClear;

	public void SetIconType(IconType type)
	{
		if (type < IconType.None || (int)type >= iconObjectList.Count)
		{
			return;
		}
		for (int i = 0; i < iconObjectList.Count; i++)
		{
			if (i == (int)type)
			{
				iconObjectList[i].SetActive(true);
			}
			else
			{
				iconObjectList[i].SetActive(false);
			}
		}
	}

	public void SetSpriteType(SpriteType type)
	{
		if (type >= SpriteType.Kaleidx_01 || (int)type < multipleImageDiscover.MultiSprites.Count)
		{
			multipleImageDiscover.ChangeSprite((int)type);
		}
		if (type >= SpriteType.Kaleidx_01 || (int)type < multipleImageClear.MultiSprites.Count)
		{
			multipleImageClear.ChangeSprite((int)type);
		}
	}
}
