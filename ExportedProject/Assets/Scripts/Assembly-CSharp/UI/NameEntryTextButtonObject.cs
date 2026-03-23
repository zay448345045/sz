using IO;

namespace UI
{
	public class NameEntryTextButtonObject : CommonButtonObject
	{
		protected override void SetTrigger(string trigger)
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
				if (c != 'A')
				{
					if (c != 'N' || !(trigger == "NonActive"))
					{
						return;
					}
					break;
				}
				if (!(trigger == "Activated"))
				{
					return;
				}
				goto IL_00ea;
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
					goto IL_00ea;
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
				goto IL_00ea;
			case 3:
				if (!(trigger == "Out"))
				{
					return;
				}
				break;
			case 8:
				if (!(trigger == "Disabled"))
				{
					return;
				}
				break;
			case 7:
				if (!(trigger == "Pressed"))
				{
					return;
				}
				break;
			case 5:
			case 6:
				return;
				IL_00ea:
				MechaManager.LedIf[MonitorIndex].SetColorButton((byte)ButtonIndex, CommonButtonObject.LedColors32(_ledColor));
				return;
			}
			MechaManager.LedIf[MonitorIndex].SetColorButton((byte)ButtonIndex, CommonButtonObject.LedColors32(LedColors.Black));
		}
	}
}
