using System;
using System.Collections.Generic;
using System.Linq;
using CustomUI;
using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Monitor.MapResult.Common;
using Monitor.TicketSelect;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor.MapResult
{
	public class Phase2CommonMember : CommonBase
	{
		public List<Monitor.MapResult.Common.CommonValue> _valueListRainbow = new List<Monitor.MapResult.Common.CommonValue>();

		public List<CommonValueUint> _valueListRainbowUint = new List<CommonValueUint>();

		public List<uint> _valueListRainbowCountUpRate = new List<uint>();

		public List<int> _rainbowPinIcon = new List<int>();

		public int _rainbowID;

		public int _rainbowStart;

		public int _rainbowEnd;

		public int _rainbowReleasePin;

		public bool _isJustRainbow;

		public int _isJustNextRainbowID;

		public bool _rainbowChallengeStart;

		public bool _isChallenge;

		public bool _isCommonStart = true;

		public bool _isChallengeDifficultyOK;

		public int _challengeInfoType;

		public bool _isChallengeClear;

		public int _bonusIconDispCount;

		public int _bonusIconMax;

		public List<List<NumImage>> _listListBonusIconPoint = new List<List<NumImage>>();

		public PassBonusIconColor _passBonusIconColor = new PassBonusIconColor();

		public int _restPinMeterChildMax;

		public int _restPinMeterValue;

		public CommonValueUint _remainUntilPinCommonValue = new CommonValueUint();

		public int _totalMapRunMeterChildMax;

		public uint _totalMapRunMeterValue;

		public int _toatalBonusMeterChildMax;

		public uint _toatalBonusMeterValue;

		public CommonValueUint _toatalBonusCommonValue = new CommonValueUint();

		public CommonValueUint _stockBonusValue = new CommonValueUint();

		private GameObject _prefabPrize;

		public int _prizeMax;

		public int _prizeWindowType;

		public List<GameObject> _nullListPrize = new List<GameObject>();

		public List<GameObject> _objListPrize = new List<GameObject>();

		public Animator _prize;

		public Animator _lime;

		public Animator _lemon;

		public Animator _otohime;

		private GameObject _prefabChallengeInfo;

		public List<GameObject> _nullListChallengeInfo = new List<GameObject>();

		public List<GameObject> _objListChallengeInfo = new List<GameObject>();

		public Animator _challengeInfo;

		public List<BounusIconDispInfo> _dispInfo = new List<BounusIconDispInfo>();

		public Monitor.MapResult.Common.CommonValue _nearPinX = new Monitor.MapResult.Common.CommonValue();

		public Monitor.MapResult.Common.CommonValue _farPinX = new Monitor.MapResult.Common.CommonValue();

		public bool _isSetPosNearPin;

		public bool _isSetPosFarPin;

		public bool _isUpdateNearPin;

		public bool _isUpdateFarPin;

		private GameObject _prefabNearPin;

		private GameObject _prefabNearPinGhost;

		private GameObject _prefabNearPinHand;

		public GameObject _objNearPin;

		public GameObject _objNearPinGhost;

		public GameObject _objNearPinHand;

		public GameObject _objFarPin;

		public GameObject _objFarPinGhost;

		public GameObject _objFarPinHand;

		public float _scroll1;

		public float _scroll2;

		public float _scrollBase1;

		public float _scrollBase2;

		public Vector3[] _posBG_Base = new Vector3[4];

		public Vector3[] _posBG = new Vector3[4];

		public Vector2 _texSizeBG;

		public GameObject _Derakkuma2;

		public GameObject _DerakkumaFire;

		public GameObject _DerakkumaSmoke01;

		public GameObject _DerakkumaSmoke02;

		public GameObject _DerakkumaSmoke03;

		public GameObject _DerakkumaSmoke;

		public Monitor.MapResult.Common.CommonValue _DerakkumaPosX;

		public float _DerakkumaPosY;

		public int _RoadSpeedType;

		public List<int> _distanceBase = new List<int>();

		public List<uint> _distanceStart = new List<uint>();

		public List<uint> _distanceEnd = new List<uint>();

		public uint _paramTotalTime;

		public uint _paramMinWaitTime0;

		public uint _paramMinWaitTime1;

		public uint _paramMinWaitTime2;

		public uint _paramAddFrame;

		public uint _paramDispPercent;

		public float _paramRainbowMinDiff = 1E-08f;

		public float _paramNearPinStart = 500f;

		public float _paramNearPinReached = 70f;

		public float _paramNearPinUnreached = 150f;

		public bool _isReleasePinOver;

		public bool _isEndPinClear;

		public bool _isGetNewCharacter;

		public bool _isInfinityLimitOver;

		public bool _isInfinityLastPinOver;

		public bool _isInfinityAllGet;

		public uint _limitDistanceMax = 2147483647u;

		public uint _nextOtomodachiDistance;

		public int _nextOtomodachiInsertID = -1;

		public int _nextOtomodachiOriginalMapTresureID = -1;

		public bool _nextOtomodachiNothing;

		public List<int> _releaseIslandID = new List<int>();

		private GameObject _prefabNewIsland;

		public GameObject _objIsland;

		public List<Animator> _animAwakeStarRoot = new List<Animator>();

		public List<Animator> _animAwakeStar = new List<Animator>();

		public List<Animator> _animAwakeStarEffect = new List<Animator>();

		public List<Animator> _animAwakeStarSpark = new List<Animator>();

		public int _monitorID;

		public void InitializeNearPin(GameObject obj)
		{
			_prefabNearPin = Resources.Load<GameObject>("Process/MapResult/Prefabs/Pin_Parts/UI_Pin_Landmark_All");
			GameObject gameObject = new GameObject("EmptyPinParent");
			gameObject.transform.SetParent(obj.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject.transform.localScale = Vector3.one;
			float num = 0f;
			GameObject gameObject2 = new GameObject("EmptyPinChild");
			gameObject2.transform.SetParent(gameObject.transform);
			num = -1f * _prefabNearPin.transform.localPosition.y;
			num += -40f;
			gameObject2.transform.localPosition = new Vector3(0f, num, 0f);
			gameObject2.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject2.transform.localScale = Vector3.one;
			_objNearPin = UnityEngine.Object.Instantiate(_prefabNearPin);
			GameObject objNearPin = _objNearPin;
			objNearPin.transform.SetParent(gameObject2.transform);
			objNearPin.transform.localPosition = _prefabNearPin.transform.localPosition;
			objNearPin.transform.localRotation = _prefabNearPin.transform.localRotation;
			objNearPin.transform.localScale = _prefabNearPin.transform.localScale;
			_prefabNearPinGhost = Resources.Load<GameObject>("Process/MapResult/Prefabs/Pin_Parts/UI_Pin_Ghost");
			GameObject gameObject3 = new GameObject("EmptyGhostChild");
			gameObject3.transform.SetParent(gameObject.transform);
			gameObject3.transform.localPosition = new Vector3(0f, 0f, 0f);
			gameObject3.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject3.transform.localScale = Vector3.one;
			_objNearPinGhost = UnityEngine.Object.Instantiate(_prefabNearPinGhost);
			GameObject objNearPinGhost = _objNearPinGhost;
			objNearPinGhost.transform.SetParent(gameObject3.transform);
			objNearPinGhost.transform.localPosition = _prefabNearPinGhost.transform.localPosition;
			objNearPinGhost.transform.localRotation = _prefabNearPinGhost.transform.localRotation;
			objNearPinGhost.transform.localScale = _prefabNearPinGhost.transform.localScale;
			objNearPinGhost.transform.localPosition = new Vector3(0f, 70f, 0f);
			int index = 0;
			int index2 = 0;
			GameObject gameObject4 = objNearPinGhost.transform.GetChild(index).gameObject.transform.GetChild(index2).gameObject;
			_prefabNearPinHand = Resources.Load<GameObject>("Process/MapResult/Prefabs/UI_WalkFriend");
			_objNearPinHand = UnityEngine.Object.Instantiate(_prefabNearPinHand);
			GameObject objNearPinHand = _objNearPinHand;
			objNearPinHand.transform.SetParent(gameObject4.transform);
			objNearPinHand.transform.localPosition = _prefabNearPinHand.transform.localPosition;
			objNearPinHand.transform.localRotation = _prefabNearPinHand.transform.localRotation;
			objNearPinHand.transform.localScale = _prefabNearPinHand.transform.localScale;
			gameObject4.transform.localPosition = new Vector3(0f, -70f, 0f);
			objNearPin.SetActive(false);
			for (int i = 0; i < objNearPin.transform.childCount; i++)
			{
				objNearPin.transform.GetChild(i).transform.gameObject.SetActive(false);
			}
			objNearPinGhost.SetActive(false);
		}

		public void InitializeFarPin(GameObject obj)
		{
			_prefabNearPin = Resources.Load<GameObject>("Process/MapResult/Prefabs/Pin_Parts/UI_Pin_Landmark_All");
			GameObject gameObject = new GameObject("EmptyPinParent");
			gameObject.transform.SetParent(obj.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject.transform.localScale = Vector3.one;
			float num = 0f;
			GameObject gameObject2 = new GameObject("EmptyPinChild");
			gameObject2.transform.SetParent(gameObject.transform);
			num = -1f * _prefabNearPin.transform.localPosition.y;
			num += -40f;
			gameObject2.transform.localPosition = new Vector3(0f, num, 0f);
			gameObject2.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject2.transform.localScale = Vector3.one;
			_objFarPin = UnityEngine.Object.Instantiate(_prefabNearPin);
			GameObject objFarPin = _objFarPin;
			objFarPin.transform.SetParent(gameObject2.transform);
			objFarPin.transform.localPosition = _prefabNearPin.transform.localPosition;
			objFarPin.transform.localRotation = _prefabNearPin.transform.localRotation;
			objFarPin.transform.localScale = _prefabNearPin.transform.localScale;
			_prefabNearPinGhost = Resources.Load<GameObject>("Process/MapResult/Prefabs/Pin_Parts/UI_Pin_Ghost");
			GameObject gameObject3 = new GameObject("EmptyGhostChild");
			gameObject3.transform.SetParent(gameObject.transform);
			gameObject3.transform.localPosition = new Vector3(0f, 0f, 0f);
			gameObject3.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject3.transform.localScale = Vector3.one;
			_objFarPinGhost = UnityEngine.Object.Instantiate(_prefabNearPinGhost);
			GameObject objFarPinGhost = _objFarPinGhost;
			objFarPinGhost.transform.SetParent(gameObject3.transform);
			objFarPinGhost.transform.localPosition = _prefabNearPinGhost.transform.localPosition;
			objFarPinGhost.transform.localRotation = _prefabNearPinGhost.transform.localRotation;
			objFarPinGhost.transform.localScale = _prefabNearPinGhost.transform.localScale;
			objFarPinGhost.transform.localPosition = new Vector3(0f, 70f, 0f);
			int index = 0;
			int index2 = 0;
			GameObject gameObject4 = objFarPinGhost.transform.GetChild(index).gameObject.transform.GetChild(index2).gameObject;
			_prefabNearPinHand = Resources.Load<GameObject>("Process/MapResult/Prefabs/UI_WalkFriend");
			_objFarPinHand = UnityEngine.Object.Instantiate(_prefabNearPinHand);
			GameObject objFarPinHand = _objFarPinHand;
			objFarPinHand.transform.SetParent(gameObject4.transform);
			objFarPinHand.transform.localPosition = _prefabNearPinHand.transform.localPosition;
			objFarPinHand.transform.localRotation = _prefabNearPinHand.transform.localRotation;
			objFarPinHand.transform.localScale = _prefabNearPinHand.transform.localScale;
			gameObject4.transform.localPosition = new Vector3(0f, -70f, 0f);
			objFarPin.SetActive(false);
			for (int i = 0; i < objFarPin.transform.childCount; i++)
			{
				objFarPin.transform.GetChild(i).transform.gameObject.SetActive(false);
			}
			objFarPinGhost.SetActive(false);
		}

		public void InitializeDistanceInfo(GameObject obj, bool isEndless)
		{
			int num = 0;
			int num2 = 0;
			num = 2;
			MultipleImage component = obj.transform.GetChild(num).gameObject.transform.GetChild(1).gameObject.GetComponent<MultipleImage>();
			num2 = 0;
			if (isEndless)
			{
				num2 = 1;
			}
			component.ChangeSprite(num2);
		}

		public void InitializeRoad(int mapID, GameObject obj, float diff1, float diff2)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			num = 1;
			GameObject gameObject = obj.transform.GetChild(num).gameObject;
			Image image = null;
			Transform transform = null;
			Sprite sprite = null;
			num2 = 0;
			GameObject gameObject2 = gameObject.transform.GetChild(num2).gameObject;
			num3 = 0;
			image = gameObject2.transform.GetChild(num3).gameObject.GetComponent<Image>();
			_texSizeBG = image.rectTransform.sizeDelta;
			num3 = 1;
			num4 = 0;
			transform = gameObject2.transform.GetChild(num3).gameObject.transform;
			_posBG_Base[num4] = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z);
			image = transform.GetComponent<Image>();
			sprite = AssetManager.Instance().GetMapBgSprite(mapID, "UI_RunBG_01");
			image.sprite = UnityEngine.Object.Instantiate(sprite);
			num3 = 0;
			num4 = 1;
			transform = gameObject2.transform.GetChild(num3).gameObject.transform;
			_posBG_Base[num4] = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z);
			image = transform.GetComponent<Image>();
			sprite = AssetManager.Instance().GetMapBgSprite(mapID, "UI_RunBG_01");
			image.sprite = UnityEngine.Object.Instantiate(sprite);
			num2 = 1;
			GameObject gameObject3 = gameObject.transform.GetChild(num2).gameObject;
			num3 = 0;
			num4 = 2;
			transform = gameObject3.transform.GetChild(num3).gameObject.transform;
			_posBG_Base[num4] = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z);
			image = transform.GetComponent<Image>();
			sprite = AssetManager.Instance().GetMapBgSprite(mapID, "UI_RunBG_02");
			image.sprite = UnityEngine.Object.Instantiate(sprite);
			num3 = 1;
			num4 = 3;
			transform = gameObject3.transform.GetChild(num3).gameObject.transform;
			_posBG_Base[num4] = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z);
			image = transform.GetComponent<Image>();
			sprite = AssetManager.Instance().GetMapBgSprite(mapID, "UI_RunBG_02");
			image.sprite = UnityEngine.Object.Instantiate(sprite);
			_scrollBase1 = diff1;
			_scrollBase2 = diff2;
			_scroll1 = 0f;
			_scroll2 = 0f;
		}

		public void ScrollRoad(GameObject obj)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			num = 1;
			GameObject gameObject = obj.transform.GetChild(num).gameObject;
			float[] array = new float[4];
			for (int i = 0; i < 2; i++)
			{
				array[i] = _posBG_Base[i].x - 1f * _scroll1;
			}
			for (int j = 2; j < 4; j++)
			{
				array[j] = _posBG_Base[j].x - 1f * _scroll2;
			}
			num2 = 0;
			GameObject gameObject2 = gameObject.transform.GetChild(num2).gameObject;
			num3 = 1;
			Image component = gameObject2.transform.GetChild(num3).gameObject.GetComponent<Image>();
			num4 = 0;
			component.transform.localPosition = new Vector3(array[num4], _posBG_Base[num4].y, 0f);
			num3 = 0;
			Image component2 = gameObject2.transform.GetChild(num3).gameObject.GetComponent<Image>();
			num4 = 1;
			component2.transform.localPosition = new Vector3(array[num4], _posBG_Base[num4].y, 0f);
			num2 = 1;
			GameObject gameObject3 = gameObject.transform.GetChild(num2).gameObject;
			num3 = 0;
			Image component3 = gameObject3.transform.GetChild(num3).gameObject.GetComponent<Image>();
			num4 = 2;
			component3.transform.localPosition = new Vector3(array[num4], _posBG_Base[num4].y, 0f);
			num3 = 1;
			Image component4 = gameObject3.transform.GetChild(num3).gameObject.GetComponent<Image>();
			num4 = 3;
			component4.transform.localPosition = new Vector3(array[num4], _posBG_Base[num4].y, 0f);
			_scroll1 += _scrollBase1;
			_scroll2 += _scrollBase2;
			if (_scroll1 >= _texSizeBG.x)
			{
				_scroll1 -= _texSizeBG.x;
			}
			if (_scroll2 >= _texSizeBG.x)
			{
				_scroll2 -= _texSizeBG.x;
			}
		}

		public void InitializeRainbow(AssetManager manager, List<MapTreasurePinData> list, uint current, uint total, bool isEndless)
		{
			_paramTotalTime = 120u;
			_paramMinWaitTime0 = 60u;
			_paramMinWaitTime1 = 45u;
			_paramMinWaitTime2 = 30u;
			_paramAddFrame = 12u;
			_paramDispPercent = 80u;
			_paramRainbowMinDiff = 1E-08f;
			_paramNearPinStart = 500f;
			_paramNearPinReached = 70f;
			_paramNearPinUnreached = 150f;
			int num = 0;
			List<MapTreasureType> list2 = new List<MapTreasureType>();
			int num2 = 0;
			foreach (MapTreasurePinData item4 in list)
			{
				num = item4.TreasureId.id;
				if (Singleton<DataManager>.Instance.GetMapTreasureData(num) == null)
				{
					list2.Add((MapTreasureType)(-1));
				}
				else
				{
					list2.Add(Singleton<DataManager>.Instance.GetMapTreasureData(num).TreasureType);
				}
				num2++;
			}
			List<uint> list3 = new List<uint>();
			List<uint> list4 = new List<uint>();
			if (list[0].Distance == 0)
			{
				list4.Add((uint)list[0].Distance);
			}
			else
			{
				list4.Add(0u);
			}
			foreach (var item5 in list.Select((MapTreasurePinData value5, int index8) => new
			{
				value = value5,
				index = index8
			}))
			{
				int index = item5.index;
				uint distance = (uint)item5.value.Distance;
				distance = GetArrangedDistance(distance, index);
				list3.Add(distance);
				list4.Add(distance);
				_rainbowPinIcon.Add(index);
			}
			List<uint> list5 = null;
			List<int> list6 = null;
			list5 = list3;
			uint value = list5[0];
			list5.Reverse();
			uint value2 = list5[0];
			for (int num3 = 0; num3 < list3.Count; num3++)
			{
				if (list5[num3] == 0)
				{
					list5[num3] = value2;
				}
				else
				{
					value2 = list5[num3];
				}
			}
			list5.Reverse();
			list5[0] = value;
			list5 = list4;
			value2 = list5[1];
			for (int num4 = 1; num4 < list5.Count; num4++)
			{
				if (list5[num4] == 0)
				{
					list5[num4] = value2;
				}
				else
				{
					value2 = list5[num4];
				}
			}
			list6 = _rainbowPinIcon;
			int value3 = list6[0];
			list6.Reverse();
			int value4 = list6[0];
			for (int num5 = 0; num5 < list3.Count; num5++)
			{
				if (list6[num5] == -1)
				{
					list6[num5] = value4;
				}
				else
				{
					value4 = list6[num5];
				}
			}
			list6.Reverse();
			list6[0] = value3;
			list5 = null;
			list6 = null;
			value2 = 0u;
			value4 = 0;
			for (int num6 = 0; num6 < list3.Count; num6++)
			{
				int item = (int)(list3[num6] - list4[num6]);
				_distanceBase.Add(item);
			}
			for (int num7 = 0; num7 < list3.Count; num7++)
			{
				_distanceStart.Add(list4[num7]);
				_distanceEnd.Add(list3[num7]);
			}
			uint num8 = total - current;
			uint num9 = num8 / (_paramTotalTime - 1);
			uint num10 = num9;
			foreach (var item6 in list.Select((MapTreasurePinData value5, int index8) => new
			{
				value = value5,
				index = index8
			}))
			{
				int index2 = item6.index;
				uint distance2 = (uint)item6.value.Distance;
				Monitor.MapResult.Common.CommonValue item2 = new Monitor.MapResult.Common.CommonValue();
				_valueListRainbow.Add(item2);
				_valueListRainbow[index2].start = 0f;
				_valueListRainbow[index2].end = 100f;
				CommonValueUint item3 = new CommonValueUint();
				_valueListRainbowUint.Add(item3);
				_valueListRainbowUint[index2].start = 0u;
				_valueListRainbowUint[index2].end = (uint)_distanceBase[index2];
				distance2 = GetArrangedDistance(distance2, index2);
				_valueListRainbowCountUpRate.Add(0u);
				uint num11 = 0u;
				num11 = list4[index2];
				uint num12 = list3[index2];
				uint num13 = distance2 - num11;
				uint num14 = num12 - num11;
				float num15 = num13;
				float num16 = num14;
				_valueListRainbow[index2].diff = 100f / (float)_paramTotalTime;
				if (list2[index2] == MapTreasureType.Otomodachi && num16 != 0f)
				{
					_valueListRainbow[index2].end = num15 / num16 * 100f;
					_valueListRainbowUint[index2].end = num13;
				}
			}
			foreach (var item7 in list.Select((MapTreasurePinData value5, int index8) => new
			{
				value = value5,
				index = index8
			}))
			{
				int index3 = item7.index;
				if (list2[index3] == MapTreasureType.Otomodachi && index3 != 0)
				{
					if (_nextOtomodachiInsertID != -1 && index3 == _nextOtomodachiInsertID && index3 == list.Count - 1)
					{
						_valueListRainbow[index3].start = 0f;
						_valueListRainbowUint[index3].start = 0u;
					}
					else if (index3 < list2.Count)
					{
						_valueListRainbow[index3 + 1].start = _valueListRainbow[index3].end;
						_valueListRainbowUint[index3 + 1].start = _valueListRainbowUint[index3].end;
					}
				}
			}
			_isSetPosNearPin = false;
			_isSetPosFarPin = false;
			_isUpdateNearPin = false;
			_isUpdateFarPin = false;
			_rainbowEnd = 0;
			foreach (var item8 in list.Select((MapTreasurePinData value5, int index8) => new
			{
				value = value5,
				index = index8
			}))
			{
				int index4 = item8.index;
				uint distance3 = (uint)item8.value.Distance;
				distance3 = GetArrangedDistance(distance3, index4);
				if (total > distance3)
				{
					_rainbowEnd = index4 + 1;
				}
			}
			num = _rainbowEnd;
			uint num17 = 0u;
			bool flag = false;
			if (num >= list3.Count && list3.Count > 0 && total >= list3[list3.Count - 1])
			{
				flag = true;
			}
			if (flag)
			{
				_valueListRainbow[list3.Count - 1].end = 100f;
				_valueListRainbowUint[list3.Count - 1].end = (uint)_distanceBase[list3.Count - 1];
			}
			else
			{
				num17 = list4[num];
				uint num18 = list3[num];
				uint num19 = total - num17;
				uint num20 = num18 - num17;
				float num21 = num19;
				float num22 = num20;
				if (num22 != 0f)
				{
					_valueListRainbow[num].end = num21 / num22 * 100f;
					if (num21 == num22 && num19 != num20)
					{
						_valueListRainbow[num].end = 99.9f;
					}
					_valueListRainbowUint[num].end = num19;
				}
			}
			_rainbowEnd++;
			_rainbowChallengeStart = false;
			_isChallenge = false;
			_isCommonStart = true;
			_isChallengeDifficultyOK = false;
			_isChallengeClear = false;
			_rainbowStart = 0;
			foreach (var item9 in list.Select((MapTreasurePinData value5, int index8) => new
			{
				value = value5,
				index = index8
			}))
			{
				int index5 = item9.index;
				uint distance4 = (uint)item9.value.Distance;
				distance4 = GetArrangedDistance(distance4, index5);
				if (current == 0 && distance4 == 0)
				{
					_rainbowStart = 0;
				}
				else
				{
					if (current < distance4)
					{
						continue;
					}
					bool flag2 = true;
					if (current == distance4)
					{
						MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(item9.value.TreasureId.id);
						if (mapTreasureData != null && (mapTreasureData.TreasureType == MapTreasureType.MapTaskMusic || mapTreasureData.TreasureType == MapTreasureType.Challenge) && !GameManager.PlayResultParams[_monitorID].GetIsClearChallengeMusic())
						{
							_rainbowChallengeStart = true;
							_rainbowStart = index5 + 1;
							_rainbowStart = index5;
							flag2 = false;
						}
					}
					if (flag2)
					{
						_rainbowStart = index5 + 1;
					}
				}
			}
			if (_rainbowStart == 0)
			{
				_rainbowStart++;
			}
			num = _rainbowStart;
			uint num23 = 0u;
			bool flag3 = false;
			if (num >= list3.Count && list3.Count > 0 && current >= list3[list3.Count - 1])
			{
				flag3 = true;
				_isInfinityLastPinOver = true;
			}
			if (flag3)
			{
				_valueListRainbow[list3.Count - 1].start = 100f;
				_valueListRainbowUint[list3.Count - 1].start = (uint)_distanceBase[list3.Count - 1];
			}
			else
			{
				num23 = list4[num];
				uint num24 = list3[num];
				uint num25 = current - num23;
				uint num26 = num24 - num23;
				float num27 = num25;
				float num28 = num26;
				if (num28 != 0f)
				{
					_valueListRainbow[num].start = num27 / num28 * 100f;
					if (num27 == num28 && num25 != num26)
					{
						_valueListRainbow[num].start = 99.9f;
					}
					_valueListRainbowUint[num].start = num25;
				}
			}
			for (int num29 = 0; num29 < _valueListRainbow.Count; num29++)
			{
				_valueListRainbow[num29].current = _valueListRainbow[num29].start;
				_valueListRainbowUint[num29].current = _valueListRainbowUint[num29].start;
			}
			foreach (var item10 in list.Select((MapTreasurePinData value5, int index8) => new
			{
				value = value5,
				index = index8
			}))
			{
				int index6 = item10.index;
				float num30 = _valueListRainbow[index6].end - _valueListRainbow[index6].start;
				uint num31 = 0u;
				num31 = list4[index6];
				num8 = list3[index6] - num31;
				float num32 = (float)num8 * (num30 / 100f);
				float num33 = 1f;
				if (num9 == 0)
				{
					num9 = 1u;
				}
				num33 = ((num32 != 0f) ? (num32 / (float)num9) : 1f);
				uint num34 = 0u;
				num34 = _paramMinWaitTime2;
				if (num30 >= 30f)
				{
					num34 = _paramMinWaitTime1;
				}
				if (num30 >= 60f)
				{
					num34 = _paramMinWaitTime0;
				}
				if (num33 < (float)num34)
				{
					num10 = num8 / num34;
					if (num10 == 0)
					{
						num10 = 1u;
					}
					num33 = ((num32 != 0f) ? (num32 / (float)num10) : ((float)num34));
					if (num33 < (float)num34)
					{
						num33 = num34;
					}
				}
				else if (index6 >= _rainbowStart && num33 > (float)num34)
				{
					num33 = num34;
				}
				uint num35 = 0u;
				num35 = (uint)item10.value.Distance;
				num35 = GetArrangedDistance(num35, index6);
				if (total >= num35 && num33 < (float)num34)
				{
					num33 = num34;
				}
				_valueListRainbow[index6].diff = 100f / num33;
				uint num36 = _valueListRainbowUint[index6].end - _valueListRainbowUint[index6].start;
				uint num37 = 0u;
				_valueListRainbowUint[index6].diff = num36 / (uint)num33;
				if (_valueListRainbowUint[index6].diff == 0)
				{
					_valueListRainbowUint[index6].diff = 1u;
					if (num36 != 0 && num36 < (uint)num33)
					{
						num37 = (uint)num33 / num36;
						if (num37 * num36 < (uint)num33)
						{
							num37++;
						}
						_valueListRainbowCountUpRate[index6] = num37;
					}
				}
				_valueListRainbow[index6].diff = num30 / num33;
				if (_valueListRainbow[index6].diff <= _paramRainbowMinDiff)
				{
					_valueListRainbow[index6].diff = _paramRainbowMinDiff;
				}
			}
			_rainbowID = _rainbowStart;
			_isInfinityAllGet = false;
			if (_rainbowID >= _valueListRainbow.Count)
			{
				_rainbowID = _valueListRainbow.Count - 1;
				_rainbowStart = _rainbowID;
				_rainbowEnd = _rainbowID + 1;
				_isInfinityAllGet = true;
			}
			_rainbowReleasePin = list.FindIndex((MapTreasurePinData data) => data.Flag == MapTreasureFlag.ReleaseFlag);
			_isJustRainbow = false;
			_isJustNextRainbowID = -1;
			if (isEndless)
			{
				return;
			}
			foreach (var item11 in list3.Select((uint value5, int index8) => new
			{
				value = value5,
				index = index8
			}))
			{
				int index7 = item11.index;
				if (item11.value != 0 && item11.value == total && index7 < list3.Count - 1)
				{
					_isJustRainbow = true;
					_isJustNextRainbowID = index7 + 1;
					break;
				}
			}
		}

		public void SetBonusIcon(AssetManager manager, BonusWindow bonusWindow, List<List<NumImage>> _listList, UserChara leaderChara)
		{
			bonusWindow.GetBonusPartsCount();
			for (int i = 0; i < 5; i++)
			{
				bonusWindow.SetActiveBonusObjectChild(false, i);
				bonusWindow.InitializeBonusObjectChild(_monitorID, i);
				bonusWindow.SetActiveBonusObject(true, i);
				bonusWindow.SetActiveEffect(false, i);
				NumImage numImage = null;
				List<NumImage> list = new List<NumImage>();
				int numBonusObjIndex = 0;
				numImage = bonusWindow.GetNumBonusObject(i, numBonusObjIndex);
				list.Add(numImage);
				numBonusObjIndex = 1;
				numImage = bonusWindow.GetNumBonusObject(i, numBonusObjIndex);
				list.Add(numImage);
				numBonusObjIndex = 2;
				numImage = bonusWindow.GetNumBonusObject(i, numBonusObjIndex);
				list.Add(numImage);
				_listList.Add(list);
			}
			for (int j = 0; j < 5; j++)
			{
				int iD = _dispInfo[j].ID;
				Texture2D texture2D = null;
				Sprite sprite = null;
				switch (_dispInfo[j].bonusKind)
				{
				case BounusIconDispInfo.BonusKind.BonusKindChara:
				{
					BonusCharaObject obj2 = (BonusCharaObject)bonusWindow.GetBonusObject(j, 0);
					obj2.SetBGImage((int)leaderChara.Awakening);
					int mapId = 1;
					sprite = AssetManager.Instance().GetMapBgSprite(mapId, "UI_Chara_Base_S");
					obj2.SetCharaBaseImage(sprite);
					texture2D = manager.GetCharacterTexture2D(iD);
					sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero, 100f, 0u, SpriteMeshType.FullRect);
					obj2.SetCharaImage(sprite);
					obj2.SetFrameImage((int)leaderChara.Awakening);
					break;
				}
				case BounusIconDispInfo.BonusKind.BonusKindCleaRank:
				{
					BonusMedalObject bonusMedalObject = (BonusMedalObject)bonusWindow.GetBonusObject(j, 1);
					string text2 = "UI_CHR_PlayBonus_Sync";
					switch ((BounusIconDispInfo.RankKind)iD)
					{
					case BounusIconDispInfo.RankKind.RankKindNone:
						text2 = "UI_CHR_PlayBonus_FC";
						break;
					case BounusIconDispInfo.RankKind.RankKindFullSyncDX:
						text2 = "UI_CHR_PlayBonus_FSD";
						break;
					case BounusIconDispInfo.RankKind.RankKindFullSyncDXPlus:
						text2 = "UI_CHR_PlayBonus_FSDp";
						break;
					case BounusIconDispInfo.RankKind.RankKindFullSync:
						text2 = "UI_CHR_PlayBonus_FS";
						break;
					case BounusIconDispInfo.RankKind.RankKindFullSyncPlus:
						text2 = "UI_CHR_PlayBonus_FSp";
						break;
					case BounusIconDispInfo.RankKind.RankKindFullCombo:
						text2 = "UI_CHR_PlayBonus_FC";
						break;
					case BounusIconDispInfo.RankKind.RankKindFullComboPlus:
						text2 = "UI_CHR_PlayBonus_FCp";
						break;
					case BounusIconDispInfo.RankKind.RankKindAllPerfect:
						text2 = "UI_CHR_PlayBonus_AP";
						break;
					case BounusIconDispInfo.RankKind.RankKindAllPerfectPlus:
						text2 = "UI_CHR_PlayBonus_APp";
						break;
					case BounusIconDispInfo.RankKind.RankKindSyncPlay:
						text2 = "UI_CHR_PlayBonus_Sync";
						break;
					case BounusIconDispInfo.RankKind.RankKindTrialPlay:
						text2 = "UI_CHR_PlayBonus_Invite";
						break;
					}
					texture2D = Resources.Load<Sprite>("Process/MapResult/Sprites/Bonus/PlayBonus/" + text2).texture;
					sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
					bonusMedalObject.SetMedalImage(sprite);
					break;
				}
				case BounusIconDispInfo.BonusKind.BonusKindTicketGrade:
				{
					BonusTicketObject obj = (BonusTicketObject)bonusWindow.GetBonusObject(j, 4);
					bool flag = false;
					TicketData ticketData = null;
					string text = "UI_CMN_Tix_Icon_NoTicket_S";
					if ((uint)(iD - -1) <= 1u)
					{
						flag = true;
					}
					if (!flag)
					{
						ticketData = Singleton<DataManager>.Instance.GetTicket(iD);
						if (ticketData != null)
						{
							int num = (int)TicketSelectMonitor.ConvertTicketKind(ticketData);
							if ((uint)(num - -1) > 1u && (uint)(num - 1) <= 5u)
							{
								text = ticketData.filename + "_S";
							}
						}
					}
					texture2D = Resources.Load<Sprite>("Common/Sprites/Ticket/" + text).texture;
					sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
					obj.SetTicketImage(sprite);
					break;
				}
				case BounusIconDispInfo.BonusKind.BonusKindTrackNum:
					((BonusTrackObject)bonusWindow.GetBonusObject(j, 3)).SetTextNumTrack(iD.ToString());
					break;
				}
			}
		}

		public string GetWindowPrefabName(int type)
		{
			string result = "";
			switch (type)
			{
			case 0:
				result = "UI_CharaAwakeWindow";
				break;
			case 1:
				result = "UI_CharaWindow";
				break;
			case 2:
				result = "UI_ClearWindow";
				break;
			case 3:
			case 4:
			case 9:
				result = "UI_CollectionWindow";
				break;
			case 5:
				result = "UI_IslandWindow";
				break;
			case 6:
				result = "UI_MusicWindow";
				break;
			case 7:
				result = "UI_UnlockMusicWindow";
				break;
			case 8:
				result = "UI_UnlockMusicWindow_PFC";
				break;
			}
			return result;
		}

		public void InitializePrize(GameObject parent, List<Animator> _root, List<Animator> _star, List<Animator> _star_eff, List<Animator> _star_spark)
		{
			string text = "";
			for (int i = 0; i < 10; i++)
			{
				text = GetWindowPrefabName(i);
				_prefabPrize = Resources.Load<GameObject>("Common/Prefabs/GetWindow/" + text);
				SetEmptyWithPrefab(parent.transform, _nullListPrize, _objListPrize, _prefabPrize);
				SetActiveChildren(_objListPrize[i], false);
				if (i == 0)
				{
					GameObject gameObject = null;
					GameObject gameObject2 = null;
					GameObject gameObject3 = null;
					gameObject2 = _objListPrize[i].transform.GetChild(6).gameObject;
					gameObject3 = Resources.Load<GameObject>("Common/Prefabs/UI_CMN_CharaStar");
					gameObject = UnityEngine.Object.Instantiate(gameObject3);
					gameObject.transform.SetParent(gameObject2.transform);
					_root.Add(gameObject.GetComponent<Animator>());
					_root[0].gameObject.transform.localPosition = Vector3.zero;
					for (int j = 1; j <= 5; j++)
					{
						_star.Add(gameObject.transform.GetChild(j).gameObject.GetComponent<Animator>());
					}
					gameObject2 = gameObject2.transform.GetChild(0).gameObject.transform.GetChild(6).gameObject;
					gameObject3 = Resources.Load<GameObject>("Common/Prefabs/EFF_CharaStar_GetStar");
					for (int k = 0; k < gameObject2.transform.childCount; k++)
					{
						gameObject = UnityEngine.Object.Instantiate(gameObject3);
						gameObject.transform.SetParent(gameObject2.transform.GetChild(k).gameObject.transform);
						_star_eff.Add(gameObject.GetComponent<Animator>());
						_star_eff[k].gameObject.transform.localPosition = Vector3.zero;
						gameObject.SetActive(false);
					}
					int index = gameObject2.transform.childCount - 1;
					gameObject3 = Resources.Load<GameObject>("Common/Prefabs/EFF_CharaStar_Spark");
					gameObject = UnityEngine.Object.Instantiate(gameObject3);
					gameObject.transform.SetParent(gameObject2.transform.GetChild(index).gameObject.transform);
					_star_spark.Add(gameObject.GetComponent<Animator>());
					_star_spark[0].gameObject.transform.localPosition = Vector3.zero;
					gameObject.SetActive(false);
				}
			}
		}

		public string GetChallengeInfoPrefabName(int type)
		{
			string result = "";
			switch (type)
			{
			case 0:
				result = "UI_PFC_Dialog_01";
				break;
			case 1:
				result = "UI_PFC_Dialog_02";
				break;
			}
			return result;
		}

		public void ReplaceText(int type)
		{
			switch (type)
			{
			case 0:
			{
				Transform child2 = _objListChallengeInfo[type].transform.GetChild(1).GetChild(0);
				child2.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>()
					.text = CommonMessageID.ChallengeInfoAssignmentTitle.GetName();
				child2.GetChild(5).GetChild(0).GetComponent<TextMeshProUGUI>()
					.text = CommonMessageID.ChallengeInfoAssignmentMessage01.GetName();
				child2.GetChild(6).GetComponent<TextMeshProUGUI>().text = CommonMessageID.ChallengeInfoAssignmentMessage02.GetName();
				break;
			}
			case 1:
			{
				Transform child = _objListChallengeInfo[type].transform.GetChild(1).GetChild(0);
				child.GetChild(3).GetChild(3).GetComponent<TextMeshProUGUI>()
					.text = CommonMessageID.ChallengeInfoPerfectTitle.GetName();
				child.GetChild(4).GetChild(0).GetComponent<TextMeshProUGUI>()
					.text = CommonMessageID.ChallengeInfoPerfectMessage01.GetName();
				child.GetChild(5).GetComponent<TextMeshProUGUI>().text = CommonMessageID.ChallengeInfoPerfectMessage02.GetName();
				break;
			}
			}
		}

		public void InitializeChallengeInfo(GameObject parent)
		{
			string text = "";
			for (int i = 0; i < 2; i++)
			{
				text = GetChallengeInfoPrefabName(i);
				_prefabChallengeInfo = Resources.Load<GameObject>("Common/Prefabs/PerfectChallenge/" + text);
				SetEmptyWithPrefab(parent.transform, _nullListChallengeInfo, _objListChallengeInfo, _prefabChallengeInfo);
				float y = 420f;
				_objListChallengeInfo[i].transform.localPosition = new Vector3(0f, y, 0f);
				SetActiveChildren(_objListChallengeInfo[i], false);
				ReplaceText(i);
			}
		}

		public int GetChallengeID(MapData mapData, List<MapTreasurePinData> list, int current)
		{
			int result = -1;
			int convertedTreasureID = GetConvertedTreasureID(mapData, list, current, true);
			MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
			if (mapTreasureData != null && (uint)(mapTreasureData.TreasureType - 7) <= 1u)
			{
				int challengeInfoType = _challengeInfoType;
				if (challengeInfoType != 0 && challengeInfoType == 1)
				{
					result = mapTreasureData.Challenge.id;
				}
			}
			return result;
		}

		public int GetChallengeMusicID(MapData mapData, List<MapTreasurePinData> list, int current)
		{
			int result = -1;
			int convertedTreasureID = GetConvertedTreasureID(mapData, list, current, true);
			MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
			if (mapTreasureData != null)
			{
				ChallengeData challengeData = null;
				if ((uint)(mapTreasureData.TreasureType - 7) <= 1u)
				{
					switch (_challengeInfoType)
					{
					case 0:
						result = mapTreasureData.MusicId.id;
						break;
					case 1:
						challengeData = Singleton<DataManager>.Instance.GetChallengeData(mapTreasureData.Challenge.id);
						if (challengeData != null)
						{
							result = challengeData.Music.id;
						}
						break;
					}
				}
			}
			return result;
		}

		public void SetChallengeAppearedInfo(AssetManager manager, MapData mapData, List<MapTreasurePinData> list, GameObject info, int current)
		{
			int convertedTreasureID = GetConvertedTreasureID(mapData, list, current, true);
			MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
			if (mapTreasureData == null)
			{
				return;
			}
			Image image = null;
			Texture2D texture2D = null;
			ChallengeData challengeData = null;
			int num = 0;
			if ((uint)(mapTreasureData.TreasureType - 7) > 1u)
			{
				return;
			}
			switch (_challengeInfoType)
			{
			case 0:
				image = info.transform.GetChild(1).GetChild(0).GetChild(7)
					.GetChild(1)
					.gameObject.GetComponent<Image>();
				num = mapTreasureData.MusicId.id;
				texture2D = manager.GetJacketTexture2D(num);
				image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
				break;
			case 1:
				image = info.transform.GetChild(1).GetChild(0).GetChild(6)
					.GetChild(1)
					.gameObject.GetComponent<Image>();
				challengeData = Singleton<DataManager>.Instance.GetChallengeData(mapTreasureData.Challenge.id);
				if (challengeData != null)
				{
					num = challengeData.Music.id;
					texture2D = manager.GetJacketTexture2D(num);
					image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
				}
				break;
			}
		}

		public void SetChallengeLockedInfo(AssetManager manager, MapData mapData, List<MapTreasurePinData> list, GameObject info, int current)
		{
			int convertedTreasureID = GetConvertedTreasureID(mapData, list, current, true);
			MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
			if (mapTreasureData == null)
			{
				return;
			}
			Image image = null;
			Texture2D texture2D = null;
			ChallengeData challengeData = null;
			int num = 0;
			if ((uint)(mapTreasureData.TreasureType - 7) > 1u)
			{
				return;
			}
			switch (_challengeInfoType)
			{
			case 0:
				info.transform.GetChild(0).GetChild(5).GetChild(0)
					.gameObject.GetComponent<MultipleImage>().ChangeSprite(0);
				image = info.transform.GetChild(0).GetChild(5).GetChild(1)
					.gameObject.GetComponent<Image>();
				num = mapTreasureData.MusicId.id;
				texture2D = manager.GetJacketTexture2D(num);
				image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
				break;
			case 1:
				info.transform.GetChild(0).GetChild(5).GetChild(0)
					.gameObject.GetComponent<MultipleImage>().ChangeSprite(1);
				image = info.transform.GetChild(0).GetChild(5).GetChild(1)
					.gameObject.GetComponent<Image>();
				challengeData = Singleton<DataManager>.Instance.GetChallengeData(mapTreasureData.Challenge.id);
				if (challengeData != null)
				{
					num = challengeData.Music.id;
					texture2D = manager.GetJacketTexture2D(num);
					image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
				}
				break;
			}
		}

		public void SetOtomodachiMusic(MapData mapData, List<MapTreasurePinData> list, uint total, int monitor, List<int> music)
		{
			for (int i = _rainbowStart; i < _rainbowEnd; i++)
			{
				uint num = 0u;
				if (i < list.Count)
				{
					num = (uint)list[i].Distance;
					num = GetArrangedDistance(num, i);
				}
				if (i < list.Count && total >= num)
				{
					int convertedTreasureID = GetConvertedTreasureID(mapData, list, i, true);
					MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
					music.Add(-1);
					if (mapTreasureData != null)
					{
						MapTreasureType treasureType = mapTreasureData.TreasureType;
					}
				}
			}
		}

		public void SetPin(AssetManager manager, MapData mapData, List<MapTreasurePinData> list, int current, int otomodachi_music_id, bool reached, bool near, bool isSpecialMap)
		{
			int num = 0;
			num = GetConvertedTreasureID(mapData, list, current, true);
			MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(num);
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			if (near)
			{
				gameObject = _objNearPin;
				gameObject2 = _objNearPinGhost;
			}
			else
			{
				gameObject = _objFarPin;
				gameObject2 = _objFarPinGhost;
			}
			gameObject.SetActive(false);
			gameObject2.SetActive(false);
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			GameObject gameObject3 = null;
			Texture2D texture2D = null;
			int num5 = 0;
			if (mapTreasureData == null)
			{
				return;
			}
			MapTreasureType mapTreasureType = mapTreasureData.TreasureType;
			if (isSpecialMap)
			{
				mapTreasureType = MapTreasureType.Icon;
			}
			switch (mapTreasureType)
			{
			case MapTreasureType.Character:
			{
				num2 = 2;
				gameObject3 = gameObject.transform.GetChild(num2).gameObject;
				for (int k = 0; k < gameObject3.transform.childCount; k++)
				{
					gameObject3.transform.GetChild(k).gameObject.SetActive(false);
				}
				num3 = 1;
				GameObject gameObject6 = gameObject3.transform.GetChild(num3).gameObject;
				num4 = 0;
				Image component2 = gameObject6.transform.GetChild(num4).gameObject.GetComponent<Image>();
				num5 = mapTreasureData.CharacterId.id;
				texture2D = manager.GetCharacterTexture2D(num5);
				component2.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero, 100f, 0u, SpriteMeshType.FullRect);
				if (!reached)
				{
					gameObject3.gameObject.GetComponent<MultipleImage>().ChangeSprite(1);
				}
				else
				{
					gameObject3.gameObject.GetComponent<MultipleImage>().ChangeSprite(0);
				}
				gameObject.SetActive(true);
				gameObject3.SetActive(true);
				gameObject6.SetActive(true);
				break;
			}
			case MapTreasureType.MusicNew:
			{
				num2 = 2;
				gameObject3 = gameObject.transform.GetChild(num2).gameObject;
				for (int j = 0; j < gameObject3.transform.childCount; j++)
				{
					gameObject3.transform.GetChild(j).gameObject.SetActive(false);
				}
				num3 = 0;
				GameObject gameObject5 = gameObject3.transform.GetChild(num3).gameObject;
				Image component = gameObject5.GetComponent<Image>();
				num5 = mapTreasureData.MusicId.id;
				texture2D = manager.GetJacketTexture2D(num5);
				component.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
				if (!reached)
				{
					gameObject3.gameObject.GetComponent<MultipleImage>().ChangeSprite(3);
				}
				else
				{
					gameObject3.gameObject.GetComponent<MultipleImage>().ChangeSprite(2);
				}
				gameObject.SetActive(true);
				gameObject3.SetActive(true);
				gameObject5.SetActive(true);
				break;
			}
			case MapTreasureType.NamePlate:
			case MapTreasureType.Frame:
			case MapTreasureType.Title:
			case MapTreasureType.Icon:
			case MapTreasureType.Present:
			{
				num2 = 2;
				gameObject3 = gameObject.transform.GetChild(num2).gameObject;
				for (int i = 0; i < gameObject3.transform.childCount; i++)
				{
					gameObject3.transform.GetChild(i).gameObject.SetActive(false);
				}
				num3 = 2;
				GameObject gameObject4 = gameObject3.transform.GetChild(num3).gameObject;
				if (!reached)
				{
					gameObject3.gameObject.GetComponent<MultipleImage>().ChangeSprite(5);
				}
				else
				{
					gameObject3.gameObject.GetComponent<MultipleImage>().ChangeSprite(4);
				}
				gameObject.SetActive(true);
				gameObject3.SetActive(true);
				gameObject4.SetActive(true);
				break;
			}
			case MapTreasureType.LevelUpAll:
			case MapTreasureType.Otomodachi:
			case MapTreasureType.MapTaskMusic:
			case MapTreasureType.Challenge:
			case MapTreasureType.Gate:
			case MapTreasureType.Key:
				break;
			}
		}

		public void SetNearPin(AssetManager manager, MapData mapData, List<MapTreasurePinData> list, int current, int otomodachi_music_id, bool reached, bool isSpecialMap)
		{
			bool near = true;
			SetPin(manager, mapData, list, current, otomodachi_music_id, reached, near, isSpecialMap);
		}

		public void SetFarPin(AssetManager manager, MapData mapData, List<MapTreasurePinData> list, int current, int otomodachi_music_id, bool reached, bool isSpecialMap)
		{
			bool near = false;
			SetPin(manager, mapData, list, current, otomodachi_music_id, reached, near, isSpecialMap);
		}

		public void SetRainbowPin(AssetManager manager, List<MapTreasurePinData> list, GameObject pin, int current)
		{
			int num = _rainbowPinIcon[current];
			if (num < 0 || num >= list.Count)
			{
				return;
			}
			int id = list[num].TreasureId.id;
			MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(id);
			int index = 0;
			int index2 = 0;
			if (mapTreasureData != null)
			{
				switch (mapTreasureData.TreasureType)
				{
				case MapTreasureType.Character:
					index = 0;
					index2 = 1;
					break;
				case MapTreasureType.MusicNew:
					index = 1;
					index2 = 1;
					break;
				case MapTreasureType.MapTaskMusic:
				case MapTreasureType.Challenge:
					index = 1;
					index2 = 1;
					break;
				case MapTreasureType.NamePlate:
				case MapTreasureType.Frame:
				case MapTreasureType.Title:
				case MapTreasureType.Icon:
				case MapTreasureType.Present:
					index = 2;
					break;
				}
			}
			GameObject gameObject = null;
			for (int i = 0; i < pin.transform.childCount; i++)
			{
				gameObject = pin.transform.GetChild(i).gameObject;
				gameObject.SetActive(false);
				for (int j = 0; j < gameObject.transform.childCount; j++)
				{
					gameObject.transform.GetChild(j).gameObject.SetActive(false);
				}
			}
			pin.transform.GetChild(index).gameObject.SetActive(true);
			gameObject = pin.transform.GetChild(index).gameObject;
			Image image = null;
			Texture2D texture2D = null;
			ChallengeData challengeData = null;
			int num2 = 0;
			if (mapTreasureData == null)
			{
				return;
			}
			switch (mapTreasureData.TreasureType)
			{
			case MapTreasureType.Character:
			{
				image = gameObject.transform.GetChild(index2).GetComponent<Image>();
				num2 = mapTreasureData.CharacterId.id;
				texture2D = manager.GetCharacterTexture2D(num2);
				image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero, 100f, 0u, SpriteMeshType.FullRect);
				gameObject.SetActive(true);
				for (int l = 0; l < gameObject.transform.childCount; l++)
				{
					gameObject.transform.GetChild(l).gameObject.SetActive(true);
				}
				gameObject.transform.GetChild(3).gameObject.SetActive(false);
				break;
			}
			case MapTreasureType.MusicNew:
			{
				image = gameObject.transform.GetChild(index2).gameObject.GetComponent<Image>();
				num2 = mapTreasureData.MusicId.id;
				texture2D = manager.GetJacketTexture2D(num2);
				image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
				gameObject.SetActive(true);
				for (int m = 0; m < gameObject.transform.childCount; m++)
				{
					gameObject.transform.GetChild(m).gameObject.SetActive(true);
				}
				gameObject.transform.GetChild(2).gameObject.SetActive(false);
				break;
			}
			case MapTreasureType.MapTaskMusic:
			{
				image = gameObject.transform.GetChild(index2).gameObject.GetComponent<Image>();
				num2 = mapTreasureData.MusicId.id;
				texture2D = manager.GetJacketTexture2D(num2);
				image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
				gameObject.SetActive(true);
				for (int num3 = 0; num3 < gameObject.transform.childCount; num3++)
				{
					gameObject.transform.GetChild(num3).gameObject.SetActive(true);
				}
				gameObject.transform.GetChild(2).gameObject.SetActive(false);
				break;
			}
			case MapTreasureType.Challenge:
			{
				image = gameObject.transform.GetChild(index2).gameObject.GetComponent<Image>();
				challengeData = Singleton<DataManager>.Instance.GetChallengeData(mapTreasureData.Challenge.id);
				if (challengeData != null)
				{
					num2 = challengeData.Music.id;
					texture2D = manager.GetJacketTexture2D(num2);
					image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
				}
				gameObject.SetActive(true);
				for (int n = 0; n < gameObject.transform.childCount; n++)
				{
					gameObject.transform.GetChild(n).gameObject.SetActive(true);
				}
				gameObject.transform.GetChild(2).gameObject.SetActive(false);
				break;
			}
			case MapTreasureType.NamePlate:
			case MapTreasureType.Frame:
			case MapTreasureType.Title:
			case MapTreasureType.Icon:
			case MapTreasureType.Present:
			{
				gameObject.SetActive(true);
				for (int k = 0; k < gameObject.transform.childCount; k++)
				{
					gameObject.transform.GetChild(k).gameObject.SetActive(true);
				}
				gameObject.transform.GetChild(3).gameObject.SetActive(false);
				break;
			}
			case MapTreasureType.LevelUpAll:
			case MapTreasureType.Otomodachi:
				break;
			}
		}

		public bool IsPrizeCharacter(List<MapTreasurePinData> list, int current, bool otomodachi)
		{
			bool result = false;
			int index = _rainbowPinIcon[current];
			if (otomodachi)
			{
				index = current;
			}
			int id = list[index].TreasureId.id;
			MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(id);
			if (mapTreasureData != null && mapTreasureData.TreasureType == MapTreasureType.Character)
			{
				result = true;
			}
			return result;
		}

		public int GetConvertedTreasureID(MapData mapData, List<MapTreasurePinData> list, int current, bool otomodachi)
		{
			bool flag = false;
			int num = _rainbowPinIcon[current];
			if (otomodachi)
			{
				num = current;
				if (_nextOtomodachiInsertID != -1 && num == _nextOtomodachiInsertID && _nextOtomodachiOriginalMapTresureID != -1)
				{
					num = _nextOtomodachiOriginalMapTresureID;
					flag = true;
				}
			}
			if (flag)
			{
				return mapData.TreasureExDatas[num].TreasureId.id;
			}
			return list[num].TreasureId.id;
		}

		public uint GetArrangedDistance(uint d, int i)
		{
			uint num = d;
			if (i == 0 && num != 0)
			{
				num = 0u;
			}
			return num;
		}

		public uint GetPrizeDistance(List<MapTreasurePinData> list, int i)
		{
			uint result = 0u;
			if (i < list.Count)
			{
				result = (uint)list[i].Distance;
				result = GetArrangedDistance(result, i);
			}
			return result;
		}

		public bool IsGetPrize(List<MapTreasurePinData> list, int i, uint current)
		{
			bool result = false;
			uint num = 0u;
			if (i < list.Count)
			{
				num = GetPrizeDistance(list, i);
				if (current >= num)
				{
					result = true;
				}
			}
			return result;
		}

		public int GetPrizeWindowType(MapData mapData, List<MapTreasurePinData> list, int current, bool otomodachi)
		{
			int num = 0;
			num = GetConvertedTreasureID(mapData, list, current, otomodachi);
			MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(num);
			int result = -1;
			if (mapTreasureData != null)
			{
				switch (mapTreasureData.TreasureType)
				{
				case MapTreasureType.Character:
					result = 1;
					break;
				case MapTreasureType.MusicNew:
					result = 6;
					break;
				case MapTreasureType.MapTaskMusic:
					result = 7;
					break;
				case MapTreasureType.Challenge:
					result = 8;
					break;
				case MapTreasureType.NamePlate:
				case MapTreasureType.Frame:
				case MapTreasureType.Title:
				case MapTreasureType.Icon:
					result = 3;
					break;
				case MapTreasureType.Present:
					result = 9;
					break;
				case MapTreasureType.Gate:
					result = 4;
					break;
				}
			}
			if (mapTreasureData == null)
			{
				result = -1;
			}
			return result;
		}

		public int SetPrize(AssetManager manager, MapData mapData, List<MapTreasurePinData> list, GameObject prize, int current, bool otomodachi, int otomodachi_music_id)
		{
			int num = 0;
			num = GetConvertedTreasureID(mapData, list, current, otomodachi);
			MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(num);
			int num2 = 0;
			int index = 0;
			int index2 = 0;
			if (mapTreasureData != null)
			{
				switch (mapTreasureData.TreasureType)
				{
				case MapTreasureType.Character:
					index = 3;
					index2 = 5;
					break;
				case MapTreasureType.MusicNew:
					index = 4;
					index2 = 3;
					break;
				case MapTreasureType.MapTaskMusic:
					index = 4;
					index2 = 3;
					break;
				case MapTreasureType.Challenge:
					index = 7;
					index2 = 6;
					break;
				case MapTreasureType.Otomodachi:
					index = 3;
					index2 = 4;
					break;
				case MapTreasureType.NamePlate:
				case MapTreasureType.Frame:
				case MapTreasureType.Title:
				case MapTreasureType.Icon:
				case MapTreasureType.Present:
					index = 3;
					break;
				}
			}
			num2 = GetPrizeWindowType(mapData, list, current, otomodachi);
			for (int i = 0; i < prize.transform.childCount; i++)
			{
				prize.transform.GetChild(i).gameObject.SetActive(false);
			}
			if (num2 == -1)
			{
				return num2;
			}
			prize.SetActive(true);
			GameObject gameObject = prize.gameObject;
			Image image = null;
			Texture2D texture2D = null;
			GameObject gameObject2 = null;
			Sprite sprite = null;
			ChallengeData challengeData = null;
			int num3 = 0;
			Color color = new Color(1f, 1f, 1f, 1f);
			Color color2 = new Color(1f, 1f, 1f, 1f);
			if (mapTreasureData != null)
			{
				switch (mapTreasureData.TreasureType)
				{
				case MapTreasureType.Character:
				{
					CharaWindow component2 = gameObject.GetComponent<CharaWindow>();
					num3 = mapTreasureData.CharacterId.id;
					texture2D = manager.GetCharacterTexture2D(num3);
					sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero, 100f, 0u, SpriteMeshType.FullRect);
					component2.Set(sprite, Singleton<DataManager>.Instance.GetChara(mapTreasureData.CharacterId.id).name.str);
					gameObject2 = gameObject.transform.GetChild(index2).gameObject;
					color = gameObject2.GetComponent<Image>().color;
					color2 = new Color(color.r, color.g, color.b, 255f);
					gameObject2.GetComponent<Image>().color = color2;
					break;
				}
				case MapTreasureType.MusicNew:
					gameObject2 = gameObject.transform.GetChild(index).gameObject;
					image = gameObject2.transform.GetChild(1).GetComponent<Image>();
					num3 = mapTreasureData.MusicId.id;
					texture2D = manager.GetJacketTexture2D(num3);
					image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
					gameObject2 = gameObject.transform.GetChild(index2).gameObject;
					color = gameObject2.GetComponent<Image>().color;
					color2 = new Color(color.r, color.g, color.b, 255f);
					gameObject2.GetComponent<Image>().color = color2;
					gameObject2.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = Singleton<DataManager>.Instance.GetMusic(mapTreasureData.MusicId.id).name.str;
					gameObject2.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = CommonMessageID.GetWindowMusic.GetName();
					break;
				case MapTreasureType.MapTaskMusic:
					gameObject2 = gameObject.transform.GetChild(index).gameObject;
					image = gameObject2.transform.GetChild(1).GetComponent<Image>();
					num3 = mapTreasureData.MusicId.id;
					texture2D = manager.GetJacketTexture2D(num3);
					image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
					gameObject2 = gameObject.transform.GetChild(index2).gameObject;
					color = gameObject2.GetComponent<Image>().color;
					color2 = new Color(color.r, color.g, color.b, 255f);
					gameObject2.GetComponent<Image>().color = color2;
					gameObject2.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = Singleton<DataManager>.Instance.GetMusic(mapTreasureData.MusicId.id).name.str;
					break;
				case MapTreasureType.Challenge:
					gameObject2 = gameObject.transform.GetChild(index).gameObject;
					image = gameObject2.transform.GetChild(1).GetComponent<Image>();
					challengeData = Singleton<DataManager>.Instance.GetChallengeData(mapTreasureData.Challenge.id);
					if (challengeData != null)
					{
						num3 = challengeData.Music.id;
						texture2D = manager.GetJacketTexture2D(num3);
						image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
					}
					gameObject2 = gameObject.transform.GetChild(index2).gameObject;
					color = gameObject2.GetComponent<Image>().color;
					color2 = new Color(color.r, color.g, color.b, 255f);
					gameObject2.GetComponent<Image>().color = color2;
					if (challengeData != null)
					{
						gameObject2.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = Singleton<DataManager>.Instance.GetMusic(challengeData.Music.id).name.str;
					}
					break;
				case MapTreasureType.NamePlate:
				{
					GameObject gameObject3 = gameObject;
					gameObject = gameObject3.transform.GetChild(3).gameObject;
					gameObject2 = gameObject.transform.GetChild(0).gameObject;
					SetActiveChildren(gameObject2, false);
					gameObject = gameObject2.transform.GetChild(2).gameObject;
					gameObject.SetActive(true);
					gameObject2 = gameObject.transform.GetChild(1).gameObject;
					image = gameObject2.GetComponent<Image>();
					num3 = mapTreasureData.NamePlate.id;
					texture2D = manager.GetPlateTexture2D(num3);
					image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
					gameObject = gameObject3.transform.GetChild(4).gameObject;
					gameObject2 = gameObject.transform.GetChild(0).gameObject;
					gameObject2.GetComponent<TextMeshProUGUI>().text = Singleton<DataManager>.Instance.GetPlate(mapTreasureData.NamePlate.id).name.str;
					break;
				}
				case MapTreasureType.Frame:
				{
					GameObject gameObject6 = gameObject;
					gameObject = gameObject6.transform.GetChild(3).gameObject;
					gameObject2 = gameObject.transform.GetChild(0).gameObject;
					SetActiveChildren(gameObject2, false);
					gameObject = gameObject2.transform.GetChild(1).gameObject;
					gameObject.SetActive(true);
					gameObject2 = gameObject.transform.GetChild(1).gameObject;
					image = gameObject2.GetComponent<Image>();
					num3 = mapTreasureData.Frame.id;
					texture2D = manager.GetFrameTexture2D(num3);
					image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
					gameObject = gameObject6.transform.GetChild(4).gameObject;
					gameObject2 = gameObject.transform.GetChild(0).gameObject;
					gameObject2.GetComponent<TextMeshProUGUI>().text = Singleton<DataManager>.Instance.GetFrame(mapTreasureData.Frame.id).name.str;
					break;
				}
				case MapTreasureType.Title:
				{
					GameObject gameObject5 = gameObject;
					gameObject = gameObject5.transform.GetChild(3).gameObject;
					gameObject2 = gameObject.transform.GetChild(0).gameObject;
					SetActiveChildren(gameObject2, false);
					gameObject = gameObject2.transform.GetChild(3).gameObject;
					gameObject.SetActive(true);
					gameObject2 = gameObject.transform.GetChild(1).gameObject;
					image = gameObject2.GetComponent<Image>();
					num3 = mapTreasureData.Title.id;
					TitleData title = Singleton<DataManager>.Instance.GetTitle(num3);
					num3 = ((title != null) ? title.GetID() : (-1));
					if (num3 != -1)
					{
						sprite = Resources.Load<Sprite>("Common/Sprites/Thumb/UI_CMN_Usertitle_Thumb");
					}
					if (sprite != null && image != null)
					{
						image.sprite = UnityEngine.Object.Instantiate(sprite);
					}
					gameObject = gameObject5.transform.GetChild(4).gameObject;
					gameObject2 = gameObject.transform.GetChild(0).gameObject;
					gameObject2.GetComponent<TextMeshProUGUI>().text = Singleton<DataManager>.Instance.GetTitle(mapTreasureData.Title.id).name.str;
					break;
				}
				case MapTreasureType.Icon:
				{
					GameObject gameObject4 = gameObject;
					gameObject = gameObject4.transform.GetChild(3).gameObject;
					gameObject2 = gameObject.transform.GetChild(0).gameObject;
					SetActiveChildren(gameObject2, false);
					gameObject = gameObject2.transform.GetChild(3).gameObject;
					gameObject.SetActive(true);
					gameObject2 = gameObject.transform.GetChild(1).gameObject;
					image = gameObject2.GetComponent<Image>();
					num3 = mapTreasureData.Icon.id;
					IconData icon = Singleton<DataManager>.Instance.GetIcon(num3);
					num3 = ((icon != null) ? icon.GetID() : (-1));
					if (num3 != -1)
					{
						texture2D = manager.GetIconTexture2D(_monitorID, num3);
						if (texture2D != null)
						{
							sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
						}
					}
					if (sprite != null && image != null)
					{
						image.sprite = UnityEngine.Object.Instantiate(sprite);
					}
					gameObject = gameObject4.transform.GetChild(4).gameObject;
					gameObject2 = gameObject.transform.GetChild(0).gameObject;
					gameObject2.GetComponent<TextMeshProUGUI>().text = Singleton<DataManager>.Instance.GetIcon(mapTreasureData.Icon.id).name.str;
					break;
				}
				case MapTreasureType.Present:
				{
					CollectionWindow component = gameObject.GetComponent<CollectionWindow>();
					if (component != null)
					{
						component.SetItem(CommonMessageID.PartnerPresent.GetName());
					}
					break;
				}
				}
			}
			return num2;
		}

		public MapTreasureData GetMapTreasureData(MapData mapData, List<MapTreasurePinData> list, int current, bool otomodachi)
		{
			int convertedTreasureID = GetConvertedTreasureID(mapData, list, current, otomodachi);
			return Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
		}

		public int SetMapClear(int mapID, GameObject prize)
		{
			int num = 0;
			int num2 = 0;
			num = 2;
			num2 = 4;
			for (int i = 0; i < prize.transform.childCount; i++)
			{
				prize.transform.GetChild(i).gameObject.SetActive(false);
			}
			prize.SetActive(true);
			GameObject gameObject = prize.gameObject.transform.GetChild(num2).gameObject;
			gameObject.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = AssetManager.Instance().GetMapBgSprite(mapID, "UI_IslandComp");
			gameObject.transform.GetChild(1).gameObject.SetActive(false);
			gameObject.transform.GetChild(0).gameObject.SetActive(false);
			gameObject.transform.GetChild(0).gameObject.SetActive(true);
			return num;
		}

		public int SetMapRelease(int mapID, GameObject prize, int select_id)
		{
			int num = 0;
			num = 5;
			for (int i = 0; i < prize.transform.childCount; i++)
			{
				prize.transform.GetChild(i).gameObject.SetActive(false);
			}
			prize.gameObject.SetActive(true);
			GameObject gameObject = prize.gameObject;
			GameObject gameObject2 = gameObject.transform.GetChild(3).gameObject;
			foreach (Transform item in gameObject2.transform)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			_prefabNewIsland = AssetManager.Instance().GetIslandPrefab(mapID);
			if (_prefabNewIsland == null)
			{
				throw new Exception(string.Format("MapResultMonitor._prefabNewIsland is null. mapID: {0}", mapID));
			}
			_objIsland = UnityEngine.Object.Instantiate(_prefabNewIsland);
			_objIsland.transform.SetParent(gameObject2.transform);
			_objIsland.transform.localPosition = Vector3.zero;
			MapData mapData = Singleton<DataManager>.Instance.GetMapData(mapID);
			if (mapData.IsInfinity)
			{
				_objIsland.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
			}
			GameObject gameObject3 = gameObject.transform.GetChild(5).transform.gameObject;
			Color color = gameObject3.GetComponent<Image>().color;
			Color color2 = new Color(color.r, color.g, color.b, 1f);
			gameObject3.GetComponent<Image>().color = color2;
			TextMeshProUGUI component = gameObject3.transform.GetChild(0).transform.gameObject.GetComponent<TextMeshProUGUI>();
			string str = mapData.name.str;
			component.text = str;
			return num;
		}
	}
}
