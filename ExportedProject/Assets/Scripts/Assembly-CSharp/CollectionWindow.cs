using DB;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectionWindow : EventWindowBase
{
	[SerializeField]
	private GameObject _jacketRoot;

	[SerializeField]
	private GameObject _namePlateRoot;

	[SerializeField]
	private GameObject _frameRoot;

	[SerializeField]
	private GameObject _iconRoot;

	[SerializeField]
	private GameObject _titleRoot;

	[SerializeField]
	private GameObject _itemRoot;

	[SerializeField]
	private Image _namePlate;

	[SerializeField]
	private Image _frame;

	[SerializeField]
	private Image _icon;

	[SerializeField]
	private Image _titleBackground;

	[SerializeField]
	private CustomTextScroll _titleTextScroll;

	[SerializeField]
	private TextMeshProUGUI _itemName;

	[SerializeField]
	private TextMeshProUGUI _infoText;

	[SerializeField]
	private TextMeshProUGUI _infoText2;

	private bool _setInfoText;

	private void Awake()
	{
		if (!_setInfoText)
		{
			_infoText.text = CommonMessageID.GetWindowCollection.GetName();
		}
		_infoText2.text = CommonMessageID.LoginBonusPreviewInfo.GetName();
	}

	public void SetNamePlate(Sprite collectSprite, string itemName)
	{
		_jacketRoot.SetActive(false);
		_namePlateRoot.SetActive(true);
		_frameRoot.SetActive(false);
		_iconRoot.SetActive(false);
		_titleRoot.SetActive(false);
		_itemRoot.SetActive(false);
		_namePlate.sprite = collectSprite;
		_itemName.text = itemName;
	}

	public void SetFrame(Sprite collectSprite, string itemName)
	{
		_jacketRoot.SetActive(false);
		_namePlateRoot.SetActive(false);
		_frameRoot.SetActive(true);
		_iconRoot.SetActive(false);
		_titleRoot.SetActive(false);
		_itemRoot.SetActive(false);
		_frame.sprite = collectSprite;
		_itemName.text = itemName;
	}

	public void SetIcon(Sprite collectSprite, string itemName)
	{
		_jacketRoot.SetActive(false);
		_namePlateRoot.SetActive(false);
		_frameRoot.SetActive(false);
		_iconRoot.SetActive(true);
		_titleRoot.SetActive(false);
		_itemRoot.SetActive(false);
		_icon.sprite = collectSprite;
		_itemName.text = itemName;
	}

	public void SetTitle(string itemName)
	{
		_jacketRoot.SetActive(false);
		_namePlateRoot.SetActive(false);
		_frameRoot.SetActive(false);
		_iconRoot.SetActive(false);
		_titleRoot.SetActive(true);
		_itemRoot.SetActive(false);
		_itemName.text = itemName;
	}

	public void SetItem(string itemName)
	{
		_jacketRoot.SetActive(false);
		_namePlateRoot.SetActive(false);
		_frameRoot.SetActive(false);
		_iconRoot.SetActive(false);
		_titleRoot.SetActive(false);
		_itemRoot.SetActive(true);
		_itemName.text = itemName;
	}

	public void SetInfo(string infoText)
	{
		_infoText.text = infoText;
		_setInfoText = true;
	}
}
