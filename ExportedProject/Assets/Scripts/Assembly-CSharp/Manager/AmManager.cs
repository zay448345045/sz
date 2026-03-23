using AMDaemon;
using IO;
using MAI2.Util;
using MAI2System;

namespace Manager
{
	public class AmManager : SingletonStateMachine<AmManager, AmManager.EState>
	{
		public enum EState
		{
			WaitAmDaemonReady = 0,
			Run = 1
		}

		public bool IsEnableEmoneyExecute = true;

		public bool IsCheckDisableEmoneyBrandID = true;

		public bool IsEmoneyUnconfirm;

		public bool IsReady { get; private set; }

		public VersionNo VersionNo { get; private set; }

		public Backup Backup { get; private set; }

		public Credit Credit { get; private set; }

		public AimeReaderManager AimeReader { get; private set; }

		public EMoney Emoney { get; private set; }

		public bool IsLanAvailable { get; private set; }

		public Accounting Accounting { get; private set; }

		public Network Network { get; private set; }

		public Delivery Delivery { get; private set; }

		public NewTouchPanel[] NewTouchPanel { get; private set; }

		public void Initialize()
		{
		}

		public void Execute()
		{
			updateState(-1f);
		}

		public void Terminate()
		{
			Backup backup = Backup;
			if (backup != null)
			{
				backup.terminate();
			}
			Credit credit = Credit;
			if (credit != null)
			{
				credit.Terminate();
			}
			Accounting accounting = Accounting;
			if (accounting != null)
			{
				accounting.terminate();
			}
			Network network = Network;
			if (network != null)
			{
				network.terminate();
			}
			Delivery delivery = Delivery;
			if (delivery != null)
			{
				delivery.terminate();
			}
			if (NewTouchPanel == null)
			{
				return;
			}
			NewTouchPanel[] newTouchPanel = NewTouchPanel;
			foreach (NewTouchPanel obj in newTouchPanel)
			{
				if (obj != null)
				{
					obj.Terminate();
				}
			}
		}

		public void SetIsLanAvailable(bool isAvailable)
		{
			IsLanAvailable = isAvailable;
		}

		public void StartTouchPanel()
		{
			for (int i = 0; i < NewTouchPanel.Length; i++)
			{
				StartTouchPanel(i);
			}
		}

		public void StartTouchPanel(int index)
		{
			NewTouchPanel[] newTouchPanel = NewTouchPanel;
			if (((newTouchPanel != null) ? newTouchPanel[index] : null) != null)
			{
				NewTouchPanel[index].Initialize((uint)index);
			}
		}

		private void Execute_WaitAmDaemonReady()
		{
			if (!Core.IsReady)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				if (Sequence.IsPlaying(i))
				{
					Sequence.EndPlay(i);
				}
			}
			if (Sequence.IsTest)
			{
				Sequence.EndTest();
			}
			AMDaemon.Version currentVersion = AppImage.CurrentVersion;
			VersionNo = new VersionNo(currentVersion.Major, currentVersion.Minor, currentVersion.Patch);
			Backup = new Backup();
			Backup.initialize();
			Credit = new Credit();
			Credit.Initialize();
			Emoney = new EMoney();
			Emoney.Initialize();
			Accounting = new Accounting();
			Accounting.initialize();
			AimeReader = new AimeReaderManager();
			AimeReader.Initialize();
			Network = new Network();
			Network.initialize();
			Delivery = new Delivery();
			Delivery.initialize();
			IsLanAvailable = true;
			if (NewTouchPanel != null)
			{
				NewTouchPanel[] newTouchPanel = NewTouchPanel;
				foreach (NewTouchPanel obj in newTouchPanel)
				{
					if (obj != null)
					{
						obj.Terminate();
					}
				}
			}
			NewTouchPanel = new NewTouchPanel[2];
			for (int k = 0; k < NewTouchPanel.Length; k++)
			{
				NewTouchPanel[k] = new NewTouchPanel();
				NewTouchPanel[k].Initialize((uint)k);
			}
			IsReady = true;
			setNextState(EState.Run);
		}

		private void Execute_Run()
		{
			Backup.execute();
			Credit.Execute();
			Emoney.Update();
			Accounting.execute();
			AimeReader.Execute();
			Network.execute();
			Delivery.execute();
			NewTouchPanel[] newTouchPanel = NewTouchPanel;
			for (int i = 0; i < newTouchPanel.Length; i++)
			{
				newTouchPanel[i].Execute();
			}
		}
	}
}
