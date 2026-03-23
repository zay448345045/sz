using System;
using AMDaemon;
using DB;
using MAI2.Util;
using Manager;
using Process;
using UnityEngine.UI;
using Util;

namespace Monitor.TestMode.SubSequence
{
	public class TestModePageTop : TestModePage
	{
		private enum ItemEnum
		{
			Bookkeep = 0,
			Input = 1,
			Output = 2,
			MonitorTest = 3,
			TouchPanel = 4,
			Camera = 5,
			GameSetting = 6,
			GameSystem = 7,
			Aime = 8,
			Close = 9,
			Network = 10,
			Emoney = 11,
			Vfd = 12,
			Accounting = 13,
			DeliveryLog = 14,
			BackupClear = 15,
			SystemTest = 16,
			DeliveryServer = 17,
			Debug_SoundTest = 18,
			Debug_IniSet = 19,
			Debug_EventSet = 20,
			Debug_Led = 21,
			Exit = 22
		}

		private TestModeMonitor _parentMonitor;

		private new void Awake()
		{
			base.Awake();
			base.OnCreate();
			OnFinishCallBack = TestModeExit;
			RawImage rawImage = Utility.findChildRecursive<RawImage>(base.transform, "RawImage");
			if (null != rawImage)
			{
				rawImage.texture = TestModeProcess.TestModeRenderTexture;
			}
		}

		protected override void OnSelectItem(Item item, int index)
		{
			if (index == 16)
			{
				Finish(Result.GoToSystemTest);
			}
		}

		protected override void OnInitializeItem(Item item, int index)
		{
			switch (index)
			{
			case 11:
				if (!SingletonStateMachine<AmManager, AmManager.EState>.Instance.IsEnableEmoneyExecute)
				{
					item.SetState(Item.State.InvisibleTemp);
				}
				break;
			case 14:
				if (!LanInstall.IsServer)
				{
					item.SetState(Item.State.InvisibleTemp);
				}
				break;
			case 18:
			case 19:
			case 21:
				item.SetState(Item.State.InvisibleTemp);
				break;
			case 20:
				item.SetState(Item.State.InvisibleTemp);
				break;
			case 17:
				item.ValueText.text = (LanInstall.IsServer ? TestmodeRootID.Deliver00.GetName() : TestmodeRootID.Deliver01.GetName());
				break;
			case 12:
			case 13:
			case 15:
			case 16:
				break;
			}
		}

		private void TestModeExit(Result result)
		{
			_parentMonitor.IsExit = true;
			_parentMonitor.Result = result;
		}

		public void SetParent(TestModeMonitor parentMonitor)
		{
			_parentMonitor = parentMonitor;
		}

		protected override string GetLabelString(int index)
		{
			return ((TestmodeRootID)Enum.Parse(typeof(TestmodeRootID), GetLabelName(index))).GetName();
		}

		protected override string GetTitleString(int index)
		{
			return ((TestmodeRootID)Enum.Parse(typeof(TestmodeRootID), GetTitleName(index))).GetName();
		}
	}
}
