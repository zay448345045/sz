using System;
using DB;
using IO;
using MAI2.Util;
using Manager;
using UnityEngine;

namespace Monitor.TestMode.SubSequence
{
	public class TestModePageOutputTest : TestModePage
	{
		private enum MenuItem
		{
			ButtonLed_1P = 0,
			BodyLed_1P = 1,
			CircleLed_1P = 2,
			SideLed_1P = 3,
			BillboardLed_1P = 4,
			QrLed_1P = 5,
			ButtonLed_2P = 6,
			BodyLed_2P = 7,
			CircleLed_2P = 8,
			SideLed_2P = 9,
			BillboardLed_2P = 10,
			QrLed_2P = 11,
			CameraLed = 12,
			CameraLedRec = 13,
			CoinBlocker = 14,
			Max = 15
		}

		public enum LedStatus
		{
			Off = 0,
			Red = 1,
			Green = 2,
			Blue = 3,
			White = 4,
			Sequential = 5,
			Max = 6
		}

		private enum AutoBtnPtn
		{
			AllOff = 0,
			White1 = 1,
			White2 = 2,
			White3 = 3,
			White4 = 4,
			White5 = 5,
			White6 = 6,
			White7 = 7,
			White8 = 8,
			End = 9
		}

		private readonly LedBlockID[] _menuItem2LedBlockID = new LedBlockID[15]
		{
			LedBlockID.Button1_1P,
			LedBlockID.Body_1P,
			LedBlockID.Circle_1P,
			LedBlockID.Side_1P,
			LedBlockID.Billboard_1P,
			LedBlockID.QrLed_1P,
			LedBlockID.Button1_2P,
			LedBlockID.Body_2P,
			LedBlockID.Circle_2P,
			LedBlockID.Side_2P,
			LedBlockID.Billboard_2P,
			LedBlockID.QrLed_2P,
			LedBlockID.Cam,
			LedBlockID.CamRec,
			LedBlockID.End
		};

		private bool _isCoinBlockerEnable = true;

		private readonly LedStatus[] _ledStatus = new LedStatus[29];

		private AutoBtnPtn[] _buttonLedAutoTestIndex = new AutoBtnPtn[2];

		private long[] _buttonLedAutoTestCounter = new long[2];

		private readonly bool[] _extcButtonAutoTest = new bool[2];

		protected override void OnCreate()
		{
			base.OnCreate();
			SetCoinBlockerEnable(true);
			MechaManager.SetAllCuOff();
			AllButtonOff();
		}

		protected override void OnUpdateItem(Item item, int index)
		{
			switch ((MenuItem)index)
			{
			case MenuItem.CoinBlocker:
				item.SetValueString(GetCoinBlockerOnOff(_isCoinBlockerEnable));
				break;
			case MenuItem.ButtonLed_1P:
			case MenuItem.ButtonLed_2P:
				item.SetValueString(getRGBLedStatusString(_ledStatus[(int)_menuItem2LedBlockID[index]]));
				break;
			case MenuItem.BodyLed_1P:
			case MenuItem.CircleLed_1P:
			case MenuItem.SideLed_1P:
			case MenuItem.QrLed_1P:
			case MenuItem.BodyLed_2P:
			case MenuItem.CircleLed_2P:
			case MenuItem.SideLed_2P:
			case MenuItem.QrLed_2P:
			case MenuItem.CameraLed:
			case MenuItem.CameraLedRec:
				if (index < 14)
				{
					item.SetValueString(getWhiteLedStatusString(_ledStatus[(int)_menuItem2LedBlockID[index]]));
				}
				break;
			default:
				if (index < 14)
				{
					item.SetValueString(getRGBLedStatusString(_ledStatus[(int)_menuItem2LedBlockID[index]]));
				}
				break;
			}
		}

		protected override void OnSelectItem(Item item, int index)
		{
			switch ((MenuItem)index)
			{
			case MenuItem.CoinBlocker:
				ToggleCoinBlocker();
				return;
			case MenuItem.ButtonLed_1P:
				ToggleButtonLed(LedBlockID.Button1_1P, 0);
				return;
			case MenuItem.ButtonLed_2P:
				ToggleButtonLed(LedBlockID.Button1_2P, 1);
				return;
			case MenuItem.BodyLed_1P:
			case MenuItem.CircleLed_1P:
			case MenuItem.SideLed_1P:
			case MenuItem.QrLed_1P:
			case MenuItem.BodyLed_2P:
			case MenuItem.CircleLed_2P:
			case MenuItem.SideLed_2P:
			case MenuItem.QrLed_2P:
			case MenuItem.CameraLed:
			case MenuItem.CameraLedRec:
			{
				LedBlockID ledBlockID = _menuItem2LedBlockID[index];
				if (ledBlockID.IsValid())
				{
					ToggleWhiteLed(ledBlockID);
				}
				return;
			}
			}
			if (index < 14)
			{
				LedBlockID ledBlockID2 = _menuItem2LedBlockID[index];
				if (ledBlockID2.IsValid())
				{
					ToggleRgbLed(ledBlockID2);
				}
			}
		}

		protected override void OnUpdate()
		{
			for (int i = 0; i < 2; i++)
			{
				if (_extcButtonAutoTest[i])
				{
					_buttonLedAutoTestCounter[i] += GameManager.GetGameMSecAdd();
					int num = (int)_buttonLedAutoTestCounter[i] / 500;
					if (num >= 9)
					{
						_buttonLedAutoTestCounter[i] = 0L;
					}
					DispAutoButtonLed(i, (AutoBtnPtn)num);
				}
			}
		}

		protected override void Destroy()
		{
			SetCoinBlockerEnable(true);
			MechaManager.SetAllCuOff();
			AllButtonOff();
		}

