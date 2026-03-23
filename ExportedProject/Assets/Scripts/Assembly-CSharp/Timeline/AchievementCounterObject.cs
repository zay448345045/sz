using System;
using System.Collections.Generic;
using Manager;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Timeline
{
	public class AchievementCounterObject : TimeControlBaseObject
	{
		[SerializeField]
		private float _fromAchievement;

		[SerializeField]
		private float _toAchievement;

		[SerializeField]
		[Header("達成率")]
		[Tooltip("達成率\u3000整数部")]
		private SpriteCounter[] _rateIntegerCounter;

		[SerializeField]
		[Tooltip("達成率\u3000少数1位２位")]
		private SpriteCounter[] _rateDecimal12Counter;

		[SerializeField]
		[Tooltip("達成率\u3000少数３位４位")]
		private SpriteCounter[] _rateDecimal34Counter;

		[SerializeField]
		[Header("数字")]
		private List<Sprite[]> _achievementTypeSprites;

		[SerializeField]
		private AchievementFontData[] _fontDatas;

		[SerializeField]
		private Animator _activeAnimator;

		[SerializeField]
		[Header("パーセント")]
		private MultipleImage _parsentImage;

		[SerializeField]
		private Image _parsentShadowImage;

		private bool _utageDoublePlayerScore;

		private int _state = -1;

		private static readonly int Active = Animator.StringToHash("Active");

		private void OnValidate()
		{
		}

		public void ResultInitialize()
		{
			UpdateScore(0f, _utageDoublePlayerScore);
			ChangeCounter();
		}

		public override void OnBehaviourPlay()
		{
			UpdateScore(0f, _utageDoublePlayerScore);
		}

		public override void OnClipPlay()
		{
			UpdateScore(0f, _utageDoublePlayerScore);
		}

		public override void OnClipTailEnd()
		{
			UpdateScore(1f, _utageDoublePlayerScore);
		}

		public override void OnClipHeadEnd()
		{
			UpdateScore(0f, _utageDoublePlayerScore);
		}

		public override void OnGraphStop()
		{
			UpdateScore(0f, _utageDoublePlayerScore);
		}

		public override void PrepareFrame(double normalizeTime)
		{
			UpdateScore((float)normalizeTime, _utageDoublePlayerScore);
		}

		public void SetAchievement(uint from, uint to)
		{
			_fromAchievement = from;
			_toAchievement = to;
		}

		public void SetUtageDoublePLayerScore(bool utageDoublePlayerScore)
		{
			_utageDoublePlayerScore = utageDoublePlayerScore;
		}

		private void UpdateScore(float normalize, bool utageDoublePlayerScore)
		{
			uint num = (uint)Mathf.Lerp(_fromAchievement, _toAchievement, normalize);
			MusicClearrankID clearRank = GameManager.GetClearRank(num, utageDoublePlayerScore);
			if (clearRank < MusicClearrankID.Rank_A)
			{
				if (_state != 0)
				{
					_state = 0;
					ChangeCounter();
				}
			}
			else if (clearRank < MusicClearrankID.Rank_S)
			{
				if (_state != 1)
				{
					_state = 1;
					ChangeCounter();
					if (Application.isPlaying && _activeAnimator != null)
					{
						_activeAnimator.SetTrigger(Active);
					}
				}
			}
			else if (_state != 2)
			{
				_state = 2;
				ChangeCounter();
				if (Application.isPlaying && _activeAnimator != null)
				{
					_activeAnimator.SetTrigger(Active);
				}
			}
			string text = Convert.ToString(num).PadLeft(7, '0');
			string text2 = string.Format("{0,3}", num / 10000) + ".";
			string text3 = text.Substring(3, 2);
			string text4 = text.Substring(5, 2);
			SpriteCounter[] rateIntegerCounter = _rateIntegerCounter;
			foreach (SpriteCounter obj in rateIntegerCounter)
			{
				if ((object)obj != null)
				{
					obj.ChangeText(text2);
				}
			}
			rateIntegerCounter = _rateDecimal12Counter;
			foreach (SpriteCounter obj2 in rateIntegerCounter)
			{
				if ((object)obj2 != null)
				{
					obj2.ChangeText(text3);
				}
			}
			rateIntegerCounter = _rateDecimal34Counter;
			foreach (SpriteCounter obj3 in rateIntegerCounter)
			{
				if ((object)obj3 != null)
				{
					obj3.ChangeText(text4);
				}
			}
		}

		private void ChangeCounter()
		{
			_parsentImage.ChangeSprite(_state);
			if (_parsentShadowImage != null)
			{
				_parsentShadowImage.color = _fontDatas[_state].ShadowColor;
			}
			SpriteCounter obj = _rateIntegerCounter[0];
			if ((object)obj != null)
			{
				obj.SetColor(_fontDatas[_state].ShadowColor);
			}
			SpriteCounter obj2 = _rateIntegerCounter[1];
			if ((object)obj2 != null)
			{
				obj2.SetColor(_fontDatas[_state].Base01Color);
			}
			SpriteCounter obj3 = _rateIntegerCounter[2];
			if ((object)obj3 != null)
			{
				obj3.SetColor(_fontDatas[_state].Base02Color);
			}
			SpriteCounter obj4 = _rateIntegerCounter[3];
			if ((object)obj4 != null)
			{
				obj4.SetSpriteSheet(CommonPrefab.GetAchieveIntSprites(_state));
			}
			SpriteCounter obj5 = _rateDecimal12Counter[0];
			if ((object)obj5 != null)
			{
				obj5.SetColor(_fontDatas[_state].ShadowColor);
			}
			SpriteCounter obj6 = _rateDecimal12Counter[1];
			if ((object)obj6 != null)
			{
				obj6.SetColor(_fontDatas[_state].Base01Color);
			}
			SpriteCounter obj7 = _rateDecimal12Counter[2];
			if ((object)obj7 != null)
			{
				obj7.SetColor(_fontDatas[_state].Base02Color);
			}
			SpriteCounter obj8 = _rateDecimal12Counter[3];
			if ((object)obj8 != null)
			{
				obj8.SetSpriteSheet(CommonPrefab.GetAchieveDecimalSprites(_state));
			}
			SpriteCounter obj9 = _rateDecimal34Counter[0];
			if ((object)obj9 != null)
			{
				obj9.SetColor(_fontDatas[_state].ShadowColor);
			}
			SpriteCounter obj10 = _rateDecimal34Counter[1];
			if ((object)obj10 != null)
			{
				obj10.SetColor(_fontDatas[_state].Base01Color);
			}
			SpriteCounter obj11 = _rateDecimal34Counter[2];
			if ((object)obj11 != null)
			{
				obj11.SetColor(_fontDatas[_state].Base02Color);
			}
			SpriteCounter obj12 = _rateDecimal34Counter[3];
			if ((object)obj12 != null)
			{
				obj12.SetSpriteSheet(CommonPrefab.GetAchieveDecimalSprites(_state));
			}
		}
	}
}
