using System;
using System.Collections.Generic;
using DB;
using Monitor.Entry.Parts.Screens;
using Monitor.Entry.Util;
using Monitor.MapCore;
using Process;
using UnityEngine;

namespace Monitor.Entry.Parts
{
	public class ScreenManager : MapBehaviour
	{
		[SerializeField]
		private BgBlur _bgBlur;

		private Dictionary<ScreenType, EntryScreen> _screens;

		private ScreenType _currentScreenType;

		public void Initialize()
		{
			foreach (Transform item in base.transform)
			{
				item.gameObject.SetActive(true);
			}
			Dictionary<ScreenType, EntryScreen> dictionary = new Dictionary<ScreenType, EntryScreen>();
			dictionary[ScreenType.None] = null;
			dictionary[ScreenType.ConfirmEntry] = GetComponentInChildren<ConfirmEntry>();
			dictionary[ScreenType.ConfirmGuest] = GetComponentInChildren<ConfirmGuest>();
			dictionary[ScreenType.DisplayPleaseWait] = GetComponentInChildren<DisplayPleaseWait>();
			dictionary[ScreenType.ConfirmNewAime] = GetComponentInChildren<ConfirmNewAime>();
			dictionary[ScreenType.ConfirmNewUser] = GetComponentInChildren<ConfirmNewUser>();
			dictionary[ScreenType.ConfirmExistingAime] = GetComponentInChildren<ConfirmExistingAime>();
			dictionary[ScreenType.ConfirmInheritAime] = GetComponentInChildren<ConfirmInheritAime>();
			dictionary[ScreenType.ConfirmFreedom] = GetComponentInChildren<ConfirmFreedom>();
			dictionary[ScreenType.ErrorAime] = GetComponentInChildren<ErrorAime>();
			dictionary[ScreenType.WaitPartner] = GetComponentInChildren<WaitPartner>();
			dictionary[ScreenType.DoneEntry] = GetComponentInChildren<DoneEntry>();
			dictionary[ScreenType.ConfirmFelica] = GetComponentInChildren<ConfirmFelica>();
			dictionary[ScreenType.NoticeFelicaRegistration] = GetComponentInChildren<NoticeFelicaRegistration>();
			dictionary[ScreenType.ConfirmFelicaSite] = GetComponentInChildren<ConfirmFelicaSite>();
			dictionary[ScreenType.DisplayFelicaQR] = GetComponentInChildren<DisplayFelicaQR>();
			dictionary[ScreenType.ConfirmAccessCode] = GetComponentInChildren<ConfirmAccessCode>();
			dictionary[ScreenType.DisplayAccessCodeQR] = GetComponentInChildren<DisplayAccessCodeQR>();
			dictionary[ScreenType.ErrorAccessCode] = GetComponentInChildren<ErrorAccessCode>();
			dictionary[ScreenType.WindowGeneral] = GetComponentInChildren<WindowGeneral>();
			dictionary[ScreenType.ConfirmExistingAimeContinue] = GetComponentInChildren<ConfirmExistingAimeContinue>();
			dictionary[ScreenType.NoticeDataMigration] = GetComponentInChildren<NoticeDataMigration>();
			dictionary[ScreenType.DispFelicaSiteAndQR] = GetComponentInChildren<DisplayFelicaSiteAndQR>();
			_screens = dictionary;
			foreach (Transform item2 in base.transform)
			{
				item2.gameObject.SetActive(false);
			}
		}

		public void OpenScreen(ScreenType type, params object[] args)
		{
			if (_currentScreenType != type)
			{
				RenewalBgBlur(type);
				CloseScreen();
				_screens[type].Open(args);
				_currentScreenType = type;
			}
		}

		public void CloseScreen(bool isEnd = true)
		{
			if (_currentScreenType != ScreenType.None)
			{
				_screens[_currentScreenType].Close(isEnd);
				if (isEnd)
				{
					_currentScreenType = ScreenType.None;
				}
			}
		}

		public void OpenWindow(WindowMessageID windowMessageID, WindowParam param = null)
		{
			_screens[_currentScreenType].OpenCommonWindow(windowMessageID, param);
		}

		public void CloseWindow()
		{
			CloseScreen(false);
		}

		public void LockScreenButtons()
		{
			if (_currentScreenType != ScreenType.WaitPartner)
			{
				_screens[_currentScreenType].LockButtons();
			}
		}

		private void RenewalBgBlur(ScreenType screenNew)
		{
			EntryScreen entryScreen = _screens[_currentScreenType];
			int num = Convert.ToInt32((object)entryScreen != null && entryScreen.UseBlurBg);
			EntryScreen entryScreen2 = _screens[screenNew];
			int num2 = Convert.ToInt32((object)entryScreen2 != null && entryScreen2.UseBlurBg);
			switch ((num << 1) | num2)
			{
			default:
				_bgBlur.ReferenceCanvasGroup = null;
				break;
			case 1:
				_bgBlur.ReferenceCanvasGroup = _screens[screenNew].GetComponent<CanvasGroup>();
				break;
			case 2:
				_bgBlur.ReferenceCanvasGroup = _screens[_currentScreenType].GetComponent<CanvasGroup>();
				break;
			}
		}
	}
}
