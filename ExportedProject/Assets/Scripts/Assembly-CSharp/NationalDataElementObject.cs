using TMPro;
using UI;
using UnityEngine;

public class NationalDataElementObject : MonoBehaviour
{
	[SerializeField]
	[Header("クリア率表示の親オブジェクト")]
	private GameObject _achivementObject;

	[SerializeField]
	[Header("クリア率表示")]
	private TextMeshProUGUI _achivementInt;

	[SerializeField]
	private TextMeshProUGUI _achivementDecimal;

	[SerializeField]
	[Header("下地(S, SS, SSS, SSSp)")]
	private MultipleImage _base;

	public void SetNationalDataElement(NationalDataObject.ClearType clearType, int clearRate, NationalDataObject.NationalDataDisplayType nationalDataDisplayType)
	{
		_base.ChangeSprite((int)clearType);
		_achivementObject.SetActive(nationalDataDisplayType == NationalDataObject.NationalDataDisplayType.DisplayAll);
		switch (nationalDataDisplayType)
		{
		case NationalDataObject.NationalDataDisplayType.DisplayAll:
			if (clearRate >= 0)
			{
				int num = clearRate / 10000;
				int num2 = clearRate % 10000 / 100;
				_achivementInt.SetText(num.ToString());
				_achivementDecimal.SetText("." + num2.ToString("D2"));
			}
			else
			{
				_achivementInt.SetText("");
				_achivementDecimal.SetText("―");
			}
			break;
		case NationalDataObject.NationalDataDisplayType.None:
			_achivementInt.SetText("");
			_achivementDecimal.SetText("―");
			break;
		}
	}
}
