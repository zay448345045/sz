using DB;
using MAI2.Util;
using Manager;
using Monitor;
using UnityEngine;

namespace Process
{
	public class UnlockProcess : ProcessBase
	{
		public enum UnlockSequence
		{
			Init = 0,
			GotoEnd = 1,
			Wait = 2,
			Disp = 3,
			DispEnd = 4,
			Release = 5
		}

		private UnlockSequence _state = UnlockSequence.Wait;

		private UnlockMonitor[] _monitors;

		private int _timer;

		public UnlockProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/Unlock/UnlockProcess");
			_monitors = new UnlockMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<UnlockMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<UnlockMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].SetAssetManager(container.assetManager);
				_monitors[i].Initialize(i, Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry);
			}
			bool flag = false;
			for (int j = 0; j < _monitors.Length; j++)
			{
				flag |= _monitors[j].IsUnlock();
			}
			if (!flag)
			{
				_state = UnlockSequence.GotoEnd;
			}
			else
			{
				container.processManager.NotificationFadeIn();
			}
		}

		public override void OnUpdate()
		{
			switch (_state)
			{
			case UnlockSequence.GotoEnd:
				_state = UnlockSequence.DispEnd;
				break;
			case UnlockSequence.Init:
				_state = UnlockSequence.Wait;
				break;
			case UnlockSequence.Wait:
			{
				_state = UnlockSequence.Disp;
				for (int j = 0; j < _monitors.Length; j++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(j).IsEntry && !_monitors[j].IsUnlock())
					{
						container.processManager.EnqueueMessage(j, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
					}
				}
				break;
			}
			case UnlockSequence.Disp:
			{
				for (int k = 0; k < _monitors.Length; k++)
				{
					if (_monitors[k].IsEnableSkip() && InputManager.GetButtonDown(k, InputManager.ButtonSetting.Button04))
					{
						_monitors[k].SkipAnime();
						container.processManager.EnqueueMessage(k, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
					}
				}
				if (!_monitors[0].IsPlaying() && !_monitors[1].IsPlaying())
				{
					_state = UnlockSequence.DispEnd;
					for (int l = 0; l < _monitors.Length; l++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(l).IsEntry)
						{
							container.processManager.CloseWindow(l);
						}
					}
				}
				_timer++;
				break;
			}
			case UnlockSequence.DispEnd:
			{
				bool flag = true;
				for (int i = 0; i < _monitors.Length; i++)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					if (userData.MapList.Count != 0 && userData.IsEntry && !userData.IsGuest())
					{
						flag = false;
						break;
					}
				}
				if (GameManager.IsFreedomMapSkip())
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (GameManager.IsCourseMode)
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (!GameManager.IsFinalTrack(GameManager.MusicTrackNumber) && GameManager.CategoryIndex != 196 && GameManager.CategoryIndex != 195)
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (flag)
				{
					container.processManager.AddProcess(new MapResultProcess(container), 50);
					container.processManager.ReleaseProcess(this);
				}
				else
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new MapResultProcess(container)), 50);
				}
				_state = UnlockSequence.Release;
				break;
			}
			case UnlockSequence.Release:
				return;
			}
			UnlockMonitor[] monitors = _monitors;
			for (int m = 0; m < monitors.Length; m++)
			{
				monitors[m].ViewUpdate();
			}
		}

		public override void OnLateUpdate()
		{
		}

		public override void OnRelease()
		{
			if (_monitors == null)
			{
				return;
			}
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i] != null)
				{
					Object.Destroy(_monitors[i].gameObject);
				}
			}
		}
	}
}
