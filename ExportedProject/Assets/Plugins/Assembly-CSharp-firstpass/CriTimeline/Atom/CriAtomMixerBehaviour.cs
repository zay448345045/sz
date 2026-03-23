using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriTimeline.Atom
{
	[Serializable]
	public class CriAtomMixerBehaviour : PlayableBehaviour
	{
		internal PlayableDirector m_Director;

		internal IEnumerable<TimelineClip> m_Clips;

		internal CriAtomSource m_Bind;

		internal string m_AisacControls;

		private const int cScratchTimeIntervalMs = 200;

		private DateTime m_lastScrubTime;

		public Guid m_Guid { get; private set; }

		private static bool IsEditor
		{
			get
			{
				return false;
			}
		}

		public override void OnPlayableCreate(Playable playable)
		{
			base.OnPlayableCreate(playable);
			m_Guid = Guid.NewGuid();
			if (IsEditor && !CriAtomPlugin.IsLibraryInitialized())
			{
				CriWareInitializer criWareInitializer = UnityEngine.Object.FindObjectOfType<CriWareInitializer>();
				if (criWareInitializer != null)
				{
					CriWareInitializer.InitializeAtom(criWareInitializer.atomConfig);
					return;
				}
				CriWareInitializer.InitializeAtom(new CriAtomConfig());
				Debug.Log("[CRIWARE] Timeline / Atom: Can't find CriWareInitializer component; Using default parameters in edit mode.");
			}
		}

		public override void OnGraphStop(Playable playable)
		{
			base.OnGraphStop(playable);
			if (IsEditor)
			{
				if (CriAtomTimelinePreviewer.IsInitialized)
				{
					CriAtomTimelinePreviewer.Instance.StopAllTracks();
				}
			}
			else if (m_Bind != null)
			{
				m_Bind.Stop();
			}
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			if (playerData == null)
			{
				return;
			}
			int num = 0;
			foreach (TimelineClip clip in m_Clips)
			{
				CriAtomBehaviour behaviour = ((ScriptPlayable<CriAtomBehaviour>)playable.GetInput(num)).GetBehaviour();
				CriAtomClip criAtomClip = clip.asset as CriAtomClip;
				float num2 = (criAtomClip.ignoreBlend ? 1f : playable.GetInputWeight(num));
				if (behaviour != null)
				{
					if (m_Director.time >= clip.end || m_Director.time <= clip.start)
					{
						if (behaviour.IsClipPlaying)
						{
							behaviour.Stop(criAtomClip.stopWithoutRelease);
						}
					}
					else if (!criAtomClip.muted)
					{
						long startTimeMs = (long)((m_Director.time - clip.start) * 1000.0);
						bool flag = m_Director.state == PlayState.Paused;
						if (!behaviour.IsClipPlaying)
						{
							if (!IsEditor)
							{
								behaviour.Play(m_Bind, new CriAtomClipPlayConfig(criAtomClip.cueSheet, criAtomClip.cueName, startTimeMs, clip.timeScale));
							}
							else
							{
								behaviour.PreviewPlay(m_Guid, flag, new CriAtomClipPlayConfig(criAtomClip.cueSheet, criAtomClip.cueName, startTimeMs, clip.timeScale));
								m_lastScrubTime = DateTime.Now;
							}
							criAtomClip.SetClipDuration(behaviour.CueLength);
						}
						else
						{
							DateTime now = DateTime.Now;
							if (IsEditor && flag && now - m_lastScrubTime > new TimeSpan(0, 0, 0, 0, 200))
							{
								behaviour.Stop(true);
								behaviour.PreviewPlay(m_Guid, flag, new CriAtomClipPlayConfig(criAtomClip.cueSheet, criAtomClip.cueName, startTimeMs, clip.timeScale));
								m_lastScrubTime = now;
							}
						}
					}
					if (IsEditor)
					{
						CriAtomTimelinePreviewer.Instance.SetVolume(m_Guid, behaviour.volume * num2);
						CriAtomTimelinePreviewer.Instance.SetPitch(m_Guid, behaviour.pitch);
						if (!string.IsNullOrEmpty(m_AisacControls))
						{
							CriAtomTimelinePreviewer.Instance.SetAISAC(m_Guid, m_AisacControls, behaviour.AISACValue);
						}
						CriAtomTimelinePreviewer.Instance.PlayerUpdateParameter(m_Guid, behaviour.playback);
					}
					else
					{
						m_Bind.player.SetVolume(behaviour.volume * num2);
						m_Bind.player.SetPitch(behaviour.pitch);
						if (!string.IsNullOrEmpty(m_AisacControls))
						{
							m_Bind.player.SetAisacControl(m_AisacControls, behaviour.AISACValue);
						}
						m_Bind.player.Update(behaviour.playback);
					}
				}
				num++;
			}
		}
	}
}
