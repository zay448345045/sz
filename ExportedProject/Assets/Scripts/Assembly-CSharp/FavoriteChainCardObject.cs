using DB;
using MAI2.Util;
using Manager;
using TMPro;
using UI;
using UnityEngine;

public class FavoriteChainCardObject : MonoBehaviour
{
	public enum ToggleButtonType
	{
		OFF = 0,
		ON = 1,
		LimitReached = 2,
		Max = 3
	}

	[SerializeField]
	private GameObject _mainCard;

	[SerializeField]
	private GameObject _miniCard;

	[SerializeField]
	[Header("機能有効時の表示物")]
	private GameObject _mainValidObj;

	[SerializeField]
	private GameObject _miniValidObj;

	[SerializeField]
	[Header("機能無効時の表示物")]
	private GameObject _mainInvalidObj;

	[SerializeField]
	private GameObject _miniInvalidObj;

	[SerializeField]
	[Header("お気に入り登録曲数テキスト")]
	private TextMeshProUGUI _mainFavoriteNumText;

	[SerializeField]
	private TextMeshProUGUI _miniFavoriteNumText;

	[SerializeField]
	[Header("「登録」オブジェクト")]
	private GameObject _mainRegisteredObj;

	[SerializeField]
	private GameObject _miniRegisteredObj;

	[SerializeField]
	[Header("「未登録」オブジェクト")]
	private GameObject _mainUnregisteredObj;

	[SerializeField]
	private GameObject _miniUnregisteredObj;

	[SerializeField]
	[Header("タッチボタン")]
	private MultipleImage _toggleButton;

	[SerializeField]
	[Header("テキスト類")]
	private TextMeshProUGUI[] _attentionTexts;

	[SerializeField]
	private TextMeshProUGUI[] _registeredTexts;

	[SerializeField]
	private TextMeshProUGUI[] _unregisteredTexts;

	private bool _isValid;

	private int _monitorIndex;

	private int _musicId;

	private ToggleButtonType _toggleButtonType = ToggleButtonType.Max;

	public void Initialize(int monitorIndex, int musicId)
	{
		_monitorIndex = monitorIndex;
		_musicId = musicId;
		TextMeshProUGUI[] attentionTexts = _attentionTexts;
		for (int i = 0; i < attentionTexts.Length; i++)
		{
			attentionTexts[i].text = FavoriteCardTextID.AttentionText.GetName();
		}
		attentionTexts = _registeredTexts;
		for (int j = 0; j < attentionTexts.Length; j++)
		{
			attentionTexts[j].text = FavoriteCardTextID.RegisteredText.GetName();
		}
		attentionTexts = _unregisteredTexts;
		for (int k = 0; k < attentionTexts.Length; k++)
		{
			attentionTexts[k].text = FavoriteCardTextID.UnregisteredText.GetName();
		}
		UpdateVisual();
	}

	public void UpdateVisual()
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorIndex);
		bool valid = IsFavoriteValid();
		SetValid(valid);
		bool flag = userData.IsFavoriteItemMusic(_musicId);
		bool flag2 = userData.IsMaxFavoriteMusic();
		ToggleButtonType toggleButtonType = ToggleButtonType.Max;
		toggleButtonType = ((!_isValid) ? ToggleButtonType.Max : (flag ? ToggleButtonType.ON : (flag2 ? ToggleButtonType.LimitReached : ToggleButtonType.OFF)));
		SetRegisterVisual(toggleButtonType);
		if (_isValid)
		{
			SetFavoriteMusicNum(userData.GetFavoriteMusicNum());
		}
	}

	public void SetValid(bool isValid)
	{
		_isValid = isValid;
		_mainValidObj.SetActive(_isValid);
		_mainInvalidObj.SetActive(!_isValid);
		_miniValidObj.SetActive(_isValid);
		_miniInvalidObj.SetActive(!_isValid);
	}

	public void SetRegisterVisual(ToggleButtonType toggleButtonType)
	{
		_toggleButtonType = toggleButtonType;
		if (_isValid)
		{
			bool flag = _toggleButtonType == ToggleButtonType.ON;
			_mainRegisteredObj.SetActive(flag);
			_miniRegisteredObj.SetActive(flag);
			_mainUnregisteredObj.SetActive(!flag);
			_miniUnregisteredObj.SetActive(!flag);
			if (toggleButtonType != ToggleButtonType.Max)
			{
				_toggleButton.ChangeSprite((int)toggleButtonType);
			}
		}
	}

	public void SetFavoriteMusicNum(int favoriteMusicNum)
	{
		string text = string.Format(FavoriteCardTextID.FavoriteMusicNumText.GetName(), favoriteMusicNum);
		_mainFavoriteNumText.text = text;
		_miniFavoriteNumText.text = text;
	}

	public void SetActiveSize(bool isBig)
	{
		_mainCard.SetActive(isBig);
		_miniCard.SetActive(!isBig);
	}

	private bool IsFavoriteValid()
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorIndex);
		bool flag = _musicId >= 100000;
		bool flag2 = Singleton<NotesListManager>.Instance.IsUnlock(_monitorIndex, _musicId);
		if (!GameManager.IsEventMode && !flag && flag2)
		{
			return userData.IsAimeUser();
		}
		return false;
	}
}
