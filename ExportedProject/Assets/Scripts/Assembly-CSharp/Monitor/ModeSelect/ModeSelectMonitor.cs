using System.Collections.Generic;
using AMDaemon;
using Balance;
using DB;
using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Manager;
using Manager.MaiStudio.CardTypeName;
using Manager.UserDatas;
using Mecha;
using Monitor.Entry.Parts.Screens;
using Process.CodeRead;
using Process.ModeSelect;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor.ModeSelect
{
	public class ModeSelectMonitor : MonitorBase
	{
		public enum MonitorState
		{
			None = 0,
			Init = 1,
			SelectCardFadeInJudge = 2,
			SelectCardFadeInJudgeWait = 3,
			SelectCardFadeInWait = 4,
			SelectCardFadeInSync = 5,
			SelectCardFadeInSyncWait = 6,
			SelectCardWaitInit = 7,
			SelectCardWait = 8,
			SelectCardWaitSyncBoth = 9,
			SelectCardMoveRight = 10,
			SelectCardMoveLeft = 11,
			SettingOpen_SyncAnimWait = 12,
			SettingOpen_SyncBothReached = 13,
			SettingWait = 14,
			SettingChange = 15,
			SettingChangeWait = 16,
			SettingClose_SyncAnimWait = 17,
			SettingClose_SyncBothReached = 18,
			MissionOpen_SyncAnimWait = 19,
			MissionOpen_SyncBothReached = 20,
			MissionWait = 21,
			MissionClose_SyncAnimWait = 22,
			MissionClose_SyncBothReached = 23,
			CreditJudgeInit = 24,
			CreditJudge = 25,
			EMoneyWait = 26,
			EMoneyExit = 27,
			InsertCoinFadeIn = 28,
			InsertCoinFadeInWait = 29,
			InsertCoinWait = 30,
			InsertCoinFadeOut = 31,
			InsertCoinFadeOutWait = 32,
			DecideCreditFadeIn = 33,
			DecideCreditFadeInWait = 34,
			DecideCreditWait = 35,
			DecideCreditFadeOut = 36,
			DecideCreditFadeOutWait = 37,
			CreditJudgeReset = 38,
			DecidedEntryFadeIn = 39,
			DecidedEntryFadeInWait = 40,
			DecidedEntryWait = 41,
			DecidedEntryFadeOut = 42,
			DecidedEntryFadeOutWait = 43,
			EntryResetInit = 44,
			EntryReset = 45,
			EntryTimeOutJudge = 46,
			EntryTimeOutReturnTitleFadeIn = 47,
			EntryTimeOutReturnTitleFadeInWait = 48,
			EntryTimeOutReturnTitleWait = 49,
			EntryTimeOutReturnTitleFadeOut = 50,
			EntryTimeOutReturnTitleFadeOutWait = 51,
			AddTrackInfoJudge = 52,
			AddTrackInfoJudgeWait = 53,
			AddTrackInfoFadeIn = 54,
			AddTrackInfoFadeInWait = 55,
			AddTrackInfoWait = 56,
			Finish = 57,
			End = 58
		}

		public enum MonitorButtonMode
		{
			MonitorButtonModeCommon = 0,
			MonitorButtonModeEMoney = 1
		}

		public enum ModeSelectType
		{
			ModeSelectTypeNormal = 0,
			ModeSelectTypeDani = 1,
			ModeSelectTypeFreedom = 2,
			ModeSelectTypeMAX = 3
		}

		public enum VolumeButton
		{
			VolumeButtonMinus = 0,
			VolumeButtonPlus = 1,
			VolumeButtonMax = 2
		}

		public enum AddTrackType
		{
			AddTrackTypeNone = 0,
			AddTrackType1PEvent = 1,
			AddTrackType1PNormal = 2,
			AddTrackTypeDailyBonus = 3,
			AddTrackTypeWeekDayBonus = 4,
			AddTrackType2PEvent = 5,
			AddTrackType2PNormal = 6,
			AddTrackType2POwnIsNew = 7,
			AddTrackTypeMAX = 8
		}

		public enum InfoWindowState
		{
			None = 0,
			Judge = 1,
			Open = 2,
			OpenWait = 3,
			Wait = 4,
			Close = 5,
			CloseWait = 6,
			End = 7
		}

		[SerializeField]
		public ModeSelectButtonController _buttonController;

		[SerializeField]
		public GameObject _masterNull;

		[SerializeField]
		public GameObject _masterNullSelector;

		[SerializeField]
		public GameObject _cardPassIcon;

		[SerializeField]
		public GameObject _settingWindow;

		[SerializeField]
		public GameObject _settingVolumePlus;

		[SerializeField]
		public GameObject _settingVolumeMinus;

		[SerializeField]
		public GameObject _headphoneVolume;

		[SerializeField]
		public GameObject _headphoneVolumeDigit;

		[SerializeField]
		public GameObject _settingMiniWindow;

		[SerializeField]
		public GameObject _creditWindow;

		[SerializeField]
		public GameObject _emoneyWindow;

		[SerializeField]
		public GameObject _entryInfoWindow;

		[SerializeField]
		public Animator _entryInfoAnim;

		[SerializeField]
		public Animator _entryInfoRingAnim;

		[SerializeField]
		public EntryInfoController _entryInfoController;

		[SerializeField]
		public GameObject _messageWindow;

		[SerializeField]
		public GameObject _lastBlur;

		[SerializeField]
		[Header("DBテキスト")]
		private TextMeshProUGUI _textDecideMessage;

		[SerializeField]
		private TextMeshProUGUI _textEntryWait;

		[SerializeField]
		private TextMeshProUGUI _textEntryWaitCircle;

		[SerializeField]
		private GameObject _missionWindow;

		private MissionWindowUI _missionWindowUI;

		[SerializeField]
		private GameObject _blurObject;

		[SerializeField]
		private GameObject _blackBlurObject;

		[SerializeField]
		private GameObject _missionNoticePrefab;

		private GameObject _missionNoticeObj;

		private Animator _missionNoticeAnim;

		[SerializeField]
		private DebugNGDownLoadMusicList debugNGDownLoadMusicList;

		[Header("----------------------")]
		public MonitorState _state = MonitorState.End;

		public ModeSelectProcess.ProccessActiveMode _active_mode;

		public MonitorButtonMode _button_mode;

		public int _timer;

		private int _sub_count;

		public bool _isMajorVersionUp;

		public bool _isMinorVersionUp;

		private int _monitorID;

		public bool _isEntry;

		public bool _isGuest;

		public bool _isAwake;

		public bool _isNewAime;

		public bool _isEnableOK;

		public bool _isCheckOK;

		public bool _isOK;

		public bool _isCheckLR;

		public bool _isRight;

		public bool _isLeft;

		public bool _isCheckTimeSkip;

		public bool _isTimeSkip;

		public bool _isEnableTimeSkip;

		public bool _isInvisibleTimeSkip;

		public bool _isCheckBack;

		public bool _isBack;

		private bool _isEnableBack;

		public bool _isCheckSetting;

		public bool _isSetting;

		public bool _isCheckMission;

		public bool _isMission;

		public int _isEntryNum = 1;

		public bool _isCreditResult;

		private List<GameObject> _nullListMiniCard = new List<GameObject>();

		private List<GameObject> _nullListBigCard = new List<GameObject>();

		private List<int> _objModeSelectTypeListCard = new List<int>();

		private List<CommonValue> _valueListMiniCardPosX = new List<CommonValue>();

		private List<CommonValue> _valueListMiniCardScaleXY = new List<CommonValue>();

		private List<CommonValue> _valueListBigCardPosX = new List<CommonValue>();

		private List<CommonValue> _valueListBigCardScaleXY = new List<CommonValue>();

		private bool _isMissionActive;

		private bool _isMissionComplete;

		private int _dispCardMax = 5;

		private float[] _cardMiniPosX = new float[5] { -500f, -220f, 0f, 220f, 500f };

		private float[] _cardMiniScaleXY = new float[5] { 0.75f, 0.75f, 1f, 0.75f, 0.75f };

		private float[] _cardBigPosX = new float[5] { -1080f, -540f, 0f, 540f, 1080f };

		private float[] _cardBigScaleXY = new float[5] { 1f, 1f, 1f, 1f, 1f };

		private float _baseBigPosY = 80f;

		private List<int> _modeSelectBaseType = new List<int>();

		private List<bool> _modeSelectTypeEnable = new List<bool>();

		private List<GameObject> _nullSetting = new List<GameObject>();

		private List<Animator> _animSetting = new List<Animator>();

		private List<bool> _isSettingToggleState = new List<bool>();

		private List<bool> _isSettingEnable = new List<bool>();

		private int _toggleMax = 4;

		private int[] _callSettingToggleID = new int[4] { -1, -1, -1, -1 };

		private int[] _toggleWaitCount = new int[4];

		private int _volumeValue = 50;

		private int _callSettingVolumeID = -1;

		private int _volumeWaitCount;

		private CommonValue _volumeFadeIn = new CommonValue();

		private float _cardMoveTime = 10f;

		private int _cardPosEnd;

		public bool _isEnableTimer;

		public bool _isTimerVisible;

		public bool _isDecidedOK;

		public bool _isBothDecidedEntry;

		public bool _isTimeUp;

		public int _decidedSelectModeType = -1;

		public bool _isChangeSettingSibling;

		public bool _isCallBlur;

		public bool _isChangeSibling;

		public bool _isCallLastBlur;

		public int _needCreditNum = -1;

		public int _needCoinNum = -1;

		public int _needCreditDenominator = -1;

		public int _needCreditNumerator = -1;

		public bool _isNeedCreditFraction;

		public bool _isBlockingDecideCredit;

		public bool _isDecidedEntry;

		public int _isDecidedEntryNum;

		public bool _isCanceledEntry;

		public int _isCanceledEntryNum;

		public bool _isEntrySE;

		public bool _isSetBookkeepStartTime;

		public bool _isRemainCredit;

		public bool _isGrayOKButton;

		public bool _isRequestChangeOKButtonColor;

		public bool _isSetGrayOKButton;

		public bool _isGrayBackButton;

		public bool _isRequestChangeBackButtonColor;

		public bool _isSetGrayBackButton;

		public bool _isGrayBalanceButton;

		public bool _isRequestChangeBalanceButtonColor;

		public bool _isSetGrayBalanceButton;

		private static readonly int Sync = Animator.StringToHash("Sync");

		private float syncTime;

		public bool _isHoldVolume;

		public bool _isDailyBonus;

		public bool _isWeekDayBonus;

		public int _addTrackType;

		public bool _isDispInfoWindow;

		public bool _isInvisibleButtonDispInfoWindow;

		public bool _isCallVoice;

		public bool _isInfoWindowVoice;

		public List<WindowMessageID> _windowMessageList = new List<WindowMessageID>();

		public InfoWindowState _info_state;

		public uint _info_timer;

		public uint _info_count;

		public bool _isSelectButton;

		public bool _isEMoneyReaderSuccess;

		public bool _isEMoneyReaderFailed;

		public bool _isCheckBalance;

		public bool _isBalance;

		private bool _isEnableBalance;

		public bool _isBlockingDecideBalance;

		public bool _isOwnBalanceBlocking;

		public bool _isResetAnotherBalanceBlocking;

		public bool _isBalanceNetworkDisconnection;

		public BalanceCommon _balanceCommon = new BalanceCommon();

		public bool _isBalanceAuthCompleted;

		public bool IsActiveMission
		{
			get
			{
				return _isMissionActive;
			}
		}

		public bool IsEnableModeSelectType()
		{
			int index = _dispCardMax / 2;
			int index2 = -1;
			if (!SearchModeIndex((ModeSelectType)_objModeSelectTypeListCard[index], out index2))
			{
				return false;
			}
			return _modeSelectTypeEnable[index2];
		}

		public bool IsEndAnim(Animator anim)
		{
			if (anim == null || anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
			{
				return true;
			}
			return false;
		}

		public void SetActiveChildren(GameObject obj, bool active)
		{
			int childCount = obj.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				obj.transform.GetChild(i).gameObject.SetActive(active);
			}
		}

		public void HeadphoneVolumeViewUpdate(float add)
		{
			Animator component = _settingVolumeMinus.GetComponent<Animator>();
			Animator component2 = _settingVolumePlus.GetComponent<Animator>();
			syncTime += add / 1000f;
			component.SetFloat(Sync, syncTime);
			component2.SetFloat(Sync, syncTime);
			if (1f < syncTime)
			{
				syncTime = 0f;
			}
		}

		public void OKButtonAnim(InputManager.ButtonSetting button)
		{
			int animationActive = 0;
			if (!_isBlockingDecideCredit && _isCheckOK && !_isOK && _isAwake && !_isDecidedEntry && !_isCanceledEntry && IsEnableModeSelectType() && !_isRight && !_isLeft && !_isGrayOKButton)
			{
				_buttonController.SetAnimationActive(animationActive);
				_isOK = true;
			}
		}

		public void TimeSkipButtonAnim(InputManager.ButtonSetting button)
		{
			int animationActive = 1;
			if (_isCheckTimeSkip && !_isTimeSkip && _isAwake && !_isDecidedEntry && !_isCanceledEntry && !_isInvisibleTimeSkip)
			{
				_buttonController.SetAnimationActive(animationActive);
			}
		}

		public void BackButtonAnim(InputManager.ButtonSetting button)
		{
			int animationActive = 2;
			if (_isCheckBack && !_isBack && !_isGrayBackButton)
			{
				_buttonController.SetAnimationActive(animationActive);
				_isBack = true;
			}
		}

		public void RightButtonAnim(InputManager.ButtonSetting button)
		{
			int animationActive = 3;
			switch (_button_mode)
			{
			case MonitorButtonMode.MonitorButtonModeCommon:
				animationActive = 3;
				break;
			case MonitorButtonMode.MonitorButtonModeEMoney:
				animationActive = 5;
				break;
			}
			if (_isCheckLR && !_isRight && !_isLeft && _isAwake && !_isDecidedEntry && !_isCanceledEntry)
			{
				_buttonController.SetAnimationActive(animationActive);
				_isRight = true;
			}
		}

		public void LeftButtonAnim(InputManager.ButtonSetting button)
		{
			int animationActive = 4;
			switch (_button_mode)
			{
			case MonitorButtonMode.MonitorButtonModeCommon:
				animationActive = 4;
				break;
			case MonitorButtonMode.MonitorButtonModeEMoney:
				animationActive = 6;
				break;
			}
			if (_isCheckLR && !_isRight && !_isLeft && _isAwake && !_isDecidedEntry && !_isCanceledEntry)
			{
				_buttonController.SetAnimationActive(animationActive);
				_isLeft = true;
			}
		}

		public void BalanceButtonAnim(InputManager.ButtonSetting button)
		{
			int animationActive = 7;
			if (_isCheckBalance && !_isBalance && !_isGrayBalanceButton)
			{
				_buttonController.SetAnimationActive(animationActive);
				_isBalance = true;
			}
		}

		public void SettingButtonAnim(InputManager.ButtonSetting button)
		{
			int animationActive = 8;
			if (_isCheckSetting && _isAwake && !_isDecidedEntry && !_isCanceledEntry)
			{
				if (!_isSetting)
				{
					_buttonController.SetAnimationActive(animationActive);
					_isSetting = true;
				}
				else
				{
					_buttonController.SetAnimationActive(animationActive);
					_isSetting = false;
				}
			}
		}

		public void MissionButtonAnim(InputManager.ButtonSetting button)
		{
			int animationActive = 9;
			if (_isCheckMission && _isAwake && !_isDecidedEntry && !_isCanceledEntry)
			{
				_buttonController.SetAnimationActive(animationActive);
				_isMission = !_isMission;
			}
		}

		public void ToggleButtonAnim(InputManager.TouchPanelArea button)
		{
			int num = 0;
			switch (button)
			{
			case InputManager.TouchPanelArea.A1:
			case InputManager.TouchPanelArea.D2:
				num = 0;
				break;
			case InputManager.TouchPanelArea.E2:
				num = 1;
				break;
			case InputManager.TouchPanelArea.B2:
				num = 2;
				break;
			case InputManager.TouchPanelArea.B3:
				num = 3;
				break;
			}
			if (_callSettingToggleID[num] == -1 && _isAwake && !_isDecidedEntry && !_isCanceledEntry && _isSettingEnable[num])
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
				if (_isSettingToggleState[num])
				{
					_animSetting[num].Play("On_Off", 0, 0f);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, _monitorID);
					_isSettingToggleState[num] = false;
				}
				else
				{
					_animSetting[num].Play("Off_On", 0, 0f);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, _monitorID);
					_isSettingToggleState[num] = true;
				}
				switch (num)
				{
				case 0:
					userData.Extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCodeRead, _isSettingToggleState[num]);
					break;
				case 1:
					userData.Extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoIconPhotoShoot, _isSettingToggleState[num]);
					break;
				case 2:
					userData.Extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCharaSelect, _isSettingToggleState[num]);
					break;
				case 3:
					userData.Extend.ExtendContendBit.SetFlag(ExtendContentBitID.PhotoAgree, _isSettingToggleState[num]);
					break;
				}
				_callSettingToggleID[num] = num;
				_toggleWaitCount[num] = 0;
			}
		}

		public void VolumeButtonAnim(InputManager.TouchPanelArea button, bool isHold = false)
		{
			Animator animator = null;
			int num = 0;
			switch (button)
			{
			case InputManager.TouchPanelArea.E6:
				num = 0;
				break;
			case InputManager.TouchPanelArea.E4:
				num = 1;
				break;
			}
			if (_callSettingVolumeID != -1 || !_isAwake || _isDecidedEntry || _isCanceledEntry)
			{
				return;
			}
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
			bool flag = true;
			switch (num)
			{
			case 0:
				animator = _settingVolumeMinus.GetComponent<Animator>();
				if (_volumeValue <= 5)
				{
					flag = false;
				}
				_volumeValue -= 5;
				if (_volumeValue < 0)
				{
					_volumeValue = 0;
				}
				break;
			case 1:
				animator = _settingVolumePlus.GetComponent<Animator>();
				if (_volumeValue >= 100)
				{
					flag = false;
				}
				_volumeValue += 5;
				if (_volumeValue > 100)
				{
					_volumeValue = 100;
				}
				break;
			}
			int num2 = 0;
			num2 = _volumeValue - 5;
			num2 /= 5;
			if (num2 <= 0)
			{
				num2 = 0;
			}
			if (num2 >= 19)
			{
				num2 = 19;
			}
			userData.Option.HeadPhoneVolume = (OptionHeadphonevolumeID)num2;
			SoundManager.SetHeadPhoneVolume(_monitorID, userData.Option.HeadPhoneVolume.GetValue());
			if (flag)
			{
				if (isHold)
				{
					animator.Play("Hold", 0, 0f);
				}
				else
				{
					animator.Play("Press", 0, 0f);
				}
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, _monitorID);
				_isHoldVolume = isHold;
			}
			_callSettingVolumeID = num;
			_volumeWaitCount = 0;
		}

		public void SelectButtonAnim(InputManager.ButtonSetting button)
		{
			if (_isAwake && !_isDecidedEntry && !_isCanceledEntry && !_isBlockingDecideBalance && !_isBalanceNetworkDisconnection && GotoBalance() && AMDaemon.EMoney.IsAuthCompleted && AMDaemon.EMoney.Operation.CanOperateDeal && !_isSelectButton)
			{
				_isSelectButton = true;
			}
		}

		public void isOKTimerZero()
		{
			if (_isOK)
			{
				_timer = 0;
			}
		}

		public void OKStart(bool isChangeSE = false)
		{
			if (!_isEnableOK)
			{
				_isEnableOK = true;
				_buttonController.SetVisible(true, default(int));
				_buttonController.ChangeBottonSE(ButtonControllerBase.FlatButtonType.Ok, isChangeSE);
				_isCheckOK = true;
			}
		}

		public void ResetOKStart()
		{
			if (_isEnableOK)
			{
				_buttonController.SetVisible(false, default(int));
				_buttonController.ChangeBottonSE(ButtonControllerBase.FlatButtonType.Ok);
			}
			_isEnableOK = false;
			_isCheckOK = false;
			_isOK = false;
		}

		public void TimeSkipStart(bool isInvisible = false)
		{
			if (!_isEnableTimeSkip)
			{
				_isEnableTimeSkip = true;
				if (!isInvisible)
				{
					_buttonController.SetVisible(true, 1);
				}
				_isInvisibleTimeSkip = isInvisible;
				_isCheckTimeSkip = true;
			}
		}

		public void ResetTimeSkipStart(bool isInvisible = false)
		{
			if (_isEnableTimeSkip)
			{
				if (!isInvisible)
				{
					_buttonController.SetVisible(false, 1);
				}
				_isInvisibleTimeSkip = isInvisible;
			}
			_isEnableTimeSkip = false;
			_isCheckTimeSkip = false;
			_isTimeSkip = false;
		}

		public void isBackedTimerZero()
		{
			if (_isBack)
			{
				_timer = 0;
			}
		}

		public void BackStart()
		{
			if (!_isEnableBack)
			{
				_isEnableBack = true;
				_buttonController.SetVisible(true, 2);
				_isCheckBack = true;
			}
		}

		public void ResetBackStart()
		{
			if (_isEnableBack)
			{
				_buttonController.SetVisible(false, 2);
			}
			_isEnableBack = false;
			_isCheckBack = false;
			_isBack = false;
		}

		public void BalanceStart()
		{
			if (!_isEnableBalance)
			{
				_isEnableBalance = true;
				_buttonController.SetVisible(true, 7);
				_isCheckBalance = true;
			}
		}

		public void ResetBalanceStart()
		{
			if (_isEnableBalance)
			{
				_buttonController.SetVisible(false, 7);
			}
			_isEnableBalance = false;
			_isCheckBalance = false;
			_isBalance = false;
		}

		public int GetMiniSelectorTexID(int id, bool enable = false)
		{
			int result = 0;
			switch (id)
			{
			case 0:
				result = 0;
				break;
			case 1:
				result = (enable ? 1 : 2);
				break;
			case 2:
				result = (enable ? 3 : ((_isEntryNum != 2) ? 4 : 5));
				break;
			}
			return result;
		}

		public int GetSelectorCreditNum(int id, bool isNewAime = false)
		{
			int result = 1;
			if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsFreePlay())
			{
				result = 0;
			}
			else if (!isNewAime)
			{
				switch (id)
				{
				case 0:
					result = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.GameCostEnoughPlay();
					break;
				case 1:
					result = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.GameCostEnoughPlay();
					break;
				case 2:
					result = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.GameCostEnoughFreedom();
					break;
				}
			}
			else
			{
				result = 0;
			}
			return result;
		}

		public void SetNeedCreditNum()
		{
			GameObject gameObject = null;
			string text = "";
			gameObject = _creditWindow.transform.GetChild(0).GetChild(1).gameObject;
			text = ((!_isNeedCreditFraction) ? (_needCreditNum.ToString("0") + " " + CommonMessageID.CreditInsertCoin.GetName()) : ((_needCreditNumerator == 0) ? (_needCreditNum.ToString("0") + " " + CommonMessageID.CreditInsertCoin.GetName()) : ((_needCreditNum != 0 || _needCreditNumerator <= 0) ? (_needCreditNum.ToString("0") + " " + _needCreditNumerator.ToString("0") + "/" + _needCreditDenominator.ToString("0") + " " + CommonMessageID.CreditInsertCoin.GetName()) : (_needCreditNumerator.ToString("0") + "/" + _needCreditDenominator.ToString("0") + " " + CommonMessageID.CreditInsertCoin.GetName()))));
			gameObject.transform.GetChild(1).GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = text;
		}

		public bool IsEnoughCreditNum()
		{
			if (_isNeedCreditFraction)
			{
				if (_needCreditNum > 0 || _needCreditNumerator > 0 || _needCreditNum == -1)
				{
					return false;
				}
				return true;
			}
			if (_needCreditNum > 0 || _needCreditNum == -1)
			{
				return false;
			}
			return true;
		}

		public int GetBigSelectorTexID(int id)
		{
			int result = 0;
			switch (id)
			{
			case 0:
				result = 1;
				break;
			case 1:
				result = 2;
				break;
			case 2:
				result = 0;
				break;
			}
			return result;
		}

		public ModeSelectBigCardController.UIType ConvertModeSelectTypeToUIType(ModeSelectType modeSelectType)
		{
			ModeSelectBigCardController.UIType result = ModeSelectBigCardController.UIType.Normal;
			switch (modeSelectType)
			{
			case ModeSelectType.ModeSelectTypeNormal:
				result = ModeSelectBigCardController.UIType.Normal;
				break;
			case ModeSelectType.ModeSelectTypeFreedom:
				result = ModeSelectBigCardController.UIType.Freedom;
				break;
			case ModeSelectType.ModeSelectTypeDani:
				result = ModeSelectBigCardController.UIType.Dani;
				break;
			}
			return result;
		}

		public void SetModeSelectTypeDisable(int id)
		{
			int index = -1;
			if (SearchModeIndex((ModeSelectType)id, out index))
			{
				_modeSelectTypeEnable[index] = false;
			}
		}

		private bool SearchModeIndex(ModeSelectType modeSelectType, out int index)
		{
			index = -1;
			for (int i = 0; i < _modeSelectBaseType.Count; i++)
			{
				if (modeSelectType == (ModeSelectType)_modeSelectBaseType[i])
				{
					index = i;
					return true;
				}
			}
			return false;
		}

		public bool IsToggleAnim()
		{
			bool result = false;
			for (int i = 0; i < _toggleMax; i++)
			{
				if (_callSettingToggleID[i] != -1)
				{
					result = true;
					break;
				}
			}
			return result;
		}

		public bool IsToggleAnim(int id)
		{
			bool result = false;
			int num = id;
			if (num >= _toggleMax)
			{
				num = _toggleMax - 1;
			}
			if (num < 0)
			{
				num = 0;
			}
			if (_callSettingToggleID[num] != -1)
			{
				result = true;
			}
			return result;
		}

		public bool IsVolumeAnim(int id)
		{
			bool result = false;
			int num = id;
			if (num >= 2)
			{
				num = 1;
			}
			if (num < 0)
			{
				num = 0;
			}
			if (_callSettingVolumeID != -1)
			{
				result = true;
			}
			switch (num)
			{
			case 0:
				if (_volumeValue <= 5)
				{
					result = true;
				}
				break;
			case 1:
				if (_volumeValue >= 100)
				{
					result = true;
				}
				break;
			}
			return result;
		}

		public GameObject GetSettingBlurObject()
		{
			return _blurObject;
		}

		public void SetSettingBlur()
		{
			_blurObject.SetActive(true);
			CanvasGroup component = _blurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 1f;
			}
		}

		public void ResetSettingBlur()
		{
			_blurObject.SetActive(false);
			CanvasGroup component = _blurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 0f;
			}
		}

		public void SetBlur()
		{
			_blurObject.SetActive(true);
			CanvasGroup component = _blurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 1f;
			}
		}

		public void ResetBlur()
		{
			_blurObject.SetActive(false);
			CanvasGroup component = _blurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 0f;
			}
		}

		public void SetBlackBlur()
		{
			_blackBlurObject.SetActive(true);
			CanvasGroup component = _blackBlurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 1f;
			}
		}

		public void ResetBlackBlur()
		{
			_blackBlurObject.SetActive(false);
			CanvasGroup component = _blackBlurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 0f;
			}
		}

		public void SetLastBlur()
		{
			_lastBlur.SetActive(true);
			CanvasGroup component = _lastBlur.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 1f;
			}
		}

		public void ResetLastBlur()
		{
			_lastBlur.SetActive(false);
			CanvasGroup component = _lastBlur.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 0f;
			}
		}

		public void InitSelector()
		{
			int selectedModeID = GameManager.SelectedModeID;
			int dispCardMax = _dispCardMax;
			for (int i = 0; i < dispCardMax; i++)
			{
				int index = -1;
				SearchModeIndex((ModeSelectType)selectedModeID, out index);
				int count = _modeSelectBaseType.Count;
				index = index - _dispCardMax / 2 + i;
				index %= count;
				if (index < 0)
				{
					index = count + index;
				}
				_objModeSelectTypeListCard[i] = _modeSelectBaseType[index];
			}
		}

		public void SetMiniSelector()
		{
			MultipleImage multipleImage = null;
			int num = 0;
			int num2 = 1;
			string text = "";
			bool flag = false;
			for (int i = 0; i < _dispCardMax; i++)
			{
				num2 = GetSelectorCreditNum(_objModeSelectTypeListCard[i], _isNewAime);
				int index = -1;
				if (SearchModeIndex((ModeSelectType)_objModeSelectTypeListCard[i], out index))
				{
					flag = _modeSelectTypeEnable[index];
					text = ((!flag) ? ("<color=#a9a9a9>" + num2.ToString("0") + "</color>") : ("<color=#ffffff>" + num2.ToString("0") + "</color>"));
					multipleImage = _nullListMiniCard[i].transform.GetChild(0).GetChild(0).gameObject.GetComponent<MultipleImage>();
					if (multipleImage != null)
					{
						num = GetMiniSelectorTexID(_objModeSelectTypeListCard[i], flag);
						multipleImage.ChangeSprite(num);
					}
					_nullListMiniCard[i].transform.GetChild(0).GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				}
			}
		}

		public void SetBigSelector()
		{
			MultipleImage multipleImage = null;
			int num = 0;
			int num2 = 1;
			string text = "";
			for (int i = 0; i < _dispCardMax; i++)
			{
				num2 = GetSelectorCreditNum(_objModeSelectTypeListCard[i], _isNewAime);
				int index = -1;
				if (!SearchModeIndex((ModeSelectType)_objModeSelectTypeListCard[i], out index))
				{
					continue;
				}
				bool flag = _modeSelectTypeEnable[index];
				text = num2.ToString("0");
				multipleImage = _nullListBigCard[i].transform.GetChild(0).GetChild(0).gameObject.GetComponent<MultipleImage>();
				if (multipleImage != null)
				{
					num = GetBigSelectorTexID(_objModeSelectTypeListCard[i]);
					multipleImage.ChangeSprite(num);
				}
				_nullListBigCard[i].transform.GetChild(0).GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				ModeSelectBigCardController component = _nullListBigCard[i].transform.GetChild(0).GetComponent<ModeSelectBigCardController>();
				if (component != null)
				{
					ModeSelectBigCardController.UIType type = ConvertModeSelectTypeToUIType((ModeSelectType)_objModeSelectTypeListCard[i]);
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
					int index2 = _dispCardMax / 2;
					component.SetUIType(type, userData, _objModeSelectTypeListCard[index2] == 0);
					if (userData.IsEntry)
					{
						component.SetUIDetail(type, num2, userData);
					}
				}
			}
		}

		public bool GotoBalance()
		{
			int num = 14;
			bool flag = false;
			if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsFreePlay() || !Singleton<OperationManager>.Instance.IsCoinAcceptable())
			{
				flag = false;
			}
			else if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.NowCredit > num)
			{
				flag = false;
			}
			else
			{
				flag = true;
				if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.NowCredit == num)
				{
					flag = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.CoinToCredit <= 1 || SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.Remain == 0;
				}
			}
			return flag;
		}

		public void CreateMissionNoticeObject()
		{
			_missionNoticeObj = Object.Instantiate(_missionNoticePrefab, Main.transform);
			_missionNoticeAnim = _missionNoticeObj.GetComponent<Animator>();
		}

		public void SetActiveMissionNoticeObject(bool isActive)
		{
			if (!_isMissionActive)
			{
				isActive = false;
			}
			_missionNoticeAnim.SetTrigger(isActive ? "In" : "Out");
		}

		public override void Initialize(int monIndex, bool active)
		{
			_monitorID = monIndex;
			base.Initialize(_monitorID, active);
			_settingMiniWindow.SetActive(false);
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
			if (userData.IsEntry)
			{
				MechaManager.LedIf[monIndex].ButtonLedReset();
			}
			else
			{
				Color item = new Color(0f, 0f, 0f, 1f);
				int num = MechaManager.LedIf.Length;
				int num2 = 0;
				int num3 = 0;
				int num4 = num;
				switch (_monitorID)
				{
				case 0:
					num3 = 0;
					num4 = num / 2;
					break;
				case 1:
					num3 = num / 2;
					num4 = num;
					break;
				}
				num4--;
				if (num4 < 0)
				{
					num4 = 0;
				}
				List<IO.Jvs.LedPwmFadeParam> list = new List<IO.Jvs.LedPwmFadeParam>();
				List<Color> list2 = new List<Color> { item, item };
				for (int i = 0; i < list2.Count; i++)
				{
					list.Add(new IO.Jvs.LedPwmFadeParam
					{
						StartFadeColor = list2[i],
						EndFadeColor = list2[(i + 1) % list2.Count],
						FadeTime = 4000L,
						NextIndex = (i + 1) % list2.Count
					});
				}
				Bd15070_4IF[] ledIf = MechaManager.LedIf;
				foreach (Bd15070_4IF bd15070_4IF in ledIf)
				{
					if (num2 >= num3 && num2 <= num4)
					{
						bd15070_4IF.SetColorMultiAutoFade(list);
					}
					num2++;
				}
			}
			_textDecideMessage.text = CommonMessageID.ModeSelectDecide.GetName();
			_textEntryWait.text = CommonMessageID.ModeSelectEntryWait.GetName();
			_textEntryWaitCircle.text = CommonMessageID.ModeSelectEntryWait.GetName();
			_isEntry = userData.IsEntry;
			_isGuest = userData.IsGuest();
			_isEntryNum = 1;
			_isDecidedEntryNum = 0;
			_isCanceledEntryNum = 0;
			_active_mode = ModeSelectProcess.ProccessActiveMode.Individual;
			_timer = 0;
			_sub_count = 0;
			_baseBigPosY = 84f;
			_isDispInfoWindow = false;
			_isChangeSibling = false;
			_info_state = InfoWindowState.None;
			_info_timer = 0u;
			_info_count = 0u;
			for (int k = 0; k < 3; k++)
			{
				_modeSelectBaseType.Add(k);
				_modeSelectTypeEnable.Add(true);
			}
			if (_isEntry)
			{
				SetEntryInfo();
			}
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			GameObject gameObject3 = null;
			Table table = Table.None;
			int monitorID = _monitorID;
			int num5 = 0;
			if (_isEntry)
			{
				List<int> selectedCardList = userData.Extend.SelectedCardList;
				if (selectedCardList.Count > 0 && selectedCardList[0] != 0)
				{
					num5 = selectedCardList[0];
				}
				CodeReadProcess.CardStatus status;
				UserCard userCard = CodeReadProcess.GetUserCard(monitorID, num5, out status);
				bool flag = false;
				if (userCard != null)
				{
					flag = CodeReadProcess.IsInPeriod(userCard.startDate, userCard.endDataDate) && status == CodeReadProcess.CardStatus.Normal;
				}
				if (userCard == null || !flag)
				{
					UserCard enableUserCard = CodeReadProcess.GetEnableUserCard(monitorID);
					if (enableUserCard != null)
					{
						userCard = enableUserCard;
						num5 = enableUserCard.cardTypeId;
						status = CodeReadProcess.CardStatus.Normal;
						flag = true;
						userData.Extend.UpsertCardLog(num5);
					}
				}
				Singleton<UserDataManager>.Instance.GetUserData(monitorID).Detail.CardType = ((!flag) ? 1 : num5);
				if (userCard == null || status == CodeReadProcess.CardStatus.Unowned)
				{
					Singleton<UserDataManager>.Instance.GetUserData(monitorID).Detail.CardType = 0;
				}
			}
			table = (Table)userData.Detail.CardType;
			bool flag2 = false;
			int num6 = -1;
			switch (table)
			{
			case Table.FreedomPass:
				flag2 = true;
				num6 = 0;
				break;
			case Table.GoldPass:
				flag2 = true;
				num6 = 1;
				break;
			case Table.OutOfEffect:
				flag2 = true;
				num6 = 2;
				break;
			}
			if (flag2)
			{
				_cardPassIcon.SetActive(true);
				SetActiveChildren(_cardPassIcon, false);
				if (num6 != -1)
				{
					_cardPassIcon.transform.GetChild(num6).gameObject.SetActive(true);
				}
			}
			else
			{
				_cardPassIcon.SetActive(false);
			}
			GameObject gameObject4 = _masterNullSelector.gameObject.transform.parent.gameObject;
			gameObject = _masterNull.gameObject.transform.parent.gameObject;
			gameObject3 = _masterNullSelector.transform.GetChild(0).GetChild(1).gameObject;
			for (int l = 0; l < _dispCardMax; l++)
			{
				_nullListMiniCard.Add(gameObject3.transform.GetChild(l).gameObject);
			}
			int num7 = _dispCardMax / 2;
			for (int m = 0; m < _dispCardMax; m++)
			{
				int count = _modeSelectBaseType.Count;
				int num8 = m - num7;
				num8 %= count;
				if (num8 < 0)
				{
					num8 = count - num8 * -1;
					num8 %= count;
				}
				_objModeSelectTypeListCard.Add(_modeSelectBaseType[num8]);
			}
			SetMiniSelector();
			gameObject2 = _masterNullSelector.transform.GetChild(0).GetChild(2).gameObject;
			for (int n = 0; n < _dispCardMax; n++)
			{
				_nullListBigCard.Add(gameObject2.transform.GetChild(n).gameObject);
			}
			for (int num9 = 0; num9 < _dispCardMax; num9++)
			{
				_nullListBigCard[num9].transform.GetChild(0).GetChild(0).GetChild(0)
					.gameObject.SetActive(false);
			}
			int index = _dispCardMax / 2;
			_nullListBigCard[index].transform.GetChild(0).GetChild(0).GetChild(0)
				.gameObject.SetActive(true);
			SetBigSelector();
			_settingWindow.transform.parent.gameObject.SetActive(true);
			_settingWindow.SetActive(true);
			for (int num10 = 0; num10 < _toggleMax; num10++)
			{
				_callSettingToggleID[num10] = -1;
				_toggleWaitCount[num10] = 0;
			}
			_callSettingVolumeID = -1;
			_volumeWaitCount = 0;
			_settingWindow.GetComponent<Animator>().Play("In", 0, 1f);
			for (int num11 = 0; num11 < _toggleMax; num11++)
			{
				_nullSetting.Add(_settingWindow.transform.GetChild(0).GetChild(num11 + 2).gameObject);
				_isSettingToggleState.Add(true);
				_isSettingEnable.Add(true);
			}
			for (int num12 = 0; num12 < _toggleMax; num12++)
			{
				_animSetting.Add(_nullSetting[num12].transform.GetChild(0).GetChild(4).gameObject.GetComponent<Animator>());
			}
			bool value = userData.Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.GotoCodeRead);
			bool value2 = userData.Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.GotoIconPhotoShoot);
			bool value3 = userData.Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.PhotoAgree);
			bool value4 = userData.Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.GotoCharaSelect);
			int num13 = 0;
			num13 = (int)userData.Option.HeadPhoneVolume;
			if (num13 <= 0)
			{
				num13 = 0;
			}
			if (num13 >= 19)
			{
				num13 = 19;
			}
			userData.Option.HeadPhoneVolume = (OptionHeadphonevolumeID)num13;
			_volumeValue = num13 * 5 + 5;
			_isSettingToggleState[0] = value;
			_isSettingEnable[0] = true;
			_isSettingToggleState[1] = value2;
			_isSettingEnable[1] = true;
			_isSettingToggleState[2] = value4;
			_isSettingEnable[2] = true;
			_isSettingToggleState[3] = value3;
			_isSettingEnable[3] = true;
			bool flag3 = false;
			for (int num14 = 0; num14 < _toggleMax; num14++)
			{
				flag3 = _isSettingEnable[num14];
				_nullSetting[num14].transform.GetChild(0).GetChild(5).gameObject.SetActive(!flag3);
				if (_isSettingToggleState[num14])
				{
					_animSetting[num14].Play("On_Loop", 0, 0f);
				}
				else
				{
					_animSetting[num14].Play("Off_Loop", 0, 0f);
				}
				_nullSetting[num14].transform.GetChild(0).GetChild(4).GetChild(2)
					.gameObject.SetActive(false);
			}
			float fillAmount = (float)_volumeValue / 100f;
			_headphoneVolume.GetComponent<Image>().fillAmount = fillAmount;
			string text = (_volumeValue / 5).ToString("0");
			_headphoneVolumeDigit.GetComponent<TextMeshProUGUI>().text = text;
			_creditWindow.SetActive(false);
			_emoneyWindow.SetActive(false);
			_entryInfoWindow.SetActive(false);
			_messageWindow.SetActive(false);
			_balanceCommon.Initialize(_monitorID, _creditWindow, _emoneyWindow, _buttonController);
			_balanceCommon.SetMode(BalanceCommon.ParentMode.ParentModeModeSelect, this, null);
			if (_isEntry)
			{
				_balanceCommon._nEMoneyPreviousBrandTypeID = Singleton<UserDataManager>.Instance.GetUserData(_monitorID).Detail.LastSelectEMoney - 1;
			}
			if (_isEntry)
			{
				_isAwake = true;
				if (userData.UserType == UserData.UserIDType.New)
				{
					_isNewAime = true;
				}
				_isMissionActive = userData.IsActiveMission();
				if (_isMissionActive)
				{
					_missionWindowUI = _missionWindow.GetComponent<MissionWindowUI>();
					_missionWindowUI.Initialize(monitorIndex);
					_isMissionComplete = userData.IsMissionComplete();
				}
			}
			if (!_isAwake)
			{
				for (int num15 = 0; num15 < gameObject.transform.childCount; num15++)
				{
					gameObject.transform.GetChild(num15).gameObject.SetActive(false);
				}
				_settingWindow.SetActive(false);
				_missionWindow.SetActive(false);
				_state = MonitorState.End;
				return;
			}
			if (!Singleton<UserDataManager>.Instance.GetUserData(_monitorID).Detail.ContentBit.IsFlagOn(ContentBitID.FirstLoginBonus))
			{
				_isInvisibleButtonDispInfoWindow = true;
			}
			for (int num16 = 0; num16 < _dispCardMax; num16++)
			{
				CommonValue item2 = new CommonValue();
				_valueListMiniCardPosX.Add(item2);
			}
			for (int num17 = 0; num17 < _dispCardMax; num17++)
			{
				CommonValue item3 = new CommonValue();
				_valueListMiniCardScaleXY.Add(item3);
			}
			for (int num18 = 0; num18 < _dispCardMax; num18++)
			{
				CommonValue item4 = new CommonValue();
				_valueListBigCardPosX.Add(item4);
			}
			for (int num19 = 0; num19 < _dispCardMax; num19++)
			{
				CommonValue item5 = new CommonValue();
				_valueListBigCardScaleXY.Add(item5);
			}
			_buttonController.Initialize(_monitorID);
			CreateMissionNoticeObject();
			Image image = null;
			GameObject obj = _buttonController.transform.GetChild(2).GetChild(0).GetChild(0)
				.gameObject;
			obj.SetActive(false);
			image = obj.transform.GetChild(0).gameObject.GetComponent<Image>();
			if (image != null)
			{
				image.preserveAspect = true;
				image.SetNativeSize();
			}
			obj.SetActive(true);
			GameObject obj2 = _buttonController.transform.GetChild(7).GetChild(0).GetChild(0)
				.gameObject;
			obj2.SetActive(false);
			image = obj2.transform.GetChild(0).gameObject.GetComponent<Image>();
			if (image != null)
			{
				image.preserveAspect = true;
				image.SetNativeSize();
			}
			_buttonController.transform.GetChild(7).GetChild(0).GetChild(1)
				.gameObject.transform.localRotation = Quaternion.Euler(0f, -180f, 0f);
			obj2.SetActive(true);
			GameObject obj3 = _buttonController.transform.GetChild(10).GetChild(0).GetChild(0)
				.gameObject;
			obj3.SetActive(false);
			image = obj3.transform.GetChild(0).gameObject.GetComponent<Image>();
			if (image != null)
			{
				image.preserveAspect = true;
				image.SetNativeSize();
			}
			obj3.SetActive(true);
			_buttonController.SetVisible(false, 3);
			_buttonController.SetVisible(false, 4);
			_buttonController.SetVisible(false, default(int));
			_buttonController.SetVisible(false, 1);
			_buttonController.SetVisible(false, 2);
			_buttonController.SetVisible(false, 8);
			_buttonController.SetVisible(false, 9);
			_buttonController.SetVisibleImmediate(false, 5);
			_buttonController.SetVisibleImmediate(false, 6);
			_buttonController.SetVisible(false, 7);
			_messageWindow.transform.GetChild(0).GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = "";
			_state = MonitorState.None;
			DebugNGDownLoadMusicList obj4 = debugNGDownLoadMusicList;
			if ((object)obj4 != null)
			{
				obj4.SetVisable(false);
			}
		}

		public void SetGotoParam()
		{
			if (_isAwake && _isDecidedEntry)
			{
				GameManager.IsGotoCodeRead |= _isSettingToggleState[0];
				GameManager.IsGotoPhotoShoot |= _isSettingToggleState[1];
				GameManager.IsGotoCharacterSelect |= _isSettingToggleState[2];
				GameManager.IsPhotoAgree |= _isSettingToggleState[3];
			}
		}

		private void SetCurrentHeadPhoneVolume()
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
			int num = 0;
			num = (int)userData.Option.HeadPhoneVolume;
			if (num <= 0)
			{
				num = 0;
			}
			if (num >= 19)
			{
				num = 19;
			}
			userData.Option.HeadPhoneVolume = (OptionHeadphonevolumeID)num;
			_volumeValue = num * 5 + 5;
			float fillAmount = (float)_volumeValue / 100f;
			_headphoneVolume.GetComponent<Image>().fillAmount = fillAmount;
			string text = (_volumeValue / 5).ToString("0");
			_headphoneVolumeDigit.GetComponent<TextMeshProUGUI>().text = text;
		}

		public void SetNextState(MonitorState _next, bool _forced = false)
		{
			if (_active_mode == ModeSelectProcess.ProccessActiveMode.Common)
			{
				if (_forced)
				{
					_state = _next;
				}
			}
			else
			{
				_state = _next;
			}
		}

		public void ChangeOKButtonColor()
		{
			if (_state <= MonitorState.CreditJudgeInit)
			{
				Image image = null;
				if (_isGrayOKButton && IsEnableModeSelectType())
				{
					image = _buttonController.transform.GetChild(4).GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Image>();
					if (image != null)
					{
						image.color = new Color(1f, 1f, 1f, 1f);
					}
					_isGrayOKButton = false;
					_buttonController.ChangeOKButtonColor(_isGrayOKButton);
				}
				else if (!_isGrayOKButton && !IsEnableModeSelectType())
				{
					image = _buttonController.transform.GetChild(4).GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Image>();
					if (image != null)
					{
						image.color = new Color(0.5019608f, 0.5019608f, 0.5019608f, 1f);
					}
					_isGrayOKButton = true;
					_buttonController.ChangeOKButtonColor(_isGrayOKButton);
				}
			}
			else
			{
				if (!_isRequestChangeOKButtonColor)
				{
					return;
				}
				Image image2 = null;
				if (_isSetGrayOKButton)
				{
					if (!_isGrayOKButton && !_isGrayOKButton)
					{
						image2 = _buttonController.transform.GetChild(4).GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Image>();
						if (image2 != null)
						{
							image2.color = new Color(0.5019608f, 0.5019608f, 0.5019608f, 1f);
						}
						_isGrayOKButton = true;
						_buttonController.ChangeOKButtonColor(_isGrayOKButton);
					}
				}
				else if (!_isSetGrayOKButton)
				{
					if (_isGrayOKButton)
					{
						image2 = _buttonController.transform.GetChild(4).GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Image>();
						if (image2 != null)
						{
							image2.color = new Color(1f, 1f, 1f, 1f);
						}
						_isGrayOKButton = false;
						_buttonController.ChangeOKButtonColor(_isGrayOKButton);
					}
					else
					{
						bool isGrayOKButton = _isGrayOKButton;
					}
				}
				_isRequestChangeOKButtonColor = false;
			}
		}

		public void ChangeBackButtonColor()
		{
			if (!_isRequestChangeBackButtonColor)
			{
				return;
			}
			Image image = null;
			if (_isSetGrayBackButton)
			{
				if (!_isGrayBackButton && !_isGrayBackButton)
				{
					image = _buttonController.transform.GetChild(6).GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Image>();
					if (image != null)
					{
						image.color = new Color(0.5019608f, 0.5019608f, 0.5019608f, 1f);
					}
					_isGrayBackButton = true;
					_buttonController.ChangeBackButtonColor(_isGrayBackButton);
				}
			}
			else if (!_isSetGrayBackButton)
			{
				if (_isGrayBackButton)
				{
					image = _buttonController.transform.GetChild(6).GetChild(0).gameObject.transform.GetChild(0).gameObject.GetComponent<Image>();
					if (image != null)
					{
						image.color = new Color(1f, 1f, 1f, 1f);
					}
					_isGrayBackButton = false;
					_buttonController.ChangeBackButtonColor(_isGrayBackButton);
				}
				else
				{
					bool isGrayBackButton = _isGrayBackButton;
				}
			}
			_isRequestChangeBackButtonColor = false;
		}

		public void ChangeBalanceButtonColor()
		{
			if (!_isRequestChangeBalanceButtonColor)
			{
				return;
			}
			Image image = null;
			if (_isSetGrayBalanceButton)
			{
				if (!_isGrayBalanceButton && !_isGrayBalanceButton)
				{
					image = _buttonController.transform.GetChild(1).GetChild(0).GetChild(0)
						.gameObject.transform.GetChild(0).gameObject.GetComponent<Image>();
					if (image != null)
					{
						image.color = new Color(0.5019608f, 0.5019608f, 0.5019608f, 1f);
					}
					_isGrayBalanceButton = true;
					_buttonController.ChangeBalanceButtonColor(_isGrayBalanceButton);
				}
			}
			else if (!_isSetGrayBalanceButton)
			{
				if (_isGrayBalanceButton)
				{
					image = _buttonController.transform.GetChild(1).GetChild(0).GetChild(0)
						.gameObject.transform.GetChild(0).gameObject.GetComponent<Image>();
					if (image != null)
					{
						image.color = new Color(1f, 1f, 1f, 1f);
					}
					_isGrayBalanceButton = false;
					_buttonController.ChangeBalanceButtonColor(_isGrayBalanceButton);
				}
				else
				{
					bool isGrayBalanceButton = _isGrayBalanceButton;
				}
			}
			_isRequestChangeBalanceButtonColor = false;
		}

		public override void ViewUpdate()
		{
			HeadphoneVolumeViewUpdate(GameManager.GetGameMSecAdd());
			if (_active_mode != ModeSelectProcess.ProccessActiveMode.Common && _timer > 0)
			{
				_timer--;
			}
			if (_balanceCommon._timer > 0)
			{
				_balanceCommon._timer--;
			}
			ChangeOKButtonColor();
			ChangeBackButtonColor();
			ChangeBalanceButtonColor();
			switch (_state)
			{
			case MonitorState.None:
				SetNextState(MonitorState.Init);
				break;
			case MonitorState.Init:
				_settingWindow.SetActive(false);
				_isCheckOK = false;
				_isCheckLR = false;
				_isCheckSetting = false;
				_isCheckMission = false;
				_masterNull.GetComponent<Animator>().Play("In", 0, 0f);
				_nullListMiniCard[0].SetActive(false);
				_nullListMiniCard[4].SetActive(false);
				SetNextState(MonitorState.SelectCardFadeInJudge);
				break;
			case MonitorState.SelectCardFadeInJudge:
			{
				_buttonController.SetVisibleImmediate(false, 5);
				_buttonController.SetVisibleImmediate(false, 6);
				bool flag = Singleton<CourseManager>.Instance.FirstSinRankAdd(_monitorID);
				UserData userData3 = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
				if ((!userData3.Detail.ContentBit.IsFlagOn(ContentBitID.FirstModeSelect) || (!userData3.Detail.ContentBit.IsFlagOn(ContentBitID.FirstMission) && _isMissionActive)) && !userData3.IsNewUser())
				{
					if (!userData3.Detail.ContentBit.IsFlagOn(ContentBitID.FirstModeSelect))
					{
						_windowMessageList.Add(WindowMessageID.ModeSelectFirst);
					}
					if (!userData3.Detail.ContentBit.IsFlagOn(ContentBitID.FirstMission) && _isMissionActive)
					{
						_windowMessageList.Add(WindowMessageID.Mission);
					}
					if (flag)
					{
						_windowMessageList.Add(WindowMessageID.ModeSelectSinRankAdd);
					}
					_isDispInfoWindow = true;
					_info_state = InfoWindowState.None;
					_info_timer = 0u;
					_state = MonitorState.SelectCardFadeInJudgeWait;
				}
				else if (flag)
				{
					_windowMessageList.Add(WindowMessageID.ModeSelectSinRankAdd);
					_isDispInfoWindow = true;
					_info_state = InfoWindowState.None;
					_info_timer = 0u;
					_state = MonitorState.SelectCardFadeInJudgeWait;
				}
				else
				{
					_state = MonitorState.SelectCardFadeInWait;
				}
				break;
			}
			case MonitorState.SelectCardFadeInJudgeWait:
				if (!_isDispInfoWindow)
				{
					_state = MonitorState.SelectCardFadeInWait;
				}
				else if (_isInfoWindowVoice && !_isCallVoice)
				{
					_isCallVoice = true;
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000228, _monitorID);
				}
				break;
			case MonitorState.SelectCardFadeInWait:
				if (_timer == 0)
				{
					float value = Singleton<UserDataManager>.Instance.GetUserData(_monitorID).Option.HeadPhoneVolume.GetValue();
					if (GameManager.IsSelectContinue[_monitorID])
					{
						_volumeFadeIn.start = value;
						_volumeFadeIn.current = value;
					}
					else
					{
						_volumeFadeIn.start = 0.05f;
						_volumeFadeIn.current = 0.05f;
					}
					_volumeFadeIn.end = value;
					_volumeFadeIn.diff = (_volumeFadeIn.end - _volumeFadeIn.start) / 30f;
					_timer = 30;
					_state = MonitorState.SelectCardFadeInSync;
				}
				break;
			case MonitorState.SelectCardFadeInSync:
				if (_timer == 0)
				{
					SoundManager.SetHeadPhoneVolume(_monitorID, _volumeFadeIn.end);
					_state = MonitorState.SelectCardFadeInSyncWait;
				}
				else if (!_volumeFadeIn.UpdateValue())
				{
					SoundManager.SetHeadPhoneVolume(_monitorID, _volumeFadeIn.current);
				}
				break;
			case MonitorState.SelectCardWaitInit:
				if (_timer == 0)
				{
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000263, _monitorID);
					_buttonController.SetVisibleImmediate(false, 5);
					_buttonController.SetVisibleImmediate(false, 6);
					_buttonController.SetVisible(true, 3);
					_buttonController.SetVisibleFlip(true, true, 4);
					_buttonController.SetVisible(false, 1);
					_buttonController.SetVisible(_isMissionActive, 9);
					_buttonController.SetVisible(true, 8);
					SetActiveMissionNoticeObject(!_isMissionComplete);
					_isCheckLR = true;
					_isCheckSetting = true;
					_isCheckMission = true;
					_isCheckTimeSkip = true;
					_isInvisibleTimeSkip = false;
					_buttonController.ChangeButtonType(ButtonControllerBase.FlatButtonType.Ok);
					OKStart();
					TimeSkipStart(true);
					SetNextState(MonitorState.SelectCardWait);
					_sub_count = 0;
				}
				break;
			case MonitorState.SelectCardWait:
				if (_isOK || _isTimeUp)
				{
					SetNextState(MonitorState.CreditJudgeInit);
					if (_isOK)
					{
						int index6 = _dispCardMax / 2;
						int index7 = -1;
						SearchModeIndex((ModeSelectType)_objModeSelectTypeListCard[index6], out index7);
						bool num12 = _modeSelectTypeEnable[index7];
						_isDecidedOK = true;
						if (num12)
						{
							_decidedSelectModeType = _objModeSelectTypeListCard[index6];
						}
					}
					else if (_isTimeUp)
					{
						_isDecidedOK = false;
						_isDecidedEntry = false;
						_isCanceledEntry = true;
						_decidedSelectModeType = -1;
						SetNextState(MonitorState.EntryResetInit);
						if (!_isCallBlur)
						{
							_isCallBlur = true;
						}
					}
					_buttonController.SetVisible(false, 3);
					_buttonController.SetVisible(false, 4);
					_buttonController.SetVisible(false, 9);
					_buttonController.SetVisible(false, 8);
					SetActiveMissionNoticeObject(false);
					_isCheckLR = false;
					_isRight = false;
					_isLeft = false;
					_isCheckOK = false;
					_isTimeSkip = false;
					_isCheckSetting = false;
					_isCheckMission = false;
					_timer = 60;
					_nullListMiniCard[0].SetActive(false);
					_nullListMiniCard[4].SetActive(false);
					ResetOKStart();
					ResetTimeSkipStart(true);
					break;
				}
				if (_isSetting)
				{
					_settingWindow.transform.parent.gameObject.SetActive(true);
					_settingWindow.SetActive(true);
					_settingWindow.GetComponent<Animator>().Play("In", 0, 0f);
					_buttonController.ChangeButtonType(ButtonControllerBase.FlatButtonType.SettingBack);
					_isCheckLR = false;
					_isCheckSetting = false;
					_isCheckMission = false;
					_buttonController.SetVisible(false, 3);
					_buttonController.SetVisible(false, 4);
					_buttonController.SetVisible(false, 9);
					SetActiveMissionNoticeObject(false);
					_nullListMiniCard[0].SetActive(false);
					_nullListMiniCard[4].SetActive(false);
					ResetOKStart();
					SetCurrentHeadPhoneVolume();
					SetNextState(MonitorState.SettingOpen_SyncAnimWait);
					break;
				}
				if (_isMission)
				{
					_isCheckLR = false;
					_isCheckSetting = false;
					_isCheckMission = false;
					if (!_isGuest)
					{
						if (_missionWindowUI != null)
						{
							_missionWindowUI.Open();
							_buttonController.ChangeButtonType(ButtonControllerBase.FlatButtonType.MissionClose);
						}
						else
						{
							_buttonController.SetVisible(false, 9);
						}
						_buttonController.SetVisible(false, 3);
						_buttonController.SetVisible(false, 4);
						_buttonController.SetVisible(false, 8);
						SetActiveMissionNoticeObject(false);
						_nullListMiniCard[0].SetActive(false);
						_nullListMiniCard[4].SetActive(false);
						ResetOKStart();
					}
					else
					{
						_buttonController.SetVisible(false, 3);
						_buttonController.SetVisible(false, 4);
						_buttonController.SetVisible(false, 8);
						_buttonController.SetVisible(false, 9);
						SetActiveMissionNoticeObject(false);
						_nullListMiniCard[0].SetActive(false);
						_nullListMiniCard[4].SetActive(false);
						ResetOKStart();
					}
					SetNextState(MonitorState.MissionOpen_SyncAnimWait);
					break;
				}
				if (_isRight)
				{
					for (int num13 = 0; num13 < _dispCardMax; num13++)
					{
						CommonValue commonValue5 = _valueListMiniCardPosX[num13];
						CommonValue commonValue6 = _valueListMiniCardScaleXY[num13];
						commonValue5.start = _cardMiniPosX[num13];
						commonValue5.current = _cardMiniPosX[num13];
						commonValue6.start = _cardMiniScaleXY[num13];
						commonValue6.current = _cardMiniScaleXY[num13];
						if (num13 == 0)
						{
							commonValue5.end = _cardMiniPosX[num13];
							commonValue6.end = _cardMiniScaleXY[num13];
						}
						else
						{
							commonValue5.end = _cardMiniPosX[num13 - 1];
							commonValue6.end = _cardMiniScaleXY[num13 - 1];
						}
						commonValue5.diff = (commonValue5.end - commonValue5.start) / _cardMoveTime;
						commonValue6.diff = (commonValue6.end - commonValue6.start) / _cardMoveTime;
						_cardPosEnd = 0;
					}
					for (int num14 = 0; num14 < _dispCardMax; num14++)
					{
						CommonValue commonValue7 = _valueListBigCardPosX[num14];
						CommonValue commonValue8 = _valueListBigCardScaleXY[num14];
						commonValue7.start = _cardBigPosX[num14];
						commonValue7.current = _cardBigPosX[num14];
						commonValue8.start = _cardBigScaleXY[num14];
						commonValue8.current = _cardBigScaleXY[num14];
						if (num14 == 0)
						{
							commonValue7.end = _cardBigPosX[num14];
							commonValue8.end = _cardBigScaleXY[num14];
						}
						else
						{
							commonValue7.end = _cardBigPosX[num14 - 1];
							commonValue8.end = _cardBigScaleXY[num14 - 1];
						}
						commonValue7.diff = (commonValue7.end - commonValue7.start) / _cardMoveTime;
						commonValue8.diff = (commonValue8.end - commonValue8.start) / _cardMoveTime;
						_cardPosEnd = 0;
					}
					SetNextState(MonitorState.SelectCardMoveRight);
					_nullListMiniCard[4].SetActive(true);
				}
				else if (_isLeft)
				{
					for (int num15 = 0; num15 < _dispCardMax; num15++)
					{
						CommonValue commonValue9 = _valueListMiniCardPosX[num15];
						CommonValue commonValue10 = _valueListMiniCardScaleXY[num15];
						commonValue9.start = _cardMiniPosX[num15];
						commonValue9.current = _cardMiniPosX[num15];
						commonValue10.start = _cardMiniScaleXY[num15];
						commonValue10.current = _cardMiniScaleXY[num15];
						if (num15 == _dispCardMax - 1)
						{
							commonValue9.end = _cardMiniPosX[num15];
							commonValue10.end = _cardMiniScaleXY[num15];
						}
						else
						{
							commonValue9.end = _cardMiniPosX[num15 + 1];
							commonValue10.end = _cardMiniScaleXY[num15 + 1];
						}
						commonValue9.diff = (commonValue9.end - commonValue9.start) / _cardMoveTime;
						commonValue10.diff = (commonValue10.end - commonValue10.start) / _cardMoveTime;
						_cardPosEnd = 0;
					}
					for (int num16 = 0; num16 < _dispCardMax; num16++)
					{
						CommonValue commonValue11 = _valueListBigCardPosX[num16];
						CommonValue commonValue12 = _valueListBigCardScaleXY[num16];
						commonValue11.start = _cardBigPosX[num16];
						commonValue11.current = _cardBigPosX[num16];
						commonValue12.start = _cardBigScaleXY[num16];
						commonValue12.current = _cardBigScaleXY[num16];
						if (num16 == _dispCardMax - 1)
						{
							commonValue11.end = _cardBigPosX[num16];
							commonValue12.end = _cardBigScaleXY[num16];
						}
						else
						{
							commonValue11.end = _cardBigPosX[num16 + 1];
							commonValue12.end = _cardBigScaleXY[num16 + 1];
						}
						commonValue11.diff = (commonValue11.end - commonValue11.start) / _cardMoveTime;
						commonValue12.diff = (commonValue12.end - commonValue12.start) / _cardMoveTime;
						_cardPosEnd = 0;
					}
					SetNextState(MonitorState.SelectCardMoveLeft);
					_nullListMiniCard[0].SetActive(true);
				}
				if (!_isRight && _isLeft)
				{
				}
				break;
			case MonitorState.SelectCardMoveRight:
			case MonitorState.SelectCardMoveLeft:
			{
				if (_sub_count < 60)
				{
					_sub_count++;
				}
				_cardPosEnd = 0;
				for (int j = 0; j < _dispCardMax; j++)
				{
					CommonValue commonValue = _valueListMiniCardPosX[j];
					CommonValue commonValue2 = _valueListMiniCardScaleXY[j];
					if (commonValue.UpdateValue())
					{
						_cardPosEnd++;
					}
					commonValue2.UpdateValue();
					_nullListMiniCard[j].transform.localPosition = new Vector3(commonValue.current, 0f, 0f);
					_nullListMiniCard[j].transform.localScale = new Vector3(commonValue2.current, commonValue2.current, 1f);
				}
				for (int k = 0; k < _dispCardMax; k++)
				{
					CommonValue commonValue3 = _valueListBigCardPosX[k];
					CommonValue commonValue4 = _valueListBigCardScaleXY[k];
					commonValue3.UpdateValue();
					commonValue4.UpdateValue();
					_nullListBigCard[k].transform.localPosition = new Vector3(commonValue3.current, _baseBigPosY, 0f);
					_nullListBigCard[k].transform.localScale = new Vector3(commonValue4.current, commonValue4.current, 1f);
				}
				if (_cardPosEnd == _dispCardMax)
				{
					for (int l = 0; l < _dispCardMax; l++)
					{
						_nullListMiniCard[l].transform.localPosition = new Vector3(_cardMiniPosX[l], 0f, 0f);
						_nullListMiniCard[l].transform.localScale = new Vector3(_cardMiniScaleXY[l], _cardMiniScaleXY[l], 1f);
					}
					for (int m = 0; m < _dispCardMax; m++)
					{
						_nullListBigCard[m].transform.localPosition = new Vector3(_cardBigPosX[m], _baseBigPosY, 0f);
						_nullListBigCard[m].transform.localScale = new Vector3(_cardBigScaleXY[m], _cardBigScaleXY[m], 1f);
					}
					for (int n = 0; n < _dispCardMax; n++)
					{
						_nullListBigCard[n].transform.GetChild(0).GetChild(0).GetChild(0)
							.gameObject.SetActive(false);
					}
					int index = _dispCardMax / 2;
					_nullListBigCard[index].transform.GetChild(0).GetChild(0).GetChild(0)
						.gameObject.SetActive(true);
					_nullListBigCard[index].transform.GetChild(0).GetChild(0).GetChild(0)
						.GetComponent<Image>()
						.color = new Color(1f, 1f, 1f, 1f);
					if (_isRight)
					{
						int num2 = _dispCardMax - 1;
						int index2 = _dispCardMax - 1;
						int modeSelectType = _objModeSelectTypeListCard[index2];
						int index3 = -1;
						SearchModeIndex((ModeSelectType)modeSelectType, out index3);
						int count = _modeSelectBaseType.Count;
						index3++;
						index3 %= count;
						modeSelectType = _modeSelectBaseType[index3];
						for (int num3 = 0; num3 < num2; num3++)
						{
							_objModeSelectTypeListCard[num3] = _objModeSelectTypeListCard[num3 + 1];
						}
						_objModeSelectTypeListCard[index2] = modeSelectType;
						SetMiniSelector();
						SetBigSelector();
					}
					else if (_isLeft)
					{
						int dispCardMax = _dispCardMax;
						int index4 = 0;
						int modeSelectType2 = _objModeSelectTypeListCard[index4];
						int index5 = -1;
						SearchModeIndex((ModeSelectType)modeSelectType2, out index5);
						int count2 = _modeSelectBaseType.Count;
						index5 += count2;
						index5--;
						index5 %= count2;
						modeSelectType2 = _modeSelectBaseType[index5];
						int num4 = _dispCardMax - 1;
						for (int num5 = 1; num5 < dispCardMax; num5++)
						{
							_objModeSelectTypeListCard[num4 - (num5 - 1)] = _objModeSelectTypeListCard[num4 - num5];
						}
						_objModeSelectTypeListCard[index4] = modeSelectType2;
						SetMiniSelector();
						SetBigSelector();
					}
					SetNextState(MonitorState.SelectCardWaitSyncBoth, true);
					_isRight = false;
					_isLeft = false;
					_nullListMiniCard[0].SetActive(false);
					_nullListMiniCard[4].SetActive(false);
				}
				else
				{
					int num6 = _dispCardMax / 2;
					int num7 = num6;
					float num8 = 255f / _cardMoveTime;
					num8 = 255f - num8 * (float)_sub_count * 2.5f;
					if (num8 < 0f)
					{
						num8 = 0f;
					}
					num7 = num6;
					_nullListBigCard[num7].transform.GetChild(0).GetChild(0).GetChild(0)
						.GetComponent<Image>()
						.color = new Color(1f, 1f, 1f, num8 / 255f);
					float num9 = 0.3f;
					float num10 = 255f / (_cardMoveTime * num9);
					int num11 = (int)(_cardMoveTime * (1f - num9));
					num10 = ((_sub_count < num11) ? 0f : (0f + num10 * (float)(_sub_count - num11)));
					if (_isRight)
					{
						num7 = num6 + 1;
						_nullListBigCard[num7].transform.GetChild(0).GetChild(0).GetChild(0)
							.gameObject.SetActive(true);
						_nullListBigCard[num7].transform.GetChild(0).GetChild(0).GetChild(0)
							.GetComponent<Image>()
							.color = new Color(1f, 1f, 1f, num10 / 255f);
					}
					if (_isLeft)
					{
						num7 = num6 - 1;
						_nullListBigCard[num7].transform.GetChild(0).GetChild(0).GetChild(0)
							.gameObject.SetActive(true);
						_nullListBigCard[num7].transform.GetChild(0).GetChild(0).GetChild(0)
							.GetComponent<Image>()
							.color = new Color(1f, 1f, 1f, num10 / 255f);
					}
				}
				break;
			}
			case MonitorState.SelectCardWaitSyncBoth:
				SetNextState(MonitorState.SelectCardWait);
				break;
			case MonitorState.SettingOpen_SyncAnimWait:
			{
				Animator component2 = _settingWindow.GetComponent<Animator>();
				if (IsEndAnim(component2))
				{
					SetCurrentHeadPhoneVolume();
					Animator component3 = _settingVolumeMinus.GetComponent<Animator>();
					Animator component4 = _settingVolumePlus.GetComponent<Animator>();
					component3.Play("Loop", 0, 0f);
					component4.Play("Loop", 0, 0f);
					SetNextState(MonitorState.SettingOpen_SyncBothReached, true);
				}
				_isCheckSetting = false;
				break;
			}
			case MonitorState.SettingOpen_SyncBothReached:
			{
				for (int i = 0; i < _toggleMax; i++)
				{
					_toggleWaitCount[i] = 0;
				}
				_volumeWaitCount = 0;
				SetNextState(MonitorState.SettingWait);
				_isCheckSetting = true;
				break;
			}
			case MonitorState.SettingWait:
			{
				if (_isTimeUp || (!_isSetting && !IsToggleAnim()))
				{
					_isCheckOK = false;
					_isCheckLR = false;
					_isCheckMission = false;
					_settingWindow.GetComponent<Animator>().Play("Out", 0, 0f);
					if (_isTimeUp)
					{
						_buttonController.SetVisible(false, 8);
					}
					else
					{
						_buttonController.ChangeButtonType(ButtonControllerBase.FlatButtonType.Setting);
					}
					SetNextState(MonitorState.SettingClose_SyncAnimWait);
					_isCheckSetting = false;
				}
				else
				{
					for (int num17 = 0; num17 < _toggleMax; num17++)
					{
						if (_callSettingToggleID[num17] != -1)
						{
							int index8 = _callSettingToggleID[num17];
							Animator anim = _animSetting[index8];
							if (IsEndAnim(anim) && _toggleWaitCount[num17] >= 2)
							{
								_toggleWaitCount[num17] = 0;
								_callSettingToggleID[num17] = -1;
							}
						}
					}
					if (_callSettingVolumeID != -1)
					{
						Animator anim2 = null;
						switch (_callSettingVolumeID)
						{
						case 0:
							anim2 = _settingVolumeMinus.GetComponent<Animator>();
							break;
						case 1:
							anim2 = _settingVolumePlus.GetComponent<Animator>();
							break;
						}
						if (_isHoldVolume || (IsEndAnim(anim2) && _volumeWaitCount >= 2))
						{
							float fillAmount = (float)_volumeValue / 100f;
							_headphoneVolume.GetComponent<Image>().fillAmount = fillAmount;
							string text2 = (_volumeValue / 5).ToString("0");
							_headphoneVolumeDigit.GetComponent<TextMeshProUGUI>().text = text2;
							_volumeWaitCount = 0;
							_callSettingVolumeID = -1;
							Animator component9 = _settingVolumeMinus.GetComponent<Animator>();
							Animator component10 = _settingVolumePlus.GetComponent<Animator>();
							if (_isHoldVolume)
							{
								if (_volumeValue <= 5 || _volumeValue >= 100)
								{
									component9.Play("Loop", 0, 0f);
									component10.Play("Loop", 0, 0f);
									_isHoldVolume = false;
								}
							}
							else
							{
								component9.Play("Loop", 0, 0f);
								component10.Play("Loop", 0, 0f);
							}
						}
					}
				}
				for (int num18 = 0; num18 < _toggleMax; num18++)
				{
					if (_toggleWaitCount[num18] < 60)
					{
						_toggleWaitCount[num18]++;
					}
				}
				if (_volumeWaitCount < 60)
				{
					_volumeWaitCount++;
				}
				break;
			}
			case MonitorState.SettingClose_SyncAnimWait:
			{
				Animator component6 = _settingWindow.GetComponent<Animator>();
				if (IsEndAnim(component6))
				{
					SetNextState(MonitorState.SettingClose_SyncBothReached, true);
				}
				_isCheckSetting = false;
				_isCheckMission = false;
				break;
			}
			case MonitorState.SettingClose_SyncBothReached:
				_isCheckLR = true;
				_isCheckSetting = true;
				_isCheckMission = true;
				if (!_isTimeUp)
				{
					_buttonController.SetVisible(true, 3);
					_buttonController.SetVisibleFlip(true, true, 4);
					_buttonController.SetVisible(_isMissionActive, 9);
					SetActiveMissionNoticeObject(!_isMissionComplete);
					_buttonController.ChangeButtonType(ButtonControllerBase.FlatButtonType.Ok);
					OKStart();
					_buttonController.ChangeOKButtonColor(_isGrayOKButton);
				}
				SetNextState(MonitorState.SelectCardWait);
				_isCheckSetting = true;
				break;
			case MonitorState.MissionOpen_SyncAnimWait:
			{
				Animator component8 = _missionWindow.GetComponent<Animator>();
				if (IsEndAnim(component8) || _isGuest)
				{
					SetNextState(MonitorState.MissionOpen_SyncBothReached, true);
				}
				_isCheckMission = false;
				break;
			}
			case MonitorState.MissionOpen_SyncBothReached:
				SetNextState(MonitorState.MissionWait);
				_isCheckMission = true;
				break;
			case MonitorState.MissionWait:
				if (_isTimeUp || !_isMission)
				{
					_isCheckOK = false;
					_isCheckLR = false;
					_isCheckSetting = false;
					if (_missionWindowUI != null)
					{
						_missionWindowUI.Close();
					}
					if (_isTimeUp)
					{
						_buttonController.SetVisible(false, 8);
						_buttonController.SetVisible(false, 9);
					}
					else if (_isMissionActive)
					{
						SetActiveMissionNoticeObject(!_isMissionComplete);
						_buttonController.ChangeButtonType(ButtonControllerBase.FlatButtonType.Mission);
					}
					else
					{
						_buttonController.SetVisible(false, 9);
					}
					SetNextState(MonitorState.MissionClose_SyncAnimWait);
					_isCheckMission = false;
				}
				break;
			case MonitorState.MissionClose_SyncAnimWait:
			{
				Animator component5 = _missionWindow.GetComponent<Animator>();
				if (IsEndAnim(component5) || _isGuest)
				{
					SetNextState(MonitorState.MissionClose_SyncBothReached, true);
				}
				_isCheckSetting = false;
				_isCheckMission = false;
				break;
			}
			case MonitorState.MissionClose_SyncBothReached:
				_isCheckLR = true;
				_isCheckSetting = true;
				_isCheckMission = true;
				if (!_isTimeUp)
				{
					_buttonController.SetVisible(true, 3);
					_buttonController.SetVisibleFlip(true, true, 4);
					_buttonController.SetVisible(true, 8);
					_buttonController.ChangeButtonType(ButtonControllerBase.FlatButtonType.Ok);
					OKStart();
					_buttonController.ChangeOKButtonColor(_isGrayOKButton);
				}
				SetNextState(MonitorState.SelectCardWait);
				break;
			case MonitorState.CreditJudgeInit:
				if (_timer == 0)
				{
					_buttonController.SetVisible(false, default(int));
					_buttonController.SetVisible(false, 1);
					_buttonController.SetVisible(false, 8);
					_isOK = false;
					SetNextState(MonitorState.CreditJudge);
				}
				break;
			case MonitorState.CreditJudge:
				_isOK = false;
				_isCallBlur = true;
				_timer = 60;
				_active_mode = ModeSelectProcess.ProccessActiveMode.Individual;
				if (!IsEnoughCreditNum())
				{
					_state = MonitorState.InsertCoinFadeIn;
					break;
				}
				_state = MonitorState.DecideCreditFadeIn;
				if (_isTimeUp)
				{
					_isDecidedOK = false;
					_isDecidedEntry = false;
					_isCanceledEntry = true;
					ResetTimeSkipStart();
					_state = MonitorState.EntryResetInit;
				}
				break;
			case MonitorState.EMoneyWait:
				if (_balanceCommon.IsEnd())
				{
					_state = MonitorState.EMoneyExit;
				}
				else
				{
					_balanceCommon.ViewUpdate();
				}
				break;
			case MonitorState.EMoneyExit:
				_button_mode = MonitorButtonMode.MonitorButtonModeCommon;
				_state = MonitorState.CreditJudgeReset;
				break;
			case MonitorState.InsertCoinFadeIn:
			{
				GameObject gameObject9 = null;
				_creditWindow.SetActive(true);
				_emoneyWindow.SetActive(false);
				gameObject9 = _creditWindow.transform.GetChild(0).GetChild(1).gameObject;
				gameObject9.SetActive(true);
				gameObject9 = _creditWindow.transform.GetChild(0).GetChild(2).gameObject;
				gameObject9.SetActive(false);
				_creditWindow.transform.GetChild(0).GetComponent<Animator>().Play("InsertCoin_In", 0, 0f);
				gameObject9 = _creditWindow.transform.GetChild(0).GetChild(1).gameObject;
				gameObject9.transform.GetChild(0).gameObject.GetComponent<Animator>().Play("Loop", 0, 0f);
				SetNeedCreditNum();
				gameObject9.transform.GetChild(2).GetChild(0).gameObject.GetComponent<Animator>().Play("In", 0, 0f);
				gameObject9.transform.GetChild(3).gameObject.GetComponent<Animator>().Play("Out", 0, 1f);
				gameObject9.transform.GetChild(4).gameObject.GetComponent<Animator>().Play("Out", 0, 1f);
				if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.IsEnableEmoneyExecute)
				{
					if (GotoBalance() && AMDaemon.EMoney.IsAuthCompleted)
					{
						gameObject9.transform.GetChild(5).gameObject.SetActive(true);
						gameObject9.transform.GetChild(5).GetChild(1).gameObject.GetComponent<MultipleImage>().ChangeSprite(_monitorID);
						_isBalanceAuthCompleted = true;
					}
					else
					{
						gameObject9.transform.GetChild(5).gameObject.SetActive(false);
						gameObject9.transform.GetChild(5).GetChild(1).gameObject.GetComponent<MultipleImage>().ChangeSprite(_monitorID);
						_isBalanceAuthCompleted = false;
					}
				}
				else
				{
					gameObject9.transform.GetChild(5).gameObject.SetActive(false);
					gameObject9.transform.GetChild(5).GetChild(1).gameObject.GetComponent<MultipleImage>().ChangeSprite(_monitorID);
					_isBalanceAuthCompleted = false;
				}
				_state = MonitorState.InsertCoinFadeInWait;
				_timer = 2;
				_sub_count = 0;
				break;
			}
			case MonitorState.InsertCoinFadeInWait:
			{
				Animator animator5 = null;
				animator5 = _creditWindow.transform.GetChild(0).GetComponent<Animator>();
				if (IsEndAnim(animator5))
				{
					animator5.Play("InsertCoin_Loop", 0, 0f);
					GameObject obj = _creditWindow.transform.GetChild(0).GetChild(1).gameObject;
					animator5 = obj.transform.GetChild(0).gameObject.GetComponent<Animator>();
					if (IsEndAnim(animator5))
					{
						animator5.Play("Loop", 0, 0f);
					}
					animator5 = obj.transform.GetChild(2).GetChild(0).gameObject.GetComponent<Animator>();
					animator5.Play("Coin", 0, 0f);
					if (!_isTimeUp)
					{
						TimeSkipStart();
					}
					_state = MonitorState.InsertCoinWait;
				}
				else if (_timer == 0 && _sub_count == 0)
				{
					GameObject obj2 = _creditWindow.transform.GetChild(0).GetChild(1).gameObject;
					obj2.transform.GetChild(3).gameObject.GetComponent<Animator>().Play("Out", 0, 1f);
					obj2.transform.GetChild(4).gameObject.GetComponent<Animator>().Play("Out", 0, 1f);
					_sub_count++;
				}
				break;
			}
			case MonitorState.InsertCoinWait:
			{
				Animator animator = null;
				GameObject gameObject = null;
				GameObject gameObject2 = null;
				animator = _creditWindow.transform.GetChild(0).GetComponent<Animator>();
				if (IsEndAnim(animator))
				{
					animator.Play("InsertCoin_Loop", 0, 0f);
				}
				gameObject = _creditWindow.transform.GetChild(0).GetChild(1).gameObject;
				animator = gameObject.transform.GetChild(0).gameObject.GetComponent<Animator>();
				if (IsEndAnim(animator))
				{
					animator.Play("Loop", 0, 0f);
				}
				animator = gameObject.transform.GetChild(2).GetChild(0).gameObject.GetComponent<Animator>();
				if (IsEndAnim(animator))
				{
					animator.Play("Coin", 0, 0f);
				}
				if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.IsEnableEmoneyExecute)
				{
					if (AMDaemon.EMoney.IsAuthCompleted)
					{
						if (!_isBalanceAuthCompleted)
						{
							gameObject.transform.GetChild(5).gameObject.SetActive(true);
							_isBalanceAuthCompleted = true;
						}
						if (_isBalanceNetworkDisconnection)
						{
							if (!_balanceCommon._isOwnBalanceError01)
							{
								gameObject2 = gameObject.transform.GetChild(3).gameObject;
								if (!_balanceCommon._isOwnBalanceError02)
								{
									animator = gameObject2.GetComponent<Animator>();
									animator.Play("In", 0, 0f);
								}
								gameObject.transform.GetChild(5).gameObject.SetActive(false);
								_balanceCommon._isOwnBalanceError01 = true;
							}
						}
						else if (!_isBalanceNetworkDisconnection)
						{
							_balanceCommon.ResetError01();
						}
						if (_isOwnBalanceBlocking)
						{
							if (!_balanceCommon._isOwnBalanceError01 && !_balanceCommon._isOwnBalanceError02)
							{
								animator = gameObject.transform.GetChild(4).gameObject.GetComponent<Animator>();
								animator.Play("In", 0, 0f);
								gameObject.transform.GetChild(5).gameObject.SetActive(false);
								_balanceCommon._isOwnBalanceError02 = true;
							}
						}
						else if (!_isOwnBalanceBlocking)
						{
							_balanceCommon.ResetError02();
						}
					}
					else if (!AMDaemon.EMoney.IsAuthCompleted && _isBalanceAuthCompleted)
					{
						_balanceCommon.ResetError();
						gameObject.transform.GetChild(5).gameObject.SetActive(false);
						gameObject2 = gameObject.transform.GetChild(3).gameObject;
						gameObject2.GetComponent<Animator>().Play("Out", 0, 1f);
						gameObject.transform.GetChild(4).gameObject.GetComponent<Animator>().Play("Out", 0, 1f);
						_isBalanceAuthCompleted = false;
					}
				}
				if (_isTimeUp)
				{
					_isDecidedOK = false;
					_isDecidedEntry = false;
					_isCanceledEntry = true;
					ResetTimeSkipStart();
					SetNextState(MonitorState.EntryResetInit);
					if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.IsEnableEmoneyExecute)
					{
						_balanceCommon.ResetError();
					}
				}
				else if ((!_isNeedCreditFraction && _needCreditNum == 0) || (_isNeedCreditFraction && _needCreditNum == 0 && _needCreditNumerator == 0))
				{
					_state = MonitorState.InsertCoinFadeOut;
				}
				else if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.IsEnableEmoneyExecute && _isSelectButton)
				{
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, _monitorID);
					_isSelectButton = false;
					ResetTimeSkipStart();
					animator = _creditWindow.transform.GetChild(0).GetComponent<Animator>();
					animator.Play("InsertCoin_Out", 0, 0f);
					_button_mode = MonitorButtonMode.MonitorButtonModeEMoney;
					_state = MonitorState.EMoneyWait;
					_balanceCommon._state = BalanceCommon.BalanceCommonState.EMoney01Init;
				}
				break;
			}
			case MonitorState.InsertCoinFadeOut:
				_creditWindow.transform.GetChild(0).GetComponent<Animator>().Play("InsertCoin_Out", 0, 0f);
				_state = MonitorState.InsertCoinFadeOutWait;
				_timer = 30;
				break;
			case MonitorState.InsertCoinFadeOutWait:
			{
				Animator component7 = _creditWindow.transform.GetChild(0).GetComponent<Animator>();
				if (_timer == 0 || IsEndAnim(component7))
				{
					if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.IsEnableEmoneyExecute)
					{
						_balanceCommon.ResetError();
					}
					_state = MonitorState.DecideCreditFadeIn;
				}
				break;
			}
			case MonitorState.DecideCreditFadeIn:
			{
				GameObject gameObject7 = null;
				GameObject gameObject8 = null;
				_creditWindow.SetActive(true);
				_emoneyWindow.SetActive(false);
				gameObject7 = _creditWindow.transform.GetChild(0).GetChild(1).gameObject;
				gameObject7.SetActive(false);
				gameObject7 = _creditWindow.transform.GetChild(0).GetChild(2).gameObject;
				gameObject7.SetActive(true);
				_creditWindow.transform.GetChild(0).GetComponent<Animator>().Play("Decide_In", 0, 0f);
				gameObject7 = _creditWindow.transform.GetChild(0).GetChild(2).gameObject;
				gameObject7.transform.GetChild(0).gameObject.GetComponent<Animator>();
				switch (_monitorID)
				{
				case 0:
					gameObject8 = gameObject7.transform.GetChild(3).gameObject;
					gameObject7.transform.GetChild(4).gameObject.SetActive(false);
					break;
				case 1:
					gameObject8 = gameObject7.transform.GetChild(4).gameObject;
					gameObject7.transform.GetChild(3).gameObject.SetActive(false);
					break;
				}
				gameObject8.GetComponent<Animator>().Play("Loop", 0, 0f);
				gameObject7.transform.GetChild(5).gameObject.SetActive(false);
				_state = MonitorState.DecideCreditFadeInWait;
				break;
			}
			case MonitorState.DecideCreditFadeInWait:
			{
				Animator animator6 = null;
				GameObject gameObject5 = null;
				GameObject gameObject6 = null;
				animator6 = _creditWindow.transform.GetChild(0).GetComponent<Animator>();
				if (IsEndAnim(animator6))
				{
					animator6.Play("Decide_Loop", 0, 0f);
					gameObject5 = _creditWindow.transform.GetChild(0).GetChild(2).gameObject;
					animator6 = gameObject5.transform.GetChild(0).gameObject.GetComponent<Animator>();
					switch (_monitorID)
					{
					case 0:
						gameObject6 = gameObject5.transform.GetChild(3).gameObject;
						gameObject5.transform.GetChild(4).gameObject.SetActive(false);
						break;
					case 1:
						gameObject6 = gameObject5.transform.GetChild(4).gameObject;
						gameObject5.transform.GetChild(3).gameObject.SetActive(false);
						break;
					}
					animator6 = gameObject6.GetComponent<Animator>();
					if (IsEndAnim(animator6))
					{
						animator6.Play("Loop", 0, 0f);
					}
					_buttonController.ChangeButtonType(ButtonControllerBase.FlatButtonType.Decide);
					_isRequestChangeOKButtonColor = true;
					_isSetGrayOKButton = false;
					OKStart(true);
					if (!_isTimeUp)
					{
						TimeSkipStart();
					}
					_state = MonitorState.DecideCreditWait;
				}
				break;
			}
			case MonitorState.DecideCreditWait:
			{
				Animator animator2 = null;
				GameObject gameObject3 = null;
				GameObject gameObject4 = null;
				animator2 = _creditWindow.transform.GetChild(0).GetComponent<Animator>();
				if (IsEndAnim(animator2))
				{
					animator2.Play("Decide_Loop", 0, 0f);
				}
				gameObject3 = _creditWindow.transform.GetChild(0).GetChild(2).gameObject;
				animator2 = gameObject3.transform.GetChild(0).gameObject.GetComponent<Animator>();
				switch (_monitorID)
				{
				case 0:
					gameObject4 = gameObject3.transform.GetChild(3).gameObject;
					gameObject3.transform.GetChild(4).gameObject.SetActive(false);
					break;
				case 1:
					gameObject4 = gameObject3.transform.GetChild(4).gameObject;
					gameObject3.transform.GetChild(3).gameObject.SetActive(false);
					break;
				default:
					gameObject4 = gameObject3.transform.GetChild(3).gameObject;
					gameObject3.transform.GetChild(4).gameObject.SetActive(false);
					break;
				}
				animator2 = gameObject4.GetComponent<Animator>();
				if (IsEndAnim(animator2))
				{
					animator2.Play("Loop", 0, 0f);
				}
				if (_isOK)
				{
					_isDecidedEntry = true;
					ResetOKStart();
					ResetTimeSkipStart();
					UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
					userData2.Extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCodeRead, _isSettingToggleState[0]);
					userData2.Extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoIconPhotoShoot, _isSettingToggleState[1]);
					userData2.Extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCharaSelect, _isSettingToggleState[2]);
					userData2.Extend.ExtendContendBit.SetFlag(ExtendContentBitID.PhotoAgree, _isSettingToggleState[3]);
					int num = 0;
					num = _volumeValue - 5;
					num /= 5;
					if (num <= 0)
					{
						num = 0;
					}
					if (num >= 19)
					{
						num = 19;
					}
					userData2.Option.HeadPhoneVolume = (OptionHeadphonevolumeID)num;
					_volumeValue = num * 5 + 5;
					SoundManager.SetHeadPhoneVolume(_monitorID, userData2.Option.HeadPhoneVolume.GetValue());
					_state = MonitorState.DecideCreditFadeOut;
				}
				else if (_isTimeUp)
				{
					_isDecidedOK = false;
					_isDecidedEntry = false;
					_isCanceledEntry = true;
					ResetTimeSkipStart();
					SetNextState(MonitorState.EntryResetInit);
				}
				else if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.IsEnableEmoneyExecute && _isSelectButton)
				{
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, _monitorID);
					_isSelectButton = false;
					ResetOKStart();
					ResetTimeSkipStart();
					animator2 = _creditWindow.transform.GetChild(0).GetComponent<Animator>();
					animator2.Play("Decide_Out", 0, 0f);
					_button_mode = MonitorButtonMode.MonitorButtonModeEMoney;
					_state = MonitorState.EMoneyWait;
					_balanceCommon._state = BalanceCommon.BalanceCommonState.EMoney01Init;
				}
				break;
			}
			case MonitorState.DecideCreditFadeOut:
				_creditWindow.transform.GetChild(0).GetComponent<Animator>().Play("Decide_Out", 0, 0f);
				_state = MonitorState.DecideCreditFadeOutWait;
				_timer = 30;
				break;
			case MonitorState.DecideCreditFadeOutWait:
			{
				Animator component = _creditWindow.transform.GetChild(0).GetComponent<Animator>();
				if (_timer == 0 || IsEndAnim(component))
				{
					_state = MonitorState.DecidedEntryFadeIn;
				}
				break;
			}
			case MonitorState.CreditJudgeReset:
				ResetOKStart();
				ResetTimeSkipStart();
				_isResetAnotherBalanceBlocking = true;
				_state = MonitorState.CreditJudge;
				break;
			case MonitorState.DecidedEntryFadeIn:
				_sub_count = 0;
				_isEntrySE = false;
				_creditWindow.SetActive(false);
				_emoneyWindow.SetActive(false);
				_entryInfoWindow.SetActive(true);
				_entryInfoAnim.gameObject.SetActive(true);
				if (_isEntryNum == 1)
				{
					_entryInfoAnim.Play("Entry", 0, 0f);
				}
				else
				{
					_entryInfoAnim.Play("Waiting_In", 0, 0f);
				}
				_entryInfoRingAnim.Play("Loop", 0, 0f);
				_state = MonitorState.DecidedEntryFadeInWait;
				break;
			case MonitorState.DecidedEntryFadeInWait:
				_sub_count++;
				if (_sub_count > 15 && !_isEntrySE)
				{
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000011, _monitorID);
					_isEntrySE = true;
				}
				_entryInfoAnim.gameObject.SetActive(true);
				if (_isEntryNum == 1)
				{
					if (IsEndAnim(_entryInfoAnim))
					{
						_state = MonitorState.DecidedEntryFadeOut;
					}
				}
				else if (IsEndAnim(_entryInfoAnim))
				{
					_entryInfoAnim.Play("Waiting_Loop", 0, 0f);
					_state = MonitorState.DecidedEntryWait;
				}
				if (IsEndAnim(_entryInfoRingAnim))
				{
					_entryInfoRingAnim.Play("Loop", 0, 0f);
				}
				break;
			case MonitorState.DecidedEntryWait:
				_entryInfoAnim.gameObject.SetActive(true);
				if (_isEntryNum == 1)
				{
					if (IsEndAnim(_entryInfoAnim))
					{
						_state = MonitorState.DecidedEntryFadeOut;
					}
				}
				else if (IsEndAnim(_entryInfoAnim))
				{
					_entryInfoAnim.Play("Waiting_Loop", 0, 0f);
				}
				if (IsEndAnim(_entryInfoRingAnim))
				{
					_entryInfoRingAnim.Play("Loop", 0, 0f);
				}
				if (_isDecidedEntryNum + _isCanceledEntryNum >= _isEntryNum)
				{
					_state = MonitorState.DecidedEntryFadeOut;
				}
				break;
			case MonitorState.DecidedEntryFadeOut:
				_state = MonitorState.DecidedEntryFadeOutWait;
				_timer = 90;
				break;
			case MonitorState.DecidedEntryFadeOutWait:
				if (_timer == 0)
				{
					_state = MonitorState.EntryTimeOutJudge;
				}
				break;
			case MonitorState.EntryResetInit:
				if (_timer == 0)
				{
					_creditWindow.SetActive(false);
					_emoneyWindow.SetActive(false);
					_entryInfoWindow.SetActive(false);
					_messageWindow.SetActive(false);
					_buttonController.SetVisible(false, default(int));
					_buttonController.SetVisible(false, 1);
					_buttonController.SetVisible(false, 8);
					SetNextState(MonitorState.EntryReset);
				}
				break;
			case MonitorState.EntryReset:
				_state = MonitorState.EntryTimeOutJudge;
				break;
			case MonitorState.EntryTimeOutJudge:
				switch (_isEntryNum)
				{
				case 1:
					if (_isCanceledEntryNum >= _isEntryNum)
					{
						_state = MonitorState.EntryTimeOutReturnTitleFadeIn;
					}
					else if (_isDecidedEntryNum >= _isEntryNum)
					{
						_state = MonitorState.AddTrackInfoJudge;
					}
					break;
				case 2:
					if (_isCanceledEntryNum >= _isEntryNum)
					{
						_state = MonitorState.EntryTimeOutReturnTitleFadeIn;
					}
					else if (_isDecidedEntryNum >= _isEntryNum)
					{
						_state = MonitorState.AddTrackInfoJudge;
					}
					else if (_isDecidedEntryNum + _isCanceledEntryNum >= _isEntryNum)
					{
						_state = MonitorState.AddTrackInfoJudge;
					}
					break;
				}
				break;
			case MonitorState.EntryTimeOutReturnTitleFadeIn:
			{
				string text = "";
				_messageWindow.SetActive(true);
				_messageWindow.transform.GetChild(0).GetComponent<Animator>().Play("In", 0, 0f);
				text = ((SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsFreePlay() || !_isRemainCredit) ? CommonMessageID.EntryTimeOut.GetName() : CommonMessageID.EntryTimeOutCredit.GetName());
				_messageWindow.transform.GetChild(0).GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				_state = MonitorState.EntryTimeOutReturnTitleFadeInWait;
				break;
			}
			case MonitorState.EntryTimeOutReturnTitleFadeInWait:
			{
				Animator animator4 = null;
				animator4 = _messageWindow.transform.GetChild(0).GetComponent<Animator>();
				if (IsEndAnim(animator4))
				{
					_state = MonitorState.EntryTimeOutReturnTitleWait;
				}
				break;
			}
			case MonitorState.EntryTimeOutReturnTitleWait:
				_state = MonitorState.EntryTimeOutReturnTitleFadeOut;
				_timer = 120;
				break;
			case MonitorState.EntryTimeOutReturnTitleFadeOut:
				if (_timer == 0)
				{
					_messageWindow.SetActive(true);
					_messageWindow.transform.GetChild(0).GetComponent<Animator>().Play("Out", 0, 0f);
					_state = MonitorState.EntryTimeOutReturnTitleFadeOutWait;
				}
				break;
			case MonitorState.EntryTimeOutReturnTitleFadeOutWait:
			{
				Animator animator3 = null;
				animator3 = _messageWindow.transform.GetChild(0).GetComponent<Animator>();
				if (IsEndAnim(animator3))
				{
					_messageWindow.SetActive(false);
					_state = MonitorState.Finish;
				}
				break;
			}
			case MonitorState.AddTrackInfoJudge:
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
				_isDailyBonus = DoneEntry.IsDailyBonus(userData);
				_isWeekDayBonus = DoneEntry.IsWeekdayBonus(userData);
				if (_isDecidedEntry)
				{
					_state = MonitorState.AddTrackInfoJudgeWait;
				}
				else
				{
					_state = MonitorState.Finish;
				}
				break;
			}
			case MonitorState.AddTrackInfoFadeIn:
				_state = MonitorState.AddTrackInfoFadeInWait;
				_timer = 30;
				break;
			case MonitorState.AddTrackInfoFadeInWait:
				if (_timer == 0)
				{
					switch (_addTrackType)
					{
					case 3:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_ENTRY_MUSIC_UP, _monitorID);
						SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000008, _monitorID);
						break;
					case 4:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_ENTRY_MUSIC_UP, _monitorID);
						SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000008, _monitorID);
						break;
					case 6:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_ENTRY_MUSIC_UP, _monitorID);
						SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000008, _monitorID);
						break;
					case 7:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_ENTRY_MUSIC_UP, _monitorID);
						SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000008, _monitorID);
						break;
					}
					_state = MonitorState.AddTrackInfoWait;
					_timer = 120;
				}
				break;
			case MonitorState.AddTrackInfoWait:
				if (_timer == 0)
				{
					_state = MonitorState.Finish;
				}
				break;
			case MonitorState.Finish:
				if (_timer == 0)
				{
					SetNextState(MonitorState.End);
				}
				break;
			}
			ChangeOKButtonColor();
			ChangeBackButtonColor();
			ChangeBalanceButtonColor();
		}

		public bool IsEnd()
		{
			return _state == MonitorState.End;
		}

		public int GetNextCenterCardMode(bool moveLeft)
		{
			int num = _dispCardMax / 2;
			if (!moveLeft)
			{
				return _objModeSelectTypeListCard[num + 1];
			}
			return _objModeSelectTypeListCard[num - 1];
		}

		public void PlayButtonAnim(int buttonId)
		{
			_buttonController.SetAnimationActive(buttonId);
		}

		public void SetEntryInfo()
		{
			UserCircleDataResult userCircleDataResult = Singleton<UserDataManager>.Instance.GetUserData(_monitorID).userCircleDataResult;
			if (userCircleDataResult.circleId == 0L || userCircleDataResult.isPlace)
			{
				_entryInfoController.SetCircleParentActive(false);
				return;
			}
			_entryInfoController.SetCircleParentActive(true);
			_entryInfoController.SetCircleInfo(_monitorID);
			_entryInfoController.SetCircleMemberRanking(_monitorID);
			_entryInfoController.SetCircleChallenage(_monitorID);
		}
	}
}
