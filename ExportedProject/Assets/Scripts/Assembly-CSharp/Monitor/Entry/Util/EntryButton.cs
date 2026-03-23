using System;
using MAI2.Util;
using Manager;
using Monitor.MapCore;
using Monitor.MapCore.Component;
using UI;
using UnityEngine;

namespace Monitor.Entry.Util
{
	public class EntryButton : MapBehaviour
	{
		private EntryButtonUI _ui;

		private DelayComponent _delay;

		private int _cueIndex = -1;

		public bool IsCallActivate;

		public bool IsFinishedActivate;

		public bool IsFinishedDeactivate;

		public Action<EntryButton> OnPress { get; set; }

		public Action<EntryButton> OnPush { get; set; }

		public Func<bool> IsValid { get; set; }

		public bool IsLock { get; set; }

		public bool IsPressed { get; private set; }

		public InputManager.ButtonSetting ButtonSetting
		{
			get
			{
				return _ui.ButtonSetting;
			}
		}

		public CommonButtonObject.LedColors LedColor
		{
			get
			{
				if (IsPressed)
				{
					return CommonButtonObject.LedColors.White;
				}
				return _ui.LedColor;
			}
		}

		public Color32 LedColor32
		{
			get
			{
				return CommonButtonObject.LedColors32(LedColor);
			}
		}

		private void Awake()
		{
			_ui = GetComponent<EntryButtonUI>();
			_delay = base.gameObject.AddComponent<DelayComponent>();
		}

		public void Initialize(InputManager.ButtonSetting buttonSetting, Sprite sprite, CommonButtonObject.LedColors ledColor, int cueIndex)
		{
			_ui.Initialize(base.Monitor.MonitorIndex, buttonSetting, ledColor);
			_ui.SetSymbol(sprite, false);
			_cueIndex = cueIndex;
			IsCallActivate = false;
			IsFinishedActivate = false;
			IsFinishedDeactivate = false;
		}

		public void ChangeButtonSprite(Sprite sprite)
		{
			_ui.SetSymbol(sprite, false);
		}

		public void ChangeButtonColor(CommonButtonObject.LedColors ledColor, bool nowFlash = false)
		{
			_ui.ChangeColor(ledColor, nowFlash);
		}

		public void Activate()
		{
			UpdateColor();
			_ui.SetActiveButton(true);
			IsCallActivate = true;
			IsFinishedActivate = false;
			_delay.StartDelay(0.3f, delegate
			{
				State = StateUpdate;
			});
		}

		public void Deactivate(bool isDestroy = true)
		{
			if (isDestroy)
			{
				SetStateTerminate();
			}
			_ui.SetActiveButton(false);
			_ui.ChangeColor(CommonButtonObject.LedColors.Black, true);
			if (isDestroy)
			{
				IsCallActivate = false;
				IsFinishedActivate = false;
				IsFinishedDeactivate = true;
				if (base.gameObject != null)
				{
					_delay.StartDelay(0.2f, delegate
					{
						UnityEngine.Object.Destroy(base.gameObject);
					});
				}
			}
			if (!isDestroy)
			{
				IsCallActivate = false;
				IsFinishedActivate = false;
				IsFinishedDeactivate = false;
			}
		}

		private void StateUpdate(float deltaTime)
		{
			if (IsCallActivate && !IsFinishedActivate)
			{
				IsFinishedActivate = true;
			}
			if (InputManager.GetButtonLongPush(base.Monitor.MonitorIndex, _ui.ButtonSetting, 125L))
			{
				IsPressed = true;
			}
			else
			{
				IsPressed = false;
			}
			if (IsLock || !UpdateColor() || !InputManager.GetButtonDown(base.Monitor.MonitorIndex, _ui.ButtonSetting))
			{
				return;
			}
			Action<EntryButton> onPress = OnPress;
			if (onPress != null)
			{
				onPress(this);
			}
			_ui.Pressed();
			Singleton<SeManager>.Instance.PlaySE(_cueIndex, base.Monitor.MonitorIndex);
			_delay.StartDelay(0.4f, delegate
			{
				Action<EntryButton> onPush = OnPush;
				if (onPush != null)
				{
					onPush(this);
				}
			});
		}

		private bool UpdateColor()
		{
			Func<bool> isValid = IsValid;
			bool flag = isValid != null && isValid();
			_ui.SetImageColor(flag ? Color.white : Color.gray);
			return flag;
		}

		public void SetSyncTimer(float timer)
		{
			_ui.ViewUpdate(timer);
		}
	}
}
