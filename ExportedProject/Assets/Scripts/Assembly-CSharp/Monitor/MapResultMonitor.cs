using System;
using System.Collections.Generic;
using System.Linq;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Manager;
using Manager.MaiStudio;
using Manager.MaiStudio.CardTypeName;
using Manager.UserDatas;
using Monitor.LoginBonus;
using Monitor.MapResult;
using Monitor.MapResult.Common;
using Monitor.TicketSelect;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Util;

namespace Monitor
{
	public class MapResultMonitor : MonitorBase
	{
		[Serializable]
		public class Phase2
		{
			public Animator _earth02;

			public Animator _travelGauge01;

			public Image _imgRainbow01;

			public Animator _lockRainbow01;

			public GameObject _objRainbowPin01;

			public GameObject _objRainbowReached01;

			public Animator _travelGauge02;

			public Image _imgRainbow02;

			public Animator _lockRainbow02;

			public GameObject _objRainbowPin02;

			public GameObject _objRainbowReached02;

			public Animator _ground;

			public Animator _restPinMeter;

			public Animator _challengeInfo01;

			[SerializeField]
			private SpriteCounter _lifeNum;

			[SerializeField]
			private GameObject _challengeLevel;

			[SerializeField]
			private TextMeshProUGUI _challengeText01;

			[SerializeField]
			private TextMeshProUGUI _challengeText02;

			[SerializeField]
			private TextMeshProUGUI _stageFailedText;

			[SerializeField]
			private TextMeshProUGUI _taskText01;

			[SerializeField]
			private TextMeshProUGUI _taskText02;

			[SerializeField]
			private TextMeshProUGUI _mapCounterText;

			public Animator _challengeInfo02;

			public MapMoveDistanceInfo _objRestPinMeter;

			public MapMoveDistanceInfo _objTotalMapRunMeter;

			public GameObject _objWalk;

			public BonusWindow _bonusWindow;

			public Animator _totalBonusMeter;

			public Animator _totalBonusMeterBoosted;

			[NonSerialized]
			public Animator _activeTotalBonusMeter;

			public MapMoveDistanceInfo _objTotalBonusMeter;

			public MapMoveDistanceInfo _objTotalBonusMeterBoosted;

			public MapStockController _objMapStock;

			public MapStockController _objMapStockBoosted;

			[NonSerialized]
			public MapStockController _mapStockController;

			[NonSerialized]
			public Animator _stockWindow;

			public GameObject _blur;

			public Phase2CommonMember m = new Phase2CommonMember();

			public void Initialize(AssetManager manager, List<MapTreasurePinData> list, uint distance, uint total, MapData mapData)
			{
				GameObject gameObject = null;
				GameObject gameObject2 = null;
				int num = 0;
				int num2 = 0;
				gameObject = _objWalk;
				gameObject2 = Resources.Load<GameObject>("Common/Prefabs/Derakkuma/UI_CMN_Derakkuma");
				m._Derakkuma2 = UnityEngine.Object.Instantiate(gameObject2);
				m.SetEmpty2Prefab(gameObject, gameObject2, m._Derakkuma2);
				gameObject = m._Derakkuma2.transform.parent.gameObject;
				gameObject.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
				num = 1;
				num2 = 3;
				gameObject = m._Derakkuma2.transform.GetChild(num).gameObject.transform.GetChild(num2).gameObject;
				gameObject2 = Resources.Load<GameObject>("Process/MapResult/Prefabs/Eff_DXFire");
				m._DerakkumaFire = UnityEngine.Object.Instantiate(gameObject2);
				m.SetEmptyPrefab(gameObject, gameObject2, m._DerakkumaFire);
				gameObject = m._DerakkumaFire.transform.parent.gameObject;
				gameObject.transform.localPosition = new Vector3(0f, 300f, 0f);
				gameObject = m._Derakkuma2.transform.parent.gameObject;
				gameObject = gameObject.transform.parent.gameObject;
				gameObject2 = Resources.Load<GameObject>("Process/MapResult/Prefabs/Eff_Derakkuma_Run_01");
				m._DerakkumaSmoke01 = UnityEngine.Object.Instantiate(gameObject2);
				m.SetEmptyPrefab(gameObject, gameObject2, m._DerakkumaSmoke01);
				gameObject2 = Resources.Load<GameObject>("Process/MapResult/Prefabs/Eff_Derakkuma_Run_02");
				m._DerakkumaSmoke02 = UnityEngine.Object.Instantiate(gameObject2);
				m.SetEmptyPrefab(gameObject, gameObject2, m._DerakkumaSmoke02);
				gameObject2 = Resources.Load<GameObject>("Process/MapResult/Prefabs/Eff_Derakkuma_Run_03");
				m._DerakkumaSmoke03 = UnityEngine.Object.Instantiate(gameObject2);
				m.SetEmptyPrefab(gameObject, gameObject2, m._DerakkumaSmoke03);
				m._DerakkumaSmoke01.SetActive(false);
				m._DerakkumaSmoke02.SetActive(false);
				m._DerakkumaSmoke03.SetActive(false);
				m._DerakkumaSmoke = null;
				m._isEndPinClear = false;
				m._isReleasePinOver = false;
				m._isGetNewCharacter = false;
				m._isInfinityLimitOver = false;
				m._isInfinityLastPinOver = false;
				_challengeText01.text = CommonMessageID.MapResultInfoChallenge01.GetName();
				_challengeText02.text = CommonMessageID.MapResultInfoChallenge02.GetName();
				_stageFailedText.text = CommonMessageID.MapResultInfoStageFailed.GetName();
				_taskText01.text = CommonMessageID.MapResultInfoTask01.GetName();
				_taskText02.text = CommonMessageID.MapResultInfoTask02.GetName();
				_mapCounterText.text = CommonMessageID.RegionalSelectTotalDistancce.GetName() + " :";
				_objMapStock.Init();
				_objMapStockBoosted.Init();
				if (mapData.boostRate10 == 10)
				{
					_mapStockController = _objMapStock;
					_activeTotalBonusMeter = _totalBonusMeter;
					_totalBonusMeter.gameObject.SetActive(true);
					_totalBonusMeterBoosted.gameObject.SetActive(false);
				}
				else
				{
					_mapStockController = _objMapStockBoosted;
					_activeTotalBonusMeter = _totalBonusMeterBoosted;
					_totalBonusMeter.gameObject.SetActive(false);
					_totalBonusMeterBoosted.gameObject.SetActive(true);
				}
				_stockWindow = _mapStockController.GetStockWindowAnimator();
			}

			public void SetLifeInfo(int challenge_id)
			{
				uint num = 100u;
				uint index = 3u;
				int num2 = 3;
				bool flag = false;
				if (challenge_id != -1)
				{
					ChallengeDetail challengeDetail = ChallengeManager.GetChallengeDetail(challenge_id);
					if (challengeDetail.isEnable)
					{
						num = (uint)challengeDetail.startLife;
						index = (uint)challengeDetail.unlockDifficulty;
						num2 = challengeDetail.nextRelaxDay;
						flag = challengeDetail.infoEnable;
					}
				}
				string text = num.ToString("D000");
				if (num > 999)
				{
					text = "999";
				}
				_lifeNum.ChangeText(text);
				if (num < 100)
				{
					_lifeNum.FrameList[2].Scale = 0f;
					if (num < 10)
					{
						_lifeNum.FrameList[1].Scale = 0f;
					}
				}
				MultipleImage component = _challengeLevel.GetComponent<MultipleImage>();
				if (component != null)
				{
					component.ChangeSprite((int)index);
				}
				if (_challengeText02 != null)
				{
					if (flag)
					{
						_challengeText02.text = CommonMessageID.MapResultInfoChallenge02.GetName().Replace(CommonMessageID.MapResultInfoChallenge02Replace.GetName(), num2.ToString());
					}
					else
					{
						_challengeText02.text = "";
					}
				}
			}
		}

		[Serializable]
		public class Phase3
		{
			public GameObject _blur;

			public Animator _party;

			[SerializeField]
			private GameObject _levelUpWindowPrefab;

			public GameObject _levelUpInfo;

			[SerializeField]
			private GameObject _awakeWindowPrefab;

			public GameObject _awakeUIInfo;

			[SerializeField]
			private GameObject _rebornStarWindowPrefab;

			public GameObject _rebornStarUIInfo;

			public Animator _levelBonusAddInfo;

			public Animator _levelNum;

			public SpriteCounter _totalLevelNum01;

			public SpriteCounter _totalLevelNum02;

			public GameObject _icons;

			public Phase3CommonMember m = new Phase3CommonMember();

			public void Initialize(AssetManager manager, GameObject obj, List<UserChara> info, Table card_type, float ticket_rate)
			{
				m.Initialize(manager, obj, info, card_type, ticket_rate);
			}

			public void SetTotalLevelInfo(int ref_id)
			{
				uint num = m._dispInfo[ref_id].total;
				string text = "0";
				string text2 = "0";
				if (num > 99)
				{
					num = 99u;
				}
				if (num < 10)
				{
					text2 = num.ToString("0");
					_totalLevelNum01.gameObject.SetActive(false);
					_totalLevelNum02.gameObject.SetActive(true);
					_totalLevelNum02.ChangeText(text2);
					return;
				}
				uint num2 = num / 10;
				uint num3 = num % 10;
				text = num2.ToString("0");
				text2 = num3.ToString("0");
				_totalLevelNum01.gameObject.SetActive(true);
				_totalLevelNum01.ChangeText(text);
				_totalLevelNum02.gameObject.SetActive(true);
				_totalLevelNum02.ChangeText(text2);
			}

			public GameObject GetLevelUpWindowPrefab()
			{
				return _levelUpWindowPrefab;
			}

			public GameObject GetAwakeWindowPrefab()
			{
				return _awakeWindowPrefab;
			}

			public GameObject GetRebornStarWindowPrefab()
			{
				return _rebornStarWindowPrefab;
			}
		}

		private enum MonitorState
		{
			None = 0,
			Phase2FadeIn = 1,
			Phase2DerakkumaFadeIn = 2,
			Phase2DerakkumaFadeInWait = 3,
			Phase2RainbowReachedChallengePreJudge = 4,
			Phase2RainbowReachedChallengeClearUnlockRainbow = 5,
			Phase2RainbowReachedChallengeClearFadeIn = 6,
			Phase2RainbowReachedChallengeClearFadeInWait = 7,
			Phase2RainbowReachedChallengeClear = 8,
			Phase2RainbowReachedChallengeClearNoWait = 9,
			Phase2RainbowReachedChallengeClearWait = 10,
			Phase2RainbowReachedChallengeClearFadeOut = 11,
			Phase2RainbowReachedChallengeClearFadeOutWait = 12,
			Phase2RainbowReachedChallengeFailedFadeIn = 13,
			Phase2RainbowReachedChallengeFailedFadeInWait = 14,
			Phase2RainbowReachedChallengeFailedFadeOut = 15,
			Phase2RainbowReachedChallengeFailedFadeOutWait = 16,
			Phase2GetBonusFadeIn = 17,
			Phase2GetBonusFadeInWait = 18,
			Phase2BonusMeterFadeIn = 19,
			Phase2BonusMeterFadeInWait = 20,
			Phase2GetBonusIconFadeInPreInit = 21,
			Phase2GetBonusIconFadeIn = 22,
			Phase2GetBonusIconFadeInWait = 23,
			Phase2GetBonusIconFadeOut = 24,
			Phase2GetBonusIconFadeOutWait = 25,
			Phase2MoveBonusMiniIcon = 26,
			Phase2MoveBonusMiniIconWait = 27,
			Phase2GetBonusIconJudge = 28,
			Phase2GetStockSet = 29,
			Phase2GetStockInWait = 30,
			Phase2GetStockUpdateWait = 31,
			Phase2GetStockUpdate = 32,
			Phase2GetStockOut = 33,
			Phase2GetBonusFadeOut = 34,
			Phase2GetBonusFadeOutWait = 35,
			Phase2MeterFadeIn = 36,
			Phase2MeterFadeInWait = 37,
			Phase2AddRainbow = 38,
			Phase2AddRainbowWait = 39,
			Phase2RainbowReachedOtomodachiFadeIn = 40,
			Phase2RainbowReachedOtomodachiFadeInWait = 41,
			Phase2RainbowReachedOtomodachiFadeOut = 42,
			Phase2RainbowReachedOtomodachiFadeOutWait = 43,
			Phase2RainbowReached = 44,
			Phase2RainbowReachedWait = 45,
			Phase2RainbowReachedChallengePostJudge = 46,
			Phase2RainbowReachedChallengeFadeIn = 47,
			Phase2RainbowReachedChallengeFadeInWait = 48,
			Phase2RainbowReachedChallengeInfo01FadeIn = 49,
			Phase2RainbowReachedChallengeInfo01FadeInWait = 50,
			Phase2RainbowReachedChallengeInfo01FadeOut = 51,
			Phase2RainbowReachedChallengeInfo01FadeOutWait = 52,
			Phase2RainbowReachedChallengeInfo02FadeIn = 53,
			Phase2RainbowReachedChallengeInfo02FadeInWait = 54,
			Phase2RainbowReachedChallengeInfo02FadeOut = 55,
			Phase2RainbowReachedChallengeInfo02FadeOutWait = 56,
			Phase2RainbowReachedGetPrizeFadeIn = 57,
			Phase2RainbowReachedGetPrizeFadeInWait = 58,
			Phase2RainbowReachedGetPrizeFadeOut = 59,
			Phase2RainbowReachedGetPrizeFadeOutWait = 60,
			Phase2NextRainbow = 61,
			Phase2MapClearStockWait = 62,
			Phase2NextRainbowWait = 63,
			Phase2NextRainbowJudge = 64,
			Phase2MapClearFadeIn = 65,
			Phase2MapClearFadeInWait = 66,
			Phase2MapClearFadeOut = 67,
			Phase2MapClearFadeOutWait = 68,
			Phase2MapClearCollectionFadeIn = 69,
			Phase2MapClearCollectionFadeInWait = 70,
			Phase2MapClearCollectionGet = 71,
			Phase2MapClearCollectionGetWait = 72,
			Phase2MapClearCollectionFadeOut = 73,
			Phase2MapClearCollectionFadeOutWait = 74,
			Phase2MapClearGateGetWait = 75,
			Phase2MapClearGateFadeOut = 76,
			Phase2MapClearGateFadeOutWait = 77,
			Phase2MapReleaseFadeIn = 78,
			Phase2MapReleaseFadeInWait = 79,
			Phase2MapReleaseFadeOut = 80,
			Phase2MapReleaseFadeOutWait = 81,
			Phase2MapReleaseJudge = 82,
			Phase2RainbowFadeOut = 83,
			Phase2RainbowFadeOutWait = 84,
			Phase2TotalMapRunFadeIn = 85,
			Phase2TotalMapRunFadeInWaitJudge = 86,
			Phase2TotalMapRunFadeInWaitJudgeWait = 87,
			Phase2TotalMapRunWait = 88,
			Phase2FadeOut = 89,
			Phase2FadeOutWait = 90,
			Phase3FadeIn = 91,
			Phase3LevelUpInfoFadeIn = 92,
			Phase3LevelUpInfoFadeInWait = 93,
			Phase3LevelUpInfoFadeOut = 94,
			Phase3LevelUpInfoFadeOutWait = 95,
			Phase3LevelBonusAddInfoFadeIn = 96,
			Phase3LevelBonusAddInfoFadeInWait = 97,
			Phase3LevelBonusIconFadeIn = 98,
			Phase3LevelBonusIconFadeInWait = 99,
			Phase3LevelBonusIconFadeOut = 100,
			Phase3LevelBonusIconFadeOutWait = 101,
			Phase3MoveLevelBonusMiniIcon = 102,
			Phase3MoveLevelBonusMiniIconWait = 103,
			Phase3LevelBonusIconJudge = 104,
			Phase3LevelBonusAddInfoFadeOut = 105,
			Phase3LevelBonusAddInfoFadeOutWait = 106,
			Phase3LevelBonusAddInfoNext = 107,
			Phase3AddAwake = 108,
			Phase3AddAwakeWait = 109,
			Phase3AwakeReached = 110,
			Phase3AwakeReachedWait = 111,
			Phase3NextAwake = 112,
			Phase3NextAwakeWait = 113,
			Phase3NextAwakeJudge = 114,
			Phase3AwakeInfo = 115,
			Phase3AwakeInfoFadeIn = 116,
			Phase3AwakeInfoFadeInWait = 117,
			Phase3AwakeInfoFadeOut = 118,
			Phase3AwakeInfoFadeOutWait = 119,
			Phase3AwakeInfoJudge = 120,
			Phase3ReincarnatedFadeIn = 121,
			Phase3ReincarnatedFadeInWait = 122,
			Phase3ReincarnatedFadeOut = 123,
			Phase3ReincarnatedJudge = 124,
			Phase3PreFadeOutJudge = 125,
			Phase3PreFadeOutJudgeWait = 126,
			Phase3PreFadeOut = 127,
			Phase3FadeOut = 128,
			Phase3FadeOutWait = 129,
			Finish = 130,
			End = 131
		}

		public enum InfoWindowState
		{
			None = 0,
			Open = 1,
			OpenWait = 2,
			Wait = 3,
			Close = 4,
			CloseWait = 5,
			End = 6
		}

		public enum BackGroundType
		{
			Default = 0,
			Special = 1,
			End = 2
		}

		public enum BonusIconTicketTexID
		{
			NO_TICKET = 0,
			FREE_1_5 = 1,
			PAID_2 = 2,
			PAID_3 = 3,
			PAID_4 = 4,
			PAID_5 = 5,
			PAID_6 = 6,
			EVENT_5 = 7,
			LINK = 8,
			SHOP_WEEKLY = 9,
			SHOP_CHARA = 10
		}

		[SerializeField]
		private MapResultButtonController _buttonController;

		[SerializeField]
		private Phase2 _phase2;

		[SerializeField]
		private Phase3 _phase3;

		private MonitorState _state = MonitorState.End;

		private int _timer;

		private int _sub_count;

		private bool _isBlockingSE;

		private SoundManager.PlayerID _loopSE1;

		private SoundManager.PlayerID _loopSE2;

		private bool _isSetLoopSE1;

		private bool _isSetLoopSE2;

		public AssetManager _assetManager;

		public bool _isEntry;

		public bool _isGuest;

		public bool _isNeedAwake;

		public bool _isTrial;

		private List<UserMapData> _dataListUserMap = new List<UserMapData>();

		private List<StringID> _dataListBonusMusicID = new List<StringID>();

		private List<MapTreasurePinData> _listPinInfo = new List<MapTreasurePinData>();

		private int _mapID;

		private int _musicID;

		private UserMapData _userMap;

		private MapData _mapData;

		private List<UserChara> _charaInfo = new List<UserChara>();

		private List<uint> _charaBaseV = new List<uint>();

		private UserData _userData;

		private int _monitorID;

		private List<int> _otomodachiMusicID = new List<int>();

		public bool _isCheckSkip;

		public bool _isSkip;

		private uint _count;

		private bool _isEnableSkip;

		private int _DispGetWindowTime = 300;

		private int _DispMapClearTime = 600;

		private int _DispGetGateTime = 600;

		private int _DispTotalMapRunTime = 30;

		private uint _current;

		private uint _total;

		private bool _isCardPass;

		private Table _cardPassType;

		private bool _isBossMusic;

		private bool _isEnableRainbow;

		public bool _isDispInfoWindow1;

		public bool _isDispInfoWindow2;

		public bool _isCallVoice;

		public bool _isInfoWindowVoice;

		[SerializeField]
		private MultipleImage _earthImage;

		[SerializeField]
		private Image _groundImage;

		[SerializeField]
		private RawImage _bgImage;

		public InfoWindowState _info_state;

		public uint _info_timer;

		private int _ticketID;

		private float _ticketLevelUpRate = 1f;

		private BonusIconTicketTexID _levelBonusIconTicketTexID;

		private bool _isSpecialMap;

		public bool IsSpecialMap
		{
			get
			{
				return _isSpecialMap;
			}
		}

		public void SkipAnim(InputManager.ButtonSetting button)
		{
			if (_isCheckSkip && !_isSkip)
			{
				_buttonController.SetAnimationActive(0);
				_isSkip = true;
			}
		}

		public void SetAssetManager(AssetManager manager)
		{
			_assetManager = manager;
		}

		public GameObject GetBlurObject()
		{
			return _phase2._earth02.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject.transform.GetChild(2).gameObject;
		}

		public void SetBlur()
		{
			GameObject blurObject = GetBlurObject();
			blurObject.SetActive(true);
			CanvasGroup component = blurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 1f;
			}
		}