		private void ToggleButtonLed(LedBlockID ledBlock, int index)
		{
			LedStatus ledStatus = _ledStatus[ledBlock.GetEnumValue()] + 1;
			if (ledStatus >= LedStatus.Max)
			{
				ledStatus = LedStatus.Off;
			}
			_ledStatus[ledBlock.GetEnumValue()] = ledStatus;
			_extcButtonAutoTest[index] = false;
			if (ledStatus != LedStatus.Sequential)
			{
				MechaManager.LedIf[index].SetColorMulti(getRGBLedStatusColor(ledStatus), 0);
				return;
			}
			_buttonLedAutoTestCounter[index] = 0L;
			_extcButtonAutoTest[index] = true;
		}

		private void ToggleCoinBlocker()
		{
			bool coinBlockerEnable = !_isCoinBlockerEnable;
			SetCoinBlockerEnable(coinBlockerEnable);
		}

		private void ToggleRgbLed(LedBlockID ledBlock)
		{
			LedStatus ledStatus = _ledStatus[ledBlock.GetEnumValue()] + 1;
			if (ledStatus > LedStatus.White)
			{
				ledStatus = LedStatus.Off;
			}
			SetRgbLedStatus(ledBlock, ledStatus);
		}

		private void ToggleWhiteLed(LedBlockID ledBlock)
		{
			LedStatus ledStatus = _ledStatus[ledBlock.GetEnumValue()] + 1;
			if (ledStatus >= LedStatus.Green)
			{
				ledStatus = LedStatus.Off;
			}
			SetWhiteLedStatus(ledBlock, ledStatus);
		}

		private void SetCoinBlockerEnable(bool flag)
		{
			_isCoinBlockerEnable = flag;
			Singleton<OperationManager>.Instance.SetCoinBlockerMode(CoinBlocker.Mode.TestMode, flag);
		}

		public string GetCoinBlockerOnOff(bool flag)
		{
			if (!flag)
			{
				return TestmodeOutputID.BlockerOff.GetName();
			}
			return TestmodeOutputID.BlockerOn.GetName();
		}

		private void AllButtonOff()
		{
			for (int i = 0; i < MechaManager.LedIf.Length; i++)
			{
				MechaManager.LedIf[i].SetColorMulti(Color.black, 0);
				_extcButtonAutoTest[i] = false;
				_buttonLedAutoTestCounter[i] = 0L;
				_buttonLedAutoTestIndex[i] = AutoBtnPtn.End;
			}
		}

		private void SetRgbLedStatus(LedBlockID ledBlock, LedStatus ledStatus)
		{
			_ledStatus[ledBlock.GetEnumValue()] = ledStatus;
			ledBlock.SetColor(getRGBLedStatusColor(ledStatus));
		}

		private void SetWhiteLedStatus(LedBlockID ledBlock, LedStatus ledStatus)
		{
			_ledStatus[ledBlock.GetEnumValue()] = ledStatus;
			ledBlock.SetColor(getWhiteLedStatusColor(ledStatus));
		}

		private string getRGBLedStatusString(LedStatus ledStatus)
		{
			switch (ledStatus)
			{
			case LedStatus.Red:
				return "ON(RED)";
			case LedStatus.Green:
				return "ON(GREEN)";
			case LedStatus.Blue:
				return "ON(BLUE)";
			case LedStatus.White:
				return "ON(WHITE)";
			case LedStatus.Sequential:
				return "ON(SEQUENTIAL)";
			default:
				return "OFF";
			}
		}

		private string getWhiteLedStatusString(LedStatus ledStatus)
		{
			if (ledStatus == LedStatus.Off || ledStatus != LedStatus.Red)
			{
				return "OFF";
			}
			return "ON";
		}

		private Color getRGBLedStatusColor(LedStatus ledStatus)
		{
			switch (ledStatus)
			{
			case LedStatus.Red:
				return Color.red;
			case LedStatus.Green:
				return Color.green;
			case LedStatus.Blue:
				return Color.blue;
			case LedStatus.White:
				return Color.white;
			default:
				return Color.black;
			}
		}

		private Color getWhiteLedStatusColor(LedStatus ledStatus)
		{
			if (ledStatus == LedStatus.Off || ledStatus != LedStatus.Red)
			{
				return Color.black;
			}
			return Color.white;
		}

		private void DispAutoButtonLed(int monitor, AutoBtnPtn tempIndex)
		{
			bool flag = false;
			if (_buttonLedAutoTestIndex[monitor] != tempIndex)
			{
				_buttonLedAutoTestIndex[monitor] = tempIndex;
				flag = true;
			}
			if (flag)
			{
				switch (tempIndex)
				{
				case AutoBtnPtn.AllOff:
				case AutoBtnPtn.End:
					MechaManager.LedIf[monitor].SetColorMulti(Color.black, 0);
					break;
				case AutoBtnPtn.White1:
				case AutoBtnPtn.White2:
				case AutoBtnPtn.White3:
				case AutoBtnPtn.White4:
				case AutoBtnPtn.White5:
				case AutoBtnPtn.White6:
				case AutoBtnPtn.White7:
				case AutoBtnPtn.White8:
				{
					int num = (int)(tempIndex - 1);
					MechaManager.LedIf[monitor].SetColor((byte)num, Color.white);
					break;
				}
				}
			}
		}

		protected override string GetLabelString(int index)
		{
			return ((TestmodeOutputID)Enum.Parse(typeof(TestmodeOutputID), GetLabelName(index))).GetName();
		}

		protected override string GetTitleString(int index)
		{
			return ((TestmodeOutputID)Enum.Parse(typeof(TestmodeOutputID), GetTitleName(index))).GetName();
		}
	}
}
