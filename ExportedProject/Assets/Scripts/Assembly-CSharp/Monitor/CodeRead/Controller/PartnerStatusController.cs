using Process.CodeRead;
using UI.DaisyChainList;
using UnityEngine;

namespace Monitor.CodeRead.Controller
{
	public class PartnerStatusController : CodeReadControllerBase
	{
		protected readonly int BlonzIn = Animator.StringToHash("Partner_Status_Blonz_in");

		protected readonly int SilverIn = Animator.StringToHash("Partner_Status_Silver_in");

		protected readonly int GoldIn = Animator.StringToHash("Partner_Status_Gold_in");

		[SerializeField]
		private GameObject _leftObject;

		[SerializeField]
		private GameObject _rightObject;

		[SerializeField]
		[Header("カードスロットターゲット")]
		private RectTransform _leftCardSlot;

		[SerializeField]
		private RectTransform _rightCardSlot;

		[SerializeField]
		[Header("カードスロットオリジナルオブジェクト")]
		private ReadCodeController _originalCode;

		[SerializeField]
		[Header("効果ダウンターゲット")]
		private RectTransform _parentLeftEffectDown;

		[SerializeField]
		[Header("効果ダウンターゲット")]
		private RectTransform _parentRightEffectDown;

		[SerializeField]
		[Header("効果ダウンオリジナル")]
		private EffectDownController _originalEffectDown;

		private EffectDownController _leftEffectDown;

		private EffectDownController _rightEffectDown;

		private ReadCodeController _leftCode;

		private ReadCodeController _rightCode;

		public void Initialize(int playerIndex, Direction direction)
		{
			Initialize(playerIndex);
			switch (direction)
			{
			case Direction.Left:
				_rightObject.SetActive(false);
				_leftCode = Object.Instantiate(_originalCode, _leftCardSlot);
				_leftCode.gameObject.SetActive(false);
				_leftEffectDown = Object.Instantiate(_originalEffectDown, _parentLeftEffectDown);
				_leftEffectDown.gameObject.SetActive(false);
				break;
			case Direction.Right:
				_leftObject.SetActive(false);
				_rightCode = Object.Instantiate(_originalCode, _rightCardSlot);
				_rightCode.gameObject.SetActive(false);
				_rightEffectDown = Object.Instantiate(_originalEffectDown, _parentRightEffectDown);
				_rightEffectDown.gameObject.SetActive(false);
				break;
			default:
				_rightObject.SetActive(false);
				_leftObject.SetActive(false);
				break;
			}
		}

		public void SetData(CodeReadProcess.ReadCard card, bool isDownEffect, CodeReadProcess.CardStatus status)
		{
			ReadCodeController leftCode = _leftCode;
			if ((object)leftCode != null)
			{
				leftCode.gameObject.SetActive(true);
			}
			ReadCodeController leftCode2 = _leftCode;
			if ((object)leftCode2 != null)
			{
				leftCode2.SetData(card);
			}
			ReadCodeController rightCode = _rightCode;
			if ((object)rightCode != null)
			{
				rightCode.gameObject.SetActive(true);
			}
			ReadCodeController rightCode2 = _rightCode;
			if ((object)rightCode2 != null)
			{
				rightCode2.SetData(card);
			}
			EffectDownController leftEffectDown = _leftEffectDown;
			if ((object)leftEffectDown != null)
			{
				leftEffectDown.gameObject.SetActive(isDownEffect);
			}
			EffectDownController rightEffectDown = _rightEffectDown;
			if ((object)rightEffectDown != null)
			{
				rightEffectDown.gameObject.SetActive(isDownEffect);
			}
			if (isDownEffect)
			{
				EffectDownController leftEffectDown2 = _leftEffectDown;
				if ((object)leftEffectDown2 != null)
				{
					leftEffectDown2.SetData(status);
				}
				EffectDownController rightEffectDown2 = _rightEffectDown;
				if ((object)rightEffectDown2 != null)
				{
					rightEffectDown2.SetData(status);
				}
			}
		}

		public override void Play(AnimationType type)
		{
			if (IsAnimationActive())
			{
				switch (type)
				{
				case AnimationType.In:
					MainAnimator.Play(In);
					break;
				case AnimationType.Out:
					MainAnimator.Play(Out);
					break;
				}
			}
		}

		public void PlayTypeIn(FusionType type)
		{
			if (IsAnimationActive())
			{
				switch (type)
				{
				case FusionType.Blonz:
					MainAnimator.Play(BlonzIn);
					break;
				case FusionType.Silver:
					MainAnimator.Play(SilverIn);
					break;
				case FusionType.Gold:
					MainAnimator.Play(GoldIn);
					break;
				default:
					MainAnimator.Play(In);
					break;
				}
			}
		}
	}
}
