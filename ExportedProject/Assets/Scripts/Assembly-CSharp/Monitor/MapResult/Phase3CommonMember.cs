using System.Collections.Generic;
using System.Linq;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.MaiStudio.CardTypeName;
using Manager.UserDatas;
using Monitor.MapResult.Common;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor.MapResult
{
	public class Phase3CommonMember : CommonBase
	{
		public class AwakeInfo
		{
			public enum MonitorSubState
			{
				SubNone = 0,
				SubAddAwake = 1,
				SubAddAwakeWait = 2,
				SubAwakeReached = 3,
				SubAwakeReachedWait = 4,
				SubNextAwake = 5,
				SubNextAwakeWait = 6,
				SubNextAwakeJudge = 7,
				SubFinish = 8,
				SubEnd = 9
			}

			public List<CommonValue> _valueListLevel;

			public int _awakeID;

			public int _awakeStart;

			public int _awakeEnd;

			public bool _isAwake;

			public bool _reincarnated;

			public bool _isBlock;

			public bool _isEnd;

			public int _awakeCount;

			public int _currentLevel;

			public int _totalLevel;

			public int _displayLevel;

			public int _bonusMax;

			public uint _preReincarnationNum;

			public uint _reincarnationNum;

			public bool _isAwakeOverCurrent;

			public bool _isAwakeOverTotal;

			public bool _isAwakeOverPervVerCurrent;

			public bool _isAwakeOverPervVerTotal;

			public bool _isStayAwakeCenter;

			public bool _isLevelOverCurrent;

			public MonitorSubState _sub_state;

			public int _sub_timer;

			public AwakeInfo()
			{
				_valueListLevel = new List<CommonValue>();
				_awakeID = 0;
				_awakeStart = 0;
				_awakeEnd = 0;
				_isAwake = false;
				_reincarnated = false;
				_isBlock = false;
				_isEnd = false;
				_awakeCount = 0;
				_currentLevel = 0;
				_totalLevel = 0;
				_displayLevel = 0;
				_bonusMax = 0;
				_preReincarnationNum = 0u;
				_reincarnationNum = 0u;
				_isAwakeOverCurrent = false;
				_isAwakeOverTotal = false;
				_isAwakeOverPervVerCurrent = false;
				_isAwakeOverPervVerTotal = false;
				_isStayAwakeCenter = false;
				_isLevelOverCurrent = false;
				_sub_state = MonitorSubState.SubNone;
				_sub_timer = 0;
			}
		}

		private GameObject _prefabChara;

		private List<GameObject> _nullListChara = new List<GameObject>();

		public List<GameObject> _objListChara = new List<GameObject>();

		public List<CharaLevelNumber> _objListLevel = new List<CharaLevelNumber>();

		private GameObject _prefabLevelUpInfo;

		private GameObject _objLevelUpInfo;

		public Animator _levelUpInfo;

		private GameObject _prefabAwakeUIInfo;

		private GameObject _objAwakeUIInfo;

		public Animator _awakeUIInfo;

		private GameObject _prefabRebornStarUIInfo;

		private GameObject _objRebornStarUIInfo;

		public Animator _rebornStarUIInfo;

		private int[] awake_icon_index = new int[5] { 4, 1, 3, 0, 2 };

		private int[] awake_big_icon_index = new int[5] { 4, 1, 2, 0, 3 };

		private int[] awake_big_icon_index2 = new int[5] { 4, 1, 3, 0, 2 };

		public List<AwakeInfo> _awakeInfo = new List<AwakeInfo>();

		public int _charaEnd;

		public MapMoveDistanceInfo _charaAwakeWindowMeter;

		public int _levelMax = 999999;

		public int _levelMin = 1;

		public int _awakeLevelMax = 9999;

		public int _awakeLevelNormalMax = 999;

		public bool _isLevelUpVoice;

		public bool _isLevelUpSE;

		public bool _isPlatinumPass;

		public bool _isAwakeInfo;

		public uint _charaCount;

		public List<Animator> _animListLevelBonusIcon = new List<Animator>();

		public List<LevelBounusIconDispInfo> _dispInfo = new List<LevelBounusIconDispInfo>();

		public int _levelBonusIconDispCount;

		public int _levelBonusIconMax;

		public bool _isInActiveLevelBonus;

		public uint _nLevelBonusSECount;

		public void SetAwakeInfo(AssetManager manager, GameObject awake, List<UserChara> info, int chara_id, bool isAwakeEnd)
		{
			UserChara userChara = info[chara_id];
			if (!isAwakeEnd)
			{
				for (int i = 0; i < awake.transform.childCount; i++)
				{
					awake.transform.GetChild(i).gameObject.SetActive(false);
				}
				awake.gameObject.SetActive(true);
			}
			GameObject gameObject = awake.gameObject;
			Texture2D texture2D = null;
			GameObject gameObject2 = null;
			Sprite sprite = null;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			gameObject2 = gameObject.transform.GetChild(3).gameObject;
			MultiImage component = gameObject2.transform.GetChild(1).gameObject.GetComponent<MultiImage>();
			num3 = userChara.ID;
			texture2D = manager.GetCharacterTexture2D(num3);
			sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero, 100f, 0u, SpriteMeshType.FullRect);
			component.sprite = sprite;
			num = Singleton<DataManager>.Instance.GetChara(userChara.ID).color.id;
			Color24 colorDark = Singleton<DataManager>.Instance.GetMapColorData(num).ColorDark;
			Color color = new Color((float)(int)colorDark.R / 255f, (float)(int)colorDark.G / 255f, (float)(int)colorDark.B / 255f);
			component.color = color;
			if (!isAwakeEnd)
			{
				gameObject2.transform.GetChild(0).gameObject.SetActive(false);
				gameObject2.transform.GetChild(0).gameObject.SetActive(true);
			}
			GameObject gameObject3 = null;
			int num4 = 0;
			gameObject2 = gameObject.transform.GetChild(6).gameObject;
			GameObject gameObject4 = (gameObject3 = gameObject2.transform.GetChild(0).gameObject);
			num4 = GetAwakeIconIndex(0, true) + 1;
			gameObject2 = gameObject4.transform.GetChild(num4).gameObject;
			gameObject2.SetActive(true);
			if (!isAwakeEnd)
			{
				num2 = Singleton<DataManager>.Instance.GetChara(userChara.ID).genre.id;
				Image image = null;
				for (int j = 1; j < 6; j++)
				{
					gameObject2 = gameObject3.transform.GetChild(j).gameObject.transform.GetChild(0).gameObject;
					image = gameObject2.GetComponent<Image>();
					sprite = ((j != 5) ? AssetManager.Instance().GetMapBgSprite(num2, "UI_Chara_Star_S") : AssetManager.Instance().GetMapBgSprite(num2, "UI_Chara_Star"));
					if (sprite != null)
					{
						image.sprite = Object.Instantiate(sprite);
					}
				}
			}
			AwakeInfo awakeInfo = _awakeInfo[chara_id];
		}

		public void SetCharacterAwakeInfoOverTotal(GameObject img_star)
		{
			GameObject gameObject = null;
			int num = 0;
			Image image = null;
			Sprite sprite = null;
			num = GetAwakeIconIndex(0, false);
			img_star.SetActive(true);
			image = img_star.GetComponent<Image>();
			sprite = Resources.Load<Sprite>("Common/Sprites/CharacterColor/UI_CMN_Chara_star_big_MAX");
			if (sprite != null)
			{
				image.sprite = Object.Instantiate(sprite);
			}
			gameObject = img_star.transform.parent.parent.gameObject;
			for (int i = 1; i < 5; i++)
			{
				num = GetAwakeIconIndex(i, false);
				image = gameObject.transform.GetChild(num).gameObject.transform.GetChild(1).gameObject.GetComponent<Image>();
				sprite = Resources.Load<Sprite>("Common/Sprites/CharacterColor/UI_CMN_Chara_star_small_MAX");
				if (sprite != null)
				{
					image.sprite = Object.Instantiate(sprite);
				}
			}
		}

		public void UpdateCharacterAwakeInfo(GameObject awake, List<UserChara> info, int chara_id)
		{
			GameObject gameObject = null;
			UserChara userChara = info[chara_id];
			gameObject = awake.GetComponent<CharaParts>().GetAwakeIconControllerObj();
			GameObject gameObject2 = null;
			int num = 0;
			AwakeInfo awakeInfo = _awakeInfo[chara_id];
			int awakeEnd = awakeInfo._awakeEnd;
			awakeEnd--;
			if (awakeEnd < 0)
			{
				awakeEnd = 0;
			}
			if (awakeInfo._valueListLevel[awakeEnd].end >= 100f)
			{
				for (int i = 0; i <= awakeEnd + 1; i++)
				{
					num = GetAwakeIconIndex(i, false);
					gameObject.transform.GetChild(num).gameObject.SetActive(true);
				}
			}
			else
			{
				for (int j = 0; j < awakeEnd + 1; j++)
				{
					num = GetAwakeIconIndex(j, false);
					gameObject.transform.GetChild(num).gameObject.SetActive(true);
				}
			}
			num = GetAwakeIconIndex(0, false);
			GameObject gameObject3 = gameObject.transform.GetChild(num).gameObject;
			gameObject3.SetActive(true);
			gameObject2 = gameObject3.transform.GetChild(2).gameObject;
			gameObject2.SetActive(true);
			Image component = gameObject2.GetComponent<Image>();
			if (awakeInfo._valueListLevel[awakeEnd].end >= 100f)
			{
				component.fillAmount = 0f;
			}
			else
			{
				component.fillAmount = awakeInfo._valueListLevel[awakeEnd].end / 100f;
			}
			gameObject2 = gameObject3.transform.GetChild(3).gameObject;
			if (awakeInfo._isAwakeOverPervVerTotal || awakeInfo._isAwakeOverTotal)
			{
				gameObject2.SetActive(true);
				if (awakeInfo._isAwakeOverTotal)
				{
					SetCharacterAwakeInfoOverTotal(gameObject2);
				}
			}
			else
			{
				gameObject2.SetActive(false);
			}
		}

		public bool isExistAwakeIconIndex(int i, bool isBigIcon)
		{
			bool result = true;
			int num = 0;
			num = ((!isBigIcon) ? (awake_icon_index.Count() - 1) : (awake_big_icon_index.Count() - 1));
			if (i > num)
			{
				result = false;
			}
			if (num < 0)
			{
				result = false;
			}
			return result;
		}

		public int GetAwakeIconIndex(int i, bool isBigIcon)
		{
			int num = 0;
			num = ((!isBigIcon) ? (awake_icon_index.Count() - 1) : (awake_big_icon_index.Count() - 1));
			int num2 = i;
			if (i >= num)
			{
				num2 = num;
			}
			if (num <= 0)
			{
				num2 = 0;
			}
			if (isBigIcon)
			{
				return awake_big_icon_index[num2];
			}
			return awake_icon_index[num2];
		}

		public int GetAwakeIconIndex2(int i, bool isBigIcon)
		{
			int num = 0;
			num = ((!isBigIcon) ? (awake_icon_index.Count() - 1) : (awake_big_icon_index2.Count() - 1));
			int num2 = i;
			if (i >= num)
			{
				num2 = num;
			}
			if (num <= 0)
			{
				num2 = 0;
			}
			if (isBigIcon)
			{
				return awake_big_icon_index2[num2];
			}
			return awake_icon_index[num2];
		}

		public void Initialize(AssetManager manager, GameObject obj, List<UserChara> info, Table card_type, float ticket_rate)
		{
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			_prefabChara = Resources.Load<GameObject>("Process/CharacterSelect/Prefabs/UI_Character");
			for (int i = 0; i < obj.transform.childCount; i++)
			{
				gameObject = obj.transform.GetChild(i).gameObject.transform.GetChild(0).gameObject;
				gameObject2 = gameObject.transform.GetChild(1).gameObject;
				GameObject gameObject3 = new GameObject("EmptyChara");
				gameObject3.transform.SetParent(gameObject2.transform);
				gameObject3.transform.localPosition = Vector3.zero;
				gameObject3.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
				gameObject3.transform.localScale = Vector3.one;
				_nullListChara.Add(gameObject3);
				_objListChara.Add(Object.Instantiate(_prefabChara));
				_objListChara[i].transform.SetParent(_nullListChara[i].transform);
				_objListChara[i].transform.localPosition = _prefabChara.transform.localPosition;
				_objListChara[i].transform.localRotation = _prefabChara.transform.localRotation;
				_objListChara[i].transform.localScale = _prefabChara.transform.localScale;
				int childCount = _objListChara[i].transform.childCount;
				_objListChara[i].SetActive(false);
			}
			for (int j = 0; j < info.Count; j++)
			{
				Texture2D texture2D = null;
				Sprite sprite = null;
				int iD = info[j].ID;
				Singleton<DataManager>.Instance.GetChara(info[j].ID);
				texture2D = manager.GetCharacterTexture2D(iD);
				sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero, 100f, 0u, SpriteMeshType.FullRect);
				CharaParts component = _objListChara[j].GetComponent<CharaParts>();
				component.SetParts(sprite, 0f, (int)info[j].DisplayLevel, (int)info[j].Awakening, info[j].Reincarnation);
				GameObject gameObject4 = _objListChara[j].transform.GetChild(0).gameObject.transform.GetChild(1).gameObject;
				gameObject = gameObject4.transform.GetChild(1).gameObject;
				gameObject.GetComponent<MultiImage>().sprite = sprite;
				gameObject.gameObject.SetActive(false);
				gameObject = gameObject4.transform.GetChild(2).gameObject;
				gameObject.gameObject.SetActive(false);
				_objListChara[j].SetActive(true);
				CharaLevelNumber item = new CharaLevelNumber(component.GetOdoSpriteText());
				_objListLevel.Add(item);
			}
			int num = 1;
			int num2 = 1;
			_isPlatinumPass = false;
			LevelBounusIconDispInfo levelBounusIconDispInfo = new LevelBounusIconDispInfo();
			LevelBounusIconDispInfo levelBounusIconDispInfo2 = new LevelBounusIconDispInfo();
			LevelBounusIconDispInfo levelBounusIconDispInfo3 = new LevelBounusIconDispInfo();
			levelBounusIconDispInfo.bonusKind = LevelBounusIconDispInfo.BonusKind.BonusKindTrack;
			levelBounusIconDispInfo2.bonusKind = LevelBounusIconDispInfo.BonusKind.BonusKindPassGrade;
			levelBounusIconDispInfo3.bonusKind = LevelBounusIconDispInfo.BonusKind.BonusKindTicketGrade;
			if (card_type == Table.PlatinumPass)
			{
				_isPlatinumPass = true;
			}
			switch (card_type)
			{
			case Table.GoldPass:
				num2 = 2;
				levelBounusIconDispInfo2.point = 2u;
				break;
			case Table.FreedomPass:
				num2 = 1;
				levelBounusIconDispInfo2.point = 1u;
				break;
			}
			if (GameManager.IsFreedomMode)
			{
				num = (int)GameManager.GetMaxTrackCount();
				if (num >= 6)
				{
					num = 6;
				}
				levelBounusIconDispInfo.point = (uint)num;
				levelBounusIconDispInfo.total = levelBounusIconDispInfo.point;
			}
			else
			{
				if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
				{
					num = (int)(GameManager.GetMaxTrackCount() + GameManager.PlayedLongMusicNum);
				}
				levelBounusIconDispInfo.point = (uint)num;
				levelBounusIconDispInfo.total = levelBounusIconDispInfo.point;
			}
			num = (int)(levelBounusIconDispInfo2.total = (uint)(num * num2));
			if (ticket_rate > 1f)
			{
				float num3 = (float)num * ticket_rate;
				int num4 = (int)num3;
				float num5 = num3 - (float)num4;
				num = num4;
				if (num5 >= 0.1f)
				{
					num++;
				}
				levelBounusIconDispInfo3.point = (uint)(ticket_rate * 100f);
				levelBounusIconDispInfo3.total = (uint)num;
			}
			else
			{
				levelBounusIconDispInfo3.total = (uint)num;
			}
			_dispInfo.Add(levelBounusIconDispInfo);
			_dispInfo.Add(levelBounusIconDispInfo2);
			_dispInfo.Add(levelBounusIconDispInfo3);
			_charaCount = (uint)info.Count;
			for (int k = 0; k < info.Count; k++)
			{
				_objListLevel[k].SetNumber((int)info[k].DisplayLevel);
			}
			for (int l = 0; l < info.Count; l++)
			{
				AwakeInfo item2 = new AwakeInfo();
				_awakeInfo.Add(item2);
				AwakeInfo awakeInfo = _awakeInfo[l];
				UserChara userChara = info[l];
				UserChara userChara2 = new UserChara(info[l].ID, info[l].Count, info[l].DisplayLevel);
				Singleton<DataManager>.Instance.GetChara(userChara.ID);
				List<CharaAwakeData> list = Singleton<DataManager>.Instance.GetCharaAwakes().Select(delegate(KeyValuePair<int, CharaAwakeData> x)
				{
					KeyValuePair<int, CharaAwakeData> keyValuePair = x;
					return keyValuePair.Value;
				}).ToList();
				uint reincarnation = userChara.Reincarnation;
				int num6 = (int)userChara.Level;
				if (num6 >= _awakeLevelMax)
				{
					awakeInfo._isAwakeOverCurrent = true;
				}
				if (num6 >= _awakeLevelNormalMax)
				{
					awakeInfo._isAwakeOverPervVerCurrent = true;
				}
				if (num6 >= _levelMax)
				{
					awakeInfo._isLevelOverCurrent = true;
					num6 = _levelMax;
				}
				awakeInfo._currentLevel = num6;
				int num7 = 0;
				num7 = num6 + num;
				if (num7 >= _awakeLevelMax)
				{
					awakeInfo._isAwakeOverTotal = true;
				}
				if (num7 >= _awakeLevelNormalMax)
				{
					awakeInfo._isAwakeOverPervVerTotal = true;
				}
				if (num7 > _levelMax)
				{
					num7 = _levelMax;
				}
				awakeInfo._totalLevel = num7;
				userChara2.AddLevel((uint)(awakeInfo._totalLevel - awakeInfo._currentLevel));
				bool reincarnated = userChara.Reincarnation + userChara2.Reincarnation != 0;
				awakeInfo._bonusMax = (int)userChara2.GetMovementParam(true, false, false, reincarnated);
				awakeInfo._bonusMax *= 1000;
				awakeInfo._reincarnated = userChara.Reincarnation + userChara2.Reincarnation > reincarnation;
				awakeInfo._preReincarnationNum = reincarnation;
				awakeInfo._reincarnationNum = userChara.Reincarnation + userChara2.Reincarnation;
				awakeInfo._displayLevel = (int)userChara2.ClacDisplayLevel();
				int num8 = 0;
				foreach (var item5 in list.Select((CharaAwakeData value, int index3) => new
				{
					value = value,
					index = index3
				}))
				{
					int index = item5.index;
					if (num6 >= item5.value.awakeLevel)
					{
						num8 = item5.index + 1;
					}
					CommonValue item3 = new CommonValue();
					awakeInfo._valueListLevel.Add(item3);
					awakeInfo._valueListLevel[index].start = 0f;
					awakeInfo._valueListLevel[index].end = 100f;
					int num9 = 0;
					int num10 = 0;
					if (index > 0)
					{
						num9 = list[index - 1].awakeLevel;
					}
					num10 = list[index].awakeLevel;
					if ((float)(num10 - num9) != 0f)
					{
						awakeInfo._valueListLevel[index].diff = 100f / (float)(num10 - num9);
					}
				}
				int count = awakeInfo._valueListLevel.Count;
				CommonValue item4 = new CommonValue();
				awakeInfo._valueListLevel.Add(item4);
				awakeInfo._valueListLevel[count].start = 100f;
				awakeInfo._valueListLevel[count].end = 100f;
				awakeInfo._valueListLevel[count].diff = 0f;
				awakeInfo._awakeEnd = 0;
				foreach (var item6 in list.Select((CharaAwakeData value, int index3) => new
				{
					value = value,
					index = index3
				}))
				{
					int index2 = item6.index;
					if (num7 > item6.value.awakeLevel)
					{
						awakeInfo._awakeEnd = index2 + 1;
					}
				}
				if (awakeInfo._awakeEnd >= list.Count)
				{
					awakeInfo._isAwakeOverTotal = true;
					awakeInfo._awakeEnd = list.Count - 1;
					if (awakeInfo._awakeEnd < 0)
					{
						awakeInfo._awakeEnd = 0;
					}
				}
				int awakeEnd = awakeInfo._awakeEnd;
				int num11 = 0;
				int num12 = 0;
				if (list.Count > 0)
				{
					if (awakeEnd > 0)
					{
						num11 = list[awakeEnd - 1].awakeLevel;
					}
					num12 = (awakeInfo._isAwakeOverTotal ? list[list.Count - 1].awakeLevel : list[awakeEnd].awakeLevel);
				}
				if ((float)(num12 - num11) != 0f)
				{
					awakeInfo._valueListLevel[awakeEnd].end = (float)(num7 - num11) / (float)(num12 - num11) * 100f;
				}
				else
				{
					awakeInfo._valueListLevel[awakeEnd].end = 100f;
				}
				if (awakeInfo._valueListLevel[awakeEnd].end >= 100f)
				{
					awakeInfo._valueListLevel[awakeEnd].end = 100f;
				}
				awakeInfo._awakeEnd++;
				awakeInfo._awakeStart = num8;
				int num13 = num8;
				int num14 = 0;
				int num15 = 0;
				if (list.Count > 0)
				{
					if (num13 > 0)
					{
						num14 = list[num13 - 1].awakeLevel;
					}
					if (num13 >= list.Count)
					{
						awakeInfo._isAwakeOverCurrent = true;
					}
					num15 = (awakeInfo._isAwakeOverCurrent ? list[list.Count - 1].awakeLevel : list[num13].awakeLevel);
				}
				if ((float)(num15 - num14) != 0f)
				{
					awakeInfo._valueListLevel[num13].start = (float)(num6 - num14) / (float)(num15 - num14) * 100f;
				}
				else
				{
					awakeInfo._valueListLevel[num13].start = 100f;
				}
				if (awakeInfo._valueListLevel[num13].start >= 100f)
				{
					awakeInfo._valueListLevel[num13].start = 100f;
				}
				for (int num16 = 0; num16 < awakeInfo._valueListLevel.Count; num16++)
				{
					awakeInfo._valueListLevel[num16].current = awakeInfo._valueListLevel[num16].start;
				}
				awakeInfo._awakeID = awakeInfo._awakeStart;
			}
			for (int num17 = 0; num17 < info.Count; num17++)
			{
				AwakeInfo awakeInfo2 = _awakeInfo[num17];
				UserChara userChara3 = info[num17];
				gameObject = _objListChara[num17].GetComponent<CharaParts>().GetAwakeIconControllerObj();
				for (int num18 = 0; num18 < gameObject.transform.childCount; num18++)
				{
					gameObject.transform.GetChild(num18).gameObject.SetActive(false);
				}
				float start = awakeInfo2._valueListLevel[awakeInfo2._awakeStart].start;
				int awakeIconIndex = GetAwakeIconIndex(0, false);
				gameObject.transform.GetChild(awakeIconIndex).gameObject.transform.GetChild(2).transform.gameObject.GetComponent<Image>().fillAmount = start / 100f;
				if (awakeInfo2._isAwakeOverCurrent)
				{
					gameObject.transform.GetChild(awakeIconIndex).gameObject.transform.GetChild(3).transform.gameObject.SetActive(true);
				}
				else
				{
					gameObject.transform.GetChild(awakeIconIndex).gameObject.transform.GetChild(3).transform.gameObject.SetActive(false);
				}
				gameObject.transform.GetChild(awakeIconIndex).gameObject.SetActive(true);
				for (int num19 = 1; num19 < awakeInfo2._awakeStart + 1; num19++)
				{
					awakeIconIndex = GetAwakeIconIndex(num19, false);
					gameObject.transform.GetChild(awakeIconIndex).gameObject.SetActive(true);
				}
				awakeIconIndex = GetAwakeIconIndex(0, false);
				gameObject2 = gameObject.transform.GetChild(awakeIconIndex).GetChild(3).gameObject;
				if (awakeInfo2._isAwakeOverPervVerCurrent || awakeInfo2._isAwakeOverCurrent)
				{
					gameObject2.SetActive(true);
					if (awakeInfo2._isAwakeOverCurrent)
					{
						SetCharacterAwakeInfoOverTotal(gameObject2);
					}
				}
				else
				{
					gameObject2.SetActive(false);
				}
			}
			for (int num20 = 0; num20 < _awakeInfo.Count; num20++)
			{
				int awakeStart = _awakeInfo[num20]._awakeStart;
				int awakeEnd2 = _awakeInfo[num20]._awakeEnd;
				for (int num21 = awakeStart; num21 < awakeEnd2; num21++)
				{
					if (_awakeInfo[num20]._valueListLevel[num21].end >= 100f)
					{
						_awakeInfo[num20]._awakeCount++;
					}
				}
			}
			_isAwakeInfo = false;
			_levelBonusIconDispCount = 0;
			_levelBonusIconMax = 0;
			_isInActiveLevelBonus = false;
			_nLevelBonusSECount = 0u;
		}

		public void InitializeLevelUpInfo(GameObject obj, GameObject prefab)
		{
			_prefabLevelUpInfo = prefab;
			GameObject gameObject = new GameObject("Empty");
			gameObject.transform.SetParent(obj.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject.transform.localScale = Vector3.one;
			_objLevelUpInfo = Object.Instantiate(_prefabLevelUpInfo);
			_objLevelUpInfo.transform.SetParent(gameObject.transform);
			_objLevelUpInfo.transform.localPosition = _prefabLevelUpInfo.transform.localPosition;
			_objLevelUpInfo.transform.localRotation = _prefabLevelUpInfo.transform.localRotation;
			_objLevelUpInfo.transform.localScale = _prefabLevelUpInfo.transform.localScale;
			_levelUpInfo = _objLevelUpInfo.GetComponent<Animator>();
			_levelUpInfo.gameObject.SetActive(false);
		}

		public void InitializeAwakeInfo(GameObject obj, GameObject prefab)
		{
			_prefabAwakeUIInfo = prefab;
			GameObject gameObject = new GameObject("Empty");
			gameObject.transform.SetParent(obj.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject.transform.localScale = Vector3.one;
			_objAwakeUIInfo = Object.Instantiate(_prefabAwakeUIInfo);
			_objAwakeUIInfo.transform.SetParent(gameObject.transform);
			_objAwakeUIInfo.transform.localPosition = _prefabAwakeUIInfo.transform.localPosition;
			_objAwakeUIInfo.transform.localRotation = _prefabAwakeUIInfo.transform.localRotation;
			_objAwakeUIInfo.transform.localScale = _prefabAwakeUIInfo.transform.localScale;
			_awakeUIInfo = _objAwakeUIInfo.GetComponent<Animator>();
			_awakeUIInfo.gameObject.SetActive(false);
		}

		public void InitializeAwakeCharaDistance(CharaAwakeWindow charaAwakeWindow)
		{
			_charaAwakeWindowMeter = charaAwakeWindow.GetMeterObj();
			charaAwakeWindow.GetMessageObj().SetActive(false);
		}

		public void InitializeRebornStarInfo(GameObject obj, GameObject prefab)
		{
			_prefabRebornStarUIInfo = prefab;
			GameObject gameObject = new GameObject("Empty");
			gameObject.transform.SetParent(obj.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject.transform.localScale = Vector3.one;
			_objRebornStarUIInfo = Object.Instantiate(_prefabRebornStarUIInfo);
			_objRebornStarUIInfo.transform.SetParent(gameObject.transform);
			_objRebornStarUIInfo.transform.localPosition = _prefabRebornStarUIInfo.transform.localPosition;
			_objRebornStarUIInfo.transform.localRotation = _prefabRebornStarUIInfo.transform.localRotation;
			_objRebornStarUIInfo.transform.localScale = _prefabRebornStarUIInfo.transform.localScale;
			_rebornStarUIInfo = _objRebornStarUIInfo.GetComponent<Animator>();
			_rebornStarUIInfo.gameObject.SetActive(false);
		}
	}
}
