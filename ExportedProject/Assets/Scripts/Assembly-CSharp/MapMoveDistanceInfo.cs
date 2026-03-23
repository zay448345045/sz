using CustomUI;
using UnityEngine;

public class MapMoveDistanceInfo : MonoBehaviour
{
	[SerializeField]
	[Header("ちほー進行距離表示")]
	private NumImage[] _distanceMeters;

	[SerializeField]
	[Header("ボーナス倍率表示")]
	private NumImage[] _bonusNumbers;

	public void SetDistance(int distance)
	{
		if (_distanceMeters == null)
		{
			return;
		}
		NumImage[] distanceMeters = _distanceMeters;
		foreach (NumImage numImage in distanceMeters)
		{
			if (numImage != null)
			{
				numImage.CounterAsInt = distance;
			}
		}
	}

	public void SetColorAll(Color newColor)
	{
		if (_distanceMeters == null)
		{
			return;
		}
		NumImage[] distanceMeters = _distanceMeters;
		foreach (NumImage numImage in distanceMeters)
		{
			if (numImage != null)
			{
				numImage.SetColor(newColor);
			}
		}
	}

	public void SetBonusNum(int bonusNum)
	{
		if (_bonusNumbers == null)
		{
			return;
		}
		NumImage[] bonusNumbers = _bonusNumbers;
		foreach (NumImage numImage in bonusNumbers)
		{
			if (numImage != null)
			{
				numImage.CounterAsInt = bonusNum;
			}
		}
	}
}