		public void ResetBlur()
		{
			GameObject blurObject = GetBlurObject();
			blurObject.SetActive(false);
			CanvasGroup component = blurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 0f;
			}
		}

		public void SetLastBlur()
		{
			GameObject blurObject = GetBlurObject();
			int siblingIndex = blurObject.transform.GetSiblingIndex();
			blurObject.transform.SetSiblingIndex(siblingIndex + 2);
			blurObject.SetActive(true);
			CanvasGroup component = blurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 1f;
			}
		}

		private void SetEarthImage()
		{
			int num = (_isSpecialMap ? 1 : 0);
			_earthImage.ChangeSprite(num);
			_groundImage.color = CommonScriptable.GetColorSetting().GameMapResultBackGround[num];
			_bgImage.color = CommonScriptable.GetColorSetting().GameMapResultBackGround[num];
		}

		private void InitTreasurePinData()
		{
			foreach (MapTreasureExData treasureExData in _mapData.TreasureExDatas)
			{
				foreach (MapTreasurePinData item in _listPinInfo)
				{
					if (treasureExData.Distance == item.Distance)
					{
						_listPinInfo.Remove(item);
						break;
					}
				}
				MapTreasurePinData mapTreasurePinData = new MapTreasurePinData();
				mapTreasurePinData.SetData(treasureExData.Distance, treasureExData.Flag, treasureExData.TreasureId);
				_listPinInfo.Add(mapTreasurePinData);
				if (treasureExData.SubParam1 > 0 && treasureExData.SubParam2 > 0)
				{
					int num = 1;
					do
					{
						mapTreasurePinData = new MapTreasurePinData();
						mapTreasurePinData.SetData(treasureExData.Distance + treasureExData.SubParam1 * num, treasureExData.Flag, treasureExData.TreasureId);
						_listPinInfo.Add(mapTreasurePinData);
						num++;
					}
					while (treasureExData.Distance + treasureExData.SubParam1 * num <= treasureExData.SubParam2);
				}
			}
			if (_mapData.TreasureExDatas.Count > 0 && _mapData.TreasureExDatas[0].Distance != 0)
			{
				MapTreasurePinData mapTreasurePinData2 = new MapTreasurePinData();
				MapTreasureExData mapTreasureExData = _mapData.TreasureExDatas[0];
				mapTreasurePinData2.SetData(mapTreasureExData.Distance, mapTreasureExData.Flag, mapTreasureExData.TreasureId);
				_listPinInfo.Insert(0, mapTreasurePinData2);
			}
			_listPinInfo.Sort((MapTreasurePinData x, MapTreasurePinData y) => x.Distance - y.Distance);
		}

		public override void Initialize(int monIndex, bool active)
		{
			_monitorID = monIndex;
			base.Initialize(_monitorID, active);
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
			int num = 0;
			num = userData.MapList.Count;
			for (int i = 0; i < num; i++)
			{
				UserMapData userMapData = new UserMapData();
				userMapData = userData.MapList[i];
				_dataListUserMap.Add(userMapData);
			}
			_isEntry = userData.IsEntry;
			_isGuest = userData.IsGuest();
			_isTrial = userData.IsTrial();
			if (_isTrial)
			{
				_isEntry = false;
			}
			if (_isTrial || _isGuest)
			{
				int siblingIndex = _buttonController.gameObject.transform.GetSiblingIndex();
				_buttonController.gameObject.transform.SetSiblingIndex(siblingIndex + 1);
			}
			_mapID = userData.Detail.SelectMapID;
			_isSpecialMap = GameManager.IsSpecialMap(_mapID);
			SetEarthImage();
			_musicID = 0;
			if (Singleton<GamePlayManager>.Instance.GetDebugGameScore(_monitorID) == null)
			{
				_musicID = GameManager.SelectMusicID[_monitorID];
			}
			else
			{
				_musicID = Singleton<GamePlayManager>.Instance.GetDebugGameScore(_monitorID).GameScoreData[GameManager.MusicTrackNumber - 1].Score.id;
			}
			if (_dataListUserMap.Count == 0 || !_isEntry || _isGuest)
			{
				GameObject obj = _phase2._earth02.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject;
				obj.transform.GetChild(0).gameObject.SetActive(false);
				obj.transform.GetChild(1).gameObject.SetActive(false);
				_state = MonitorState.End;
				return;
			}
			int num2 = 0;
			foreach (KeyValuePair<int, MapData> mapData3 in Singleton<DataManager>.Instance.GetMapDatas())
			{
				int key = mapData3.Key;
				MapData value2 = mapData3.Value;
				num2 += key;
			}
			num2 *= 2;
			int num3 = userData.MapList.FindIndex((UserMapData m) => m.ID == _mapID);
			if (_dataListUserMap.Count == 0 || num3 < 0)
			{
				KeyValuePair<int, MapData> keyValuePair = Singleton<DataManager>.Instance.GetMapDatas().First();
				_mapID = keyValuePair.Key;
				userData.Detail.SelectMapID = keyValuePair.Key;
				MapData mapData = Singleton<DataManager>.Instance.GetMapData(_mapID);
				List<int> list = new List<int>();
				for (int num4 = 0; num4 < mapData.ReleaseConditionIds.list.Count; num4++)
				{
					list.Add(mapData.ReleaseConditionIds.list[num4].id);
				}
				UserMapData userMapData2 = new UserMapData();
				userMapData2.ID = _mapID;
				userMapData2.CharaColorKey = mapData.ColorId.id;
				Color24 color = Singleton<DataManager>.Instance.GetMapColorData(mapData.ColorId.id).Color;
				float r = (float)(int)color.R / 255f;
				float g = (float)(int)color.G / 255f;
				float b = (float)(int)color.B / 255f;
				userMapData2.MapColor = new Color(r, g, b, 1f);
				userMapData2.ReleaseIds = list;
				userMapData2.Name = mapData.name.str;
				userMapData2.BoostRate10 = mapData.boostRate10;
				_dataListUserMap.Add(userMapData2);
				num3 = 0;
			}
			_userMap = _dataListUserMap[num3];
			_mapData = Singleton<DataManager>.Instance.GetMapData(_mapID);
			_isEnableRainbow = true;
			if (_mapData.IsInfinity || _isSpecialMap)
			{
				_isEnableRainbow = false;
			}
			_userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
			int num5 = _userData.MapList.FindIndex((UserMapData m) => m.ID == _mapID);
			if (num5 < 0)
			{
				num5 = 0;
			}
			_current = _userData.MapList[num5].Distance;
			_phase2.m._nextOtomodachiDistance = 0u;
			_phase2.m._nextOtomodachiInsertID = -1;
			_phase2.m._nextOtomodachiOriginalMapTresureID = -1;
			_phase2.m._nextOtomodachiNothing = false;
			_phase2.m._monitorID = _monitorID;
			List<int> list2 = new List<int>();
			List<uint> list3 = new List<uint>();
			uint num6 = 0u;
			foreach (var item in _mapData.TreasureExDatas.Select((MapTreasureExData value2, int index2) => new
			{
				value = value2,
				index = index2
			}))
			{
				if (item.value.SubParam1 > 0 || item.value.SubParam2 > 0)
				{
					list2.Add(item.index);
				}
			}
			if (list2.Count > 0)
			{
				foreach (var item2 in list2.Select((int value2, int index2) => new
				{
					value = value2,
					index = index2
				}))
				{
					int value = item2.value;
					uint distance = (uint)_mapData.TreasureExDatas[value].Distance;
					uint num7 = (uint)_mapData.TreasureExDatas[value].SubParam1;
					uint num8 = (uint)_mapData.TreasureExDatas[value].SubParam2;
					uint num9 = 0u;
					if ((int)num7 <= 0)
					{
						num7 = 0u;
					}
					if ((int)num8 <= 0)
					{
						num8 = 0u;
					}
					uint num10 = 0u;
					uint num11 = 0u;
					num10 = num7;
					num11 = 0u;
					if (num10 != 0 && _current >= distance)
					{
						uint num12 = _current - distance;
						num11 = num12 / num10;
						num11 = ((num12 % num10 == 0) ? (num11 + 1) : (num11 + 1));
					}
					num9 = num11 * num10;
					if (num9 != 0)
					{
						int num13 = -1;
						foreach (var item3 in _mapData.TreasureExDatas.Select((MapTreasureExData value2, int index2) => new
						{
							value = value2,
							index = index2
						}))
						{
							if (item3.value.Distance == num9 + distance)
							{
								num13 = item3.index;
								break;
							}
						}
						while (num13 >= 0)
						{
							num11++;
							num9 = num11 * num10;
							if (num9 > _phase2.m._limitDistanceMax || num9 + distance > _phase2.m._limitDistanceMax)
							{
								num13 = -1;
								num9 = 0u;
								break;
							}
							num13 = -1;
							foreach (var item4 in _mapData.TreasureExDatas.Select((MapTreasureExData value2, int index2) => new
							{
								value = value2,
								index = index2
							}))
							{
								if (item4.value.Distance == num9 + distance)
								{
									num13 = item4.index;
									break;
								}
							}
						}
					}
					if (num9 != 0)
					{
						num9 += distance;
						if (num9 >= _phase2.m._limitDistanceMax)
						{
							num9 = 0u;
						}
						if (num8 != 0 && num9 > num8)
						{
							num9 = 0u;
						}
					}
					int count = _userData.MapList.Count;
					count--;
					if (count >= 0 && !_mapData.IsInfinity)
					{
						uint distance2 = _userData.MapList[count].Distance;
						if (num9 >= distance2)
						{
							num9 = 0u;
						}
					}
					if (_current < (uint)_mapData.TreasureExDatas[value].Distance)
					{
						num9 = 0u;
					}
					list3.Add(num9);
				}
			}
			int num14 = -1;
			if (list2.Count > 0)
			{
				list2.Reverse();
				list3.Reverse();
				uint num15 = _phase2.m._limitDistanceMax;
				foreach (var item5 in list2.Select((int value2, int index2) => new
				{
					value = value2,
					index = index2
				}))
				{
					int value3 = item5.value;
					int index = item5.index;
					uint num16 = list3[index];
					if (num16 != 0 && num16 < num15 && num16 > _current)
					{
						num15 = num16;
						num14 = index;
					}
				}
				if (num15 != 0 && num15 <= _phase2.m._limitDistanceMax)
				{
					num6 = num15;
				}
				else
				{
					num14 = -1;
				}
			}
			if (num6 != 0)
			{
				_phase2.m._nextOtomodachiDistance = num6;
				if (num14 != -1)
				{
					_phase2.m._nextOtomodachiOriginalMapTresureID = list2[num14];
				}
				else
				{
					_phase2.m._nextOtomodachiDistance = 0u;
				}
			}
			if (num6 == 0)
			{
				_phase2.m._nextOtomodachiDistance = 0u;
			}
			InitTreasurePinData();
			num = _mapData.TreasureExDatas.Count;
			if (_phase2.m._nextOtomodachiDistance != 0)
			{
				for (int num17 = 0; num17 < num; num17++)
				{
					if (_mapData.TreasureExDatas[num17].Distance >= _phase2.m._nextOtomodachiDistance && _phase2.m._nextOtomodachiInsertID == -1 && (uint)_mapData.TreasureExDatas[num17].Distance >= _phase2.m._nextOtomodachiDistance)
					{
						_phase2.m._nextOtomodachiInsertID = _listPinInfo.Count - 1;
					}
				}
				if (_phase2.m._nextOtomodachiInsertID == -1)
				{
					_phase2.m._nextOtomodachiInsertID = _listPinInfo.Count - 1;
				}
			}
			else
			{
				bool isInfinity2 = _mapData.IsInfinity;
			}
			MapBonusMusicData mapBonusMusicData = Singleton<DataManager>.Instance.GetMapBonusMusicData(_mapData.BonusMusicId.id);
			num = mapBonusMusicData.MusicIds.list.Count;
			for (int num18 = 0; num18 < num; num18++)
			{
				StringID stringID = new StringID();
				stringID = mapBonusMusicData.MusicIds.list[num18];
				_dataListBonusMusicID.Add(stringID);
				MusicData otherMusic = Singleton<DataManager>.Instance.GetOtherMusic(stringID.id);
				if (otherMusic != null)
				{
					_dataListBonusMusicID.Add(otherMusic.name);
				}
			}
			int num19 = -1;
			switch (_monitorID)
			{
			case 0:
				num19 = 1;
				break;
			case 1:
				num19 = 0;
				break;
			}
			if (num19 >= 0)
			{
				UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(num19);
				if (userData2.IsEntry && !userData2.IsGuest() && !userData2.IsTrial())
				{
					int selectMapID = userData2.Detail.SelectMapID;
					MapData mapData2 = Singleton<DataManager>.Instance.GetMapData(selectMapID);
					MapBonusMusicData mapBonusMusicData2 = Singleton<DataManager>.Instance.GetMapBonusMusicData(mapData2.BonusMusicId.id);
					num = mapBonusMusicData2.MusicIds.list.Count;
					for (int num20 = 0; num20 < num; num20++)
					{
						StringID stringID2 = new StringID();
						stringID2 = mapBonusMusicData2.MusicIds.list[num20];
						_dataListBonusMusicID.Add(stringID2);
						MusicData otherMusic2 = Singleton<DataManager>.Instance.GetOtherMusic(stringID2.id);
						if (otherMusic2 != null)
						{
							_dataListBonusMusicID.Add(otherMusic2.name);
						}
					}
				}
			}
			int num21 = -1;
			GameScoreList[] gameScores = Singleton<GamePlayManager>.Instance.GetGameScores(monitorIndex);
			foreach (GameScoreList score in gameScores)
			{
				num21 = _dataListBonusMusicID.FindIndex((StringID m) => m.id == score.SessionInfo.musicId);
				if (num21 >= 0)
				{
					break;
				}
			}
			_state = MonitorState.None;
			int[] charaSlot = userData.Detail.CharaSlot;
			int num23 = 0;
			for (int num24 = 0; num24 < charaSlot.Length; num24++)
			{
				if (charaSlot[num24] > 0)
				{
					CharaData data = Singleton<DataManager>.Instance.GetChara(charaSlot[num24]);
					UserChara userChara = userData.CharaList.Find((UserChara a2) => a2.ID == data.GetID());
					bool matchColor = userData.Detail.IsMatchColor(_monitorID, userChara.ID);
					bool leader = false;
					if (num23 == 0)
					{
						leader = true;
					}
					bool isInfinity = Singleton<DataManager>.Instance.GetMapData(Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).Detail.SelectMapID).IsInfinity;
					bool reincarnated = userChara.Reincarnation != 0;
					uint movementParam = userChara.GetMovementParam(matchColor, leader, isInfinity, reincarnated);
					movementParam *= 1000;
					UserChara userChara2 = new UserChara();
					userChara2 = userChara;
					_charaInfo.Add(userChara2);
					_charaBaseV.Add(movementParam);
					num23++;
				}
			}
			_cardPassType = Table.OutOfEffect;
			UserDetail detail = userData.Detail;
			_cardPassType = (Table)detail.CardType;
			if (Singleton<MapMaster>.Instance.TicketID != null)
			{
				_ticketID = Singleton<MapMaster>.Instance.TicketID[_monitorID];
			}
			if (_ticketID > 0)
			{
				bool flag = false;
				TicketData ticketData = null;
				if ((uint)(_ticketID - -1) <= 1u)
				{
					flag = true;
				}
				if (!flag)
				{
					ticketData = Singleton<DataManager>.Instance.GetTicket(_ticketID);
					if (ticketData != null)
					{
						switch ((int)TicketSelectMonitor.ConvertTicketKind(ticketData))
						{
						case -1:
						case 0:
							_ticketLevelUpRate = 1f;
							break;
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
							if ((float)ticketData.charaMagnification < 1f)
							{
								_ticketLevelUpRate = 1f;
							}
							else
							{
								_ticketLevelUpRate = (float)ticketData.charaMagnification / 100f;
							}
							break;
						}
					}
				}
			}
			_phase3.Initialize(_assetManager, _phase3._party.gameObject, _charaInfo, _cardPassType, _ticketLevelUpRate);
			uint num25 = 0u;
			foreach (var item6 in _charaBaseV.Select((uint value2, int index2) => new
			{
				value = value2,
				index = index2
			}))
			{
				num25 += item6.value;
			}
			num25 *= (uint)_mapData.boostRate10 / 10u;
			if (_charaInfo.Count > 0)
			{
				BounusIconDispInfo bounusIconDispInfo = new BounusIconDispInfo();
				bounusIconDispInfo.ID = _charaInfo[0].ID;
				bounusIconDispInfo.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo.bonusKind = BounusIconDispInfo.BonusKind.BonusKindChara;
				bounusIconDispInfo.point = num25;
				bounusIconDispInfo.addPoint = num25;
				_phase2.m._dispInfo.Add(bounusIconDispInfo);
			}
			else
			{
				BounusIconDispInfo bounusIconDispInfo2 = new BounusIconDispInfo();
				bounusIconDispInfo2.ID = _charaInfo[0].ID;
				bounusIconDispInfo2.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo2.bonusKind = BounusIconDispInfo.BonusKind.BonusKindChara;
				bounusIconDispInfo2.point = num25;
				bounusIconDispInfo2.addPoint = num25;
				_phase2.m._dispInfo.Add(bounusIconDispInfo2);
			}
			BounusIconDispInfo.RankKind iD = BounusIconDispInfo.RankKind.RankKindNone;
			int num26 = 0;
			bool flag2 = false;
			if (!flag2)
			{
				switch (GameManager.PlayResultParams[monitorIndex].GetSyncflagID())
				{
				case PlaySyncflagID.ChainLow:
					iD = BounusIconDispInfo.RankKind.RankKindFullSync;
					num26 = 4000;
					flag2 = true;
					break;
				case PlaySyncflagID.ChainHi:
					iD = BounusIconDispInfo.RankKind.RankKindFullSyncPlus;
					num26 = 4000;
					flag2 = true;
					break;
				case PlaySyncflagID.SyncLow:
					iD = BounusIconDispInfo.RankKind.RankKindFullSyncDX;
					num26 = 4000;
					flag2 = true;
					break;
				case PlaySyncflagID.SyncHi:
					iD = BounusIconDispInfo.RankKind.RankKindFullSyncDXPlus;
					num26 = 4000;
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				switch (GameManager.PlayResultParams[monitorIndex].GetComboflagID())
				{
				case PlayComboflagID.Silver:
					iD = BounusIconDispInfo.RankKind.RankKindFullCombo;
					num26 = 2000;
					flag2 = true;
					break;
				case PlayComboflagID.Gold:
					iD = BounusIconDispInfo.RankKind.RankKindFullComboPlus;
					num26 = 2000;
					flag2 = true;
					break;
				case PlayComboflagID.AllPerfect:
					iD = BounusIconDispInfo.RankKind.RankKindAllPerfect;
					num26 = 3000;
					flag2 = true;
					break;
				case PlayComboflagID.AllPerfectPlus:
					iD = BounusIconDispInfo.RankKind.RankKindAllPerfectPlus;
					num26 = 3000;
					flag2 = true;
					break;
				}
			}
			if (!flag2 && GameManager.PlayResultParams[monitorIndex].GetIsMultiPlayBonus())
			{
				iD = BounusIconDispInfo.RankKind.RankKindSyncPlay;
				num26 = 1000;
				flag2 = true;
			}
			if (!flag2 && GameManager.PlayResultParams[monitorIndex].GetIsTrialPlayBonus())
			{
				iD = BounusIconDispInfo.RankKind.RankKindTrialPlay;
				num26 = 1000;
				flag2 = true;
			}
			if (num26 > 0)
			{
				BounusIconDispInfo bounusIconDispInfo3 = new BounusIconDispInfo();
				bounusIconDispInfo3.ID = (int)iD;
				bounusIconDispInfo3.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo3.bonusKind = BounusIconDispInfo.BonusKind.BonusKindCleaRank;
				bounusIconDispInfo3.point = (uint)num26;
				bounusIconDispInfo3.addPoint = num25 + (uint)num26;
				_phase2.m._dispInfo.Add(bounusIconDispInfo3);
			}
			else
			{
				num26 = 0;
				BounusIconDispInfo bounusIconDispInfo4 = new BounusIconDispInfo();
				bounusIconDispInfo4.ID = (int)iD;
				bounusIconDispInfo4.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo4.bonusKind = BounusIconDispInfo.BonusKind.BonusKindCleaRank;
				bounusIconDispInfo4.point = (uint)num26;
				bounusIconDispInfo4.addPoint = num25 + (uint)num26;
				_phase2.m._dispInfo.Add(bounusIconDispInfo4);
			}
			int num27 = 0;
			if (num21 >= 0)
			{
				num27 = _mapData.BonusMusicMagnification;
			}
			if (num27 == 0 && _mapData.IsInfinity)
			{
				num27 = 1000;
			}
			if (num27 > 0)
			{
				BounusIconDispInfo bounusIconDispInfo5 = new BounusIconDispInfo();
				bounusIconDispInfo5.ID = _musicID;
				bounusIconDispInfo5.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo5.bonusKind = BounusIconDispInfo.BonusKind.BonusKindPlayBonusMusic;
				bounusIconDispInfo5.point = (uint)num27;
				bounusIconDispInfo5.addPoint = (uint)((int)num25 + num26 + num27);
				_phase2.m._dispInfo.Add(bounusIconDispInfo5);
			}
			else
			{
				num27 = 0;
				BounusIconDispInfo bounusIconDispInfo6 = new BounusIconDispInfo();
				bounusIconDispInfo6.ID = _musicID;
				bounusIconDispInfo6.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo6.bonusKind = BounusIconDispInfo.BonusKind.BonusKindPlayBonusMusic;
				bounusIconDispInfo6.point = (uint)num27;
				bounusIconDispInfo6.addPoint = (uint)((int)num25 + num26 + num27);
				_phase2.m._dispInfo.Add(bounusIconDispInfo6);
			}
			_isCardPass = false;
			int num28 = 0;
			float num29 = 1f;
			if (Singleton<MapMaster>.Instance.TicketID != null)
			{
				_ticketID = Singleton<MapMaster>.Instance.TicketID[_monitorID];
			}
			if (_ticketID > 0)
			{
				bool flag3 = false;
				TicketData ticketData2 = null;
				if ((uint)(_ticketID - -1) <= 1u)
				{
					flag3 = true;
				}
				if (!flag3)
				{
					ticketData2 = Singleton<DataManager>.Instance.GetTicket(_ticketID);
					if (ticketData2 != null)
					{
						switch ((int)TicketSelectMonitor.ConvertTicketKind(ticketData2))
						{
						case 3:
							num28 = ticketData2.areaPercent;
							num29 = (float)ticketData2.areaPercent / 100f;
							_levelBonusIconTicketTexID = BonusIconTicketTexID.FREE_1_5;
							break;
						case 2:
							num28 = ticketData2.areaPercent;
							num29 = (float)ticketData2.areaPercent / 100f;
							_levelBonusIconTicketTexID = BonusIconTicketTexID.EVENT_5;
							break;
						case 1:
							num28 = ticketData2.areaPercent;
							num29 = (float)ticketData2.areaPercent / 100f;
							switch (ticketData2.areaPercent)
							{
							case 200:
								_levelBonusIconTicketTexID = BonusIconTicketTexID.PAID_2;
								break;
							case 300:
								_levelBonusIconTicketTexID = BonusIconTicketTexID.PAID_3;
								break;
							case 400:
								_levelBonusIconTicketTexID = BonusIconTicketTexID.PAID_4;
								break;
							case 500:
								_levelBonusIconTicketTexID = BonusIconTicketTexID.PAID_5;
								break;
							case 600:
								_levelBonusIconTicketTexID = BonusIconTicketTexID.PAID_6;
								break;
							}
							break;
						case 4:
							num28 = ticketData2.areaPercent;
							num29 = (float)ticketData2.areaPercent / 100f;
							_levelBonusIconTicketTexID = BonusIconTicketTexID.LINK;
							break;
						case 5:
							num28 = ticketData2.areaPercent;
							num29 = (float)ticketData2.areaPercent / 100f;
							_levelBonusIconTicketTexID = BonusIconTicketTexID.SHOP_WEEKLY;
							break;
						case 6:
							num28 = ticketData2.areaPercent;
							num29 = (float)ticketData2.areaPercent / 100f;
							_levelBonusIconTicketTexID = BonusIconTicketTexID.SHOP_CHARA;
							break;
						}
					}
				}
			}
			if (num28 > 0)
			{
				_isCardPass = true;
			}
			else
			{
				_levelBonusIconTicketTexID = BonusIconTicketTexID.NO_TICKET;
			}
			num25 = 0u;
			foreach (var item7 in _charaBaseV.Select((uint value2, int index2) => new
			{
				value = value2,
				index = index2
			}))
			{
				num25 += item7.value;
			}
			num25 *= (uint)_mapData.boostRate10 / 10u;
			if ((uint)num28 > 100u)
			{
				num29 = (float)num28 / 100f;
			}
			uint num30 = 0u;
			uint num31 = 0u;
			uint num32 = 0u;
			uint num33 = 0u;
			if (!GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
			{
				num30 = 0u;
				num32 = 0u;
				num33 = 0u;
			}
			else
			{
				num33 = (uint)((int)num25 + num26 + num27) * (GameManager.MusicTrackNumber + GameManager.PlayedLongMusicNum);
				num32 = (uint)((float)num33 * num29);
				num30 = num32;
				num31 = num30 % 10;
				if (num31 != 0)
				{
					num30 -= num31;
				}
				num31 = num30 % 1000;
				if (num31 != 0)
				{
					num30 -= num31;
					num30 += 1000;
				}
				num30 += (uint)_userData.Detail.MapStock;
			}
			_total = _current + num30;
			BounusIconDispInfo bounusIconDispInfo7 = new BounusIconDispInfo();
			bounusIconDispInfo7.ID = (int)(GameManager.MusicTrackNumber + GameManager.PlayedLongMusicNum);
			bounusIconDispInfo7.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
			bounusIconDispInfo7.bonusKind = BounusIconDispInfo.BonusKind.BonusKindTrackNum;
			bounusIconDispInfo7.point = GameManager.MusicTrackNumber + GameManager.PlayedLongMusicNum;
			bounusIconDispInfo7.addPoint = num33;
			_phase2.m._dispInfo.Add(bounusIconDispInfo7);
			if (num28 > 0)
			{
				BounusIconDispInfo bounusIconDispInfo8 = new BounusIconDispInfo();
				bounusIconDispInfo8.ID = _ticketID;
				bounusIconDispInfo8.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo8.bonusKind = BounusIconDispInfo.BonusKind.BonusKindTicketGrade;
				bounusIconDispInfo8.point = (uint)num28;
				bounusIconDispInfo8.addPoint = num32;
				_phase2.m._dispInfo.Add(bounusIconDispInfo8);
			}
			else
			{
				num28 = 0;
				BounusIconDispInfo bounusIconDispInfo9 = new BounusIconDispInfo();
				bounusIconDispInfo9.ID = _ticketID;
				bounusIconDispInfo9.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo9.bonusKind = BounusIconDispInfo.BonusKind.BonusKindTicketGrade;
				bounusIconDispInfo9.point = (uint)num28;
				bounusIconDispInfo9.addPoint = num32;
				_phase2.m._dispInfo.Add(bounusIconDispInfo9);
			}
			int siblingIndex2 = _buttonController.gameObject.transform.GetSiblingIndex();
			_buttonController.gameObject.transform.SetSiblingIndex(siblingIndex2 + 1);
			_buttonController.Initialize(_monitorID);
			_timer = 0;
			_sub_count = 0;
			_phase2.m.InitializeRainbow(_assetManager, _listPinInfo, _current, _total, _isEnableRainbow);
			_phase2.m._bonusIconDispCount = 0;
			_phase2.m._bonusIconMax = _phase2.m._dispInfo.Count;
			_phase2.m.SetBonusIcon(_assetManager, _phase2._bonusWindow, _phase2.m._listListBonusIconPoint, _charaInfo[0]);
			_phase2.m._RoadSpeedType = 0;
			if (_total - _current >= 2001)
			{
				_phase2.m._RoadSpeedType = 2;
			}
			else if (_total - _current >= 501)
			{
				_phase2.m._RoadSpeedType = 1;
			}
			else
			{
				_phase2.m._RoadSpeedType = 0;
			}
			float diff = 10f;
			float diff2 = 50f;
			switch (_phase2.m._RoadSpeedType)
			{
			case 0:
				diff2 = 2.5f;
				diff = 2f;
				break;
			case 1:
				diff2 = 10f;
				diff = 7f;
				break;
			case 2:
				diff2 = 25f;
				diff = 18f;
				break;
			}
			_phase2.m.InitializeRoad(_mapID, _phase2._ground.gameObject, diff, diff2);
			_phase2.m.InitializeDistanceInfo(_phase2._ground.gameObject, _mapData.IsInfinity);
			_phase2.m.InitializeNearPin(_phase2._objWalk);
			_phase2.m.InitializeFarPin(_phase2._objWalk);
			_phase2.Initialize(_assetManager, _listPinInfo, _current, _total, _mapData);
			GameObject gameObject = _buttonController.gameObject.transform.parent.gameObject;
			GameObject gameObject2 = new GameObject("EmptyPrize");
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject2.transform.localScale = Vector3.one;
			gameObject2.transform.SetSiblingIndex(3);
			_phase2.m.InitializePrize(gameObject2, _phase2.m._animAwakeStarRoot, _phase2.m._animAwakeStar, _phase2.m._animAwakeStarEffect, _phase2.m._animAwakeStarSpark);
			_phase2.m.InitializeChallengeInfo(gameObject2);
			_phase2.m.SetOtomodachiMusic(_mapData, _listPinInfo, _total, _monitorID, _otomodachiMusicID);
			_isCheckSkip = false;
			_isSkip = false;
			_count = 0u;
			_isEnableSkip = false;
			_buttonController.SetVisible(false, default(int));
			_phase3.m.InitializeLevelUpInfo(_phase3._levelUpInfo, _phase3.GetLevelUpWindowPrefab());
			_phase3.m.InitializeAwakeInfo(_phase3._awakeUIInfo, _phase3.GetAwakeWindowPrefab());
			_phase3.m.InitializeAwakeCharaDistance(_phase2.m._objListPrize[0].GetComponent<CharaAwakeWindow>());
			_phase3.m.InitializeRebornStarInfo(_phase3._rebornStarUIInfo, _phase3.GetRebornStarWindowPrefab());
			_phase3.m._levelBonusIconMax = _phase3.m._dispInfo.Count;
			for (int num34 = 0; num34 < _phase3.m._dispInfo.Count; num34++)
			{
				switch (_phase3.m._dispInfo[num34].bonusKind)
				{
				case LevelBounusIconDispInfo.BonusKind.BonusKindTrack:
					_phase3.m._animListLevelBonusIcon.Add(_phase3._icons.transform.GetChild(0).gameObject.GetComponent<Animator>());
					break;
				case LevelBounusIconDispInfo.BonusKind.BonusKindPassGrade:
				{
					_phase3.m._animListLevelBonusIcon.Add(_phase3._icons.transform.GetChild(1).gameObject.GetComponent<Animator>());
					Table cardPassType = _cardPassType;
					if (cardPassType != Table.GoldPass && cardPassType == Table.FreedomPass)
					{
						_phase3.m._dispInfo[num34].ID = 1;
					}
					else
					{
						_phase3.m._dispInfo[num34].ID = 0;
					}
					break;
				}
				case LevelBounusIconDispInfo.BonusKind.BonusKindTicketGrade:
					_phase3.m._animListLevelBonusIcon.Add(_phase3._icons.transform.GetChild(2).gameObject.GetComponent<Animator>());
					_phase3.m._dispInfo[num34].ID = (int)_levelBonusIconTicketTexID;
					break;
				}
			}
			_isDispInfoWindow1 = false;
			_isDispInfoWindow2 = false;
			_info_state = InfoWindowState.None;
			_info_timer = 0u;
		}

		private void CheckChallengeStatus()
		{
			_phase2.m._isChallenge = false;
			_phase2.m._isCommonStart = true;
			_phase2.m._isChallengeDifficultyOK = false;
			_phase2.m._challengeInfoType = 0;
			int convertedTreasureID = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, _phase2.m._rainbowID, true);
			MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
			if (mapTreasureData == null)
			{
				return;
			}
			int num = 0;
			bool flag = false;
			ChallengeData challengeData = null;
			switch (mapTreasureData.TreasureType)
			{
			case MapTreasureType.MapTaskMusic:
				_phase2.m._challengeInfoType = 0;
				flag = true;
				num = mapTreasureData.MusicId.id;
				break;
			case MapTreasureType.Challenge:
				_phase2.m._challengeInfoType = 1;
				flag = true;
				challengeData = Singleton<DataManager>.Instance.GetChallengeData(mapTreasureData.Challenge.id);
				if (challengeData != null)
				{
					num = challengeData.Music.id;
				}
				break;
			}
			if (!flag)
			{
				return;
			}
			_phase2.m._isChallenge = true;
			_phase2.m._isCommonStart = false;
			if (!_phase2.m._rainbowChallengeStart)
			{
				_phase2.m._isCommonStart = false;
				return;
			}
			_phase2.m._isChallengeClear = false;
			if (GameManager.SelectMusicID[_monitorID] == num)
			{
				switch (_phase2.m._challengeInfoType)
				{
				case 0:
				{
					bool isUtageCoop = Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).SessionInfo.isUtageCoop;
					if (GameManager.GetClearRank((int)Singleton<GamePlayManager>.Instance.GetAchivement(monitorIndex), isUtageCoop) >= MusicClearrankID.Rank_A)
					{
						_phase2.m._isChallengeClear = true;
						GameManager.PlayResultParams[_monitorID].SetIsClearChallengeMusic(true);
					}
					break;
				}
				case 1:
				{
					bool flag2 = false;
					bool flag3 = false;
					NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[num];
					for (int i = 0; i < notesWrapper.ChallengeDetail.Length; i++)
					{
						if (notesWrapper.ChallengeDetail[i].isEnable && notesWrapper.ChallengeDetail[i].startLife > 0)
						{
							flag2 = true;
							break;
						}
					}
					flag3 = GameManager.IsPerfectChallenge;
					if (flag2 && flag3 && GameManager.SelectDifficultyID[_monitorID] >= (int)notesWrapper.ChallengeDetail[_monitorID].unlockDifficulty)
					{
						_phase2.m._isChallengeDifficultyOK = true;
						if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorID).Life != 0)
						{
							_phase2.m._isChallengeClear = true;
							GameManager.PlayResultParams[_monitorID].SetIsClearChallengeMusic(true);
						}
					}
					break;
				}
				}
			}
			else
			{
				_phase2.m._isCommonStart = false;
			}
			if (_phase2.m._isChallengeClear)
			{
				_isBossMusic = true;
				_phase2.m._isCommonStart = true;
				GameManager.CategoryIndex = 10;
				_userData.Extend.CategoryIndex = 10;
				_userData.Extend.SelectMusicID = num;
			}
			else
			{
				_isBossMusic = false;
				_phase2.m._isCommonStart = false;
			}
		}

		private MapTreasureData GetChallengeTresureData()
		{
			int convertedTreasureID = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, _phase2.m._rainbowID, true);
			return Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
		}

		private bool isHaveChallengeMusicNoWait(int music_id)
		{
			bool result = false;
			if (music_id != -1)
			{
				MusicData music = Singleton<DataManager>.Instance.GetMusic(music_id);
				if (music.lockType != MusicLockType.Lock && music.lockType != MusicLockType.Challenge && music.lockType != MusicLockType.Hide)
				{
					result = music.lockType != MusicLockType.Unlock || true;
				}
				else if (Singleton<UserDataManager>.Instance.GetUserData(_monitorID).MusicUnlockList.Contains(music.name.id))
				{
					result = true;
				}
			}
			return result;
		}

		public void isSkipedTimerZero()
		{
			if (_isSkip)
			{
				_timer = 0;
			}
		}

		public void SkipStart()
		{
			if (!_isEnableSkip)
			{
				_isEnableSkip = true;
				_buttonController.SetVisible(true, default(int));
				_isCheckSkip = true;
			}
		}

		public void CheckSkipStart()
		{
			_count++;
			if (_count >= 60)
			{
				SkipStart();
			}
		}

		public void CheckRainbowSkipStart()
		{
			_count++;
			if (_count >= 60)
			{
				SkipStart();
			}
		}

		public void CheckGetWindowSkipStart()
		{
			_count++;
			if (_count >= 15)
			{
				SkipStart();
			}
		}

		public void CheckAwakeSkipStart()
		{
			_count++;
			if (_count >= 15)
			{
				SkipStart();
			}
		}

		public void CheckReincarnationSkipStart()
		{
			_count++;
			if (_count >= 15)
			{
				SkipStart();
			}
		}

		public void CheckMapClearSkipStart()
		{
			_count++;
			if (_count >= _DispMapClearTime - 360)
			{
				SkipStart();
			}
		}

		public void CheckTotalMapRunSkipStart()
		{
			_count++;
			if (_count >= _DispTotalMapRunTime - 120)
			{
				SkipStart();
			}
		}

		public void CheckKaleidxScopeGateSkipStart()
		{
			_count++;
			if (_count >= 60)
			{
				SkipStart();
			}
		}

		public void ResetSkipStart()
		{
			_count = 0u;
			if (_isEnableSkip)
			{
				_buttonController.SetVisible(false, default(int));
			}
			_isEnableSkip = false;
			_isCheckSkip = false;
			_isSkip = false;
		}

		public override void ViewUpdate()
		{
			if (_timer > 0)
			{
				_timer--;
			}
			switch (_state)
			{
			case MonitorState.None:
				_phase2._earth02.gameObject.SetActive(false);
				_phase2._travelGauge01.gameObject.SetActive(false);
				_phase2._lockRainbow01.gameObject.SetActive(false);
				_phase2._travelGauge02.gameObject.SetActive(false);
				_phase2._lockRainbow02.gameObject.SetActive(false);
				_phase2._ground.gameObject.SetActive(false);
				_phase2._restPinMeter.gameObject.SetActive(false);
				_phase2._challengeInfo01.gameObject.SetActive(false);
				_phase2._challengeInfo02.gameObject.SetActive(false);
				_phase2._bonusWindow.gameObject.SetActive(false);
				_phase2._objMapStock.gameObject.SetActive(false);
				_phase2._objMapStockBoosted.gameObject.SetActive(false);
				_phase2._totalBonusMeter.gameObject.SetActive(false);
				_phase2._totalBonusMeterBoosted.gameObject.SetActive(false);
				_phase2.m._Derakkuma2.SetActive(false);
				_phase3._party.gameObject.SetActive(false);
				_phase3._levelNum.gameObject.SetActive(false);
				_phase3.m.SetActiveChildren(_phase3._icons, false);
				_phase3._levelBonusAddInfo.gameObject.SetActive(false);
				_isNeedAwake = false;
				if (_isEntry)
				{
					_state = MonitorState.Phase2FadeIn;
					if (GameManager.IsFreedomMode && Singleton<MapMaster>.Instance.IsCallAwake != null && Singleton<MapMaster>.Instance.IsNeedAwake != null && !Singleton<MapMaster>.Instance.IsCallAwake[_monitorID] && Singleton<MapMaster>.Instance.IsNeedAwake[_monitorID])
					{
						_total = _current;
						_isNeedAwake = true;
					}
				}
				_isSetLoopSE1 = false;
				_isSetLoopSE2 = false;
				_count = 0u;
				break;
			case MonitorState.Phase2FadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase2._earth02.gameObject.SetActive(true);
				_phase2._earth02.Play("In", 0, 0f);
				if (_isNeedAwake)
				{
					_phase2._restPinMeter.gameObject.SetActive(true);
					_phase2._restPinMeter.gameObject.GetComponent<CanvasGroup>().alpha = 1f;
					for (int num38 = 0; num38 < _phase2.m._restPinMeterChildMax; num38++)
					{
						_phase2._restPinMeter.gameObject.transform.GetChild(num38).gameObject.SetActive(true);
					}
					_phase2._ground.gameObject.transform.GetChild(2).gameObject.transform.GetChild(1).gameObject.SetActive(true);
					Monitor.MapResult.Common.CommonValue commonValue3 = _phase2.m._valueListRainbow[_phase2.m._rainbowID];
					int num39 = _phase2.m._distanceBase[_phase2.m._rainbowID];
					Monitor.MapResult.Common.CommonValueUint commonValueUint2 = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID];
					uint start3 = commonValueUint2.start;
					uint start4 = (uint)num39 - start3;
					_phase2.m._remainUntilPinCommonValue.start = start4;
					uint end7 = commonValueUint2.end;
					Monitor.MapResult.Common.CommonValueUint remainUntilPinCommonValue2 = _phase2.m._remainUntilPinCommonValue;
					if (_mapData.IsInfinity)
					{
						_phase2.m._remainUntilPinCommonValue.start = _phase2.m._distanceStart[_phase2.m._rainbowID] + start3;
					}
					_phase2._objRestPinMeter.SetDistance((int)remainUntilPinCommonValue2.start / 1000);
				}
				else
				{
					if (_isEnableRainbow)
					{
						_phase2._travelGauge01.gameObject.SetActive(true);
						_phase2._travelGauge01.Play("Fade_In", 0, 0f);
					}
					if (_phase2.m._rainbowChallengeStart)
					{
						_phase2._lockRainbow01.gameObject.SetActive(true);
						_phase2._lockRainbow01.Play("In", 0, 0f);
						_phase2._objRainbowReached01.SetActive(false);
					}
				}
				float start5 = _phase2.m._valueListRainbow[_phase2.m._rainbowID].start;
				_phase2._imgRainbow01.fillAmount = start5 / 100f;
				float z2 = 90f - 1.8f * start5;
				_phase2._objRainbowReached01.transform.localRotation = Quaternion.Euler(0f, 0f, z2);
				int num40 = _phase2.m._rainbowID + 1;
				bool num41 = num40 >= _phase2.m._rainbowEnd || num40 >= _listPinInfo.Count;
				bool flag15 = false;
				if (num41 && start5 >= 100f)
				{
					flag15 = true;
					if (!_mapData.IsInfinity && num40 >= _listPinInfo.Count)
					{
						_phase2.m._isEndPinClear = true;
					}
				}
				else
				{
					_phase2.m.SetRainbowPin(_assetManager, _listPinInfo, _phase2._objRainbowPin01, _phase2.m._rainbowID);
				}
				if (flag15)
				{
					_phase2._objRainbowPin01.SetActive(false);
				}
				_phase2._ground.gameObject.SetActive(true);
				_phase2._ground.Play("Ground_In", 0, 0f);
				_phase2.m._totalMapRunMeterValue = _current;
				_phase2._objTotalMapRunMeter.SetDistance((int)_phase2.m._totalMapRunMeterValue / 1000);
				_state = MonitorState.Phase2DerakkumaFadeIn;
				_timer = 0;
				_isSetLoopSE1 = false;
				break;
			}
			case MonitorState.Phase2DerakkumaFadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase2.m._Derakkuma2.SetActive(true);
				_phase2.m._DerakkumaPosX = new Monitor.MapResult.Common.CommonValue();
				Vector3 localPosition = _phase2.m._Derakkuma2.transform.localPosition;
				_phase2.m._DerakkumaPosY = localPosition.y;
				_phase2.m._DerakkumaPosX.start = -2100f;
				_phase2.m._DerakkumaPosX.current = _phase2.m._DerakkumaPosX.start;
				_phase2.m._DerakkumaPosX.end = 0f;
				_phase2.m._DerakkumaPosX.diff = (_phase2.m._DerakkumaPosX.end - _phase2.m._DerakkumaPosX.start) / 60f;
				_phase2.m._Derakkuma2.transform.localPosition = new Vector3(_phase2.m._DerakkumaPosX.start, _phase2.m._DerakkumaPosY, 0f);
				if (!_isCardPass)
				{
					_phase2.m._DerakkumaFire.transform.parent.gameObject.SetActive(false);
				}
				Animator component5 = _phase2.m._Derakkuma2.GetComponent<Animator>();
				int layerIndex7 = component5.GetLayerIndex("Result");
				component5.SetLayerWeight(layerIndex7, 0f);
				layerIndex7 = component5.GetLayerIndex("Side");
				component5.SetLayerWeight(layerIndex7, 1f);
				component5.Play("S_Walk_R", layerIndex7, 0f);
				if (_isSetLoopSE1)
				{
					SoundManager.StopSE(_loopSE1);
					_isSetLoopSE1 = false;
				}
				_loopSE1 = SoundManager.PlayLoopSE(Mai2.Mai2Cue.Cue.SE_MAP_MOVE_WALK_01, _monitorID);
				_isSetLoopSE1 = true;
				if (!_isNeedAwake)
				{
					bool flag18 = true;
					bool flag19 = false;
					CheckChallengeStatus();
					if (_isSpecialMap && _isBossMusic)
					{
						_phase2._travelGauge01.gameObject.SetActive(true);
						_phase2._travelGauge01.Play("Fade_In", 0, 0f);
					}
					if (_phase2.m._isChallenge && _phase2.m._rainbowChallengeStart)
					{
						flag18 = false;
					}
					if (flag18)
					{
						if (GameManager.IsFreedomMode)
						{
							if ((_isNeedAwake || GameManager.IsFreedomTimeUp || GameManager.GetMaxTrackCount() >= 6) && Singleton<MapMaster>.Instance.IsCallAwake != null)
							{
								flag19 = true;
							}
						}
						else if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
						{
							flag19 = true;
						}
						if (flag19)
						{
							SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000144, _monitorID);
						}
					}
				}
				_state = MonitorState.Phase2DerakkumaFadeInWait;
				_timer = 60;
				float start6 = _phase2.m._valueListRainbow[_phase2.m._rainbowID].start;
				int num53 = _phase2.m._rainbowID + 1;
				bool num54 = num53 >= _phase2.m._rainbowEnd || num53 >= _listPinInfo.Count;
				bool flag20 = false;
				if (num54 && start6 >= 100f)
				{
					flag20 = true;
				}
				bool num55 = num54 && _mapData.IsInfinity;
				int num56 = _phase2.m._rainbowID;
				bool flag21 = false;
				if (_phase2.m._nextOtomodachiInsertID != -1 && num56 == _phase2.m._nextOtomodachiInsertID && num56 == _listPinInfo.Count - 1 && _phase2.m._valueListRainbow[num56].end >= 100f)
				{
					flag21 = true;
				}
				if (!num55)
				{
					Monitor.MapResult.Common.CommonValue commonValue4 = _phase2.m._valueListRainbow[num56];
				}
				else if (flag21)
				{
					Monitor.MapResult.Common.CommonValue commonValue5 = _phase2.m._valueListRainbow[num56];
				}
				else if (num56 >= _listPinInfo.Count - 1)
				{
					int num57 = _phase2.m._valueListRainbow.Count - 1;
					Monitor.MapResult.Common.CommonValue commonValue6 = _phase2.m._valueListRainbow[num57];
					num56 = num57;
				}
				else
				{
					Monitor.MapResult.Common.CommonValue commonValue7 = _phase2.m._valueListRainbow[num56];
				}
				uint num58 = 0u;
				uint prizeDistance3 = _phase2.m.GetPrizeDistance(_listPinInfo, _phase2.m._rainbowID);
				uint num59 = 0u;
				if (_phase2.m._rainbowID > 0)
				{
					num59 = _phase2.m.GetPrizeDistance(_listPinInfo, _phase2.m._rainbowID - 1);
				}
				uint num60 = prizeDistance3 - num59;
				if (num60 > 10000)
				{
					num60 /= 100;
					num60 *= _phase2.m._paramDispPercent;
					num60 = num59 + num60;
				}
				else
				{
					float num61 = (float)num60 / 100f;
					num61 *= (float)_phase2.m._paramDispPercent;
					num60 = num59 + (uint)num61;
				}
				bool flag22 = num55 && _phase2.m.GetPrizeDistance(_listPinInfo, num56) == _total;
				bool flag23 = num55 && _phase2.m.GetPrizeDistance(_listPinInfo, num56) <= _total && num56 >= _listPinInfo.Count - 1;
				bool flag24 = !num55 || flag21 || flag22 || flag23 || _current >= num60;
				bool flag25 = _phase2.m._nextOtomodachiNothing;
				if (_phase2.m._nextOtomodachiNothing && num56 < _listPinInfo.Count - 1)
				{
					flag25 = false;
				}
				if (!flag20 && !_phase2.m._isUpdateNearPin && _phase2.m._rainbowID <= _listPinInfo.Count - 1 && _current >= num60 && flag24 && !flag25 && num60 != 0 && _current >= num60)
				{
					_phase2.m._isUpdateNearPin = true;
					_phase2.m._nearPinX.start = _phase2.m._paramNearPinStart;
					if (_phase2.m.IsGetPrize(_listPinInfo, num56, _current))
					{
						_phase2.m._nearPinX.end = _phase2.m._paramNearPinReached;
					}
					else
					{
						_phase2.m._nearPinX.end = _phase2.m._paramNearPinUnreached;
					}
					_phase2.m._nearPinX.diff = 0f;
					_phase2.m._nearPinX.diff = (_phase2.m._nearPinX.end - _phase2.m._nearPinX.start) / (100f - (float)_phase2.m._paramDispPercent);
					uint num62 = (prizeDistance3 - num59) / 100;
					uint num63 = _current - num59;
					if (num62 == 0)
					{
						num58 = 0u;
					}
					else if (num60 > 10000)
					{
						num58 = num63 / num62;
						num58 -= _phase2.m._paramDispPercent;
					}
					else
					{
						num58 = (uint)((float)num63 / (float)num62 - (float)_phase2.m._paramDispPercent);
					}
					_phase2.m._nearPinX.current = _phase2.m._nearPinX.start;
					_phase2.m._nearPinX.current = _phase2.m._nearPinX.start;
					int otomodachi_music_id2 = -1;
					if (_otomodachiMusicID != null && _otomodachiMusicID.Count > 0 && num56 - _phase2.m._rainbowStart < _otomodachiMusicID.Count)
					{
						otomodachi_music_id2 = _otomodachiMusicID[num56 - _phase2.m._rainbowStart];
					}
					_phase2.m.SetNearPin(_assetManager, _mapData, _listPinInfo, num56, otomodachi_music_id2, false, _isSpecialMap);
				}
				if (_phase2.m._isUpdateNearPin)
				{
					for (int num64 = 0; num64 < num58; num64++)
					{
						_phase2.m._nearPinX.UpdateValue();
					}
					float current6 = _phase2.m._nearPinX.current;
					float num65 = 0f;
					num65 = _phase2.m._objNearPin.transform.localPosition.y;
					_phase2.m._objNearPin.transform.localPosition = new Vector3(current6, num65, 0f);
					num65 = _phase2.m._objNearPinGhost.transform.localPosition.y;
					_phase2.m._objNearPinGhost.transform.localPosition = new Vector3(current6, num65, 0f);
					_phase2.m._isSetPosNearPin = true;
				}
				_phase2.m._isUpdateNearPin = false;
				break;
			}
			case MonitorState.Phase2DerakkumaFadeInWait:
			{
				bool num71 = _phase2.m._DerakkumaPosX.UpdateValue();
				_phase2.m._Derakkuma2.transform.localPosition = new Vector3(_phase2.m._DerakkumaPosX.current, _phase2.m._DerakkumaPosY, 0f);
				if (_isNeedAwake)
				{
					_timer = 0;
				}
				if (num71 || _timer == 0)
				{
					_phase2.m._Derakkuma2.transform.localPosition = new Vector3(_phase2.m._DerakkumaPosX.end, _phase2.m._DerakkumaPosY, 0f);
					_state = MonitorState.Phase2RainbowReachedChallengePreJudge;
					Animator component7 = _phase2.m._Derakkuma2.GetComponent<Animator>();
					int layerIndex10 = component7.GetLayerIndex("Result");
					component7.SetLayerWeight(layerIndex10, 0f);
					layerIndex10 = component7.GetLayerIndex("Side");
					component7.SetLayerWeight(layerIndex10, 1f);
					component7.Play("S_Default_R", layerIndex10, 0f);
					if (_isSetLoopSE1)
					{
						SoundManager.StopSE(_loopSE1);
						_isSetLoopSE1 = false;
					}
					_timer = 0;
				}
				if (_isNeedAwake)
				{
					_state = MonitorState.Phase2RainbowFadeOut;
				}
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengePreJudge:
				CheckChallengeStatus();
				if (_phase2.m._isChallenge)
				{
					if (_phase2.m._isCommonStart)
					{
						_phase2._lockRainbow01.Play("Out_Unlock", 0, 0f);
						_phase2._objRainbowReached01.SetActive(true);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_KEY_OPEN, _monitorID);
						_state = MonitorState.Phase2RainbowReachedChallengeClearUnlockRainbow;
					}
					else if (_phase2.m._rainbowChallengeStart)
					{
						_total = _phase2.m._distanceEnd[_phase2.m._rainbowID];
						_state = MonitorState.Phase2RainbowReachedChallengeFailedFadeIn;
					}
					else if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
					{
						_state = MonitorState.Phase2GetBonusFadeIn;
					}
					else
					{
						_state = MonitorState.Phase2RainbowFadeOut;
					}
				}
				else if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
				{
					_state = MonitorState.Phase2GetBonusFadeIn;
				}
				else
				{
					_state = MonitorState.Phase2RainbowFadeOut;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClearUnlockRainbow:
				if (_phase2.m.IsEndAnim(_phase2._lockRainbow01))
				{
					_phase2._lockRainbow01.gameObject.SetActive(false);
					_state = MonitorState.Phase2RainbowReachedChallengeClearFadeIn;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClearFadeIn:
				if (_timer == 0)
				{
					_phase2._restPinMeter.gameObject.SetActive(false);
					_phase2._totalBonusMeter.gameObject.SetActive(false);
					_phase2._totalBonusMeterBoosted.gameObject.SetActive(false);
					_phase2.m.SetChallengeLockedInfo(_assetManager, _mapData, _listPinInfo, _phase2._challengeInfo02.gameObject, _phase2.m._rainbowID);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, false);
					_phase2._challengeInfo02.gameObject.SetActive(true);
					_phase2._challengeInfo02.gameObject.transform.GetChild(0).gameObject.SetActive(true);
					int layerIndex15 = _phase2._challengeInfo02.GetLayerIndex("Base Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex15, 1f);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
						_phase2._challengeInfo02.gameObject.transform.GetChild(1).gameObject.SetActive(true);
						_phase2._challengeInfo02.Play("CompAnm_PerfectChallenge", 0, 0f);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_SONG_CLEAR_02, _monitorID);
						SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000258, _monitorID);
						break;
					case 0:
						_phase2._challengeInfo02.gameObject.transform.GetChild(2).gameObject.SetActive(true);
						_phase2._challengeInfo02.Play("CompAnm_Task", 0, 0f);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_SONG_CLEAR_01, _monitorID);
						SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000259, _monitorID);
						break;
					}
					layerIndex15 = _phase2._challengeInfo02.GetLayerIndex("Color Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex15, 1f);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
						_phase2._challengeInfo02.Play("Color_PerfectChallenge", layerIndex15, 0f);
						break;
					case 0:
						_phase2._challengeInfo02.Play("Color_Task", layerIndex15, 0f);
						break;
					}
					_state = MonitorState.Phase2RainbowReachedChallengeClearFadeInWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClearFadeInWait:
				if (_phase2.m.IsEndAnim(_phase2._challengeInfo02) || _timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedChallengeClear;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClear:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase2._challengeInfo02.Play("Out", 0, 0f);
				int num69 = 0;
				int index7 = 7;
				int num70 = -1;
				bool flag27 = false;
				int convertedTreasureID2 = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, _phase2.m._rainbowID, true);
				MapTreasureData mapTreasureData5 = Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID2);
				if (mapTreasureData5 != null)
				{
					ChallengeData challengeData2 = null;
					switch (mapTreasureData5.TreasureType)
					{
					case MapTreasureType.MapTaskMusic:
						_phase2.m._challengeInfoType = 0;
						num70 = mapTreasureData5.MusicId.id;
						break;
					case MapTreasureType.Challenge:
						_phase2.m._challengeInfoType = 1;
						challengeData2 = Singleton<DataManager>.Instance.GetChallengeData(mapTreasureData5.Challenge.id);
						if (challengeData2 != null)
						{
							num70 = challengeData2.Music.id;
						}
						break;
					}
				}
				if (num70 != -1)
				{
					flag27 = isHaveChallengeMusicNoWait(num70);
				}
				if (flag27)
				{
					num69 = _phase2.m.GetPrizeWindowType(_mapData, _listPinInfo, _phase2.m._rainbowID, false);
					_phase2.m._prizeWindowType = num69;
					_state = MonitorState.Phase2RainbowReachedChallengeClearNoWait;
					_timer = 10;
					ResetSkipStart();
					break;
				}
				switch (_phase2.m._challengeInfoType)
				{
				case 0:
					index7 = 7;
					break;
				case 1:
					index7 = 8;
					break;
				}
				num69 = _phase2.m.SetPrize(_assetManager, _mapData, _listPinInfo, _phase2.m._objListPrize[index7], _phase2.m._rainbowID, false, -1);
				_phase2.m._prizeWindowType = num69;
				if (num69 != -1)
				{
					_phase2.m._objListPrize[index7].SetActive(true);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index7], true);
					GameObject gameObject6 = _phase2.m._objListPrize[index7].gameObject;
					gameObject6.SetActive(true);
					_phase2.m._prize = gameObject6.GetComponent<Animator>();
					_phase2.m._prize.Play("In", 0, 0f);
					switch (_phase2.m._challengeInfoType)
					{
					case 0:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
						break;
					case 1:
					{
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
						GameObject gameObject7 = _phase2.m._prize.gameObject;
						_phase2.m._lime = gameObject7.transform.GetChild(3).GetChild(0).gameObject.GetComponent<Animator>();
						_phase2.m._lime.Play("Lime_fun_Window_01", 0, 0f);
						_phase2.m._lemon = gameObject7.transform.GetChild(4).GetChild(0).gameObject.GetComponent<Animator>();
						_phase2.m._lemon.Play("Lemon_fun_Window_01", 0, 0f);
						_phase2.m._otohime = gameObject7.transform.GetChild(5).GetChild(0).gameObject.GetComponent<Animator>();
						_phase2.m._otohime.Play("fun_Window_01", 0, 0f);
						break;
					}
					}
				}
				_state = MonitorState.Phase2RainbowReachedChallengeClearWait;
				_timer = _DispGetWindowTime;
				ResetSkipStart();
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengeClearNoWait:
				if (_timer == 0)
				{
					_state = (GameManager.IsFinalTrack(GameManager.MusicTrackNumber) ? MonitorState.Phase2GetBonusFadeIn : MonitorState.Phase2NextRainbow);
					_timer = 30;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClearWait:
			{
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedChallengeClearFadeOut;
				}
				int challengeInfoType = _phase2.m._challengeInfoType;
				if (challengeInfoType != 0 && challengeInfoType == 1)
				{
					if (_phase2.m.IsEndAnim(_phase2.m._lime))
					{
						_phase2.m._lime.Play("Lime_fun_Window_01", 0, 0f);
					}
					if (_phase2.m.IsEndAnim(_phase2.m._lemon))
					{
						_phase2.m._lemon.Play("Lemon_fun_Window_01", 0, 0f);
					}
				}
				CheckGetWindowSkipStart();
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengeClearFadeOut:
				if (_timer == 0)
				{
					if (_phase2.m._prize != null)
					{
						_phase2.m._prize.Play("Out", 0, 0f);
					}
					_state = MonitorState.Phase2RainbowReachedChallengeClearFadeOutWait;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClearFadeOutWait:
			{
				if (!_phase2.m.IsEndAnim(_phase2.m._prize) && _timer != 0)
				{
					break;
				}
				int prizeWindowType2 = _phase2.m._prizeWindowType;
				int num34 = 7;
				num34 = prizeWindowType2;
				if (prizeWindowType2 != -1)
				{
					_phase2.m._objListPrize[num34].gameObject.SetActive(false);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[num34], false);
					_phase2.m._objListPrize[num34].SetActive(false);
				}
				num34 = _phase2.m._challengeInfoType;
				_phase2.m.SetActiveChildren(_phase2._challengeInfo01.gameObject.transform.GetChild(0).gameObject, false);
				_phase2._challengeInfo01.gameObject.SetActive(false);
				_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, false);
				_phase2._challengeInfo02.gameObject.SetActive(false);
				int convertedTreasureID = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, _phase2.m._rainbowID, true);
				MapTreasureData mapTreasureData2 = Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
				if (mapTreasureData2 != null)
				{
					ChallengeData challengeData = null;
					int num35 = 0;
					switch (mapTreasureData2.TreasureType)
					{
					case MapTreasureType.MapTaskMusic:
						_phase2.m._challengeInfoType = 0;
						_userData.AddUnlockMusic(UserData.MusicUnlock.Base, mapTreasureData2.MusicId.id);
						num35 = GameManager.SelectDifficultyID[_monitorID];
						_userData.Activity.TaskMusicClear(mapTreasureData2.MusicId.id, num35);
						break;
					case MapTreasureType.Challenge:
						_phase2.m._challengeInfoType = 1;
						challengeData = Singleton<DataManager>.Instance.GetChallengeData(mapTreasureData2.Challenge.id);
						if (challengeData != null)
						{
							_userData.AddUnlockMusic(UserData.MusicUnlock.Base, challengeData.Music.id);
							num35 = GameManager.SelectDifficultyID[_monitorID];
							_userData.Activity.ChallengeMusicClear(challengeData.Music.id, num35);
						}
						break;
					}
				}
				_state = (GameManager.IsFinalTrack(GameManager.MusicTrackNumber) ? MonitorState.Phase2GetBonusFadeIn : MonitorState.Phase2NextRainbow);
				_timer = 10;
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengeFailedFadeIn:
				if (_timer == 0)
				{
					_phase2._restPinMeter.gameObject.SetActive(false);
					_phase2._totalBonusMeter.gameObject.SetActive(false);
					_phase2._totalBonusMeterBoosted.gameObject.SetActive(false);
					_phase2._challengeInfo01.gameObject.SetActive(true);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo01.gameObject.transform.GetChild(0).gameObject, false);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
					{
						_phase2._challengeInfo01.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
						int challengeID = _phase2.m.GetChallengeID(_mapData, _listPinInfo, _phase2.m._rainbowID);
						_phase2.SetLifeInfo(challengeID);
						break;
					}
					case 0:
						_phase2._challengeInfo01.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(true);
						break;
					}
					if (_phase2.m._isChallengeDifficultyOK)
					{
						_phase2._challengeInfo01.Play("StageFailed", 0, 0f);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_SONG_FAILED, _monitorID);
					}
					else
					{
						_phase2._challengeInfo01.Play("In", 0, 0f);
					}
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000257, _monitorID);
					_phase2.m.SetChallengeLockedInfo(_assetManager, _mapData, _listPinInfo, _phase2._challengeInfo02.gameObject, _phase2.m._rainbowID);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, false);
					_phase2._challengeInfo02.gameObject.SetActive(true);
					_phase2._challengeInfo02.gameObject.transform.GetChild(0).gameObject.SetActive(true);
					int layerIndex3 = _phase2._challengeInfo02.GetLayerIndex("Base Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex3, 1f);
					_phase2._challengeInfo02.Play("In", 0, 0f);
					layerIndex3 = _phase2._challengeInfo02.GetLayerIndex("Color Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex3, 1f);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
						_phase2._challengeInfo02.Play("Color_PerfectChallenge", layerIndex3, 0f);
						break;
					case 0:
						_phase2._challengeInfo02.Play("Color_Task", layerIndex3, 0f);
						break;
					}
					_state = MonitorState.Phase2RainbowReachedChallengeFailedFadeInWait;
					_timer = 180;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeFailedFadeInWait:
				isSkipedTimerZero();
				if ((!_phase2.m._isChallengeDifficultyOK) ? (_timer == 0) : (_timer == 0))
				{
					_state = MonitorState.Phase2RainbowReachedChallengeFailedFadeOut;
					ResetSkipStart();
				}
				else
				{
					CheckSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeFailedFadeOut:
				if (_timer == 0)
				{
					_phase2._challengeInfo01.Play("Out", 0, 0f);
					_phase2._challengeInfo02.Play("Out", 0, 0f);
					_state = MonitorState.Phase2RainbowReachedChallengeInfo02FadeOutWait;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeFailedFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2._challengeInfo01) || _timer == 0)
				{
					_phase2.m.SetActiveChildren(_phase2._challengeInfo01.gameObject.transform.GetChild(0).gameObject, false);
					_phase2._challengeInfo01.gameObject.SetActive(false);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, false);
					_phase2._challengeInfo02.gameObject.SetActive(false);
					_state = MonitorState.Phase2RainbowFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2GetBonusFadeIn:
				if (_timer == 0)
				{
					_phase2._bonusWindow.gameObject.SetActive(true);
					_phase2._bonusWindow.Play("In", 0, 0f);
					_phase2._blur.GetComponent<CanvasGroup>().alpha = 1f;
					for (int num49 = 0; num49 < _phase2._bonusWindow.GetBonusPartsCount(); num49++)
					{
						_phase2._bonusWindow.SetActiveBonusObject(false, num49);
					}
					_phase2._activeTotalBonusMeter.gameObject.transform.parent.gameObject.SetActive(true);
					_phase2._activeTotalBonusMeter.gameObject.SetActive(true);
					_phase2._activeTotalBonusMeter.Play("In", 0, 0f);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_BONUS, _monitorID);
					for (int num50 = 0; num50 < _phase2.m._toatalBonusMeterChildMax; num50++)
					{
						_phase2._activeTotalBonusMeter.gameObject.transform.GetChild(num50).gameObject.SetActive(true);
					}
					if (_phase2._objTotalBonusMeter.isActiveAndEnabled)
					{
						_phase2._objTotalBonusMeter.SetDistance((int)_phase2.m._toatalBonusCommonValue.current / 1000);
					}
					if (_phase2._objTotalBonusMeterBoosted.isActiveAndEnabled)
					{
						_phase2._objTotalBonusMeterBoosted.SetDistance((int)_phase2.m._toatalBonusCommonValue.current / 1000);
					}
					_state = MonitorState.Phase2GetBonusFadeInWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2GetBonusFadeInWait:
				if (_phase2.m.IsEndAnim(_phase2._bonusWindow.GetAnimater()) || _timer == 0)
				{
					_state = MonitorState.Phase2BonusMeterFadeIn;
					_timer = 0;
				}
				break;
			case MonitorState.Phase2BonusMeterFadeIn:
				if (_timer == 0)
				{
					_state = MonitorState.Phase2BonusMeterFadeInWait;
					_timer = 0;
					if (_isSpecialMap && _isBossMusic)
					{
						_phase2._travelGauge01.gameObject.SetActive(false);
					}
				}
				break;
			case MonitorState.Phase2BonusMeterFadeInWait:
				if (_timer == 0)
				{
					_state = MonitorState.Phase2GetBonusIconFadeInPreInit;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2GetBonusIconFadeInPreInit:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase2._bonusWindow.SetActiveBonusObject(true, _phase2.m._bonusIconDispCount);
				bool flag30 = false;
				if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
				{
					if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point > 100)
					{
						flag30 = true;
					}
				}
				else if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point != 0)
				{
					flag30 = true;
				}
				if (flag30)
				{
					_phase2._bonusWindow.PlayAnimationBonusParts(_phase2.m._bonusIconDispCount, "State_Active", 0, 0f);
				}
				else
				{
					_phase2._bonusWindow.PlayAnimationBonusParts(_phase2.m._bonusIconDispCount, "State_NoActive", 0, 0f);
				}
				_state = MonitorState.Phase2GetBonusIconFadeIn;
				_timer = 1;
				break;
			}
			case MonitorState.Phase2GetBonusIconFadeIn:
			{
				isSkipedTimerZero();
				if (_timer != 0)
				{
					break;
				}
				bool flag36 = false;
				if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
				{
					if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point > 100)
					{
						flag36 = true;
					}
				}
				else if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point != 0)
				{
					flag36 = true;
				}
				if (flag36)
				{
					int num100 = (int)_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point;
					int index9 = 0;
					bool flag37 = false;
					switch (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind)
					{
					case BounusIconDispInfo.BonusKind.BonusKindChara:
						index9 = 0;
						num100 /= 1000;
						flag37 = true;
						break;
					case BounusIconDispInfo.BonusKind.BonusKindCleaRank:
						index9 = 1;
						num100 /= 1000;
						flag37 = true;
						break;
					case BounusIconDispInfo.BonusKind.BonusKindPlayBonusMusic:
						index9 = 2;
						num100 /= 1000;
						flag37 = true;
						break;
					case BounusIconDispInfo.BonusKind.BonusKindTrackNum:
						index9 = 3;
						break;
					case BounusIconDispInfo.BonusKind.BonusKindTicketGrade:
						index9 = 4;
						break;
					}
					if (flag37)
					{
						_phase2.m._listListBonusIconPoint[_phase2.m._bonusIconDispCount][index9].CounterAsInt = num100;
					}
					else if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
					{
						uint point = _phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point;
						((BonusTicketObject)_phase2._bonusWindow.GetBonusObject(_phase2.m._bonusIconDispCount, 4)).SetTextNumBonus(string.Format("×{0}", (float)point / 100f));
					}
					else if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTrackNum)
					{
						uint point2 = _phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point;
						((BonusTrackObject)_phase2._bonusWindow.GetBonusObject(_phase2.m._bonusIconDispCount, 3)).SetTextNumBonus(string.Format("×{0}", point2));
					}
					_phase2._bonusWindow.PlayAnimationBonusParts(_phase2.m._bonusIconDispCount, "In_Active", 0, 0f);
					if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindChara)
					{
						BonusCharaObject obj = (BonusCharaObject)_phase2._bonusWindow.GetBonusObject(_phase2.m._bonusIconDispCount, 0);
						obj.SetActiveMask(false);
						obj.SetActiveMask(true);
					}
				}
				_phase2.m._toatalBonusMeterValue = _phase2.m._dispInfo[_phase2.m._bonusIconDispCount].addPoint;
				if (_phase2._objTotalBonusMeter.isActiveAndEnabled)
				{
					_phase2._objTotalBonusMeter.SetDistance((int)_phase2.m._toatalBonusMeterValue / 1000);
				}
				if (_phase2._objTotalBonusMeterBoosted.isActiveAndEnabled)
				{
					_phase2._objTotalBonusMeterBoosted.SetDistance((int)_phase2.m._toatalBonusMeterValue / 1000);
				}
				if (flag36)
				{
					_phase2._activeTotalBonusMeter.Play("Action", 0, 0f);
					if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
					{
						if (_ticketID > 0)
						{
							bool flag38 = false;
							bool flag39 = false;
							bool flag40 = false;
							TicketData ticketData = null;
							if ((uint)(_ticketID - -1) <= 1u)
							{
								flag38 = true;
								flag40 = true;
							}
							if (!flag38)
							{
								ticketData = Singleton<DataManager>.Instance.GetTicket(_ticketID);
								if (ticketData != null)
								{
									switch ((int)TicketSelectMonitor.ConvertTicketKind(ticketData))
									{
									case -1:
									case 0:
										flag40 = true;
										break;
									case 3:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
										flag39 = true;
										break;
									case 2:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET_DX, _monitorID);
										flag39 = true;
										break;
									case 1:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET_DX, _monitorID);
										flag39 = true;
										break;
									case 4:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
										flag39 = true;
										break;
									case 5:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
										flag39 = true;
										break;
									case 6:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
										flag39 = true;
										break;
									}
								}
							}
							if (!flag40 && !flag39)
							{
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
							}
						}
					}
					else
					{
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
					}
				}
				_state = MonitorState.Phase2GetBonusIconFadeInWait;
				_timer = 0;
				break;
			}
			case MonitorState.Phase2GetBonusIconFadeInWait:
			{
				isSkipedTimerZero();
				bool flag31 = false;
				if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
				{
					if (_timer == 0)
					{
						flag31 = true;
					}
				}
				else
				{
					flag31 = _timer == 0;
				}
				if (flag31)
				{
					_phase2._activeTotalBonusMeter.Play("Action", 0, 1f);
					_state = MonitorState.Phase2GetBonusIconFadeOut;
					_timer = 0;
				}
				break;
			}
			case MonitorState.Phase2GetBonusIconFadeOut:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2GetBonusIconFadeOutWait;
					_timer = 0;
					SkipStart();
				}
				break;
			case MonitorState.Phase2GetBonusIconFadeOutWait:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_phase2.m._bonusIconDispCount++;
					if (_phase2.m._bonusIconDispCount == _phase2.m._bonusIconMax)
					{
						_state = MonitorState.Phase2GetStockSet;
						_timer = 60;
					}
					else
					{
						_state = MonitorState.Phase2MoveBonusMiniIcon;
					}
				}
				break;
			case MonitorState.Phase2MoveBonusMiniIcon:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2MoveBonusMiniIconWait;
					_timer = 10;
				}
				break;
			case MonitorState.Phase2MoveBonusMiniIconWait:
				if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
				{
					ResetSkipStart();
				}
				else
				{
					isSkipedTimerZero();
				}
				if (_timer == 0)
				{
					_state = MonitorState.Phase2GetBonusIconJudge;
				}
				break;
			case MonitorState.Phase2GetBonusIconJudge:
				isSkipedTimerZero();
				if (_phase2.m._bonusIconDispCount >= _phase2.m._bonusIconMax)
				{
					_state = MonitorState.Phase2GetStockSet;
					break;
				}
				_state = MonitorState.Phase2GetBonusIconFadeInPreInit;
				if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTrackNum)
				{
					_timer = 30;
				}
				break;
			case MonitorState.Phase2GetStockSet:
				if (_userData.Detail.MapStock > 0)
				{
					_state = MonitorState.Phase2GetStockInWait;
					_timer = 30;
				}
				else
				{
					_state = MonitorState.Phase2GetBonusFadeOut;
				}
				break;
			case MonitorState.Phase2GetStockInWait:
				if (_timer == 0)
				{
					_phase2.m._toatalBonusMeterValue += (uint)_userData.Detail.MapStock;
					_phase2._mapStockController.gameObject.SetActive(true);
					_phase2._mapStockController.SetDownArrowActive(false);
					_phase2._mapStockController.SetNumber((uint)_userData.Detail.MapStock);
					_state = MonitorState.Phase2GetStockUpdateWait;
				}
				break;
			case MonitorState.Phase2GetStockUpdateWait:
				if (_timer == 0)
				{
					int num104 = 40;
					_phase2.m._stockBonusValue.start = (uint)_userData.Detail.MapStock;
					_phase2.m._stockBonusValue.current = (uint)_userData.Detail.MapStock;
					_phase2.m._stockBonusValue.diff = (uint)(_userData.Detail.MapStock / num104);
					_phase2.m._stockBonusValue.end = 0u;
					_phase2.m._stockBonusValue.sub = true;
					_phase2._stockWindow.Play("Out", 0, 0f);
					_phase2._activeTotalBonusMeter.Play("Stock_Out", 0, 0f);
					_state = MonitorState.Phase2GetStockUpdate;
					_timer = num104;
				}
				break;
			case MonitorState.Phase2GetStockUpdate:
			{
				_phase2.m._stockBonusValue.UpdateValue();
				uint toatalBonusMeterValue = _phase2.m._toatalBonusMeterValue;
				uint current10 = _phase2.m._stockBonusValue.current;
				if (_timer == 0)
				{
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
					_phase2._mapStockController.SetNumber(0u);
					if (_phase2._objTotalBonusMeter.isActiveAndEnabled)
					{
						_phase2._objTotalBonusMeter.SetDistance((int)_phase2.m._toatalBonusMeterValue / 1000);
					}
					if (_phase2._objTotalBonusMeterBoosted.isActiveAndEnabled)
					{
						_phase2._objTotalBonusMeterBoosted.SetDistance((int)_phase2.m._toatalBonusMeterValue / 1000);
					}
					_state = MonitorState.Phase2GetStockOut;
					_timer = 45;
				}
				break;
			}
			case MonitorState.Phase2GetStockOut:
				if (_timer == 0)
				{
					_phase2._mapStockController.gameObject.SetActive(false);
					_state = MonitorState.Phase2GetBonusFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2GetBonusFadeOut:
				if (_timer == 0)
				{
					_phase2._bonusWindow.Play("Out", 0, 0f);
					_phase2._blur.GetComponent<CanvasGroup>().alpha = 0f;
					_state = MonitorState.Phase2GetBonusFadeOutWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2GetBonusFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2._bonusWindow.GetAnimater()) || _timer == 0)
				{
					_phase2._bonusWindow.gameObject.SetActive(false);
					_state = MonitorState.Phase2MeterFadeIn;
					_timer = 0;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2MeterFadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase2._activeTotalBonusMeter.Play("Move", 0, 0f);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_ZOOM, _monitorID);
				_phase2._restPinMeter.gameObject.SetActive(true);
				_phase2._restPinMeter.gameObject.GetComponent<CanvasGroup>().alpha = 1f;
				for (int num107 = 0; num107 < _phase2.m._restPinMeterChildMax; num107++)
				{
					_phase2._restPinMeter.gameObject.transform.GetChild(num107).gameObject.SetActive(true);
				}
				_phase2._ground.gameObject.transform.GetChild(2).gameObject.transform.GetChild(1).gameObject.SetActive(true);
				Monitor.MapResult.Common.CommonValue commonValue8 = _phase2.m._valueListRainbow[_phase2.m._rainbowID];
				int num108 = _phase2.m._distanceBase[_phase2.m._rainbowID];
				Monitor.MapResult.Common.CommonValueUint commonValueUint4 = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID];
				uint start10 = commonValueUint4.start;
				uint start11 = (uint)num108 - start10;
				_phase2.m._remainUntilPinCommonValue.start = start11;
				uint end6 = commonValueUint4.end;
				if ((uint)num108 > end6)
				{
					_phase2.m._remainUntilPinCommonValue.end = (uint)num108 - end6;
				}
				else
				{
					_phase2.m._remainUntilPinCommonValue.end = 0u;
				}
				_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
				if (!_mapData.IsInfinity)
				{
					_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
					_phase2.m._remainUntilPinCommonValue.sub = true;
				}
				else
				{
					_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
					_phase2.m._remainUntilPinCommonValue.sub = false;
				}
				if (_mapData.IsInfinity)
				{
					_phase2.m._remainUntilPinCommonValue.start = _phase2.m._distanceStart[_phase2.m._rainbowID] + start10;
					_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
					_phase2.m._remainUntilPinCommonValue.end = _phase2.m._distanceStart[_phase2.m._rainbowID] + end6;
					int i2 = _listPinInfo.Count - 1;
					uint prizeDistance5 = _phase2.m.GetPrizeDistance(_listPinInfo, i2);
					if (_current >= prizeDistance5)
					{
						_phase2.m._remainUntilPinCommonValue.start = _current;
						_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
						_phase2.m._remainUntilPinCommonValue.end = _total;
					}
				}
				uint current9 = _phase2.m._remainUntilPinCommonValue.current;
				_phase2._objRestPinMeter.SetDistance((int)current9 / 1000);
				_phase2._restPinMeter.Play("in");
				_phase2.m._totalMapRunMeterValue = _current;
				_phase2._objTotalMapRunMeter.SetDistance((int)_phase2.m._totalMapRunMeterValue / 1000);
				_state = MonitorState.Phase2MeterFadeInWait;
				_timer = 60;
				break;
			}
			case MonitorState.Phase2MeterFadeInWait:
			{
				if (!_phase2.m.IsEndAnim(_phase2._activeTotalBonusMeter) && _timer != 0)
				{
					break;
				}
				_state = MonitorState.Phase2AddRainbow;
				uint num36 = _total - _current;
				Monitor.MapResult.Common.CommonValue commonValue9 = _phase2.m._valueListRainbow[_phase2.m._rainbowID];
				int num109 = _phase2.m._distanceBase[_phase2.m._rainbowID];
				Monitor.MapResult.Common.CommonValueUint commonValueUint = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID];
				uint end = commonValueUint.end;
				uint start2 = commonValueUint.start;
				uint num37 = end - start2;
				_phase2.m._toatalBonusCommonValue.start = num36;
				if (num36 > num37)
				{
					_phase2.m._toatalBonusCommonValue.end = num36 - num37;
				}
				else
				{
					_phase2.m._toatalBonusCommonValue.end = 0u;
				}
				_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.start;
				_phase2.m._toatalBonusCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
				_phase2.m._toatalBonusCommonValue.sub = true;
				if (!_mapData.IsInfinity)
				{
					break;
				}
				int i = _listPinInfo.Count - 1;
				uint prizeDistance2 = _phase2.m.GetPrizeDistance(_listPinInfo, i);
				if (_current >= prizeDistance2)
				{
					num37 = num36;
					_phase2.m._toatalBonusCommonValue.start = num36;
					if (num36 > num37)
					{
						_phase2.m._toatalBonusCommonValue.end = num36 - num37;
					}
					else
					{
						_phase2.m._toatalBonusCommonValue.end = 0u;
					}
					_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.start;
				}
				break;
			}
			case MonitorState.Phase2AddRainbow:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					Animator component9 = _phase2.m._Derakkuma2.GetComponent<Animator>();
					int layerIndex13 = component9.GetLayerIndex("Side");
					component9.SetLayerWeight(layerIndex13, 1f);
					if (_isSetLoopSE1)
					{
						SoundManager.StopSE(_loopSE1);
						_isSetLoopSE1 = false;
					}
					if (_isCardPass)
					{
						SoundManager.StopSE(_loopSE2);
						_isSetLoopSE2 = false;
					}
					switch (_phase2.m._RoadSpeedType)
					{
					case 0:
						component9.Play("S_Run_R_01", layerIndex13, 0f);
						_phase2.m._DerakkumaSmoke01.SetActive(true);
						_phase2.m._DerakkumaSmoke = _phase2.m._DerakkumaSmoke01;
						_loopSE1 = SoundManager.PlayLoopSE(Mai2.Mai2Cue.Cue.SE_MAP_MOVE_WALK_01, _monitorID);
						break;
					case 1:
						component9.Play("S_Run_R_02", layerIndex13, 0f);
						_phase2.m._DerakkumaSmoke02.SetActive(true);
						_phase2.m._DerakkumaSmoke = _phase2.m._DerakkumaSmoke02;
						_loopSE1 = SoundManager.PlayLoopSE(Mai2.Mai2Cue.Cue.SE_MAP_MOVE_WALK_02, _monitorID);
						break;
					case 2:
						component9.Play("S_Run_R_03", layerIndex13, 0f);
						_phase2.m._DerakkumaSmoke03.SetActive(true);
						_phase2.m._DerakkumaSmoke = _phase2.m._DerakkumaSmoke03;
						_loopSE1 = SoundManager.PlayLoopSE(Mai2.Mai2Cue.Cue.SE_MAP_MOVE_WALK_03, _monitorID);
						break;
					}
					_isSetLoopSE1 = true;
					if (_isCardPass)
					{
						_loopSE2 = SoundManager.PlayLoopSE(Mai2.Mai2Cue.Cue.SE_MAP_MOVE_BOOST_01, _monitorID, 1);
						_isSetLoopSE2 = true;
						component9 = _phase2.m._DerakkumaFire.GetComponent<Animator>();
						component9.Play("Loop", 0, 0f);
					}
					_state = MonitorState.Phase2AddRainbowWait;
					_timer = 120;
					int num78 = 0;
					num78 = ((_phase2.m._rainbowID < _listPinInfo.Count - 1) ? _phase2.m._rainbowID : (_phase2.m._valueListRainbow.Count - 1));
					float num79 = _timer;
					if (_phase2.m._valueListRainbow[num78].diff != 0f)
					{
						bool flag29 = false;
						if (_phase2.m._valueListRainbow[num78].diff > _phase2.m._paramRainbowMinDiff)
						{
							num79 = (_phase2.m._valueListRainbow[num78].end - _phase2.m._valueListRainbow[num78].start) / _phase2.m._valueListRainbow[num78].diff;
							if (num79 >= (float)(_phase2.m._paramTotalTime * 2))
							{
								flag29 = true;
							}
						}
						else
						{
							flag29 = true;
						}
						if (flag29)
						{
							num79 = ((!_mapData.IsInfinity) ? ((float)((_phase2.m._valueListRainbowUint[num78].end - _phase2.m._valueListRainbowUint[num78].start) / _phase2.m._valueListRainbowUint[num78].diff)) : ((float)((_phase2.m._valueListRainbowUint[num78].end - _phase2.m._valueListRainbowUint[num78].start) / _phase2.m._valueListRainbowUint[num78].diff)));
						}
						if (_mapData.IsInfinity)
						{
							uint prizeDistance4 = _phase2.m.GetPrizeDistance(_listPinInfo, _listPinInfo.Count - 1);
							if (_phase2.m._remainUntilPinCommonValue.current >= prizeDistance4)
							{
								_phase2.m._valueListRainbowUint[num78].start = _phase2.m._remainUntilPinCommonValue.current;
								_phase2.m._valueListRainbowUint[num78].end = _phase2.m._remainUntilPinCommonValue.current + _phase2.m._toatalBonusCommonValue.current;
								_phase2.m._valueListRainbowUint[num78].current = _phase2.m._valueListRainbowUint[num78].start;
								_phase2.m._valueListRainbowUint[num78].diff = (_phase2.m._valueListRainbowUint[num78].end - _phase2.m._valueListRainbowUint[num78].start) / _phase2.m._paramMinWaitTime2;
								_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[num78].diff;
								_phase2.m._toatalBonusCommonValue.diff = _phase2.m._valueListRainbowUint[num78].diff;
							}
						}
						num79 += 1f;
					}
					_timer = (int)num79 + (int)_phase2.m._paramAddFrame;
					_sub_count = 0;
				}
				CheckRainbowSkipStart();
				break;
			case MonitorState.Phase2AddRainbowWait:
			{
				isSkipedTimerZero();
				bool flag4 = false;
				int num15 = _phase2.m._rainbowID + 1;
				bool flag5 = num15 >= _phase2.m._rainbowEnd || num15 >= _listPinInfo.Count;
				bool flag6 = false;
				bool flag7 = false;
				flag7 = flag5 && _mapData.IsInfinity;
				int num16 = _phase2.m._rainbowID;
				bool flag8 = false;
				if (_phase2.m._nextOtomodachiInsertID != -1 && num16 == _phase2.m._nextOtomodachiInsertID && num16 == _listPinInfo.Count - 1 && _phase2.m._valueListRainbow[num16].end >= 100f && !_phase2.m._nextOtomodachiNothing)
				{
					flag8 = true;
				}
				Monitor.MapResult.Common.CommonValue commonValue = null;
				if (!flag7)
				{
					commonValue = _phase2.m._valueListRainbow[num16];
				}
				else if (flag8)
				{
					commonValue = _phase2.m._valueListRainbow[num16];
				}
				else if (num16 >= _listPinInfo.Count - 1)
				{
					int num17 = _phase2.m._valueListRainbow.Count - 1;
					commonValue = _phase2.m._valueListRainbow[num17];
					num16 = num17;
				}
				else
				{
					commonValue = _phase2.m._valueListRainbow[num16];
				}
				bool flag9 = false;
				if (_phase2.m._valueListRainbow[num16].diff > _phase2.m._paramRainbowMinDiff)
				{
					if ((_phase2.m._valueListRainbow[num16].end - _phase2.m._valueListRainbow[num16].start) / _phase2.m._valueListRainbow[num16].diff >= (float)(_phase2.m._paramTotalTime * 2))
					{
						flag9 = true;
					}
				}
				else
				{
					flag9 = true;
				}
				bool flag10 = false;
				if (_isSkip || _phase2.m._valueListRainbowCountUpRate[num16] == 0 || (_sub_count >= _phase2.m._valueListRainbowCountUpRate[num16] && _sub_count % _phase2.m._valueListRainbowCountUpRate[num16] == 0L))
				{
					flag10 = true;
				}
				if (!flag7)
				{
					if (flag10)
					{
						if (_isSkip)
						{
							_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.end;
						}
						_phase2.m._toatalBonusCommonValue.UpdateValue();
					}
				}
				else if (flag10)
				{
					if (_isSkip)
					{
						_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.end;
					}
					flag4 = _phase2.m._toatalBonusCommonValue.UpdateValue();
				}
				if (_phase2._objTotalBonusMeter.isActiveAndEnabled)
				{
					_phase2._objTotalBonusMeter.SetDistance((int)_phase2.m._toatalBonusCommonValue.current / 1000);
				}
				if (_phase2._objTotalBonusMeterBoosted.isActiveAndEnabled)
				{
					_phase2._objTotalBonusMeterBoosted.SetDistance((int)_phase2.m._toatalBonusCommonValue.current / 1000);
				}
				Monitor.MapResult.Common.CommonValueUint remainUntilPinCommonValue = _phase2.m._remainUntilPinCommonValue;
				if (flag10)
				{
					if (_isSkip)
					{
						remainUntilPinCommonValue.current = remainUntilPinCommonValue.end;
					}
					remainUntilPinCommonValue.UpdateValue();
				}
				_phase2._objRestPinMeter.SetDistance((int)remainUntilPinCommonValue.current / 1000);
				if (_mapData.IsInfinity)
				{
					uint current = remainUntilPinCommonValue.current;
					_phase2.m._totalMapRunMeterValue = current;
					_phase2._objTotalMapRunMeter.SetDistance((int)_phase2.m._totalMapRunMeterValue / 1000);
				}
				else
				{
					uint num18 = _phase2.m._distanceStart[num16];
					uint current2 = remainUntilPinCommonValue.current;
					uint num19 = 0u;
					if ((uint)_phase2.m._distanceBase[num16] >= current2)
					{
						num19 = (uint)_phase2.m._distanceBase[num16] - current2;
					}
					uint totalMapRunMeterValue = num18 + num19;
					_phase2.m._totalMapRunMeterValue = totalMapRunMeterValue;
					_phase2._objTotalMapRunMeter.SetDistance((int)_phase2.m._totalMapRunMeterValue / 1000);
				}
				float start = commonValue.start;
				if (flag5 && start >= 100f)
				{
					flag6 = true;
					if (!_mapData.IsInfinity && num15 >= _listPinInfo.Count)
					{
						_phase2.m._isEndPinClear = true;
					}
				}
				uint prizeDistance = _phase2.m.GetPrizeDistance(_listPinInfo, _phase2.m._rainbowID);
				uint num20 = 0u;
				if (_phase2.m._rainbowID > 0)
				{
					num20 = _phase2.m.GetPrizeDistance(_listPinInfo, _phase2.m._rainbowID - 1);
				}
				uint num21 = prizeDistance - num20;
				if (num21 > 10000)
				{
					num21 /= 100;
					num21 *= _phase2.m._paramDispPercent;
					num21 = num20 + num21;
				}
				else
				{
					float num22 = (float)num21 / 100f;
					num22 *= (float)_phase2.m._paramDispPercent;
					num21 = num20 + (uint)num22;
				}
				bool flag11 = flag7 && _phase2.m.GetPrizeDistance(_listPinInfo, num16) == _total;
				bool flag12 = flag7 && _phase2.m.GetPrizeDistance(_listPinInfo, num16) <= _total && num16 >= _listPinInfo.Count - 1;
				bool flag13 = !flag7 || flag8 || flag11 || flag12;
				bool flag14 = _phase2.m._nextOtomodachiNothing;
				if (_phase2.m._nextOtomodachiNothing && num16 < _listPinInfo.Count - 1)
				{
					flag14 = false;
				}
				if (!flag6 && !_phase2.m._isUpdateNearPin && _phase2.m._rainbowID <= _listPinInfo.Count - 1 && _total >= num21 && flag13 && !flag14 && _timer <= _phase2.m._paramMinWaitTime2 + _phase2.m._paramAddFrame)
				{
					_phase2.m._isSetPosFarPin = false;
					_phase2.m._isUpdateFarPin = false;
					_phase2.m._objFarPin.SetActive(false);
					_phase2.m._objFarPinGhost.SetActive(false);
					_phase2.m._isUpdateNearPin = true;
					if (!_phase2.m._isSetPosNearPin)
					{
						_phase2.m._nearPinX.start = _phase2.m._paramNearPinStart;
					}
					else
					{
						_phase2.m._nearPinX.start = _phase2.m._nearPinX.current;
					}
					if (_phase2.m.IsGetPrize(_listPinInfo, num16, _total))
					{
						_phase2.m._nearPinX.end = _phase2.m._paramNearPinReached;
					}
					else
					{
						_phase2.m._nearPinX.end = _phase2.m._paramNearPinUnreached;
					}
					_phase2.m._nearPinX.diff = 0f;
					_phase2.m._nearPinX.diff = (_phase2.m._nearPinX.end - _phase2.m._nearPinX.start) / (float)_phase2.m._paramMinWaitTime2;
					_phase2.m._nearPinX.current = _phase2.m._nearPinX.start;
					int otomodachi_music_id = -1;
					if (_otomodachiMusicID != null && _otomodachiMusicID.Count > 0 && num16 - _phase2.m._rainbowStart < _otomodachiMusicID.Count)
					{
						otomodachi_music_id = _otomodachiMusicID[num16 - _phase2.m._rainbowStart];
					}
					_phase2.m.SetNearPin(_assetManager, _mapData, _listPinInfo, num16, otomodachi_music_id, false, _isSpecialMap);
				}
				if (!flag7)
				{
					if (flag9)
					{
						if (_isSkip)
						{
							_phase2.m._valueListRainbowUint[num16].current = _phase2.m._valueListRainbowUint[num16].end;
						}
						flag4 = _phase2.m._valueListRainbowUint[num16].UpdateValue();
					}
					else
					{
						if (_isSkip)
						{
							commonValue.current = commonValue.end;
						}
						flag4 = commonValue.UpdateValue();
					}
				}
				else if (flag8)
				{
					if (flag9)
					{
						if (_isSkip)
						{
							_phase2.m._valueListRainbowUint[num16].current = _phase2.m._valueListRainbowUint[num16].end;
						}
						flag4 = _phase2.m._valueListRainbowUint[num16].UpdateValue();
					}
					else
					{
						if (_isSkip)
						{
							commonValue.current = commonValue.end;
						}
						flag4 = commonValue.UpdateValue();
					}
				}
				if (_phase2.m._isUpdateNearPin)
				{
					if (_isSkip)
					{
						_phase2.m._nearPinX.current = _phase2.m._nearPinX.end;
					}
					_phase2.m._nearPinX.UpdateValue();
					float current3 = _phase2.m._nearPinX.current;
					float num23 = 0f;
					num23 = _phase2.m._objNearPin.transform.localPosition.y;
					_phase2.m._objNearPin.transform.localPosition = new Vector3(current3, num23, 0f);
					num23 = _phase2.m._objNearPinGhost.transform.localPosition.y;
					_phase2.m._objNearPinGhost.transform.localPosition = new Vector3(current3, num23, 0f);
				}
				_phase2._imgRainbow01.fillAmount = commonValue.current / 100f;
				float z = 90f - 1.8f * commonValue.current;
				_phase2._objRainbowReached01.transform.localRotation = Quaternion.Euler(0f, 0f, z);
				_phase2.m.ScrollRoad(_phase2._ground.gameObject);
				if (flag4 || _timer == 0)
				{
					Animator component = _phase2.m._Derakkuma2.GetComponent<Animator>();
					int layerIndex = component.GetLayerIndex("Result");
					component.SetLayerWeight(layerIndex, 0f);
					layerIndex = component.GetLayerIndex("Side");
					component.SetLayerWeight(layerIndex, 1f);
					component.Play("S_Default_R", layerIndex, 0f);
					if (_phase2.m._DerakkumaSmoke != null)
					{
						_phase2.m._DerakkumaSmoke.SetActive(false);
					}
					if (_isSetLoopSE1)
					{
						SoundManager.StopSE(_loopSE1);
						_isSetLoopSE1 = false;
					}
					if (_isCardPass && _isSetLoopSE2)
					{
						SoundManager.StopSE(_loopSE2);
						_isSetLoopSE2 = false;
					}
					_phase2.m._isSetPosNearPin = false;
					_phase2.m._isUpdateNearPin = false;
					uint num24 = 0u;
					num24 = _phase2.m._toatalBonusCommonValue.end;
					if (_phase2._objTotalBonusMeter.isActiveAndEnabled)
					{
						_phase2._objTotalBonusMeter.SetDistance((int)num24 / 1000);
					}
					if (_phase2._objTotalBonusMeterBoosted.isActiveAndEnabled)
					{
						_phase2._objTotalBonusMeterBoosted.SetDistance((int)num24 / 1000);
					}
					num24 = _phase2.m._remainUntilPinCommonValue.end;
					_phase2._objRestPinMeter.SetDistance((int)num24 / 1000);
					if (_mapData.IsInfinity)
					{
						uint totalMapRunMeterValue2 = num24;
						_phase2.m._totalMapRunMeterValue = totalMapRunMeterValue2;
					}
					else
					{
						uint num25 = _phase2.m._distanceStart[num16];
						uint num26 = num24;
						uint num27 = 0u;
						if ((uint)_phase2.m._distanceBase[num16] >= num26)
						{
							num27 = (uint)_phase2.m._distanceBase[num16] - num26;
						}
						uint totalMapRunMeterValue3 = num25 + num27;
						_phase2.m._totalMapRunMeterValue = totalMapRunMeterValue3;
						_phase2._objTotalMapRunMeter.SetDistance((int)_phase2.m._totalMapRunMeterValue / 1000);
					}
					if (!flag7)
					{
						if (commonValue.end >= 100f)
						{
							_state = MonitorState.Phase2RainbowReached;
							if (_phase2.m._rainbowReleasePin >= 0 && _phase2.m._rainbowID == _phase2.m._rainbowReleasePin && !_phase2.m._isReleasePinOver)
							{
								_phase2.m._isReleasePinOver = true;
								if (_phase2.m._isReleasePinOver)
								{
									List<UserMapData> list = new List<UserMapData>();
									List<UserMapData> list2 = Singleton<MapMaster>.Instance.RefUserMapList[_monitorID];
									foreach (var item in list2.Select((UserMapData value, int index17) => new
									{
										value = value,
										index = index17
									}))
									{
										list.Add(item.value);
										if (list[list.Count - 1].ID == _mapID)
										{
											list[list.Count - 1].Distance = _phase2.m._distanceEnd[_phase2.m._rainbowID];
										}
									}
									for (int num28 = 0; num28 < list.Count; num28++)
									{
										UserMapData userMapData = list[num28];
										UserMapData[] source = list.ToArray();
										foreach (int id2 in userMapData.ReleaseIds)
										{
											UserMapData userMapData2 = source.FirstOrDefault((UserMapData m) => m.ID == id2);
											if (userMapData2 == null)
											{
												continue;
											}
											if (!Singleton<MapMaster>.Instance.IsRelease(userMapData2.ID, userMapData2.Distance))
											{
												list[num28].IsLock = true;
											}
											else
											{
												list[num28].IsLock = false;
											}
											if (list2[num28].IsEvent || list[num28].IsLock)
											{
												continue;
											}
											int select_id = _mapID;
											int mapID = list[num28].ID;
											int num29 = _userData.MapList.FindIndex((UserMapData m) => m.ID == mapID);
											int num30 = list[num28].ReleaseIds.FindIndex((int m) => m == select_id);
											if (num29 >= 0 || num30 < 0)
											{
												continue;
											}
											MapData mapData = Singleton<DataManager>.Instance.GetMapData(mapID);
											int num31 = 0;
											if (mapData != null)
											{
												num31 = mapData.OpenEventId.id;
												if (Singleton<EventManager>.Instance.IsOpenEvent(num31))
												{
													_phase2.m._releaseIslandID.Add(list[num28].ID);
												}
											}
										}
									}
								}
							}
							if (flag6)
							{
								_state = MonitorState.Phase2RainbowFadeOut;
							}
						}
						else
						{
							_state = MonitorState.Phase2NextRainbowJudge;
							int id3 = _listPinInfo[_phase2.m._rainbowID].TreasureId.id;
							if (Singleton<DataManager>.Instance.GetMapTreasureData(id3) != null && Singleton<DataManager>.Instance.GetMapTreasureData(id3).TreasureType == MapTreasureType.Otomodachi)
							{
								_state = MonitorState.Phase2RainbowReachedOtomodachiFadeIn;
							}
							int num32 = _phase2.m._rainbowID + 1;
							if (num32 >= _phase2.m._rainbowEnd)
							{
								if (num32 >= _listPinInfo.Count)
								{
									num32 = _listPinInfo.Count - 1;
								}
								if (_total < _phase2.m.GetPrizeDistance(_listPinInfo, num32))
								{
									_state = MonitorState.Phase2NextRainbowJudge;
								}
							}
						}
					}
					else
					{
						_state = MonitorState.Phase2NextRainbowJudge;
						if (_phase2.m._toatalBonusCommonValue.current == 0)
						{
							_state = MonitorState.Phase2RainbowFadeOut;
						}
						if (_phase2.m._remainUntilPinCommonValue.end >= _phase2.m._limitDistanceMax)
						{
							_phase2.m._toatalBonusCommonValue.current = 0u;
							_phase2.m._toatalBonusCommonValue.end = 0u;
							num24 = _phase2.m._toatalBonusCommonValue.end;
							if (_phase2._objTotalBonusMeter.isActiveAndEnabled)
							{
								_phase2._objTotalBonusMeter.SetDistance((int)num24 / 1000);
							}
							if (_phase2._objTotalBonusMeterBoosted.isActiveAndEnabled)
							{
								_phase2._objTotalBonusMeterBoosted.SetDistance((int)num24 / 1000);
							}
							_state = MonitorState.Phase2RainbowFadeOut;
						}
						if (_phase2.m.IsGetPrize(_listPinInfo, _phase2.m._rainbowID, _total) && !flag14)
						{
							if (commonValue.start < 100f && commonValue.end >= 100f && !_phase2.m._isInfinityLastPinOver)
							{
								_phase2.m._isInfinityLastPinOver = true;
								_state = MonitorState.Phase2RainbowReached;
							}
							else
							{
								int id4 = _listPinInfo[_phase2.m._rainbowID].TreasureId.id;
								if (Singleton<DataManager>.Instance.GetMapTreasureData(id4) != null && Singleton<DataManager>.Instance.GetMapTreasureData(id4).TreasureType == MapTreasureType.Otomodachi)
								{
									_state = MonitorState.Phase2RainbowReachedOtomodachiFadeIn;
								}
							}
						}
					}
					_timer = 60;
				}
				if (_phase2.m._isUpdateFarPin)
				{
					if (_isSkip)
					{
						_phase2.m._farPinX.current = _phase2.m._farPinX.end;
					}
					flag4 = _phase2.m._farPinX.UpdateValue();
					float current5 = _phase2.m._farPinX.current;
					float num33 = 0f;
					num33 = _phase2.m._objFarPin.transform.localPosition.y;
					_phase2.m._objFarPin.transform.localPosition = new Vector3(current5, num33, 0f);
					num33 = _phase2.m._objFarPinGhost.transform.localPosition.y;
					_phase2.m._objFarPinGhost.transform.localPosition = new Vector3(current5, num33, 0f);
					if (flag4)
					{
						_phase2.m._objFarPin.SetActive(false);
						_phase2.m._objFarPinGhost.SetActive(false);
					}
				}
				_sub_count++;
				CheckRainbowSkipStart();
				break;
			}
			case MonitorState.Phase2RainbowReachedOtomodachiFadeIn:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					int num106 = 0;
					int index15 = 0;
					int otomodachi_music_id5 = -1;
					if (_otomodachiMusicID != null && _otomodachiMusicID.Count > 0 && _phase2.m._rainbowID - _phase2.m._rainbowStart < _otomodachiMusicID.Count)
					{
						otomodachi_music_id5 = _otomodachiMusicID[_phase2.m._rainbowID - _phase2.m._rainbowStart];
					}
					num106 = _phase2.m.SetPrize(_assetManager, _mapData, _listPinInfo, _phase2.m._objListPrize[index15], _phase2.m._rainbowID, true, otomodachi_music_id5);
					_phase2.m._prizeWindowType = num106;
					_phase2.m._objListPrize[index15].SetActive(true);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index15], true);
					if (num106 != -1)
					{
						GameObject gameObject11 = _phase2.m._objListPrize[index15].transform.GetChild(num106).gameObject;
						_phase2.m._prize = gameObject11.GetComponent<Animator>();
						_phase2.m._prize.Play("Idle", 0, 0f);
						_phase2.m._prize.Play("In", 0, 0f);
					}
					_state = MonitorState.Phase2RainbowReachedOtomodachiFadeInWait;
					_timer = _DispGetWindowTime;
					ResetSkipStart();
					_state = MonitorState.Phase2RainbowReachedOtomodachiFadeOutWait;
					_timer = 0;
				}
				else
				{
					CheckRainbowSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedOtomodachiFadeInWait:
			{
				isSkipedTimerZero();
				bool num96;
				if (_phase2.m._prizeWindowType == -1)
				{
					num96 = _timer == 0;
				}
				else
				{
					if (_phase2.m.IsEndAnim(_phase2.m._prize))
					{
						goto IL_574e;
					}
					num96 = _timer == 0;
				}
				if (num96)
				{
					goto IL_574e;
				}
				goto IL_575e;
			}
			case MonitorState.Phase2RainbowReachedOtomodachiFadeOut:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedOtomodachiFadeOutWait;
					_timer = 30;
				}
				CheckGetWindowSkipStart();
				break;
			case MonitorState.Phase2RainbowReachedOtomodachiFadeOutWait:
				isSkipedTimerZero();
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					int prizeWindowType4 = _phase2.m._prizeWindowType;
					int index6 = 0;
					if (prizeWindowType4 != -1)
					{
						_phase2.m._objListPrize[index6].transform.GetChild(prizeWindowType4).gameObject.SetActive(false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index6], false);
					_phase2.m._objListPrize[index6].SetActive(false);
					if (_phase2.m._valueListRainbow[_phase2.m._rainbowID].end >= 100f)
					{
						_state = MonitorState.Phase2NextRainbow;
						if (_phase2.m._isReleasePinOver)
						{
							_state = MonitorState.Phase2MapReleaseFadeIn;
							ResetSkipStart();
						}
					}
					else
					{
						_state = MonitorState.Phase2NextRainbowJudge;
					}
					_phase2.m._objNearPin.SetActive(false);
					_phase2.m._objNearPinGhost.SetActive(false);
					int num66 = _phase2.m._rainbowID;
					if (num66 >= _listPinInfo.Count - 1)
					{
						num66 = _phase2.m._valueListRainbow.Count - 1;
					}
					int otomodachi_music_id3 = -1;
					if (_otomodachiMusicID != null && _otomodachiMusicID.Count > 0 && num66 - _phase2.m._rainbowStart < _otomodachiMusicID.Count)
					{
						otomodachi_music_id3 = _otomodachiMusicID[num66 - _phase2.m._rainbowStart];
					}
					_phase2.m._isUpdateFarPin = true;
					_phase2.m._farPinX.start = _phase2.m._paramNearPinReached;
					_phase2.m._farPinX.end = -1f * _phase2.m._paramNearPinStart;
					_phase2.m._farPinX.diff = 0f;
					_phase2.m._farPinX.diff = (_phase2.m._farPinX.end - _phase2.m._farPinX.start) / (float)_phase2.m._paramMinWaitTime2;
					_phase2.m._farPinX.current = _phase2.m._farPinX.start;
					float current7 = _phase2.m._farPinX.current;
					float num67 = 0f;
					num67 = _phase2.m._objFarPin.transform.localPosition.y;
					_phase2.m._objFarPin.transform.localPosition = new Vector3(current7, num67, 0f);
					num67 = _phase2.m._objFarPinGhost.transform.localPosition.y;
					_phase2.m._objFarPinGhost.transform.localPosition = new Vector3(current7, num67, 0f);
					_phase2.m._isSetPosFarPin = true;
					_phase2.m._isUpdateFarPin = true;
					_phase2.m.SetFarPin(_assetManager, _mapData, _listPinInfo, num66, otomodachi_music_id3, true, _isSpecialMap);
					_timer = 30;
					ResetSkipStart();
				}
				else
				{
					CheckGetWindowSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReached:
			{
				isSkipedTimerZero();
				CheckChallengeStatus();
				if (_isEnableRainbow)
				{
					if (_phase2.m._isChallenge)
					{
						if (!_phase2.m._isCommonStart && !_phase2.m._rainbowChallengeStart)
						{
						}
					}
					else
					{
						_phase2._travelGauge01.Play("MaxGauge", 0, 0f);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_RESULT_RAINBOW_MAX, _monitorID);
					}
				}
				int num81 = _phase2.m._rainbowID + 1;
				bool flag32 = num81 >= _phase2.m._rainbowEnd || num81 >= _listPinInfo.Count;
				if (!_mapData.IsInfinity)
				{
					if (num81 >= _listPinInfo.Count)
					{
						flag32 = true;
					}
				}
				else
				{
					flag32 = false;
				}
				int num82 = _phase2.m._rainbowID;
				if (num82 >= _listPinInfo.Count - 1)
				{
					num82 = _phase2.m._valueListRainbow.Count - 1;
				}
				int otomodachi_music_id4 = -1;
				if (_otomodachiMusicID != null && _otomodachiMusicID.Count > 0 && num82 - _phase2.m._rainbowStart < _otomodachiMusicID.Count)
				{
					otomodachi_music_id4 = _otomodachiMusicID[num82 - _phase2.m._rainbowStart];
				}
				int num83 = 0;
				num83 = _phase2.m.GetPrizeWindowType(_mapData, _listPinInfo, _phase2.m._rainbowID, true);
				if (flag32)
				{
					if (num83 != 3)
					{
						_phase2.m.SetNearPin(_assetManager, _mapData, _listPinInfo, num82, otomodachi_music_id4, true, _isSpecialMap);
					}
					else
					{
						_phase2.m.SetNearPin(_assetManager, _mapData, _listPinInfo, num82, otomodachi_music_id4, true, _isSpecialMap);
					}
				}
				else
				{
					_phase2.m.SetNearPin(_assetManager, _mapData, _listPinInfo, num82, otomodachi_music_id4, true, _isSpecialMap);
				}
				_phase2.m._isUpdateFarPin = true;
				_phase2.m._farPinX.start = _phase2.m._paramNearPinReached;
				_phase2.m._farPinX.end = -1f * _phase2.m._paramNearPinStart;
				_phase2.m._farPinX.diff = 0f;
				_phase2.m._farPinX.diff = (_phase2.m._farPinX.end - _phase2.m._farPinX.start) / (float)_phase2.m._paramMinWaitTime2;
				_phase2.m._farPinX.current = _phase2.m._farPinX.start;
				float current8 = _phase2.m._farPinX.current;
				float num84 = 0f;
				num84 = _phase2.m._objFarPin.transform.localPosition.y;
				_phase2.m._objFarPin.transform.localPosition = new Vector3(current8, num84, 0f);
				num84 = _phase2.m._objFarPinGhost.transform.localPosition.y;
				_phase2.m._objFarPinGhost.transform.localPosition = new Vector3(current8, num84, 0f);
				_phase2.m._isSetPosFarPin = true;
				_phase2.m._isUpdateFarPin = true;
				if (flag32)
				{
					if (num83 != 3)
					{
						_phase2.m.SetFarPin(_assetManager, _mapData, _listPinInfo, num82, otomodachi_music_id4, true, _isSpecialMap);
					}
					else
					{
						_phase2.m.SetFarPin(_assetManager, _mapData, _listPinInfo, num82, otomodachi_music_id4, true, _isSpecialMap);
					}
				}
				else
				{
					_phase2.m.SetFarPin(_assetManager, _mapData, _listPinInfo, num82, otomodachi_music_id4, true, _isSpecialMap);
				}
				_state = MonitorState.Phase2RainbowReachedWait;
				_timer = 30;
				CheckRainbowSkipStart();
				break;
			}
			case MonitorState.Phase2RainbowReachedWait:
			{
				isSkipedTimerZero();
				bool flag34 = false;
				if (_isEnableRainbow)
				{
					flag34 = ((!_phase2.m._isCommonStart) ? _phase2.m.IsEndAnim(_phase2._lockRainbow01) : _phase2.m.IsEndAnim(_phase2._travelGauge01));
				}
				if (flag34 || _timer == 0)
				{
					if (_phase2.m._isChallenge)
					{
						_state = MonitorState.Phase2RainbowReachedChallengePostJudge;
					}
					else
					{
						_state = MonitorState.Phase2RainbowReachedGetPrizeFadeIn;
						_timer = 60;
					}
				}
				CheckRainbowSkipStart();
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengePostJudge:
				if (_timer != 0)
				{
					break;
				}
				if (_phase2.m._isCommonStart)
				{
					_state = MonitorState.Phase2NextRainbow;
				}
				else
				{
					_total = _phase2.m._totalMapRunMeterValue;
					if (_phase2.m._rainbowChallengeStart)
					{
						_state = MonitorState.Phase2RainbowFadeOut;
					}
					else
					{
						_state = MonitorState.Phase2RainbowReachedChallengeFadeIn;
					}
				}
				if (_phase2.m._isChallenge)
				{
					if (_phase2.m._rainbowChallengeStart)
					{
						_phase2.m._rainbowChallengeStart = false;
					}
					_phase2.m._isChallenge = false;
					_phase2.m._isCommonStart = true;
					_phase2.m._isChallengeDifficultyOK = false;
				}
				_timer = 10;
				break;
			case MonitorState.Phase2RainbowReachedChallengeFadeIn:
				if (_timer == 0)
				{
					uint num42 = _phase2.m._toatalBonusCommonValue.end;
					uint num43 = 999000u;
					if (num42 > num43)
					{
						num42 = num43;
					}
					if (num42 != 0)
					{
						_phase2._mapStockController.gameObject.SetActive(true);
						_phase2._mapStockController.SetDownArrowActive(false);
						_phase2._mapStockController.SetNumber(num42);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_STOCK_UP, _monitorID);
						_phase2._stockWindow.Play("In", 0, 0f);
						_phase2._activeTotalBonusMeter.Play("Stock_In", 0, 0f);
						_timer = 60;
						_state = MonitorState.Phase2RainbowReachedChallengeFadeInWait;
					}
					else
					{
						_timer = 0;
						_state = MonitorState.Phase2RainbowReachedChallengeInfo01FadeIn;
					}
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeFadeInWait:
				if (_timer == 0)
				{
					_timer = 60;
					_state = MonitorState.Phase2RainbowReachedChallengeInfo01FadeIn;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo01FadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				GameObject gameObject9 = null;
				int challengeInfoType2 = _phase2.m._challengeInfoType;
				int challengeMusicID = _phase2.m.GetChallengeMusicID(_mapData, _listPinInfo, _phase2.m._rainbowID);
				if (challengeMusicID != -1 && !GameManager.IsFreedomMode)
				{
					int categoryIndex = 0;
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
						categoryIndex = 196;
						break;
					case 0:
						categoryIndex = 195;
						break;
					}
					GameManager.CategoryIndex = categoryIndex;
					_userData.Extend.CategoryIndex = categoryIndex;
					_userData.Extend.SelectMusicID = challengeMusicID;
					GameManager.IsForceChangeMusic = true;
				}
				bool flag42 = false;
				if (challengeMusicID != -1)
				{
					flag42 = isHaveChallengeMusicNoWait(challengeMusicID);
				}
				_phase2.m.SetChallengeAppearedInfo(_assetManager, _mapData, _listPinInfo, _phase2.m._objListChallengeInfo[challengeInfoType2], _phase2.m._rainbowID);
				_phase2.m._objListChallengeInfo[challengeInfoType2].SetActive(true);
				_phase2.m.SetActiveChildren(_phase2.m._objListChallengeInfo[challengeInfoType2], true);
				string text = CommonMessageID.ChallengeInfoAssignmentMessage01.GetName();
				switch (_phase2.m._challengeInfoType)
				{
				case 1:
				{
					int index13 = 4;
					gameObject9 = _phase2.m._objListChallengeInfo[challengeInfoType2].transform.GetChild(1).GetChild(0).GetChild(index13)
						.GetChild(0)
						.gameObject;
					text = ((!flag42) ? CommonMessageID.ChallengeInfoPerfectMessage01.GetName() : CommonMessageID.ChallengeInfoPerfectMessage03.GetName());
					break;
				}
				case 0:
				{
					int index12 = 5;
					gameObject9 = _phase2.m._objListChallengeInfo[challengeInfoType2].transform.GetChild(1).GetChild(0).GetChild(index12)
						.GetChild(0)
						.gameObject;
					text = ((!flag42) ? CommonMessageID.ChallengeInfoAssignmentMessage01.GetName() : CommonMessageID.ChallengeInfoAssignmentMessage03.GetName());
					break;
				}
				}
				if (gameObject9 != null)
				{
					gameObject9.GetComponent<TextMeshProUGUI>().text = text;
				}
				_phase2.m._challengeInfo = _phase2.m._objListChallengeInfo[challengeInfoType2].GetComponent<Animator>();
				_phase2.m._challengeInfo.Play("In", 0, 0f);
				switch (_phase2.m._challengeInfoType)
				{
				case 1:
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_NEW_CHALLENGE_02, _monitorID);
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000255, _monitorID);
					break;
				case 0:
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_NEW_CHALLENGE_01, _monitorID);
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000256, _monitorID);
					break;
				}
				_state = MonitorState.Phase2RainbowReachedChallengeInfo01FadeInWait;
				_timer = 30;
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengeInfo01FadeInWait:
				if (_phase2.m.IsEndAnim(_phase2.m._challengeInfo) || _timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedChallengeInfo01FadeOut;
					_timer = _DispGetWindowTime;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo01FadeOut:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_phase2.m._challengeInfo.Play("Out", 0, 0f);
					_state = MonitorState.Phase2RainbowReachedChallengeInfo01FadeOutWait;
					ResetSkipStart();
				}
				else
				{
					CheckGetWindowSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo01FadeOutWait:
				if (_timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedChallengeInfo02FadeIn;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo02FadeIn:
				if (_timer == 0)
				{
					_phase2._lockRainbow01.gameObject.SetActive(true);
					_phase2._lockRainbow01.Play("In", 0, 0f);
					_phase2._objRainbowReached01.SetActive(false);
					_phase2._restPinMeter.gameObject.SetActive(false);
					_phase2._activeTotalBonusMeter.gameObject.SetActive(false);
					_phase2._challengeInfo01.gameObject.SetActive(true);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo01.gameObject.transform.GetChild(0).gameObject, false);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
					{
						_phase2._challengeInfo01.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
						int challengeID2 = _phase2.m.GetChallengeID(_mapData, _listPinInfo, _phase2.m._rainbowID);
						_phase2.SetLifeInfo(challengeID2);
						break;
					}
					case 0:
						_phase2._challengeInfo01.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(true);
						break;
					}
					_phase2._challengeInfo01.Play("In", 0, 0f);
					_phase2.m.SetChallengeLockedInfo(_assetManager, _mapData, _listPinInfo, _phase2._challengeInfo02.gameObject, _phase2.m._rainbowID);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, false);
					_phase2._challengeInfo02.gameObject.SetActive(true);
					_phase2._challengeInfo02.gameObject.transform.GetChild(0).gameObject.SetActive(true);
					int layerIndex12 = _phase2._challengeInfo02.GetLayerIndex("Base Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex12, 1f);
					_phase2._challengeInfo02.Play("In", 0, 0f);
					layerIndex12 = _phase2._challengeInfo02.GetLayerIndex("Color Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex12, 1f);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
						_phase2._challengeInfo02.Play("Color_PerfectChallenge", layerIndex12, 0f);
						break;
					case 0:
						_phase2._challengeInfo02.Play("Color_Task", layerIndex12, 0f);
						break;
					}
					_state = MonitorState.Phase2RainbowReachedChallengeInfo02FadeInWait;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo02FadeInWait:
				if (_phase2.m.IsEndAnim(_phase2._challengeInfo01) || _timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedChallengeInfo02FadeOut;
					_timer = 300;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo02FadeOut:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_phase2._challengeInfo01.Play("Out", 0, 0f);
					_phase2._challengeInfo02.Play("Out", 0, 0f);
					_state = MonitorState.Phase2RainbowReachedChallengeInfo02FadeOutWait;
					_timer = 30;
					ResetSkipStart();
				}
				else
				{
					CheckGetWindowSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo02FadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2._challengeInfo01) || _timer == 0)
				{
					_phase2.m.SetActiveChildren(_phase2._challengeInfo01.gameObject.transform.GetChild(0).gameObject, false);
					_phase2._challengeInfo01.gameObject.SetActive(false);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, false);
					_phase2._challengeInfo02.gameObject.SetActive(false);
					_state = MonitorState.Phase2RainbowFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2RainbowReachedGetPrizeFadeIn:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					int num44 = 0;
					int num45 = _phase2.m.GetPrizeWindowType(_mapData, _listPinInfo, _phase2.m._rainbowID, false);
					if (num45 < 0)
					{
						num45 = 0;
					}
					num44 = _phase2.m.SetPrize(_assetManager, _mapData, _listPinInfo, _phase2.m._objListPrize[num45], _phase2.m._rainbowID, false, -1);
					_phase2.m._prizeWindowType = num44;
					if (_phase2.m.IsPrizeCharacter(_listPinInfo, _phase2.m._rainbowID, false))
					{
						_phase2.m._isGetNewCharacter = true;
					}
					int index2 = _phase2.m._rainbowPinIcon[_phase2.m._rainbowID];
					int id5 = _listPinInfo[index2].TreasureId.id;
					MapTreasureData mapTreasureData3 = Singleton<DataManager>.Instance.GetMapTreasureData(id5);
					if (mapTreasureData3 != null)
					{
						switch (mapTreasureData3.TreasureType)
						{
						case MapTreasureType.Character:
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
							int num46 = 0;
							num46 = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, _phase2.m._rainbowID, false);
							MapTreasureData mapTreasureData4 = Singleton<DataManager>.Instance.GetMapTreasureData(num46);
							if (mapTreasureData4 != null)
							{
								switch (mapTreasureData4.CharacterId.id)
								{
								case 102:
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000239, _monitorID);
									break;
								case 103:
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000241, _monitorID);
									break;
								case 104:
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000240, _monitorID);
									break;
								case 105:
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000242, _monitorID);
									break;
								default:
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000145, _monitorID);
									break;
								}
							}
							break;
						}
						case MapTreasureType.MusicNew:
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
							SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000146, _monitorID);
							break;
						}
					}
					_phase2.m._objListPrize[num45].SetActive(true);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[num45], true);
					RewardDetail component3 = _phase2.m._objListPrize[num45].GetComponent<RewardDetail>();
					if (component3 != null)
					{
						if (mapTreasureData3.TreasureType == MapTreasureType.Present)
						{
							component3.Initialize(LoginBonusMonitor.CollectionInfoType.ItemGet);
						}
						else
						{
							component3.Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
						}
					}
					int num47 = _phase2.m._rainbowID + 1;
					bool num48 = num47 >= _phase2.m._rainbowEnd || num47 >= _listPinInfo.Count;
					bool flag16 = false;
					flag16 = !num48 || _mapData.IsInfinity || (!_mapData.IsInfinity && num47 < _listPinInfo.Count);
					switch (num44)
					{
					default:
					{
						GameObject gameObject3 = _phase2.m._objListPrize[num45].gameObject;
						gameObject3.SetActive(true);
						_phase2.m._prize = gameObject3.GetComponent<Animator>();
						_phase2.m._prize.Play("Idle", 0, 0f);
						_phase2.m._prize.Play("In", 0, 0f);
						break;
					}
					case 3:
					case 4:
					case 9:
						if (flag16)
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET_02, _monitorID);
							GameObject gameObject2 = _phase2.m._objListPrize[num45].gameObject;
							gameObject2.SetActive(true);
							_phase2.m._prize = gameObject2.GetComponent<Animator>();
							_phase2.m._prize.Play("Idle", 0, 0f);
							_phase2.m._prize.Play("In", 0, 0f);
						}
						break;
					case -1:
						break;
					}
					if (num44 != 3 && num44 != 4)
					{
						_state = MonitorState.Phase2RainbowReachedGetPrizeFadeInWait;
						_timer = _DispGetWindowTime;
					}
					else if (flag16)
					{
						_state = MonitorState.Phase2RainbowReachedGetPrizeFadeInWait;
						_timer = _DispGetWindowTime;
					}
					else
					{
						_state = MonitorState.Phase2RainbowReachedGetPrizeFadeOutWait;
						_timer = 0;
					}
					ResetSkipStart();
				}
				else
				{
					CheckRainbowSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedGetPrizeFadeInWait:
			{
				isSkipedTimerZero();
				bool num105;
				if (_phase2.m._prizeWindowType == -1)
				{
					num105 = _timer == 0;
				}
				else
				{
					if (_phase2.m.IsEndAnim(_phase2.m._prize))
					{
						goto IL_6fc6;
					}
					num105 = _timer == 0;
				}
				if (!num105)
				{
					CheckGetWindowSkipStart();
					break;
				}
				goto IL_6fc6;
			}
			case MonitorState.Phase2RainbowReachedGetPrizeFadeOut:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedGetPrizeFadeOutWait;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedGetPrizeFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					int prizeWindowType6 = _phase2.m._prizeWindowType;
					int num103 = _phase2.m.GetPrizeWindowType(_mapData, _listPinInfo, _phase2.m._rainbowID, false);
					if (num103 < 0)
					{
						num103 = 0;
					}
					if (prizeWindowType6 != -1)
					{
						_phase2.m._objListPrize[num103].gameObject.SetActive(false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[num103], false);
					_phase2.m._objListPrize[num103].SetActive(false);
					_state = MonitorState.Phase2NextRainbow;
					num103 = _listPinInfo[_phase2.m._rainbowID].TreasureId.id;
					bool flag43 = false;
					if (Singleton<DataManager>.Instance.GetMapTreasureData(num103) != null && Singleton<DataManager>.Instance.GetMapTreasureData(num103).TreasureType == MapTreasureType.Otomodachi)
					{
						flag43 = true;
					}
					if (flag43)
					{
						_state = MonitorState.Phase2RainbowReachedOtomodachiFadeIn;
					}
					else if (_phase2.m._isReleasePinOver)
					{
						_state = MonitorState.Phase2MapReleaseFadeIn;
						ResetSkipStart();
					}
					_timer = 30;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2NextRainbow:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_phase2.m._objNearPin.SetActive(false);
					_phase2.m._objNearPinGhost.SetActive(false);
					int num73 = _phase2.m._rainbowID + 1;
					if ((num73 < _phase2.m._rainbowEnd && num73 < _listPinInfo.Count) || (!_mapData.IsInfinity && num73 < _listPinInfo.Count))
					{
						if (_isEnableRainbow)
						{
							_phase2._travelGauge01.Play("Angle_45", 0, 0f);
							_phase2._travelGauge02.gameObject.SetActive(true);
							_phase2._travelGauge02.Play("Angle_180", 0, 0f);
						}
						float num74 = 0f;
						_phase2._imgRainbow02.fillAmount = num74;
						float z4 = 90f - 1.8f * num74;
						_phase2._objRainbowReached02.transform.localRotation = Quaternion.Euler(0f, 0f, z4);
						_phase2._objRainbowPin01.SetActive(false);
						_state = MonitorState.Phase2NextRainbowWait;
						_timer = 60;
					}
					else if (!_mapData.IsInfinity)
					{
						if (num73 >= _listPinInfo.Count)
						{
							_phase2.m._isEndPinClear = true;
							uint num75 = _phase2.m._toatalBonusCommonValue.end;
							uint num76 = 999000u;
							if (num75 > num76)
							{
								num75 = num76;
							}
							if (num75 != 0)
							{
								_phase2._mapStockController.gameObject.SetActive(true);
								_phase2._mapStockController.SetDownArrowActive(false);
								_phase2._mapStockController.SetNumber(num75);
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_STOCK_UP, _monitorID);
								_phase2._stockWindow.Play("In", 0, 0f);
								_phase2._activeTotalBonusMeter.Play("Stock_In", 0, 0f);
								_state = MonitorState.Phase2MapClearStockWait;
								_timer = 90;
							}
							else
							{
								switch (_phase2.m._prizeWindowType)
								{
								case 4:
									_state = MonitorState.Phase2MapClearCollectionFadeIn;
									break;
								default:
									_state = MonitorState.Phase2MapClearFadeIn;
									break;
								case 3:
									_state = MonitorState.Phase2MapClearCollectionFadeIn;
									break;
								}
								_timer = 30;
							}
							ResetSkipStart();
						}
					}
					else
					{
						_state = MonitorState.Phase2NextRainbowWait;
					}
				}
				CheckRainbowSkipStart();
				break;
			case MonitorState.Phase2MapClearStockWait:
				if (_timer == 0)
				{
					switch (_phase2.m._prizeWindowType)
					{
					case 4:
						_state = MonitorState.Phase2MapClearCollectionFadeIn;
						break;
					default:
						_state = MonitorState.Phase2MapClearFadeIn;
						break;
					case 3:
						_state = MonitorState.Phase2MapClearCollectionFadeIn;
						break;
					}
					ResetSkipStart();
					_timer = 30;
				}
				break;
			case MonitorState.Phase2NextRainbowWait:
			{
				isSkipedTimerZero();
				bool flag17 = false;
				if (_isEnableRainbow)
				{
					flag17 = _phase2.m.IsEndAnim(_phase2._travelGauge02);
				}
				if (flag17 || _timer == 0)
				{
					_phase2._travelGauge02.gameObject.SetActive(false);
					if (_isEnableRainbow)
					{
						_phase2._travelGauge01.Play("Fade_In", 0, 1f);
					}
					float num51 = 0f;
					_phase2._imgRainbow01.fillAmount = num51;
					float z3 = 90f - 1.8f * num51;
					_phase2._objRainbowReached01.transform.localRotation = Quaternion.Euler(0f, 0f, z3);
					_phase2._objRainbowPin01.SetActive(true);
					if (!_mapData.IsInfinity)
					{
						_phase2.m.SetRainbowPin(_assetManager, _listPinInfo, _phase2._objRainbowPin01, _phase2.m._rainbowID + 1);
					}
					else
					{
						int num52 = _phase2.m._rainbowID + 1;
						if (num52 < _phase2.m._rainbowEnd && num52 < _listPinInfo.Count)
						{
							_phase2.m.SetRainbowPin(_assetManager, _listPinInfo, _phase2._objRainbowPin01, _phase2.m._rainbowID + 1);
						}
					}
					_state = MonitorState.Phase2NextRainbowJudge;
				}
				CheckRainbowSkipStart();
				break;
			}
			case MonitorState.Phase2NextRainbowJudge:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					int num85 = _phase2.m._rainbowID + 1;
					bool num86 = num85 >= _phase2.m._rainbowEnd || num85 >= _listPinInfo.Count;
					bool flag33 = false;
					flag33 = num86 && _mapData.IsInfinity;
					_phase2.m._rainbowID++;
					if (_phase2.m._rainbowID < _phase2.m._rainbowEnd && !flag33)
					{
						_state = MonitorState.Phase2AddRainbow;
						uint end2 = _phase2.m._toatalBonusCommonValue.end;
						Monitor.MapResult.Common.CommonValue commonValue10 = _phase2.m._valueListRainbow[_phase2.m._rainbowID];
						int num87 = _phase2.m._distanceBase[_phase2.m._rainbowID];
						Monitor.MapResult.Common.CommonValueUint commonValueUint3 = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID];
						uint end3 = commonValueUint3.end;
						uint start7 = commonValueUint3.start;
						uint num88 = end3 - start7;
						_phase2.m._toatalBonusCommonValue.start = end2;
						if (end2 > num88)
						{
							_phase2.m._toatalBonusCommonValue.end = end2 - num88;
						}
						else
						{
							_phase2.m._toatalBonusCommonValue.end = 0u;
						}
						_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.start;
						_phase2.m._toatalBonusCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
						_phase2.m._toatalBonusCommonValue.sub = true;
						uint start8 = commonValueUint3.start;
						uint start9 = (uint)num87 - start8;
						_phase2.m._remainUntilPinCommonValue.start = start9;
						uint end4 = commonValueUint3.end;
						if ((uint)num87 > end4)
						{
							_phase2.m._remainUntilPinCommonValue.end = (uint)num87 - end4;
						}
						else
						{
							_phase2.m._remainUntilPinCommonValue.end = 0u;
						}
						_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
						if (!_mapData.IsInfinity)
						{
							_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
							_phase2.m._remainUntilPinCommonValue.sub = true;
						}
						else
						{
							_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
							_phase2.m._remainUntilPinCommonValue.sub = false;
						}
						if (_mapData.IsInfinity)
						{
							_phase2.m._remainUntilPinCommonValue.start = _phase2.m._distanceStart[_phase2.m._rainbowID] + start8;
							_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
							_phase2.m._remainUntilPinCommonValue.end = _phase2.m._distanceStart[_phase2.m._rainbowID] + end4;
						}
					}
					else if (!_mapData.IsInfinity)
					{
						_state = MonitorState.Phase2RainbowFadeOut;
						if (_phase2._objTotalBonusMeter.isActiveAndEnabled)
						{
							_phase2._objTotalBonusMeter.SetDistance(0);
						}
						if (_phase2._objTotalBonusMeterBoosted.isActiveAndEnabled)
						{
							_phase2._objTotalBonusMeterBoosted.SetDistance(0);
						}
						if (_phase2.m._isJustRainbow && _phase2.m._isJustNextRainbowID >= 0)
						{
							uint num89 = (uint)_phase2.m._distanceBase[_phase2.m._isJustNextRainbowID];
							_phase2._objRestPinMeter.SetDistance((int)num89 / 1000);
							if (_mapData.IsInfinity)
							{
								uint totalMapRunMeterValue4 = num89;
								_phase2.m._totalMapRunMeterValue = totalMapRunMeterValue4;
								_phase2._objTotalMapRunMeter.SetDistance((int)_phase2.m._totalMapRunMeterValue / 1000);
							}
							else
							{
								int rainbowID = _phase2.m._rainbowID;
								uint num90 = _phase2.m._distanceStart[rainbowID];
								uint num91 = num89;
								uint num92 = 0u;
								if ((uint)_phase2.m._distanceBase[rainbowID] >= num91)
								{
									num92 = (uint)_phase2.m._distanceBase[rainbowID] - num91;
								}
								uint totalMapRunMeterValue5 = num90 + num92;
								_phase2.m._totalMapRunMeterValue = totalMapRunMeterValue5;
								_phase2._objTotalMapRunMeter.SetDistance((int)_phase2.m._totalMapRunMeterValue / 1000);
							}
						}
					}
					else
					{
						_state = MonitorState.Phase2AddRainbow;
						uint end5 = _phase2.m._toatalBonusCommonValue.end;
						int num93 = 0;
						if (num85 >= _listPinInfo.Count - 1)
						{
							int num94 = _phase2.m._valueListRainbow.Count - 1;
							Monitor.MapResult.Common.CommonValue commonValue11 = _phase2.m._valueListRainbow[num94];
							int num110 = _phase2.m._distanceBase[num94];
							num93 = num94;
						}
						else
						{
							Monitor.MapResult.Common.CommonValue commonValue12 = _phase2.m._valueListRainbow[_phase2.m._rainbowID];
							int num111 = _phase2.m._distanceBase[_phase2.m._rainbowID];
							num93 = _phase2.m._rainbowID;
						}
						uint num95 = end5;
						_phase2.m._toatalBonusCommonValue.start = end5;
						if (end5 > num95)
						{
							_phase2.m._toatalBonusCommonValue.end = end5 - num95;
						}
						else
						{
							_phase2.m._toatalBonusCommonValue.end = 0u;
						}
						_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.start;
						_phase2.m._toatalBonusCommonValue.diff = _phase2.m._valueListRainbowUint[num93].diff;
						_phase2.m._toatalBonusCommonValue.sub = true;
						_phase2.m._remainUntilPinCommonValue.start = _phase2.m._remainUntilPinCommonValue.end;
						_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
						_phase2.m._remainUntilPinCommonValue.end = _phase2.m._remainUntilPinCommonValue.start + end5;
						_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[num93].diff;
						_phase2.m._remainUntilPinCommonValue.sub = false;
						if (_phase2.m._toatalBonusCommonValue.current == 0)
						{
							_state = MonitorState.Phase2RainbowFadeOut;
						}
					}
				}
				CheckRainbowSkipStart();
				break;
			case MonitorState.Phase2MapClearFadeIn:
				if (_timer == 0)
				{
					int index8 = 2;
					_phase2.m.SetMapClear(_mapID, _phase2.m._objListPrize[index8]);
					_phase2.m._objListPrize[index8].SetActive(true);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index8], true);
					RewardDetail component10 = _phase2.m._objListPrize[index8].GetComponent<RewardDetail>();
					if (component10 != null)
					{
						component10.Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
					}
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_SELECT_GOAL_PICTURE, _monitorID);
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000148, _monitorID);
					GameObject gameObject8 = _phase2.m._objListPrize[index8].gameObject;
					gameObject8.SetActive(true);
					_phase2.m._prize = gameObject8.GetComponent<Animator>();
					int layerIndex14 = _phase2.m._prize.GetLayerIndex("Base Layer");
					_phase2.m._prize.SetLayerWeight(layerIndex14, 1f);
					_phase2.m._prize = gameObject8.GetComponent<Animator>();
					_phase2.m._prize.Play("In", 0, 0f);
					layerIndex14 = _phase2.m._prize.GetLayerIndex("Rotation");
					_phase2.m._prize.SetLayerWeight(layerIndex14, 1f);
					_phase2.m._prize.Play("Star_Rotation", layerIndex14, 0f);
					layerIndex14 = _phase2.m._prize.GetLayerIndex("Star");
					_phase2.m._prize.SetLayerWeight(layerIndex14, 1f);
					_phase2.m._prize.Play("Star", layerIndex14, 0f);
					_state = MonitorState.Phase2MapClearFadeInWait;
					_timer = _DispMapClearTime;
				}
				break;
			case MonitorState.Phase2MapClearFadeInWait:
				isSkipedTimerZero();
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					if (_phase2.m._toatalBonusCommonValue.end != 0)
					{
						_phase2._mapStockController.gameObject.SetActive(false);
						_phase2._activeTotalBonusMeter.Play("Move", 0, 1f);
					}
					_state = MonitorState.Phase2MapClearFadeOut;
					_timer = 30;
					ResetSkipStart();
				}
				else
				{
					CheckMapClearSkipStart();
				}
				if (_phase2.m._prize.GetCurrentAnimatorStateInfo(1).normalizedTime >= 1f)
				{
					int layerIndex8 = _phase2.m._prize.GetLayerIndex("Rotation");
					_phase2.m._prize.SetLayerWeight(layerIndex8, 1f);
					_phase2.m._prize.Play("Star_Rotation", layerIndex8, 0f);
				}
				if (_phase2.m._prize.GetCurrentAnimatorStateInfo(2).normalizedTime >= 1f)
				{
					int layerIndex9 = _phase2.m._prize.GetLayerIndex("Star");
					_phase2.m._prize.SetLayerWeight(layerIndex9, 1f);
					_phase2.m._prize.Play("Star", layerIndex9, 0f);
				}
				break;
			case MonitorState.Phase2MapClearFadeOut:
				if (_timer == 0)
				{
					_state = MonitorState.Phase2MapClearFadeOutWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2MapClearFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					int prizeWindowType3 = _phase2.m._prizeWindowType;
					int index5 = 2;
					if (prizeWindowType3 != -1)
					{
						_phase2.m._objListPrize[index5].SetActive(false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index5], false);
					_phase2.m._objListPrize[index5].SetActive(false);
					_state = MonitorState.Phase2RainbowFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2MapClearCollectionFadeIn:
				if (_timer == 0)
				{
					int index4 = 2;
					_phase2.m.SetMapClear(_mapID, _phase2.m._objListPrize[index4]);
					_phase2.m._objListPrize[index4].SetActive(true);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index4], true);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_SELECT_GOAL_PICTURE, _monitorID);
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000148, _monitorID);
					GameObject gameObject5 = _phase2.m._objListPrize[index4].gameObject;
					gameObject5.SetActive(true);
					_phase2.m._prize = gameObject5.GetComponent<Animator>();
					int layerIndex6 = _phase2.m._prize.GetLayerIndex("Base Layer");
					_phase2.m._prize.SetLayerWeight(layerIndex6, 1f);
					_phase2.m._prize = gameObject5.GetComponent<Animator>();
					_phase2.m._prize.Play("In", 0, 0f);
					layerIndex6 = _phase2.m._prize.GetLayerIndex("Rotation");
					_phase2.m._prize.SetLayerWeight(layerIndex6, 1f);
					_phase2.m._prize.Play("Star_Rotation", layerIndex6, 0f);
					layerIndex6 = _phase2.m._prize.GetLayerIndex("Star");
					_phase2.m._prize.SetLayerWeight(layerIndex6, 1f);
					_phase2.m._prize.Play("Star", layerIndex6, 0f);
					_state = MonitorState.Phase2MapClearCollectionFadeInWait;
					_timer = _DispMapClearTime;
				}
				break;
			case MonitorState.Phase2MapClearCollectionFadeInWait:
				isSkipedTimerZero();
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					if (_phase2.m._toatalBonusCommonValue.end != 0)
					{
						_phase2._mapStockController.gameObject.SetActive(false);
						_phase2._activeTotalBonusMeter.Play("Move", 0, 1f);
					}
					_phase2.m._prize.Play("Out", 0, 0f);
					_state = MonitorState.Phase2MapClearCollectionGet;
					_timer = 30;
					ResetSkipStart();
				}
				else
				{
					CheckMapClearSkipStart();
				}
				if (_phase2.m._prize.GetCurrentAnimatorStateInfo(1).normalizedTime >= 1f)
				{
					int layerIndex4 = _phase2.m._prize.GetLayerIndex("Rotation");
					_phase2.m._prize.SetLayerWeight(layerIndex4, 1f);
					_phase2.m._prize.Play("Star_Rotation", layerIndex4, 0f);
				}
				if (_phase2.m._prize.GetCurrentAnimatorStateInfo(2).normalizedTime >= 1f)
				{
					int layerIndex5 = _phase2.m._prize.GetLayerIndex("Star");
					_phase2.m._prize.SetLayerWeight(layerIndex5, 1f);
					_phase2.m._prize.Play("Star", layerIndex5, 0f);
				}
				break;
			case MonitorState.Phase2MapClearCollectionGet:
				if (_timer == 0)
				{
					int index3 = 3;
					_phase2.m.SetPrize(_assetManager, _mapData, _listPinInfo, _phase2.m._objListPrize[index3], _phase2.m._rainbowID, false, -1);
					_phase2.m._objListPrize[index3].SetActive(true);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index3], true);
					GameObject gameObject4 = _phase2.m._objListPrize[index3].gameObject;
					gameObject4.SetActive(true);
					RewardDetail component4 = gameObject4.GetComponent<RewardDetail>();
					if (component4 != null)
					{
						component4.Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
					}
					_phase2.m._prize = gameObject4.GetComponent<Animator>();
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET_02, _monitorID);
					_phase2.m._prize.Play("In", 0, 0f);
					_state = MonitorState.Phase2MapClearCollectionGetWait;
					_timer = _DispGetWindowTime;
				}
				break;
			case MonitorState.Phase2MapClearCollectionGetWait:
				isSkipedTimerZero();
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					_state = MonitorState.Phase2MapClearCollectionFadeOut;
					ResetSkipStart();
				}
				else
				{
					CheckGetWindowSkipStart();
				}
				break;
			case MonitorState.Phase2MapClearGateGetWait:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2MapClearGateFadeOut;
					ResetSkipStart();
				}
				else
				{
					CheckKaleidxScopeGateSkipStart();
				}
				break;
			case MonitorState.Phase2MapClearCollectionFadeOut:
				if (_timer == 0)
				{
					_phase2.m._prize.Play("Out", 0, 0f);
					_state = MonitorState.Phase2MapClearCollectionFadeOutWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2MapClearGateFadeOut:
				if (_timer == 0)
				{
					_state = MonitorState.Phase2MapClearGateFadeOutWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2MapClearCollectionFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					int prizeWindowType = _phase2.m._prizeWindowType;
					int index = 3;
					if (prizeWindowType != -1)
					{
						_phase2.m._objListPrize[index].gameObject.SetActive(false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index], false);
					_phase2.m._objListPrize[index].SetActive(false);
					_state = MonitorState.Phase2RainbowFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2MapClearGateFadeOutWait:
				if (_timer == 0)
				{
					int prizeWindowType7 = _phase2.m._prizeWindowType;
					int index16 = 3;
					if (prizeWindowType7 != -1)
					{
						_phase2.m._objListPrize[index16].gameObject.SetActive(false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index16], false);
					_phase2.m._objListPrize[index16].SetActive(false);
					_state = MonitorState.Phase2RainbowFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2MapReleaseFadeIn:
				if (_timer == 0)
				{
					if (_phase2.m._releaseIslandID.Count > 0)
					{
						int index14 = 5;
						int mapID2 = _phase2.m._releaseIslandID[0];
						_phase2.m.SetMapRelease(mapID2, _phase2.m._objListPrize[index14], _mapID);
						_phase2.m._objListPrize[index14].SetActive(true);
						_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index14], true);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
						GameObject gameObject10 = _phase2.m._objListPrize[index14].gameObject;
						gameObject10.SetActive(true);
						int layerIndex16 = _phase2.m._prize.GetLayerIndex("Base Layer");
						_phase2.m._prize.SetLayerWeight(layerIndex16, 0.5f);
						_phase2.m._prize = gameObject10.GetComponent<Animator>();
						_phase2.m._prize.Play("Idle", 0, 0f);
						_phase2.m._prize.Play("In", 0, 0f);
						_phase2.m._objIsland.GetComponent<Animator>().Play("In", 0, 0f);
						_state = MonitorState.Phase2MapReleaseFadeInWait;
						_timer = _DispGetWindowTime;
					}
					else
					{
						_state = MonitorState.Phase2NextRainbow;
					}
				}
				break;
			case MonitorState.Phase2MapReleaseFadeInWait:
				isSkipedTimerZero();
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					_state = MonitorState.Phase2MapReleaseFadeOut;
					ResetSkipStart();
				}
				else
				{
					CheckGetWindowSkipStart();
				}
				if (_phase2.m.IsEndAnim(_phase2.m._objIsland.GetComponent<Animator>()))
				{
					_phase2.m._objIsland.GetComponent<Animator>().Play("Loop", 0, 0f);
				}
				break;
			case MonitorState.Phase2MapReleaseFadeOut:
				if (_timer == 0)
				{
					_phase2.m._objIsland.GetComponent<Animator>().Play("Loop", 0, 1f);
					_phase2.m._prize.Play("Out", 0, 0f);
					_phase2.m._objIsland.GetComponent<Animator>().Play("Out", 0, 0f);
					_state = MonitorState.Phase2MapReleaseFadeOutWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2MapReleaseFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					int prizeWindowType5 = _phase2.m._prizeWindowType;
					int index10 = (index10 = 5);
					_phase2.m._prize.Play("Out", 0, 1f);
					_phase2.m._objIsland.GetComponent<Animator>().Play("Out", 0, 1f);
					if (prizeWindowType5 != -1)
					{
						_phase2.m._objListPrize[index10].gameObject.SetActive(false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index10], false);
					_phase2.m._objListPrize[index10].SetActive(false);
					_state = MonitorState.Phase2MapReleaseJudge;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2MapReleaseJudge:
				if (_phase2.m._releaseIslandID.Count > 0)
				{
					_phase2.m._releaseIslandID.RemoveAt(0);
				}
				if (_phase2.m._releaseIslandID.Count > 0)
				{
					_state = MonitorState.Phase2MapReleaseFadeIn;
				}
				else
				{
					_state = MonitorState.Phase2NextRainbow;
				}
				break;
			case MonitorState.Phase2RainbowFadeOut:
			{
				ResetSkipStart();
				if (_timer != 0)
				{
					break;
				}
				int num77 = _phase2.m._rainbowID + 1;
				if (num77 < _phase2.m._rainbowEnd && num77 < _listPinInfo.Count && _isEnableRainbow)
				{
					_phase2._travelGauge01.Play("Fade_Out", 0, 0f);
				}
				if (!_phase2.m._isChallenge)
				{
					_phase2._activeTotalBonusMeter.Play("Out", 0, 0f);
				}
				if (!_phase2.m._isChallenge)
				{
					if (_phase2.m._DerakkumaSmoke != null)
					{
						_phase2.m._DerakkumaSmoke.SetActive(false);
					}
					if (_isSetLoopSE1)
					{
						SoundManager.StopSE(_loopSE1);
						_isSetLoopSE1 = false;
					}
					if (_isCardPass && _isSetLoopSE2)
					{
						SoundManager.StopSE(_loopSE2);
						_isSetLoopSE2 = false;
					}
					Animator component8 = _phase2.m._Derakkuma2.GetComponent<Animator>();
					int layerIndex11 = component8.GetLayerIndex("Side");
					component8.SetLayerWeight(layerIndex11, 0f);
					component8.Play("Default", 0, 0f);
				}
				_state = MonitorState.Phase2RainbowFadeOutWait;
				break;
			}
			case MonitorState.Phase2RainbowFadeOutWait:
			{
				bool flag26 = false;
				if (_isEnableRainbow)
				{
					flag26 = _phase2.m.IsEndAnim(_phase2._travelGauge01);
				}
				if (flag26 || _timer == 0)
				{
					_phase2._travelGauge01.gameObject.SetActive(false);
					_phase2._totalBonusMeter.gameObject.SetActive(false);
					_phase2._totalBonusMeterBoosted.gameObject.SetActive(false);
					_state = MonitorState.Phase2TotalMapRunFadeIn;
					_timer = 0;
					_phase2.m._objNearPin.SetActive(false);
					_phase2.m._objNearPinGhost.SetActive(false);
				}
				break;
			}
			case MonitorState.Phase2TotalMapRunFadeIn:
				if (_timer == 0)
				{
					if (_phase2.m._isEndPinClear && _total >= _phase2.m.GetPrizeDistance(_listPinInfo, _listPinInfo.Count - 1))
					{
						_total = _phase2.m.GetPrizeDistance(_listPinInfo, _listPinInfo.Count - 1);
					}
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_RESULT_NEXT_INFO, _monitorID);
					_state = MonitorState.Phase2TotalMapRunFadeInWaitJudge;
				}
				break;
			case MonitorState.Phase2TotalMapRunFadeInWaitJudge:
				if (_mapData.IsInfinity && _total >= 999999999)
				{
					_isDispInfoWindow1 = true;
					_isCallVoice = false;
					_isInfoWindowVoice = false;
					_info_state = InfoWindowState.None;
					_info_timer = 0u;
					_state = MonitorState.Phase2TotalMapRunFadeInWaitJudgeWait;
				}
				else
				{
					_state = MonitorState.Phase2TotalMapRunWait;
					_timer = _DispTotalMapRunTime;
				}
				break;
			case MonitorState.Phase2TotalMapRunFadeInWaitJudgeWait:
				if (!_isDispInfoWindow1)
				{
					_state = MonitorState.Phase2TotalMapRunWait;
					_timer = _DispTotalMapRunTime;
				}
				else if (_isInfoWindowVoice && !_isCallVoice)
				{
					_isCallVoice = true;
				}
				break;
			case MonitorState.Phase2TotalMapRunWait:
				if (_timer == 0)
				{
					_state = MonitorState.Phase2FadeOut;
					_timer = 0;
				}
				break;
			case MonitorState.Phase2FadeOut:
				if (_timer == 0)
				{
					if (_mapData.IsInfinity)
					{
						_phase2._ground.gameObject.transform.GetChild(2).gameObject.transform.GetChild(1).gameObject.SetActive(false);
						_phase2._restPinMeter.Play("Out", 0, 0f);
					}
					_state = MonitorState.Phase2FadeOutWait;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2FadeOutWait:
				if (_timer != 0)
				{
					break;
				}
				_state = MonitorState.Phase3FadeOut;
				if (GameManager.IsFreedomMode)
				{
					if (_isNeedAwake || GameManager.IsFreedomTimeUp || GameManager.GetMaxTrackCount() >= 6)
					{
						if (Singleton<MapMaster>.Instance.IsCallAwake != null)
						{
							Singleton<MapMaster>.Instance.IsCallAwake[_monitorID] = true;
						}
						_state = MonitorState.Phase3FadeIn;
					}
				}
				else if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
				{
					_state = MonitorState.Phase3FadeIn;
				}
				break;
			case MonitorState.Phase3FadeIn:
				if (_timer == 0)
				{
					_phase3._blur.GetComponent<CanvasGroup>().alpha = 1f;
					_phase3._party.gameObject.SetActive(true);
					_state = MonitorState.Phase3LevelUpInfoFadeIn;
				}
				break;
			case MonitorState.Phase3LevelUpInfoFadeIn:
				if (_timer == 0)
				{
					Animator component2 = _phase2.m._Derakkuma2.GetComponent<Animator>();
					int layerIndex2 = component2.GetLayerIndex("Result");
					component2.SetLayerWeight(layerIndex2, 0f);
					layerIndex2 = component2.GetLayerIndex("Side");
					component2.SetLayerWeight(layerIndex2, 0f);
					component2.Play("Dance", 0, 0f);
					_state = MonitorState.Phase3LevelBonusAddInfoFadeIn;
				}
				break;
			case MonitorState.Phase3LevelUpInfoFadeInWait:
				if (_phase3.m.IsEndAnim(_phase3.m._levelUpInfo) || _timer == 0)
				{
					_state = MonitorState.Phase3LevelUpInfoFadeOut;
				}
				break;
			case MonitorState.Phase3LevelUpInfoFadeOut:
				if (_timer == 0)
				{
					if (!_phase3.m._isPlatinumPass)
					{
						_phase3.m._levelUpInfo.Play("Out", 0, 0f);
					}
					else
					{
						_phase3.m._levelUpInfo.Play("Out", 0, 0f);
					}
					_state = MonitorState.Phase3LevelUpInfoFadeOutWait;
					_timer = 30;
				}
				break;
			case MonitorState.Phase3LevelUpInfoFadeOutWait:
				if (_phase3.m.IsEndAnim(_phase3.m._levelUpInfo) || _timer == 0)
				{
					_phase3.m._levelUpInfo.gameObject.SetActive(false);
					_state = MonitorState.Phase3LevelBonusAddInfoFadeIn;
				}
				break;
			case MonitorState.Phase3LevelBonusAddInfoFadeIn:
				_phase3._levelBonusAddInfo.gameObject.SetActive(true);
				_phase3._levelBonusAddInfo.Play("In", 0, 0f);
				_state = MonitorState.Phase3LevelBonusAddInfoFadeInWait;
				break;
			case MonitorState.Phase3LevelBonusAddInfoFadeInWait:
				if (_phase3.m.IsEndAnim(_phase3._levelBonusAddInfo))
				{
					_timer = 10;
					_state = MonitorState.Phase3LevelBonusIconFadeIn;
					_isSkip = false;
				}
				break;
			case MonitorState.Phase3LevelBonusIconFadeIn:
			{
				isSkipedTimerZero();
				if (_timer != 0)
				{
					break;
				}
				int levelBonusIconDispCount = _phase3.m._levelBonusIconDispCount;
				GameObject gameObject = _phase3.m._animListLevelBonusIcon[levelBonusIconDispCount].gameObject;
				gameObject.SetActive(true);
				_phase3.m._animListLevelBonusIcon[levelBonusIconDispCount].Play("In", 0, 0f);
				if (levelBonusIconDispCount == 0)
				{
					_phase3._levelNum.gameObject.SetActive(true);
					SkipStart();
				}
				switch (_phase3.m._dispInfo[levelBonusIconDispCount].bonusKind)
				{
				case LevelBounusIconDispInfo.BonusKind.BonusKindTrack:
					gameObject.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = _phase3.m._dispInfo[levelBonusIconDispCount].point.ToString("0");
					_phase3.SetTotalLevelInfo(levelBonusIconDispCount);
					if (_isSkip)
					{
						_phase3._levelNum.Play("In_01", 0, 1f);
					}
					else
					{
						_phase3._levelNum.Play("In_01", 0, 0f);
					}
					if (_isSkip)
					{
						_phase3.m._nLevelBonusSECount++;
					}
					else
					{
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
					}
					break;
				case LevelBounusIconDispInfo.BonusKind.BonusKindPassGrade:
					if (_phase3.m._dispInfo[levelBonusIconDispCount].point == 0)
					{
						gameObject.transform.GetChild(0).gameObject.SetActive(false);
						gameObject.transform.GetChild(1).gameObject.SetActive(true);
						if (_isSkip)
						{
							_phase3.m._nLevelBonusSECount++;
						}
						else
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_COLLECTION_ALLGET_APPEAR, _monitorID);
						}
					}
					else
					{
						gameObject.transform.GetChild(0).gameObject.SetActive(true);
						gameObject.transform.GetChild(1).gameObject.SetActive(false);
						gameObject.transform.GetChild(0).GetChild(0).gameObject.GetComponent<MultipleImage>().ChangeSprite(_phase3.m._dispInfo[levelBonusIconDispCount].ID);
						gameObject.transform.GetChild(0).GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().text = _phase3.m._dispInfo[levelBonusIconDispCount].point.ToString("0");
						if (_isSkip)
						{
							_phase3.m._nLevelBonusSECount++;
						}
						else
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
						}
					}
					_phase3.SetTotalLevelInfo(levelBonusIconDispCount);
					if (_isSkip)
					{
						_phase3._levelNum.Play("In_02", 0, 1f);
					}
					else
					{
						_phase3._levelNum.Play("In_02", 0, 0f);
					}
					break;
				case LevelBounusIconDispInfo.BonusKind.BonusKindTicketGrade:
					gameObject.GetComponent<MultipleImage>().ChangeSprite(_phase3.m._dispInfo[levelBonusIconDispCount].ID);
					_phase3.SetTotalLevelInfo(levelBonusIconDispCount);
					if (_isSkip)
					{
						_phase3._levelNum.Play("In_03", 0, 1f);
					}
					else
					{
						_phase3._levelNum.Play("In_03", 0, 0f);
					}
					switch (_phase3.m._dispInfo[levelBonusIconDispCount].ID)
					{
					case 0:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
						break;
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET_DX, _monitorID);
						break;
					default:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_COLLECTION_ALLGET_APPEAR, _monitorID);
						break;
					}
					if (_isSkip && _phase3.m._nLevelBonusSECount != 0)
					{
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
						_phase3.m._nLevelBonusSECount = 0u;
					}
					break;
				}
				_state = MonitorState.Phase3LevelBonusIconFadeInWait;
				break;
			}
			case MonitorState.Phase3LevelBonusIconFadeInWait:
				if (_isSkip)
				{
					int levelBonusIconDispCount2 = _phase3.m._levelBonusIconDispCount;
					_phase3.m._animListLevelBonusIcon[levelBonusIconDispCount2].Play("In", 0, 1f);
					switch (_phase3.m._dispInfo[levelBonusIconDispCount2].bonusKind)
					{
					case LevelBounusIconDispInfo.BonusKind.BonusKindTrack:
						_phase3._levelNum.Play("In_01", 0, 1f);
						break;
					case LevelBounusIconDispInfo.BonusKind.BonusKindPassGrade:
						_phase3._levelNum.Play("In_02", 0, 1f);
						break;
					case LevelBounusIconDispInfo.BonusKind.BonusKindTicketGrade:
						_phase3._levelNum.Play("In_03", 0, 1f);
						break;
					}
					_state = MonitorState.Phase3LevelBonusIconFadeOutWait;
				}
				else
				{
					int levelBonusIconDispCount3 = _phase3.m._levelBonusIconDispCount;
					if (_phase3.m.IsEndAnim(_phase3.m._animListLevelBonusIcon[levelBonusIconDispCount3]) && _phase3.m.IsEndAnim(_phase3._levelNum))
					{
						_state = MonitorState.Phase3LevelBonusIconFadeOut;
					}
				}
				break;
			case MonitorState.Phase3LevelBonusIconFadeOut:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3LevelBonusIconFadeOutWait;
				}
				break;
			case MonitorState.Phase3LevelBonusIconFadeOutWait:
				isSkipedTimerZero();
				if (_timer != 0)
				{
					break;
				}
				_phase3.m._levelBonusIconDispCount++;
				if (_phase3.m._levelBonusIconDispCount == _phase3.m._levelBonusIconMax)
				{
					_state = MonitorState.Phase3LevelBonusAddInfoFadeOut;
					ResetSkipStart();
					break;
				}
				_state = MonitorState.Phase3MoveLevelBonusMiniIcon;
				if (_isSkip)
				{
					_timer = 0;
					_state = MonitorState.Phase3LevelBonusIconJudge;
				}
				break;
			case MonitorState.Phase3MoveLevelBonusMiniIcon:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3MoveLevelBonusMiniIconWait;
					_timer = 10;
					if (_isSkip)
					{
						_timer = 0;
					}
				}
				break;
			case MonitorState.Phase3MoveLevelBonusMiniIconWait:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3LevelBonusIconJudge;
				}
				break;
			case MonitorState.Phase3LevelBonusIconJudge:
				if (_phase3.m._levelBonusIconDispCount >= _phase3.m._levelBonusIconMax)
				{
					_state = MonitorState.Phase3LevelBonusAddInfoFadeOut;
				}
				else
				{
					_state = MonitorState.Phase3LevelBonusIconFadeIn;
				}
				break;
			case MonitorState.Phase3LevelBonusAddInfoFadeOut:
				if (_timer == 0)
				{
					_phase3.m._levelUpInfo.gameObject.SetActive(true);
					_phase3.m._levelUpInfo.Play("In", 0, 0f);
					for (int num102 = 0; num102 < _phase3.m._awakeInfo.Count; num102++)
					{
						_phase3.m._awakeInfo[num102]._sub_timer = 0;
						_phase3.m._awakeInfo[num102]._sub_state = Phase3CommonMember.AwakeInfo.MonitorSubState.SubAddAwake;
					}
					_state = MonitorState.Phase3AddAwake;
				}
				break;
			case MonitorState.Phase3AddAwake:
				_state = MonitorState.Phase3AddAwakeWait;
				_phase3.m._isLevelUpVoice = false;
				_phase3.m._isLevelUpSE = false;
				break;
			case MonitorState.Phase3AddAwakeWait:
			{
				_phase3.m._isLevelUpSE = false;
				for (int num101 = 0; num101 < _phase3.m._awakeInfo.Count; num101++)
				{
					if (_phase3.m._awakeInfo[num101]._sub_timer > 0)
					{
						_phase3.m._awakeInfo[num101]._sub_timer--;
					}
					switch (_phase3.m._awakeInfo[num101]._sub_state)
					{
					case Phase3CommonMember.AwakeInfo.MonitorSubState.SubAddAwake:
						if (_phase3.m._awakeInfo[num101]._sub_timer == 0)
						{
							_phase3.m._awakeInfo[num101]._sub_state = Phase3CommonMember.AwakeInfo.MonitorSubState.SubAddAwakeWait;
							_phase3.m._awakeInfo[num101]._sub_timer = 120;
						}
						break;
					case Phase3CommonMember.AwakeInfo.MonitorSubState.SubAddAwakeWait:
					{
						bool flag41 = false;
						int index11 = num101;
						Monitor.MapResult.Common.CommonValue commonValue2 = _phase3.m._awakeInfo[index11]._valueListLevel[_phase3.m._awakeInfo[index11]._awakeID];
						bool isBlock = _phase3.m._awakeInfo[index11]._isBlock;
						CharaParts component11 = _phase3.m._objListChara[index11].GetComponent<CharaParts>();
						if (!isBlock)
						{
							flag41 = commonValue2.UpdateValue();
							_phase3.m._awakeInfo[index11]._isEnd = flag41;
							Image component12 = component11.GetAwakeIconControllerObj().transform.GetChild(_phase3.m.GetAwakeIconIndex(0, false)).gameObject.transform.GetChild(2).transform.gameObject.GetComponent<Image>();
							if (!_phase3.m._awakeInfo[index11]._isStayAwakeCenter)
							{
								component12.fillAmount = commonValue2.current / 100f;
							}
							if (!_phase3.m._awakeInfo[index11]._isLevelOverCurrent)
							{
								_phase3.m._awakeInfo[index11]._currentLevel = _phase3.m._awakeInfo[index11]._totalLevel;
								if (_phase3.m._awakeInfo[num101]._reincarnated)
								{
									int nextLevel = Mathf.Clamp(_phase3.m._awakeInfo[num101]._totalLevel, _phase3.m._levelMin, _phase3.m._awakeLevelMax);
									component11.SetNextLevel(nextLevel);
									component11.PlayLevelUp();
								}
								else
								{
									int nextLevel2 = _phase3.m._awakeInfo[num101]._totalLevel % (_phase3.m._awakeLevelMax + 1);
									component11.SetNextLevel(nextLevel2);
									component11.PlayLevelUp();
								}
								if (!_phase3.m._isLevelUpSE)
								{
									SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_CHARA_RESULT_LVUP, _monitorID);
									_phase3.m._isLevelUpSE = true;
								}
								if (!_phase3.m._isLevelUpVoice)
								{
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000149, _monitorID);
									_phase3.m._isLevelUpVoice = true;
								}
								if (!_phase3.m._isInActiveLevelBonus)
								{
									_phase3.m._isInActiveLevelBonus = true;
								}
								_phase3.m._awakeInfo[index11]._isBlock = true;
								_phase3.m._awakeInfo[num101]._sub_timer = 90;
							}
							else
							{
								_phase3.m._awakeInfo[index11]._isBlock = true;
								_phase3.m._awakeInfo[num101]._sub_timer = 0;
							}
							if (_isSkip)
							{
								_phase3.m._awakeInfo[index11]._sub_timer = 0;
								_phase3.m._awakeInfo[index11]._isBlock = false;
								_phase3.m._awakeInfo[index11]._awakeID = _phase3.m._awakeInfo[index11]._awakeEnd;
								_phase3.m._awakeInfo[index11]._sub_state = Phase3CommonMember.AwakeInfo.MonitorSubState.SubNextAwakeJudge;
								if (!_phase3.m._isInActiveLevelBonus)
								{
									_phase3.m._isInActiveLevelBonus = true;
								}
							}
						}
						else
						{
							if (!_phase3.m.IsEndAnim(component11.GetLevelAnimator()) && _phase3.m._awakeInfo[num101]._sub_timer != 0)
							{
								break;
							}
							if (_phase3.m._awakeInfo[index11]._isAwakeOverCurrent)
							{
								flag41 = true;
							}
							else
							{
								flag41 = _phase3.m._awakeInfo[index11]._isEnd;
								if (_phase3.m._awakeInfo[index11]._currentLevel >= _phase3.m._awakeInfo[index11]._totalLevel)
								{
									flag41 = true;
								}
							}
							_phase3.m._awakeInfo[index11]._isBlock = false;
							if (!flag41 && !_isSkip)
							{
								break;
							}
							if (commonValue2.end >= 100f || _phase3.m._awakeInfo[index11]._isAwakeOverCurrent || _isSkip)
							{
								_phase3.m._awakeInfo[index11]._isStayAwakeCenter = true;
								_phase3.m._awakeInfo[index11]._sub_state = Phase3CommonMember.AwakeInfo.MonitorSubState.SubNextAwakeJudge;
								_phase3.m._awakeInfo[index11]._sub_timer = 60;
								if (_isSkip)
								{
									_phase3.m._awakeInfo[index11]._sub_timer = 0;
									_phase3.m._awakeInfo[index11]._isBlock = false;
									_phase3.m._awakeInfo[index11]._awakeID = _phase3.m._awakeInfo[index11]._awakeEnd;
								}
							}
							else
							{
								_phase3.m._awakeInfo[index11]._sub_state = Phase3CommonMember.AwakeInfo.MonitorSubState.SubNextAwakeJudge;
							}
							_phase3.m._awakeInfo[index11]._sub_timer = 30;
						}
						break;
					}
					case Phase3CommonMember.AwakeInfo.MonitorSubState.SubNextAwakeJudge:
						_state = MonitorState.Phase3LevelBonusAddInfoFadeOutWait;
						break;
					}
				}
				break;
			}
			case MonitorState.Phase3LevelBonusAddInfoFadeOutWait:
				if (_phase3.m.IsEndAnim(_phase3.m._levelUpInfo))
				{
					_phase3.m._levelUpInfo.Play("Out", 0, 0f);
					_state = MonitorState.Phase3LevelBonusAddInfoNext;
				}
				break;
			case MonitorState.Phase3LevelBonusAddInfoNext:
				if (_phase3.m.IsEndAnim(_phase3.m._levelUpInfo))
				{
					_state = MonitorState.Phase3AwakeInfo;
				}
				break;
			case MonitorState.Phase3AwakeInfo:
			{
				if (_timer != 0)
				{
					break;
				}
				int num98 = -1;
				bool flag35 = false;
				for (int num99 = 0; num99 < _phase3.m._awakeInfo.Count; num99++)
				{
					if (_phase3.m._awakeInfo[num99]._awakeCount > 0 && _phase3.m._awakeInfo[num99]._currentLevel < _phase3.m._levelMax)
					{
						num98 = num99;
						_phase3.m._awakeInfo[num99]._isAwake = true;
					}
					if (_phase3.m._awakeInfo[num99]._reincarnated)
					{
						flag35 = true;
					}
				}
				if (num98 >= 0)
				{
					_state = MonitorState.Phase3AwakeInfoFadeIn;
				}
				else if (flag35)
				{
					_state = MonitorState.Phase3ReincarnatedFadeIn;
				}
				else
				{
					_state = MonitorState.Phase3PreFadeOutJudge;
				}
				break;
			}
			case MonitorState.Phase3AwakeInfoFadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase3.m._awakeUIInfo.gameObject.SetActive(true);
				_phase3.m._awakeUIInfo.Play("In", 0, 0f);
				for (int num97 = 0; num97 < _phase3.m._awakeInfo.Count; num97++)
				{
					if (_phase3.m._awakeInfo[num97]._isAwake)
					{
						_phase3.m._charaAwakeWindowMeter.SetDistance(_phase3.m._awakeInfo[num97]._bonusMax);
						_phase3.m._objListChara[num97].GetComponent<CharaParts>().PlayAwake(_phase3.m._awakeInfo[num97]._awakeStart + _phase3.m._awakeInfo[num97]._awakeCount);
					}
				}
				SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000150, _monitorID);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
				_state = MonitorState.Phase3AwakeInfoFadeInWait;
				_timer = 0;
				ResetSkipStart();
				_sub_count = 0;
				_isBlockingSE = false;
				break;
			}
			case MonitorState.Phase3AwakeInfoFadeInWait:
				isSkipedTimerZero();
				_sub_count++;
				if (_sub_count >= 0 && !_isBlockingSE)
				{
					_isBlockingSE = true;
					for (int num80 = 0; num80 < _phase3.m._awakeInfo.Count; num80++)
					{
						if (_phase3.m._awakeInfo[num80]._isAwake)
						{
							_phase3.m.UpdateCharacterAwakeInfo(_phase3.m._objListChara[num80], _charaInfo, num80);
							int number = Mathf.Clamp(_phase3.m._awakeInfo[num80]._totalLevel, _phase3.m._levelMin, _phase3.m._awakeLevelMax);
							_phase3.m._objListLevel[num80].SetNumber(number);
						}
					}
				}
				if (_phase3.m.IsEndAnim(_phase3.m._awakeUIInfo))
				{
					_phase3.m._awakeUIInfo.Play("Out", 0, 0f);
					if (_isBlockingSE)
					{
						_timer = 30;
						_sub_count = 0;
						_state = MonitorState.Phase3AwakeInfoFadeOut;
						ResetSkipStart();
					}
					else if (!_isBlockingSE)
					{
						_sub_count = 120;
					}
				}
				else
				{
					CheckAwakeSkipStart();
				}
				break;
			case MonitorState.Phase3AwakeInfoFadeOut:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3AwakeInfoJudge;
				}
				break;
			case MonitorState.Phase3AwakeInfoJudge:
			{
				if (_timer != 0)
				{
					break;
				}
				bool flag28 = false;
				for (int num72 = 0; num72 < _phase3.m._awakeInfo.Count; num72++)
				{
					if (_phase3.m._awakeInfo[num72]._reincarnated)
					{
						flag28 = true;
					}
				}
				if (flag28)
				{
					_state = MonitorState.Phase3ReincarnatedFadeIn;
				}
				else
				{
					_state = MonitorState.Phase3PreFadeOutJudge;
				}
				break;
			}
			case MonitorState.Phase3ReincarnatedFadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase3.m._rebornStarUIInfo.gameObject.SetActive(true);
				_phase3.m._rebornStarUIInfo.Play("In", 0, 0f);
				for (int num68 = 0; num68 < _phase3.m._awakeInfo.Count; num68++)
				{
					if (_phase3.m._awakeInfo[num68]._reincarnated)
					{
						CharaParts component6 = _phase3.m._objListChara[num68].GetComponent<CharaParts>();
						component6.SetNextLevel(_phase3.m._awakeInfo[num68]._displayLevel);
						component6.SetLevel(_phase3.m._awakeInfo[num68]._displayLevel);
						if (_phase3.m._awakeInfo[num68]._preReincarnationNum != 0)
						{
							component6.PlayReincarnation(_phase3.m._awakeInfo[num68]._reincarnationNum);
						}
						else
						{
							component6.PlayReincarnationFirstTime(_phase3.m._awakeInfo[num68]._reincarnationNum);
						}
					}
				}
				ResetSkipStart();
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_RESULT_TENSEI, _monitorID);
				_state = MonitorState.Phase3ReincarnatedFadeInWait;
				_timer = 0;
				_sub_count = 0;
				_isBlockingSE = false;
				break;
			}
			case MonitorState.Phase3ReincarnatedFadeInWait:
				if (_phase3.m.IsEndAnim(_phase3.m._rebornStarUIInfo))
				{
					_phase3.m._rebornStarUIInfo.Play("Out", 0, 0f);
					_timer = 60;
					_state = MonitorState.Phase3ReincarnatedFadeOut;
					ResetSkipStart();
				}
				else
				{
					CheckReincarnationSkipStart();
				}
				break;
			case MonitorState.Phase3ReincarnatedFadeOut:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3ReincarnatedJudge;
				}
				break;
			case MonitorState.Phase3ReincarnatedJudge:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3PreFadeOutJudge;
				}
				break;
			case MonitorState.Phase3PreFadeOutJudge:
				if (_phase3.m._isAwakeInfo)
				{
					if (!Singleton<UserDataManager>.Instance.GetUserData(_monitorID).Detail.ContentBit.IsFlagOn(ContentBitID.FirstCharaAwake))
					{
						_isDispInfoWindow2 = true;
						_isCallVoice = false;
						_isInfoWindowVoice = false;
						_info_state = InfoWindowState.None;
						_info_timer = 0u;
						_state = MonitorState.Phase3PreFadeOutJudgeWait;
					}
					else
					{
						_state = MonitorState.Phase3PreFadeOut;
					}
				}
				else
				{
					_state = MonitorState.Phase3PreFadeOut;
				}
				break;
			case MonitorState.Phase3PreFadeOutJudgeWait:
				if (!_isDispInfoWindow2)
				{
					_state = MonitorState.Phase3PreFadeOut;
				}
				else if (_isInfoWindowVoice && !_isCallVoice)
				{
					_isCallVoice = true;
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000228, _monitorID);
				}
				break;
			case MonitorState.Phase3PreFadeOut:
				_state = MonitorState.Phase3FadeOut;
				_timer = 180;
				SkipStart();
				break;
			case MonitorState.Phase3FadeOut:
			{
				isSkipedTimerZero();
				if (_timer != 0)
				{
					break;
				}
				ResetSkipStart();
				_mapID = _userData.Detail.SelectMapID;
				int num = _userData.MapList.FindIndex((UserMapData m) => m.ID == _mapID);
				if (num < 0)
				{
					_userData.MapList.Add(_userMap);
					num = _userData.MapList.Count - 1;
				}
				if (_total >= _phase2.m._limitDistanceMax)
				{
					_total = _phase2.m._limitDistanceMax;
				}
				if (_userData.MapList[num].Distance != _total)
				{
					_userData.Detail.MapStock = 0;
				}
				_userData.MapList[num].Distance = _total;
				if (_phase2.m._toatalBonusCommonValue.end != 0)
				{
					_userData.Detail.MapStock = (int)_phase2.m._toatalBonusCommonValue.end;
					int num2 = 999000;
					if (_userData.Detail.MapStock > num2)
					{
						_userData.Detail.MapStock = num2;
					}
				}
				bool flag = false;
				if (!_mapData.IsInfinity)
				{
					if (_phase2.m._isReleasePinOver)
					{
						_userData.MapList[num].IsClear = true;
						flag = true;
					}
					if (_phase2.m._isEndPinClear)
					{
						_userData.MapList[num].IsComplete = true;
						flag = true;
					}
				}
				if (flag)
				{
					num = Singleton<MapMaster>.Instance.RefUserMapList[_monitorID].FindIndex((UserMapData m) => m.ID == _mapID);
					if (num >= 0)
					{
						Singleton<MapMaster>.Instance.RefUserMapList[_monitorID][num].Distance = _total;
					}
				}
				if (_phase2.m._isEndPinClear)
				{
					_userData.Activity.MapComplete(_mapID);
				}
				for (int num3 = _phase2.m._rainbowStart; num3 < _phase2.m._rainbowEnd; num3++)
				{
					if (num3 >= _listPinInfo.Count || !_phase2.m.IsGetPrize(_listPinInfo, num3, _total))
					{
						continue;
					}
					num = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, num3, true);
					MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(num);
					bool flag2 = _mapData.IsInfinity && _phase2.m._isInfinityAllGet;
					if (mapTreasureData != null && !flag2)
					{
						switch (mapTreasureData.TreasureType)
						{
						case MapTreasureType.Character:
							_userData.AddCollections(UserData.Collection.Chara, mapTreasureData.CharacterId.id);
							break;
						case MapTreasureType.MusicNew:
							_userData.AddUnlockMusic(UserData.MusicUnlock.Base, mapTreasureData.MusicId.id);
							break;
						case MapTreasureType.NamePlate:
							_userData.AddCollections(UserData.Collection.Plate, mapTreasureData.NamePlate.id, true);
							break;
						case MapTreasureType.Frame:
							_userData.AddCollections(UserData.Collection.Frame, mapTreasureData.Frame.id, true);
							break;
						case MapTreasureType.Title:
							_userData.AddCollections(UserData.Collection.Title, mapTreasureData.Title.id, true);
							break;
						case MapTreasureType.Icon:
							_userData.AddCollections(UserData.Collection.Icon, mapTreasureData.Icon.id, true);
							break;
						case MapTreasureType.Present:
							_userData.AddIntimateItem(1, true);
							break;
						}
					}
				}
				bool flag3 = false;
				int[] charaSlot = _userData.Detail.CharaSlot;
				int num4 = 1;
				int num5 = 1;
				float ticketLevelUpRate = _ticketLevelUpRate;
				bool isPlatinumPass = _phase3.m._isPlatinumPass;
				if (_cardPassType == Table.GoldPass)
				{
					num5 = 2;
				}
				if (GameManager.IsFreedomMode)
				{
					if (Singleton<MapMaster>.Instance.IsCallAwake != null && Singleton<MapMaster>.Instance.IsCallAwake[_monitorID])
					{
						num4 = (int)GameManager.GetMaxTrackCount();
						if (num4 >= 6)
						{
							num4 = 6;
						}
						flag3 = true;
					}
				}
				else if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
				{
					num4 = (int)(GameManager.GetMaxTrackCount() + GameManager.PlayedLongMusicNum);
					flag3 = true;
				}
				else
				{
					num4 = 1;
				}
				num4 *= num5;
				if (ticketLevelUpRate > 1f)
				{
					float num6 = (float)num4 * ticketLevelUpRate;
					int num7 = (int)num6;
					float num8 = num6 - (float)num7;
					num4 = num7;
					if (num8 >= 0.1f)
					{
						num4++;
					}
				}
				if (flag3)
				{
					for (int num9 = 0; num9 < charaSlot.Length; num9++)
					{
						if (charaSlot[num9] <= 0)
						{
							continue;
						}
						CharaData data2 = Singleton<DataManager>.Instance.GetChara(charaSlot[num9]);
						UserChara userChara = _userData.CharaList.Find((UserChara a2) => a2.ID == data2.GetID());
						int num10 = (int)userChara.Level;
						if (num10 >= _phase3.m._levelMax)
						{
							num10 = _phase3.m._levelMax;
						}
						int num11 = 0;
						uint num12 = (userChara.Level = (uint)(num10 + num4));
						num11 = (int)num12;
						uint num14 = userChara.ClacReincarnationLevel();
						if (num14 > userChara.Reincarnation)
						{
							num11 += (int)(num14 - userChara.Reincarnation);
						}
						if (num11 >= _phase3.m._levelMax)
						{
							num11 = _phase3.m._levelMax;
						}
						userChara.Level = (uint)num11;
						num = _userData.CharaList.FindIndex((UserChara a2) => a2.ID == data2.GetID());
						if (num >= 0)
						{
							_userData.CharaList[num].Level = (uint)num11;
							_userData.CharaList[num].DisplayLevel = _userData.CharaList[num].ClacDisplayLevel();
							_userData.CharaList[num].CalcLevelToAwake();
							if (!_phase3.m._awakeInfo[num9]._isAwakeOverCurrent && _phase3.m._awakeInfo[num9]._isAwakeOverTotal)
							{
								_userData.Activity.AwakeMaxChara(num);
							}
							else if (!_phase3.m._awakeInfo[num9]._isAwakeOverPervVerCurrent && _phase3.m._awakeInfo[num9]._isAwakeOverPervVerTotal)
							{
								_userData.Activity.AwakePreMaxChara(num);
							}
						}
					}
					if (Singleton<MapMaster>.Instance.IsCallAwake != null)
					{
						Singleton<MapMaster>.Instance.IsCallAwake[_monitorID] = true;
					}
				}
				_state = MonitorState.Phase3FadeOutWait;
				break;
			}
			case MonitorState.Phase3FadeOutWait:
				if (_timer == 0)
				{
					_phase2.m._Derakkuma2.SetActive(false);
					_phase3._party.gameObject.SetActive(false);
					_state = MonitorState.Finish;
				}
				break;
			case MonitorState.Finish:
				if (_timer == 0)
				{
					_state = MonitorState.End;
					_phase3._blur.GetComponent<CanvasGroup>().alpha = 0f;
					int siblingIndex = _buttonController.gameObject.transform.GetSiblingIndex();
					_buttonController.gameObject.transform.SetSiblingIndex(siblingIndex - 1);
				}
				break;
			case MonitorState.Phase3AwakeReached:
			case MonitorState.Phase3AwakeReachedWait:
			case MonitorState.Phase3NextAwake:
			case MonitorState.Phase3NextAwakeWait:
			case MonitorState.Phase3NextAwakeJudge:
			case MonitorState.Phase3AwakeInfoFadeOutWait:
				break;
				IL_6fc6:
				if (_phase2.m._prize != null)
				{
					_phase2.m._prize.Play("Out", 0, 0f);
				}
				_state = MonitorState.Phase2RainbowReachedGetPrizeFadeOut;
				_timer = 30;
				ResetSkipStart();
				break;
				IL_575e:
				CheckGetWindowSkipStart();
				break;
				IL_574e:
				_state = MonitorState.Phase2RainbowReachedOtomodachiFadeOut;
				_timer = 30;
				goto IL_575e;
			}
		}

		public bool IsEnd()
		{
			return _state == MonitorState.End;
		}

		public bool IsReleaseNewMap()
		{
			return _phase2.m._isEndPinClear;
		}

		public bool IsGetNewCharacter()
		{
			return _phase2.m._isGetNewCharacter;
		}
	}
}
