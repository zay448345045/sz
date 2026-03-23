using System.Collections.Generic;
using DB;
using TMPro;
using UnityEngine;

public class CourseTabController : CourseControllerBase
{
	[SerializeField]
	private CourseModeCard _miniCardOrigin;

	[SerializeField]
	private CourseModeCard _main;

	[SerializeField]
	private GameObject _daniBG;

	[SerializeField]
	private GameObject _sinDaniBG;

	[SerializeField]
	private GameObject _randomBG;

	[SerializeField]
	[Header("DBテキスト")]
	private TextMeshProUGUI _textDaniInfo;

	[SerializeField]
	private TextMeshProUGUI _textShinDaniInfo;

	[SerializeField]
	private TextMeshProUGUI _textRandomInfo;

	private CourseModeCard[] _leftPanels;

	private CourseModeCard[] _rightPanels;

	private List<CourseModeCardData> _cardDatas = new List<CourseModeCardData>();

	private void Awake()
	{
		_textDaniInfo.text = CommonMessageID.CourseDaniInfo.GetName();
		_textShinDaniInfo.text = CommonMessageID.CourceShinDaniInfo.GetName();
		_textRandomInfo.text = CommonMessageID.CourseDaniInfo.GetName();
	}

	public new void Initialize(int monitorIndex)
	{
		_monitorIndex = monitorIndex;
		_leftPanels = new CourseModeCard[_leftTransforms.Length];
		_rightPanels = new CourseModeCard[_rightTransforms.Length];
		for (int i = 0; i < _leftTransforms.Length; i++)
		{
			_leftPanels[i] = Object.Instantiate(_miniCardOrigin, _leftTransforms[i]).GetComponent<CourseModeCard>();
		}
		for (int j = 0; j < _rightTransforms.Length; j++)
		{
			_rightPanels[j] = Object.Instantiate(_miniCardOrigin, _rightTransforms[j]).GetComponent<CourseModeCard>();
		}
		_tabButtons = new TabButton[_tabButtonTrans.Length];
		for (int k = 0; k < _tabButtons.Length; k++)
		{
			_tabButtons[k] = Object.Instantiate(_tabButtonObj, _tabButtonTrans[k]).GetComponent<TabButton>();
			_tabButtons[k].Initialize(_monitorIndex);
		}
		_tabButtons[0].UseRightArrow();
		_tabButtons[1].UseLeftArrow();
	}

	public void PrepareMainPanel(CourseModeCardData cardData)
	{
		_main.Prepare(cardData);
	}

	public void SetData(List<CourseModeCardData> datas)
	{
		_cardDatas = datas;
		_isAnimation = true;
	}

	public void UpdateTab(int currentCategoryId)
	{
		if (!_isAnimation)
		{
			return;
		}
		int num = currentCategoryId;
		int num2 = _leftPanels.Length - 1;
		while (-1 < num2)
		{
			if (num < 0)
			{
				num = _cardDatas.Count - 1;
			}
			if (0 <= num)
			{
				_leftPanels[num2].Prepare(_cardDatas[num]);
				num--;
			}
			num2--;
		}
		num = currentCategoryId;
		for (int i = 0; i < _rightPanels.Length; i++)
		{
			if (_cardDatas.Count <= num)
			{
				num = 0;
			}
			if (num < _cardDatas.Count)
			{
				_rightPanels[i].Prepare(_cardDatas[num]);
				num++;
			}
		}
		CourseModeCardData courseModeCardData = _cardDatas[currentCategoryId];
		_main.Prepare(courseModeCardData);
		SetCourseBG(courseModeCardData._courseMode);
	}

	public void SetVisibleTab(bool isActive)
	{
		for (int i = 0; i < _leftPanels.Length; i++)
		{
			_leftPanels[i].gameObject.SetActive(isActive);
			_rightPanels[i].gameObject.SetActive(isActive);
		}
		_main.gameObject.SetActive(isActive);
		if (!isActive)
		{
			GameObject daniBG = _daniBG;
			if ((object)daniBG != null)
			{
				daniBG.gameObject.SetActive(isActive);
			}
			GameObject sinDaniBG = _sinDaniBG;
			if ((object)sinDaniBG != null)
			{
				sinDaniBG.gameObject.SetActive(isActive);
			}
			GameObject randomBG = _randomBG;
			if ((object)randomBG != null)
			{
				randomBG.gameObject.SetActive(isActive);
			}
		}
	}

	public new void SetVisibleParts(bool isActive)
	{
		SetVisibleTab(isActive);
		for (int i = 0; i < _tabButtons.Length; i++)
		{
			_tabButtons[i].SetActiveButton(isActive);
		}
	}

	public void SetCourseBG(int modeId)
	{
		switch (modeId)
		{
		case 1:
		{
			GameObject daniBG2 = _daniBG;
			if ((object)daniBG2 != null)
			{
				daniBG2.gameObject.SetActive(true);
			}
			GameObject sinDaniBG2 = _sinDaniBG;
			if ((object)sinDaniBG2 != null)
			{
				sinDaniBG2.gameObject.SetActive(false);
			}
			GameObject randomBG2 = _randomBG;
			if ((object)randomBG2 != null)
			{
				randomBG2.gameObject.SetActive(false);
			}
			break;
		}
		case 2:
		{
			GameObject daniBG3 = _daniBG;
			if ((object)daniBG3 != null)
			{
				daniBG3.gameObject.SetActive(false);
			}
			GameObject sinDaniBG3 = _sinDaniBG;
			if ((object)sinDaniBG3 != null)
			{
				sinDaniBG3.gameObject.SetActive(true);
			}
			GameObject randomBG3 = _randomBG;
			if ((object)randomBG3 != null)
			{
				randomBG3.gameObject.SetActive(false);
			}
			break;
		}
		case 3:
		{
			GameObject daniBG = _daniBG;
			if ((object)daniBG != null)
			{
				daniBG.gameObject.SetActive(false);
			}
			GameObject sinDaniBG = _sinDaniBG;
			if ((object)sinDaniBG != null)
			{
				sinDaniBG.gameObject.SetActive(false);
			}
			GameObject randomBG = _randomBG;
			if ((object)randomBG != null)
			{
				randomBG.gameObject.SetActive(true);
			}
			break;
		}
		}
	}
}
