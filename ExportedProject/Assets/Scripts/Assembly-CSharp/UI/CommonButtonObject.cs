using System.Collections;
using Fx;
using IO;
using Mai2.Mai2Cue;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public class CommonButtonObject : MonoBehaviour
	{
		public enum LedColors
		{
			None = 0,
			White = 1,
			Red = 2,
			Blue = 3,
			Purple = 4,
			Green = 5,
			Orange = 6,
			Yellow = 7,
			Black = 8,
			Basic = 9,
			Advanced = 10,
			Expert = 11,
			Master = 12,
			Remaster = 13,
			Max = 14
		}

		public const string PressedTrigger = "Pressed";

		public const string PressedUpTrigger = "PressedUp";

		public const string Hold = "Hold";

		public const string Idle = "Idle";

		public const string In = "In";

		public const string InReverse = "InReverse";

		public const string Out = "Out";

		public const string Loop = "Loop";

		public const string Disabled = "Disabled";

		public const string Activated = "Activated";

		public const string NonActive = "NonActive";

		public const string PrefubName = "CMN_DecideButton/FX_CMN_DecideButton_v110";

		[SerializeField]
		protected Image _symbolImage;

		[SerializeField]
		[Header("エフェクト発生オブジェクト")]
		private GameObject _effectTarget;

		protected Transform EffectTransform;

		[SerializeField]
		protected Animator ButtonAnimator;

		protected InputManager.ButtonSetting ButtonIndex;

		protected ButtonControllerBase.FlatButtonType flatButtonType;

		protected LedColors _ledColor;

		private Cue _cueIndex = (Cue)(-1);

		protected int MonitorIndex;

		protected bool IsButtonVisible;

		protected bool Initialized;

		private GameObject _particleRootObject;

		protected FX_Controler ParticleControler;

		[SerializeField]
		protected RectTransform RectTransform;

		private Coroutine _disableCoroutine;

		private void Awake()
		{
			if (ButtonAnimator == null)
			{
				ButtonAnimator = GetComponent<Animator>();
			}
			if (RectTransform == null)
			{
				RectTransform = GetComponent<RectTransform>();
			}
			IsButtonVisible = true;
			if (ButtonAnimator != null)
			{
				ButtonAnimator.Rebind();
			}
			if (!(base.transform.parent == null))
			{
				Transform transform = base.transform.parent.Find("CMN_DecideButton/FX_CMN_DecideButton_v110");
				if (transform == null)
				{
					_particleRootObject = Object.Instantiate(Resources.Load<GameObject>("CMN_DecideButton/FX_CMN_DecideButton_v110"), base.transform.parent);
					_particleRootObject.name = _particleRootObject.name.Replace("(Clone)", "");
				}
				else
				{
					_particleRootObject = transform.gameObject;
				}
				if (_effectTarget != null)
				{
					EffectTransform = _effectTarget.transform;
				}
				else
				{
					EffectTransform = base.transform;
				}
				ParticleControler = _particleRootObject.GetComponent<FX_Controler>();
				FX_Controler particleControler = ParticleControler;
				if ((object)particleControler != null)
				{
					particleControler.Stop();
				}
			}
		}

		public void Initialize(int monitorIndex, InputManager.ButtonSetting buttonIndex, LedColors ledColor)
		{
			MonitorIndex = monitorIndex;
			ButtonIndex = buttonIndex;
			_ledColor = ledColor;
			Initialized = true;
		}

		public void ChangeColor(LedColors ledColor, bool nowFlash = false)
		{
			_ledColor = ledColor;
			if (nowFlash && _ledColor != LedColors.None && base.gameObject != null && base.gameObject.activeInHierarchy && IsButtonVisible)
			{
				MechaManager.LedIf[MonitorIndex].SetColorButton((byte)ButtonIndex, LedColors32(_ledColor));
			}
		}

		public virtual void SetSymbol(Sprite synbolSprite, bool isFlip)
		{
			SetSymbolSprite(synbolSprite, isFlip);
			IsButtonVisible = true;
			if (base.gameObject.activeInHierarchy && IsButtonVisible)
			{
				SetTrigger("In");
			}
		}

		public virtual void SetSymbol(ButtonControllerBase.ButtonInformation buttonInfo, bool isFlip)
		{
			SetSymbolSprite(buttonInfo.Image, isFlip);
			ChangeColor(buttonInfo.LedColor);
			SetSE(buttonInfo.Cue);
			IsButtonVisible = true;
			if (base.gameObject.activeInHierarchy && IsButtonVisible)
			{
				SetTrigger("In");
			}
		}

		public virtual void SetFlatButtonSynbolType(ButtonControllerBase.FlatButtonType _flatButtonType)
		{
			flatButtonType = _flatButtonType;
		}

		public virtual ButtonControllerBase.FlatButtonType GetFlatButtonSynbolType()
		{
			return flatButtonType;
		}

		public void SetSymbolStartDisable(Sprite synbolSprite, bool isFlip)
		{
			SetSymbolSprite(synbolSprite, isFlip);
			if (base.gameObject.activeInHierarchy)
			{
				SetActiveImmediateButton(false);
			}
		}

		public virtual void SetSymbolSprite(Sprite synbolSprite, bool isFlip)
		{
			_symbolImage.sprite = synbolSprite;
			_symbolImage.SetNativeSize();
			_symbolImage.transform.localEulerAngles = new Vector3(0f, isFlip ? 180 : 0, 0f);
		}

		public void SetSE(int cueIndex)
		{
			_cueIndex = (Cue)cueIndex;
		}

		public void SetSE(Cue cueIndex)
		{
			_cueIndex = cueIndex;
		}

		public void SetSprite(Sprite synbolSprite, bool isFlip)
		{
			SetSymbolSprite(synbolSprite, isFlip);
		}

		public void ViewUpdate(float syncTime)
		{
			if (base.gameObject.activeSelf && base.gameObject.activeInHierarchy)
			{
				ButtonAnimator.SetFloat("SyncTimer", syncTime);
			}
		}

		public virtual void Pressed()
		{
			if (base.gameObject.activeInHierarchy)
			{
				SetTrigger("Pressed");
				if (_cueIndex != (Cue)(-1))
				{
					SoundManager.PlaySE(_cueIndex, MonitorIndex);
				}
				FX_Controler particleControler = ParticleControler;
				if ((object)particleControler != null)
				{
					particleControler.SetTransform(EffectTransform.position);
				}
				FX_Controler particleControler2 = ParticleControler;
				if ((object)particleControler2 != null)
				{
					particleControler2.Play();
				}
			}
		}

		public virtual void PressedFlip(bool isFlip)
		{
			if (base.gameObject.activeInHierarchy)
			{
				if (!isFlip)
				{
					SetTrigger("Pressed");
				}
				else
				{
					SetTrigger("PressedUp");
				}
				if (_cueIndex != (Cue)(-1))
				{
					SoundManager.PlaySE(_cueIndex, MonitorIndex);
				}
				FX_Controler particleControler = ParticleControler;
				if ((object)particleControler != null)
				{
					particleControler.SetTransform(EffectTransform.position);
				}
				FX_Controler particleControler2 = ParticleControler;
				if ((object)particleControler2 != null)
				{
					particleControler2.Play();
				}
			}
		}

		public void PressedOut()
		{
			StartCoroutine(PressedOutCoroutine());
		}

		private IEnumerator PressedOutCoroutine()
		{
			Pressed();
			yield return new WaitForSeconds(0.5f);
			IsButtonVisible = false;
			SetTrigger("Out");
			if (_disableCoroutine == null)
			{
				_disableCoroutine = StartCoroutine(DisableCoroutine());
			}
		}

		public virtual void SetActiveButton(bool isActive)
		{
			if (!isActive)
			{
				MechaManager.LedIf[MonitorIndex].SetColorButton((byte)ButtonIndex, LedColors32(LedColors.Black));
			}
			if (ButtonAnimator == null || !ButtonAnimator.gameObject.activeSelf || !ButtonAnimator.gameObject.activeInHierarchy)
			{
				return;
			}
			if (isActive)
			{
				AnimatorStateInfo currentAnimatorStateInfo = ButtonAnimator.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.IsName("Disabled") || currentAnimatorStateInfo.IsName("Out") || currentAnimatorStateInfo.IsName("Idle"))
				{
					IsButtonVisible = true;
					if (_disableCoroutine != null)
					{
						StopCoroutine(_disableCoroutine);
						_disableCoroutine = null;
					}
					if (base.gameObject.activeInHierarchy)
					{
						SetTrigger("In");
					}
				}
			}
			else if (base.gameObject.activeSelf && base.gameObject.activeInHierarchy && !ButtonAnimator.GetCurrentAnimatorStateInfo(0).IsName("Disabled") && !ButtonAnimator.GetCurrentAnimatorStateInfo(0).IsName("Out"))
			{
				IsButtonVisible = false;
				SetTrigger("Out");
				if (_disableCoroutine == null)
				{
					_disableCoroutine = StartCoroutine(DisableCoroutine());
				}
			}
		}

		public virtual void SetActiveButtonFlip(bool isActive, bool isFlip = false)
		{
			if (!isActive)
			{
				MechaManager.LedIf[MonitorIndex].SetColorButton((byte)ButtonIndex, LedColors32(LedColors.Black));
			}
			if (ButtonAnimator == null || !ButtonAnimator.gameObject.activeSelf || !ButtonAnimator.gameObject.activeInHierarchy)
			{
				return;
			}
			if (isActive)
			{
				AnimatorStateInfo currentAnimatorStateInfo = ButtonAnimator.GetCurrentAnimatorStateInfo(0);
				if (!currentAnimatorStateInfo.IsName("Disabled") && !currentAnimatorStateInfo.IsName("Out") && !currentAnimatorStateInfo.IsName("Idle"))
				{
					return;
				}
				IsButtonVisible = true;
				if (_disableCoroutine != null)
				{
					StopCoroutine(_disableCoroutine);
					_disableCoroutine = null;
				}
				if (base.gameObject.activeInHierarchy)
				{
					if (!isFlip)
					{
						SetTrigger("In");
					}
					else
					{
						SetTrigger("InReverse");
					}
				}
			}
			else if (base.gameObject.activeSelf && base.gameObject.activeInHierarchy && !ButtonAnimator.GetCurrentAnimatorStateInfo(0).IsName("Disabled") && !ButtonAnimator.GetCurrentAnimatorStateInfo(0).IsName("Out"))
			{
				IsButtonVisible = false;
				SetTrigger("Out");
				if (_disableCoroutine == null)
				{
					_disableCoroutine = StartCoroutine(DisableCoroutine());
				}
			}
		}

		public void SetNonActive(bool isShow)
		{
			SetTrigger(isShow ? "Activated" : "NonActive");
		}

		public void SetActiveImmediateButton(bool isActive)
		{
			SetTrigger(isActive ? "In" : "Disabled");
			IsButtonVisible = isActive;
		}

		public void SetLoop()
		{
			SetTrigger("Loop");
		}

		public void SetHold()
		{
			SetTrigger("Hold");
		}

		private IEnumerator DisableCoroutine()
		{
			yield return new WaitForSeconds(0.5f);
			Image symbolImage = _symbolImage;
			if ((object)symbolImage != null)
			{
				symbolImage.SetNativeSize();
			}
			_disableCoroutine = null;
		}

		public bool IsVisible()
		{
			return IsButtonVisible;
		}

		public static Color32 LedColors32(LedColors cols)
		{
			switch (cols)
			{
			case LedColors.White:
				return CommonScriptable.GetLedSetting().ButtonReactionColor;
			case LedColors.Red:
				return CommonScriptable.GetLedSetting().ButtonYesColor;
			case LedColors.Blue:
				return CommonScriptable.GetLedSetting().ButtonNoColor;
			case LedColors.Purple:
				return CommonScriptable.GetLedSetting().ButtonDetailSettingColor;
			case LedColors.Green:
				return CommonScriptable.GetLedSetting().ButtonTimeSkipColor;
			case LedColors.Orange:
				return CommonScriptable.GetLedSetting().ButtonUploadColor;
			case LedColors.Yellow:
				return CommonScriptable.GetLedSetting().ButtonCriticalColor;
			case LedColors.Black:
				return new Color32(0, 0, 0, byte.MaxValue);
			case LedColors.Basic:
				return CommonScriptable.GetLedSetting().ButtonBasicColor;
			case LedColors.Advanced:
				return CommonScriptable.GetLedSetting().ButtonAdvancesColor;
			case LedColors.Expert:
				return CommonScriptable.GetLedSetting().ButtonExpertColor;
			case LedColors.Master:
				return CommonScriptable.GetLedSetting().ButtonMasterColor;
			case LedColors.Remaster:
				return CommonScriptable.GetLedSetting().ButtonReMasterColor;
			default:
				return new Color32(0, 0, 0, byte.MaxValue);
			}
		}

		protected virtual void SetTrigger(string trigger)
		{
			ButtonAnimator.SetTrigger(trigger);
			if (_ledColor == LedColors.None)
			{
				return;
			}
			bool initialized = Initialized;
			if (trigger == null)
			{
				return;
			}
			switch (trigger.Length)
			{
			default:
				return;
			case 9:
			{
				char c = trigger[0];
				if ((uint)c <= 73u)
				{
					switch (c)
					{
					default:
						return;
					case 'I':
						if (!(trigger == "InReverse"))
						{
							return;
						}
						break;
					case 'A':
						if (!(trigger == "Activated"))
						{
							return;
						}
						break;
					}
					goto IL_011c;
				}
				if (c != 'N')
				{
					if (c != 'P' || !(trigger == "PressedUp"))
					{
						return;
					}
					break;
				}
				if (!(trigger == "NonActive"))
				{
					return;
				}
				goto IL_0140;
			}
			case 4:
			{
				char c = trigger[0];
				if (c != 'H')
				{
					if (c != 'L' || !(trigger == "Loop"))
					{
						return;
					}
					goto IL_011c;
				}
				if (!(trigger == "Hold"))
				{
					return;
				}
				break;
			}
			case 2:
				if (!(trigger == "In"))
				{
					return;
				}
				goto IL_011c;
			case 3:
				if (!(trigger == "Out"))
				{
					return;
				}
				goto IL_0140;
			case 8:
				if (!(trigger == "Disabled"))
				{
					return;
				}
				goto IL_0140;
			case 7:
				if (!(trigger == "Pressed"))
				{
					return;
				}
				break;
			case 5:
			case 6:
				return;
				IL_011c:
				MechaManager.LedIf[MonitorIndex].SetColorButton((byte)ButtonIndex, LedColors32(_ledColor));
				return;
				IL_0140:
				MechaManager.LedIf[MonitorIndex].SetColorButton((byte)ButtonIndex, LedColors32(LedColors.Black));
				return;
			}
			MechaManager.LedIf[MonitorIndex].SetColorButtonPressed((byte)ButtonIndex, LedColors32(LedColors.White));
		}
	}
}
