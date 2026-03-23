using Manager.Operation;
using UnityEngine;
using UnityEngine.UI;

public class NationalDataObject : MonoBehaviour
{
	public enum NationalDataDisplayType
	{
		DisplayAll = 0,
		None = 1,
		End = 2
	}

	public enum ClearType
	{
		S = 0,
		SS = 1,
		SSS = 2,
		SSSp = 3,
		Max = 4
	}

	[SerializeField]
	[Header("表示切り替え用オブジェクト")]
	private GameObject _viewObject;

	[SerializeField]
	[Header("アニメーション")]
	private Animator _nationalDataAnimator;

	[SerializeField]
	[Header("ベース下地")]
	private Image _nationalDataBaseImage;

	[SerializeField]
	private Image _nationalDataBaseArrow;

	[SerializeField]
	[Header("スコア表示位置")]
	private Transform[] _nationalDataObjPosList = new Transform[4];

	[SerializeField]
	[Header("スコア表示用")]
	private GameObject _nationalDataElementPrefab;

	private int _currentDifficulty;

	private int[] _clearRateInt = new int[4];

	private NationalDataElementObject[] _nationalDataElementObjectList = new NationalDataElementObject[4];

	private NationalDataDisplayType _nationalDataDisplayType;

	public void SetNationalDataDisplayType(NationalDataDisplayType nationalDataDisplayType)
	{
		_nationalDataDisplayType = nationalDataDisplayType;
	}

	public void Initialize()
	{
		for (int i = 0; i < _nationalDataObjPosList.Length; i++)
		{
			_nationalDataElementObjectList[i] = Object.Instantiate(_nationalDataElementPrefab, _nationalDataObjPosList[i]).GetComponent<NationalDataElementObject>();
		}
		SetClearRateData(null);
	}

	public void SetActive(bool isActive)
	{
		isActive = isActive && _currentDifficulty >= 2;
		_viewObject.SetActive(isActive);
	}

	public bool IsActive()
	{
		return _viewObject.activeSelf;
	}

	public void SetCurrentDifficulty(int difficulty)
	{
		_currentDifficulty = difficulty;
	}

	public void SetClearRateData(ClearRateData clearRateData)
	{
		if (clearRateData != null)
		{
			_clearRateInt[0] = clearRateData.clearRateS;
			_clearRateInt[1] = clearRateData.clearRateSs;
			_clearRateInt[2] = clearRateData.clearRateSss;
			_clearRateInt[3] = clearRateData.clearRateSssPlus;
		}
		else
		{
			_clearRateInt[0] = -1;
			_clearRateInt[1] = -1;
			_clearRateInt[2] = -1;
			_clearRateInt[3] = -1;
		}
	}

	public void UpdateNationalDataDisplay()
	{
		for (int i = 0; i < 4; i++)
		{
			_nationalDataObjPosList[i].gameObject.SetActive(true);
			_nationalDataElementObjectList[i].SetNationalDataElement((ClearType)i, _clearRateInt[i], _nationalDataDisplayType);
		}
	}

	public void SetAndUpdateNationalDataDisplay(NationalDataDisplayType nationalDataDisplayType)
	{
		SetNationalDataDisplayType(nationalDataDisplayType);
		UpdateNationalDataDisplay();
	}

	public void PlayAnimation(string animationKey)
	{
		_nationalDataAnimator.SetTrigger(animationKey);
	}

	public bool IsFinishedAnimation(string animationKey)
	{
		AnimatorStateInfo currentAnimatorStateInfo = _nationalDataAnimator.GetCurrentAnimatorStateInfo(0);
		int num = Animator.StringToHash(animationKey);
		if (currentAnimatorStateInfo.fullPathHash != Animator.StringToHash(animationKey) || !(currentAnimatorStateInfo.normalizedTime >= 1f))
		{
			return currentAnimatorStateInfo.fullPathHash != num;
		}
		return true;
	}

	public void OnAnimEvent(AnimationEvent e)
	{
		ChangeNationalDataDisplay();
	}

	public void ChangeNationalDataDisplay()
	{
		if (_nationalDataDisplayType == NationalDataDisplayType.None)
		{
			_nationalDataBaseImage.gameObject.SetActive(false);
			_nationalDataBaseArrow.gameObject.SetActive(false);
		}
		else
		{
			_nationalDataBaseImage.gameObject.SetActive(true);
			_nationalDataBaseArrow.gameObject.SetActive(true);
		}
		UpdateNationalDataDisplay();
	}
}
