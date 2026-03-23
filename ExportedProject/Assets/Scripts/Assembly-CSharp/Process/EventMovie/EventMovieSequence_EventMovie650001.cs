using Mai2.Mai2Cue;
using Manager;
using Monitor.EventMovie;
using UnityEngine;

namespace Process.EventMovie
{
	public class EventMovieSequence_EventMovie650001 : EventMovieSequenceBase
	{
		private enum ActionPhase
		{
			Start = 0,
			InputCommand = 1,
			End = 2
		}

		public int _animationLoopTimes;

		private ActionPhase _actionPhase;

		public override void Initialize(SequenceInitializeArguments initializeArguments)
		{
			base.Initialize(initializeArguments);
			_animationLoopTimes = 0;
			GameObject specialEffectPrefab = AssetManager.Instance().GetSpecialEffectPrefab("UI_EventMovie650001_Dialog");
			GameObject specialEffectPrefab2 = AssetManager.Instance().GetSpecialEffectPrefab("UI_EventMovie650001_Arrow");
			EventMovieMonitor[] monitors = _monitors;
			foreach (EventMovieMonitor obj in monitors)
			{
				obj.InstantiateSpecialDialog(specialEffectPrefab, _constructorArguments._windowParam.text);
				obj.InstantiatePauseAnimator(specialEffectPrefab2);
			}
		}

		protected override void UpdateProcessState_StartWait()
		{
			if (_stopwatch.ElapsedMilliseconds > 1000)
			{
				_gameMovie.Play(0);
				SoundManager.PlaySE(Cue.SE_KAITAI_FINAL_01, (int)_constructorArguments._playMonitorType);
				_stopwatch.Restart();
				_state = ProcessState.Start;
			}
		}

		protected override void UpdateProcessState_Start()
		{
			if (_constructorArguments._playMonitorType == EventMovieProcess.PlayMonitorType.Left || _constructorArguments._playMonitorType == EventMovieProcess.PlayMonitorType.Right)
			{
				if (_gameMovie.GetTime(0) >= 3300)
				{
					_gameMovie.Pause(0, true);
					_stopwatch.Restart();
					_monitors[(int)_constructorArguments._playMonitorType].PlayPauseAnimation("Loop");
					_animationLoopTimes = 1;
					SoundManager.PlaySE(Cue.SE_KAITAI_FINAL_02, (int)_constructorArguments._playMonitorType);
					_monitors[(int)_constructorArguments._playMonitorType].StartBlurFadeIn(0.2f);
					_state = ProcessState.ActionInMovie;
					_actionPhase = ActionPhase.Start;
				}
			}
			else
			{
				_state = ProcessState.Release;
			}
		}

		protected override void UpdateProcessState_ActionInMovie()
		{
			if (_constructorArguments._playMonitorType != EventMovieProcess.PlayMonitorType.Left && _constructorArguments._playMonitorType != EventMovieProcess.PlayMonitorType.Right)
			{
				return;
			}
			if (_actionPhase != ActionPhase.End)
			{
				int pauseAnimationLoopTimes = _monitors[(int)_constructorArguments._playMonitorType].GetPauseAnimationLoopTimes();
				if (pauseAnimationLoopTimes > 0 && _animationLoopTimes != pauseAnimationLoopTimes)
				{
					SoundManager.PlaySE(Cue.SE_KAITAI_FINAL_02, (int)_constructorArguments._playMonitorType);
					_animationLoopTimes = pauseAnimationLoopTimes;
				}
			}
			switch (_actionPhase)
			{
			case ActionPhase.Start:
				_pauseActionCommand = new InputManager.TouchPanelArea[2][]
				{
					new InputManager.TouchPanelArea[2]
					{
						InputManager.TouchPanelArea.C1,
						InputManager.TouchPanelArea.B1
					},
					new InputManager.TouchPanelArea[2]
					{
						InputManager.TouchPanelArea.C2,
						InputManager.TouchPanelArea.B5
					}
				};
				_pauseActionCurrentStep = new int[2];
				_actionPhase = ActionPhase.InputCommand;
				_pauseActionStopwatch.Start();
				break;
			case ActionPhase.InputCommand:
			{
				int num = _pauseActionCommand[0].Length;
				for (int i = 0; i < _pauseActionCurrentStep.Length; i++)
				{
					if (_pauseActionCurrentStep[i] < num && InputManager.GetTouchPanelAreaDown((int)_constructorArguments._playMonitorType, _pauseActionCommand[i][_pauseActionCurrentStep[i]]))
					{
						_pauseActionCurrentStep[i]++;
					}
				}
				if ((_pauseActionCurrentStep[0] == 0 && _pauseActionCurrentStep[1] == 0) || _pauseActionStopwatch.ElapsedMilliseconds >= 500)
				{
					_pauseActionCurrentStep[0] = 0;
					_pauseActionCurrentStep[1] = 0;
					_pauseActionStopwatch.Restart();
				}
				if ((_pauseActionCurrentStep[0] == num && _pauseActionCurrentStep[1] == num) || _stopwatch.ElapsedMilliseconds >= 30000)
				{
					_gameMovie.Pause(0, false);
					_monitors[(int)_constructorArguments._playMonitorType].SetBlurActive(false);
					_monitors[(int)_constructorArguments._playMonitorType].PlayPauseAnimation("Action");
					SoundManager.PlaySE(Cue.SE_KAITAI_FINAL_03, (int)_constructorArguments._playMonitorType);
					_pauseActionStopwatch.Stop();
					_pauseActionStopwatch.Reset();
					_actionPhase = ActionPhase.End;
				}
				break;
			}
			case ActionPhase.End:
				if (!_monitors[(int)_constructorArguments._playMonitorType].IsPlayingPauseAnimation("Action"))
				{
					_monitors[(int)_constructorArguments._playMonitorType].SetPauseAnimationActive(false);
					_state = ProcessState.EndWait;
				}
				break;
			}
		}

		protected override void UpdateProcessState_PopupWindowWait()
		{
			if (_stopwatch.ElapsedMilliseconds <= 1000)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				if (_isPlaying[i])
				{
					_monitors[i].PlaySpecialDialogAnimation("In");
					SoundManager.PlaySE(Cue.SE_KAITAI_SYOUKOHAKKEN, i);
				}
			}
			_stopwatch.Restart();
			_state = ProcessState.PopupWindowIn;
		}

		protected override void UpdateProcessState_PopupWindowIn()
		{
			for (int i = 0; i < 2; i++)
			{
				if (_isPlaying[i] && !_monitors[i].IsPlayingSpecialDialogAnimation("In"))
				{
					_state = ProcessState.PopupWindow;
				}
			}
		}

		protected override void UpdateProcessState_PopupWindow()
		{
			bool flag = false;
			if (_stopwatch.ElapsedMilliseconds > 5000)
			{
				flag = true;
				_stopwatch.Stop();
				_state = ProcessState.PopupWindowOut;
			}
			for (int i = 0; i < 2; i++)
			{
				if (_isPlaying[i])
				{
					if (!flag)
					{
						_monitors[i].PlaySpecialDialogAnimation("Loop");
					}
					else
					{
						_monitors[i].PlaySpecialDialogAnimation("Out");
					}
				}
			}
		}

		protected override void UpdateProcessState_PopWindowOut()
		{
			bool flag = false;
			for (int i = 0; i < 2; i++)
			{
				if (_isPlaying[i] && !_monitors[i].IsPlayingSpecialDialogAnimation("Out"))
				{
					flag = true;
				}
			}
			if (flag)
			{
				_state = ProcessState.Release;
			}
		}
	}
}
