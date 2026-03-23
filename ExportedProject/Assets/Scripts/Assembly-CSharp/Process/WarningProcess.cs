using Monitor;
using UnityEngine;

namespace Process
{
	public class WarningProcess : ProcessBase
	{
		public enum WarningSequence
		{
			Wait = 0,
			Warning = 1,
			Release = 2
		}

		private WarningSequence state;

		private GameObject leftInstance;

		private GameObject rightInstance;

		private WarningMonitor[] monitors;

		private static bool OnceDisp;

		public WarningProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			if (OnceDisp)
			{
				EndWarning();
				return;
			}
			OnceDisp = true;
			GameObject prefs = Resources.Load<GameObject>("Process/Warning/WarningProcess");
			leftInstance = CreateInstanceAndSetParent(prefs, container.LeftMonitor);
			rightInstance = CreateInstanceAndSetParent(prefs, container.RightMonitor);
			monitors = new WarningMonitor[2]
			{
				leftInstance.GetComponent<WarningMonitor>(),
				rightInstance.GetComponent<WarningMonitor>()
			};
			for (int i = 0; i < monitors.Length; i++)
			{
				monitors[i].Initialize(i, true);
			}
			container.processManager.NotificationFadeIn();
		}

		public override void OnUpdate()
		{
			switch (state)
			{
			case WarningSequence.Wait:
			{
				for (int j = 0; j < monitors.Length; j++)
				{
					monitors[j].SetLogoObjectActive(true);
					monitors[j].PlayLogo();
					state = WarningSequence.Warning;
				}
				break;
			}
			case WarningSequence.Warning:
				if (monitors[0].IsLogoAnimationEnd())
				{
					for (int i = 0; i < monitors.Length; i++)
					{
						monitors[i].SetLogoObjectActive(false);
					}
					EndWarning();
				}
				break;
			case WarningSequence.Release:
				break;
			}
		}

		public override void OnLateUpdate()
		{
		}

		public override void OnRelease()
		{
			if ((bool)leftInstance)
			{
				Object.Destroy(leftInstance);
			}
			if ((bool)rightInstance)
			{
				Object.Destroy(rightInstance);
			}
		}

		private void EndWarning()
		{
			state = WarningSequence.Release;
			container.processManager.AddProcess(new CommonProcess(container), 10);
			container.processManager.AddProcess(new AdvertiseProcess(container), 49);
			container.processManager.ReleaseProcess(this);
		}
	}
}
