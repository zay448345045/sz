using System;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Manager;
using Monitor;
using Process.MusicSelectInfo;
using UnityEngine;

namespace Process
{
	public class TutorialSelectProces : ProcessBase
	{
		public enum TutorialSelectSequence
		{
			Init = 0,
			Wait = 1,
			DispWait = 2,
			Disp = 3,
			DispEnd = 4,
			Release = 5
		}

		private TutorialSelectSequence _state;

		private TutorialSelectMonitor[] _monitors;

		private float _timeCounter;

		private TutorialSelectMonitor.EntryStatus _entryStatus;

		public TutorialSelectProces(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/TutorialSelect/TutorialSelectProcess");
			_monitors = new TutorialSelectMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<TutorialSelectMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<TutorialSelectMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].Initialize(i, Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry);
			}
			_entryStatus = TutorialSelectMonitor.EntryStatus.None;
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case TutorialSelectSequence.Init:
				_state = TutorialSelectSequence.Wait;
				break;
			case TutorialSelectSequence.Wait:
			{
				_timeCounter += Time.deltaTime;
				if (!(_timeCounter >= 1f))
				{
					break;
				}
				_timeCounter = 0f;
				_state = TutorialSelectSequence.DispWait;
				for (int num3 = 0; num3 < _monitors.Length; num3++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(num3).IsEntry)
					{
						_monitors[num3].Play();
					}
				}
				container.processManager.NotificationFadeIn();
				break;
			}
			case TutorialSelectSequence.DispWait:
			{
				if (!_monitors[0].IsStartDispEnd() || !_monitors[1].IsStartDispEnd())
				{
					break;
				}
				Action both = delegate
				{
					if (_entryStatus == TutorialSelectMonitor.EntryStatus.None)
					{
						_entryStatus = TutorialSelectMonitor.EntryStatus.NotTutorialSelect;
					}
				};
				container.processManager.PrepareTimer(10, 0, false, both);
				_state = TutorialSelectSequence.Disp;
				_timeCounter = 0f;
				for (int num = 0; num < _monitors.Length; num++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(num).IsEntry)
					{
						_monitors[num].Loop();
					}
				}
				break;
			}
			case TutorialSelectSequence.Disp:
			{
				if (_entryStatus == TutorialSelectMonitor.EntryStatus.None)
				{
					break;
				}
				_state = TutorialSelectSequence.DispEnd;
				_timeCounter = 0f;
				for (int num2 = 0; num2 < _monitors.Length; num2++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(num2).IsEntry)
					{
						if (_entryStatus == TutorialSelectMonitor.EntryStatus.BasicTutorialSelect)
						{
							SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000036, num2);
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, num2);
							_monitors[num2].SelectBasicTutorialSelect();
							GameManager.TutorialPlayed = GameManager.TutorialEnum.BasicPlay;
						}
						else if (_entryStatus == TutorialSelectMonitor.EntryStatus.NewTutorialSelect)
						{
							SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000036, num2);
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, num2);
							_monitors[num2].SelectNewTutorialSelect();
							GameManager.TutorialPlayed = GameManager.TutorialEnum.NewPlay;
						}
						else if (_entryStatus == TutorialSelectMonitor.EntryStatus.NotTutorialSelect)
						{
							_monitors[num2].SelectNotTutorialSelect();
							GameManager.TutorialPlayed = GameManager.TutorialEnum.NotPlay;
						}
						container.processManager.CloseWindow(num2);
					}
				}
				break;
			}
			case TutorialSelectSequence.DispEnd:
				_timeCounter += Time.deltaTime;
				if (_timeCounter >= 2f)
				{
					_timeCounter = 0f;
					_state = TutorialSelectSequence.Release;
					if (_entryStatus == TutorialSelectMonitor.EntryStatus.BasicTutorialSelect)
					{
						container.processManager.AddProcess(new FadeProcess(container, this, new TutorialProcess(container)), 50);
					}
					else if (_entryStatus == TutorialSelectMonitor.EntryStatus.NewTutorialSelect)
					{
						container.processManager.AddProcess(new FadeProcess(container, this, new TutorialProcess(container)), 50);
					}
					else
					{
						container.processManager.AddProcess(new FadeProcess(container, this, new MusicSelectInfoProcess(container)), 50);
					}
					_state = TutorialSelectSequence.Release;
					container.processManager.SetVisibleTimers(false);
				}
				break;
			case TutorialSelectSequence.Release:
				return;
			}
			TutorialSelectMonitor[] monitors = _monitors;
			for (int num4 = 0; num4 < monitors.Length; num4++)
			{
				monitors[num4].ViewUpdate();
			}
		}

		protected override void UpdateInput(int monitorId)
		{
			if (_state == TutorialSelectSequence.Disp)
			{
				DetailInputOnDisp(monitorId);
			}
		}

		private void DetailInputOnDisp(int monitorId)
		{
			if (!_monitors[monitorId].IsSelected() && Singleton<UserDataManager>.Instance.GetUserData(monitorId).IsEntry)
			{
				if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E7) || InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B7) || InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B6) || InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button06))
				{
					_entryStatus = TutorialSelectMonitor.EntryStatus.BasicTutorialSelect;
					container.processManager.ForceTimeUp();
				}
				else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E3) || InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B2) || InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B3) || InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button03))
				{
					_entryStatus = TutorialSelectMonitor.EntryStatus.NewTutorialSelect;
					container.processManager.ForceTimeUp();
				}
				else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
				{
					_entryStatus = TutorialSelectMonitor.EntryStatus.NotTutorialSelect;
					container.processManager.ForceTimeUp();
				}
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
					UnityEngine.Object.Destroy(_monitors[i].gameObject);
				}
			}
		}
	}
}
