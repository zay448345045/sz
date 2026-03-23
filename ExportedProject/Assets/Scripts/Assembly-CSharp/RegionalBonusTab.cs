using CustomUI;
using UnityEngine;

public class RegionalBonusTab : MonoBehaviour
{
	[SerializeField]
	private NumImage _bonusNum;

	public void SetBonusNum(int num)
	{
		if (!(_bonusNum == null))
		{
			_bonusNum.CounterAsInt = num;
		}
	}
}
