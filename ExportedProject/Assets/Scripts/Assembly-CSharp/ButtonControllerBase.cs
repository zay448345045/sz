using Mai2.Mai2Cue;
using Manager;
using UI;
using UnityEngine;

public class ButtonControllerBase : MonoBehaviour
{
	public struct ButtonInformation
	{
		public readonly CommonButtonObject.LedColors LedColor;

		public readonly string FileName;

		public readonly Cue Cue;

		public Sprite Image;

		public ButtonInformation(CommonButtonObject.LedColors ledColor, string fileName, Cue cue)
		{
			LedColor = ledColor;
			FileName = "Common/Sprites/Button/" + fileName;
			Cue = cue;
			Image = null;
		}
	}

	public enum FlatButtonType
	{
		Yes = 0,
		No = 1,
		Ok = 2,
		Cancel = 3,
		Skip = 4,
		Next = 5,
		Back = 6,
		TimeSkip = 7,
		Accesscode = 8,
		Agree = 9,
		Disagree = 10,
		Freedom = 11,
		GuestPlay = 12,
		DetailOption = 13,
		TrackStart = 14,
		TutorialSkip = 15,
		NameDelete = 16,
		Upload = 17,
		Plus = 18,
		Minus = 19,
		Set = 20,
		Category = 21,
		Decide = 22,
		TakeIcon = 23,
		Custom = 24,
		Entry = 25,
		Setting = 26,
		SettingBack = 27,
		EMoneyChange = 28,
		GotoArea01 = 29,
		GotoArea02 = 30,
		StampCard01 = 31,
		StampCard02 = 32,
		GivePresent = 33,
		Mission = 34,
		MissionClose = 35,
		Exchange = 36,
		End = 37
	}

	public enum SyncButtonType
	{
		None = 0,
		BalanceCommon = 1,
		End = 2
	}

	protected const string CommonSpritePath = "Common/Sprites/Button/";

	protected const string ArrowSpriteName = "UI_CMN_Arrow";

	protected const string ArrowSelectorSpriteName = "UI_MDS_Btn_Arrow";

	protected const Cue ScrollCue = Cue.SE_SYS_CURSOR;

	protected const Cue TabCue = Cue.SE_SYS_TAB;

	private static bool _isFlatButtonLoaded = false;

