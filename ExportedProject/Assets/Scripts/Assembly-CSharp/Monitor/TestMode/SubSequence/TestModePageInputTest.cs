using System;
using DB;
using Manager;

namespace Monitor.TestMode.SubSequence
{
	public class TestModePageInputTest : TestModePage
	{
		public enum ItemEnum
		{
			Button1P1 = 0,
			Button1P2 = 1,
			Button1P3 = 2,
			Button1P4 = 3,
			Button1P5 = 4,
			Button1P6 = 5,
			Button1P7 = 6,
			Button1P8 = 7,
			Select1P = 8,
			Button2P1 = 9,
			Button2P2 = 10,
			Button2P3 = 11,
			Button2P4 = 12,
			Button2P5 = 13,
			Button2P6 = 14,
			Button2P7 = 15,
			Button2P8 = 16,
			Select2P = 17,
			ServiceButton = 18,
			TestButton = 19
		}

		protected override void OnUpdateItem(Item item, int index)
		{
			base.OnUpdateItem(item, index);
			switch (index)
			{
			case 0:
				item.SetValueOnOff(InputManager.GetButtonPush(0, InputManager.ButtonSetting.Button01));
				break;
			case 9:
				item.SetValueOnOff(InputManager.GetButtonPush(1, InputManager.ButtonSetting.Button01));
				break;
			case 1:
				item.SetValueOnOff(InputManager.GetButtonPush(0, InputManager.ButtonSetting.Button02));
				break;
			case 10:
				item.SetValueOnOff(InputManager.GetButtonPush(1, InputManager.ButtonSetting.Button02));
				break;
			case 2:
				item.SetValueOnOff(InputManager.GetButtonPush(0, InputManager.ButtonSetting.Button03));
				break;
			case 11:
				item.SetValueOnOff(InputManager.GetButtonPush(1, InputManager.ButtonSetting.Button03));
				break;
			case 3:
				item.SetValueOnOff(InputManager.GetButtonPush(0, InputManager.ButtonSetting.Button04));
				break;
			case 12:
				item.SetValueOnOff(InputManager.GetButtonPush(1, InputManager.ButtonSetting.Button04));
				break;
			case 4:
				item.SetValueOnOff(InputManager.GetButtonPush(0, InputManager.ButtonSetting.Button05));
				break;
			case 13:
				item.SetValueOnOff(InputManager.GetButtonPush(1, InputManager.ButtonSetting.Button05));
				break;
			case 5:
				item.SetValueOnOff(InputManager.GetButtonPush(0, InputManager.ButtonSetting.Button06));
				break;
			case 14:
				item.SetValueOnOff(InputManager.GetButtonPush(1, InputManager.ButtonSetting.Button06));
				break;
			case 6:
				item.SetValueOnOff(InputManager.GetButtonPush(0, InputManager.ButtonSetting.Button07));
				break;
			case 15:
				item.SetValueOnOff(InputManager.GetButtonPush(1, InputManager.ButtonSetting.Button07));
				break;
			case 7:
				item.SetValueOnOff(InputManager.GetButtonPush(0, InputManager.ButtonSetting.Button08));
				break;
			case 16:
				item.SetValueOnOff(InputManager.GetButtonPush(1, InputManager.ButtonSetting.Button08));
				break;
			case 8:
				item.SetValueOnOff(InputManager.GetButtonPush(0, InputManager.ButtonSetting.Select));
				break;
			case 17:
				item.SetValueOnOff(InputManager.GetButtonPush(1, InputManager.ButtonSetting.Select));
				break;
			case 19:
				item.SetValueOnOff(InputManager.GetSystemInputPush(InputManager.SystemButtonSetting.ButtonTest));
				break;
			case 18:
				item.SetValueOnOff(InputManager.GetSystemInputPush(InputManager.SystemButtonSetting.ButtonService));
				break;
			}
		}

		protected override string GetLabelString(int index)
		{
			return ((TestmodeInputID)Enum.Parse(typeof(TestmodeInputID), GetLabelName(index))).GetName();
		}

		protected override string GetTitleString(int index)
		{
			return ((TestmodeInputID)Enum.Parse(typeof(TestmodeInputID), GetTitleName(index))).GetName();
		}
	}
}
