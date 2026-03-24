using System.Collections;
using JetBrains.Annotations;
using Main;
using Manager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Extensions
{
	public class VirtualSystemButton : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
	{
		[SerializeField] private ButtonType type;

		public enum ButtonType
		{
			[UsedImplicitly] Test = 0,
			[UsedImplicitly] Service,
			[UsedImplicitly] Coin,
			[UsedImplicitly] Aime,
			[UsedImplicitly] Select,
			[UsedImplicitly] RotLock,
			[UsedImplicitly] RotReset,
			[UsedImplicitly] SubMonToggle,
			[UsedImplicitly] GameCtrl_I,
			[UsedImplicitly] GameTrackSkip,
			[UsedImplicitly] GamePause,
			[UsedImplicitly] GameRestart,
			[UsedImplicitly] GameSlow,
			[UsedImplicitly] GameAutoPlay,
			[UsedImplicitly] GamePrev,
			[UsedImplicitly] GameNext,
			[UsedImplicitly] ToolbarToggle,
			[UsedImplicitly] MaskToggle,
			[UsedImplicitly] MouseTouchPanelToggle,
			[UsedImplicitly] FPSToggle,
			Max
		}

		public static bool[] KeyState = new bool[(int)ButtonType.Max];
		public static bool[] KeyDown = new bool[(int)ButtonType.Max];
		private static uint _prev_state = 0;
		public static bool ToolbarVisible = false;
		public static bool FPSVisible = true;
		private static bool MouseTouchPanelVisible = false;
		private static bool MaskVisible = true;
		private static bool AutoPlay = false;

		public GameObject target;
		public GameObject mask;

		public static void Execute() {
			uint newstate = 0;
			for (int i = 0; i < (int)ButtonType.Max; i++) {
				KeyDown[i] = KeyState[i] && (_prev_state & (1<<i)) == 0;
				if (KeyState[i]) {
					newstate |= 1u << i;
				}
			}
			_prev_state = newstate;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			switch (type) {
				case ButtonType.ToolbarToggle:
					ToolbarVisible = !ToolbarVisible;
					target.SetActive(ToolbarVisible);
					break;
				case ButtonType.MaskToggle:
					MaskVisible = !MaskVisible;
					mask.SetActive(MaskVisible);
					break;
				case ButtonType.FPSToggle:
					FPSVisible = !FPSVisible;
					break;
				case ButtonType.MouseTouchPanelToggle:
					MouseTouchPanelVisible = !MouseTouchPanelVisible;
					MouseTouchPanel[] mouseTouchPanel = InputManager.MouseTouchPanel;
					foreach (var t in mouseTouchPanel)
					{
						t.SetVisible(MouseTouchPanelVisible);
					}
					break;
				case ButtonType.GameAutoPlay:
					AutoPlay = !AutoPlay;
					if (AutoPlay)
					{
						GameManager.AutoPlay = (GameManager.AutoPlayMode)(1);
					}
					else
					{
						GameManager.AutoPlay = (GameManager.AutoPlayMode)(0);
					}
					break;
				case ButtonType.RotLock: {
					var main = target.GetComponent<Main.GameMainObject>().main;
						main.RotationLocked = !main.RotationLocked;
					break;
				}
				case ButtonType.RotReset: {
					var main = target.GetComponent<Main.GameMainObject>().main;
					main.RotationReset();
					break;
				}
				case ButtonType.SubMonToggle: {
					var main = target.GetComponent<Main.GameMainObject>().main;
					main.ToggleSubMonitor();
					break;
				}
				case ButtonType.Coin: {
					AMDaemon.Credit.InjectCoin();
					break;
				}
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			KeyState[(int)type] = true;
		}

		void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
		{
			KeyState[(int)type] = false;
		}
	}
}