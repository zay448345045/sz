using System.Collections.Generic;
using MAI2.Util;
using UnityEngine;

namespace Manager
{
	public class SpecialEffectManager : Singleton<SpecialEffectManager>
	{
		public enum EffectType
		{
			UI_KLD_Timer = 0,
			TimerEnd = 1,
			UI_KLD_bluescreen = 2,
			ChangeKaleidxLife = 3,
			AllMiss = 4,
			UI_KLD_ExtraTrack = 5,
			End = 6
		}

		public enum EffectSequenceType
		{
			None = 0,
			KaleidxLoseEvent = 1,
			KaleidxLastBoss = 2,
			ExTrack = 3,
			End = 4
		}

		private EffectSequenceType _effectSequenceType;

		private Dictionary<EffectType, SpecialEffectBase> _specialEffectDic = new Dictionary<EffectType, SpecialEffectBase>();

		private bool _isInitializeSpecialEffect;

		public EffectSequenceType effectSequenceType
		{
			get
			{
				return _effectSequenceType;
			}
		}

		public void Initialize()
		{
			_isInitializeSpecialEffect = false;
			_effectSequenceType = EffectSequenceType.None;
			_specialEffectDic.Clear();
		}

		public void SetIsInitializeSpecialEffect(bool isInitializeSpecialEffect)
		{
			_isInitializeSpecialEffect = isInitializeSpecialEffect;
		}

		public bool IsInitializeSpecialEffect()
		{
			return _isInitializeSpecialEffect;
		}

		public void SetEffectSequenceType(EffectSequenceType effectSequenceType)
		{
			_effectSequenceType = effectSequenceType;
		}

		public EffectSequenceType GetEffectSequenceType()
		{
			return _effectSequenceType;
		}

		public bool IsFinishedKaleidxSpecialEffect()
		{
			bool flag = true;
			if (!_isInitializeSpecialEffect)
			{
				return false;
			}
			switch (_effectSequenceType)
			{
			case EffectSequenceType.KaleidxLoseEvent:
				flag = _specialEffectDic[EffectType.UI_KLD_bluescreen].IsEnd();
				break;
			case EffectSequenceType.KaleidxLastBoss:
				flag = _specialEffectDic[EffectType.ChangeKaleidxLife].IsEnd();
				if (flag)
				{
					Singleton<GamePlayManager>.Instance.SetPauseGame(false);
					DeleteEffectObject(EffectType.UI_KLD_Timer);
				}
				break;
			case EffectSequenceType.ExTrack:
				flag = _specialEffectDic[EffectType.UI_KLD_ExtraTrack].IsEnd();
				if (flag)
				{
					Singleton<GamePlayManager>.Instance.SetWaitStartGame(false);
				}
				break;
			default:
				flag = false;
				break;
			}
			return flag;
		}

		public void InitializeEffect(EffectType effectType, int PlayerID, GameObject parent, GameObject parent2 = null)
		{
			SpecialEffectBase value = null;
			bool flag = true;
			if (!_specialEffectDic.TryGetValue(effectType, out value))
			{
				flag = false;
			}
			GameObject specialEffectPrefab = AssetManager.Instance().GetSpecialEffectPrefab(effectType.ToString());
			if (specialEffectPrefab != null && parent != null)
			{
				SpecialEffectObjBase component = Object.Instantiate(specialEffectPrefab, parent.transform).GetComponent<SpecialEffectObjBase>();
				if (!(component != null))
				{
					return;
				}
				if (!flag)
				{
					SpecialEffectBase specialEffectBase = null;
					if (effectType != EffectType.UI_KLD_Timer)
					{
						int num = 2;
					}
					if (specialEffectBase != null)
					{
						specialEffectBase.initialize(effectType, component, PlayerID);
						_specialEffectDic.Add(effectType, specialEffectBase);
					}
				}
				else
				{
					value.AddEffect(component, PlayerID);
				}
			}
			else if (!flag)
			{
				SpecialEffectBase specialEffectBase2 = null;
				if (specialEffectBase2 != null)
				{
					_specialEffectDic.Add(effectType, specialEffectBase2);
				}
			}
		}

		public void SetActiveEffect(EffectType effectType, int monitorIndex, bool isActive)
		{
			switch (effectType)
			{
			case EffectType.UI_KLD_bluescreen:
				Singleton<GamePlayManager>.Instance.SetSkipGame(true);
				break;
			case EffectType.AllMiss:
				GameManager.AutoPlay = GameManager.AutoPlayMode.Miss;
				GameManager.IsSafeLife = true;
				break;
			case EffectType.ChangeKaleidxLife:
			{
				SpecialEffectBase value2;
				if (_specialEffectDic.TryGetValue(effectType, out value2))
				{
					value2.SetActive(isActive);
				}
				break;
			}
			default:
			{
				SpecialEffectBase value;
				if (_specialEffectDic.TryGetValue(effectType, out value))
				{
					value.SetActive(isActive);
				}
				break;
			}
			case EffectType.UI_KLD_ExtraTrack:
				break;
			}
		}

		public void DeleteEffectObject(EffectType effectType)
		{
			SpecialEffectBase value;
			if (_specialEffectDic.TryGetValue(effectType, out value))
			{
				value.DeleteEffect();
				_specialEffectDic.Remove(effectType);
			}
		}
	}
}
