using CustomUI;
using UnityEngine;

public class BonusObject : MonoBehaviour
{
	[SerializeField]
	protected BonusPlate _bonusPlate;

	[SerializeField]
	protected BonusPlate _bonusPlateBoosted;

	protected BonusPlate _activeBonusPlate;

	public virtual void Initialize(int monitorIndex)
	{
		SetPlateBoosted(false);
	}

	public NumImage GetNumBonusObject()
	{
		return _activeBonusPlate.GetNumBonus();
	}

	public void SetPlateBoosted(bool isBoosted)
	{
		if (isBoosted)
		{
			if (_bonusPlateBoosted != null)
			{
				_activeBonusPlate = _bonusPlateBoosted;
				if (_bonusPlate != null)
				{
					_bonusPlate.SetActive(false);
				}
			}
		}
		else if (_bonusPlate != null)
		{
			_activeBonusPlate = _bonusPlate;
			if (_bonusPlateBoosted != null)
			{
				_bonusPlateBoosted.SetActive(false);
			}
		}
		_activeBonusPlate.SetActive(true);
	}
}