	protected static readonly ButtonInformation[] FlatButtonParam = new ButtonInformation[37]
	{
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_Yes", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_No", Cue.SE_SYS_CANCEL),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_OK", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_Cancel", Cue.SE_SYS_CANCEL),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_Skip", Cue.SE_SYS_NEXT),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_NameNext", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_Back", Cue.SE_SYS_CANCEL),
		new ButtonInformation(CommonButtonObject.LedColors.Green, "UI_CMN_Btn_TimeSkip", Cue.SE_SYS_SKIP),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_Accesscode", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_Agree", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_Disagree", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_ENT_Btn_Freedom", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_GuestPlay", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Purple, "UI_CMN_Btn_Option", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_TrackStart", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_TutorialSkip", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_NameDelete", Cue.SE_SYS_CANCEL),
		new ButtonInformation(CommonButtonObject.LedColors.Orange, "UI_CMN_Btn_Upload", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_VolPlus", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_VolMinus", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_Set", Cue.SE_COLLECTION_SET),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_Category", Cue.SE_SYS_CANCEL),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_NameDecide", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_camera", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_Custom", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_Yes", Cue.SE_ENTRY_BUTTON),
		new ButtonInformation(CommonButtonObject.LedColors.Purple, "UI_CMN_Setting_01_Btn", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Purple, "UI_CMN_Setting_02_Btn", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Orange, "UI_CMN_Btn_Emoney", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_GotoOriginalArea", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Green, "UI_CMN_Btn_GotoCollaboArea", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Green, "UI_CMN_Btn_GotoPartnerCard", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Blue, "UI_CMN_Btn_GotoOtherCard", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_Present", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Yellow, "UI_CMN_Btn_Mission_01", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Yellow, "UI_CMN_Btn_Mission_02", Cue.SE_SYS_FIX),
		new ButtonInformation(CommonButtonObject.LedColors.Red, "UI_CMN_Btn_Exchange", Cue.SE_SYS_FIX)
	};

	protected static Sprite ArrowSprite;

	protected static Sprite ArrowSelectorSprite;

	[SerializeField]
	protected Transform[] _positions;

	protected CommonButtonObject[] CommonButtons;

	protected bool IsActive;

	protected int MonitorIndex;

	protected float SyncTimer;

	public static ButtonInformation GetFlatButtonParam(int index)
	{
		int num = FlatButtonParam.Length;
		return GetFlatButtonParam((FlatButtonType)index);
	}

	public static ButtonInformation GetFlatButtonParam(FlatButtonType type)
	{
		int num = FlatButtonParam.Length;
		return FlatButtonParam[(int)type];
	}

	protected void SetCommonButtons(params CommonButtonObject[] buttons)
	{
		CommonButtons = new CommonButtonObject[buttons.Length];
		CommonButtons = buttons;
		SetAnimationActive(true);
	}

	public virtual void Initialize(int monitorIndex)
	{
		MonitorIndex = monitorIndex;
		SetAnimationActive(true);
	}

	public static void LoadDefaultResources()
	{
		if (!_isFlatButtonLoaded)
		{
			for (int i = 0; i < FlatButtonParam.Length; i++)
			{
				FlatButtonParam[i].Image = Resources.Load<Sprite>(FlatButtonParam[i].FileName);
			}
			ArrowSprite = Resources.Load<Sprite>("Common/Sprites/Button/UI_CMN_Arrow");
			ArrowSelectorSprite = Resources.Load<Sprite>("Common/Sprites/Button/UI_MDS_Btn_Arrow");
			_isFlatButtonLoaded = true;
		}
	}

	protected void SetAnimationActive(bool isActive)
	{
		IsActive = isActive;
	}

	public virtual void ViewUpdate(float gameMsecAdd)
	{
		if (!IsActive)
		{
			return;
		}
		SyncTimer += gameMsecAdd / 1000f;
		for (int i = 0; i < CommonButtons.Length; i++)
		{
			if (CommonButtons[i] != null)
			{
				CommonButtons[i].ViewUpdate(SyncTimer);
			}
		}
		if (SyncTimer > 1f)
		{
			SyncTimer = 0f;
		}
	}

	public virtual void SetVisible(bool visible, params int[] ids)
	{
		if (!IsActive)
		{
			return;
		}
		foreach (int num in ids)
		{
			CommonButtonObject obj = CommonButtons[num];
			if ((object)obj != null)
			{
				obj.SetActiveButton(visible);
			}
		}
	}

	public virtual void SetVisibleFlip(bool visible, bool isFlip = false, params int[] ids)
	{
		if (!IsActive)
		{
			return;
		}
		foreach (int num in ids)
		{
			CommonButtonObject obj = CommonButtons[num];
			if ((object)obj != null)
			{
				obj.SetActiveButtonFlip(visible, isFlip);
			}
		}
	}

	public void SetVisible(bool visible, params InputManager.ButtonSetting[] buttons)
	{
		if (!IsActive)
		{
			return;
		}
		for (int i = 0; i < buttons.Length; i++)
		{
			int num = (int)buttons[i];
			if (CommonButtons[num] != null)
			{
				CommonButtons[num].SetActiveButton(visible);
			}
		}
	}

	public void SetVisibleFlip(bool visible, bool isFlip = false, params InputManager.ButtonSetting[] buttons)
	{
		if (!IsActive)
		{
			return;
		}
		for (int i = 0; i < buttons.Length; i++)
		{
			int num = (int)buttons[i];
			if (CommonButtons[num] != null)
			{
				CommonButtons[num].SetActiveButtonFlip(visible, isFlip);
			}
		}
	}

	public void SetVisibleImmediate(bool isVisible, params int[] ids)
	{
		if (!IsActive)
		{
			return;
		}
		foreach (int num in ids)
		{
			if (CommonButtons[num] != null)
			{
				CommonButtons[num].SetActiveImmediateButton(isVisible);
			}
		}
	}

	public void SetShow(bool isShow, params int[] ids)
	{
		if (!IsActive)
		{
			return;
		}
		foreach (int num in ids)
		{
			if (CommonButtons[num] != null)
			{
				CommonButtons[num].SetNonActive(isShow);
			}
		}
	}

	public virtual void SetAnimationActive(int index)
	{
		if (IsActive && CommonButtons[index] != null)
		{
			CommonButtons[index].Pressed();
		}
	}

	public virtual void SetAnimationActiveFlip(int index, bool isFlip = false)
	{
		if (IsActive && CommonButtons[index] != null)
		{
			if (!isFlip)
			{
				CommonButtons[index].Pressed();
			}
			else
			{
				CommonButtons[index].PressedFlip(isFlip);
			}
		}
	}

	public virtual void ChangeButtonSymbol(InputManager.ButtonSetting button, int index)
	{
	}

	public virtual void SyncButtonViewUpdate(float gameMsecAdd, SyncButtonType type)
	{
		if (!IsActive)
		{
			return;
		}
		SyncTimer += gameMsecAdd / 1000f;
		if (type == SyncButtonType.BalanceCommon)
		{
			int num = 0;
			num = 5;
			if (CommonButtons[num] != null)
			{
				CommonButtons[num].ViewUpdate(SyncTimer);
			}
			num = 6;
			if (CommonButtons[num] != null)
			{
				CommonButtons[num].ViewUpdate(SyncTimer);
			}
		}
		if (SyncTimer > 1f)
		{
			SyncTimer = 0f;
		}
	}
}
