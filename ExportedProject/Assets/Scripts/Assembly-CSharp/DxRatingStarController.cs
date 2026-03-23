using System.Collections.Generic;
using DB;
using UI;
using UnityEngine;

public class DxRatingStarController : MonoBehaviour
{
	[SerializeField]
	private MultipleImage multipleImage;

	private List<int> ratingBorderTable = new List<int>();

	public void Initalize()
	{
		InitalizeRatingNumTable();
	}

	private void InitalizeRatingNumTable()
	{
		ratingBorderTable.Clear();
		for (int i = 0; i < 12; i++)
		{
			int rating = ((RateStarID)i).GetRating();
			ratingBorderTable.Add(rating);
		}
	}

	public bool SetStarNum(int rating)
	{
		int num = -1;
		bool flag = false;
		for (int i = 0; i < ratingBorderTable.Count && rating >= ratingBorderTable[i]; i++)
		{
			num = i;
		}
		if (num < 0)
		{
			flag = false;
			base.gameObject.SetActive(flag);
			return flag;
		}
		int starID = ((RateStarID)num).GetStarID();
		if (starID >= multipleImage.MultiSprites.Count)
		{
			flag = false;
			base.gameObject.SetActive(flag);
			return flag;
		}
		flag = true;
		base.gameObject.SetActive(flag);
		multipleImage.ChangeSprite(starID);
		return flag;
	}
}
