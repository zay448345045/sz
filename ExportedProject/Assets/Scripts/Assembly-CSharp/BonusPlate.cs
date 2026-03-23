using CustomUI;
using UnityEngine;

public class BonusPlate : MonoBehaviour
{
	[SerializeField]
	private NumImage _numBonus;

	public void SetActive(bool isActive)
	{
		base.gameObject.SetActive(isActive);
		if (_numBonus != null)
		{
			_numBonus.gameObject.SetActive(isActive);
		}
	}

	public NumImage GetNumBonus()
	{
		return _numBonus;
	}
}
