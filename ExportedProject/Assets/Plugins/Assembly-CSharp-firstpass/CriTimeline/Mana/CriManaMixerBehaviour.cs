using System;
using System.Collections;
using System.Collections.Generic;
using CriMana;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace CriTimeline.Mana
{
	[Serializable]
	public class CriManaMixerBehaviour : PlayableBehaviour
	{
		private enum MovieMixerState
		{
			Preloading = 0,
			Ready = 1,
			Playing = 2,
			Stopping = 3,
			Stopped = 4,
			Seeking = 5,
			SeekStopping = 6,
			SeekStopped = 7
		}

		private enum ClipState
		{
			Idle = 0,
			Prepare = 1,
			Play = 2,
			Seek = 3
		}

		internal PlayableDirector m_PlayableDirector;

		internal IEnumerable<TimelineClip> m_clips;

		internal CriManaMovieMaterial m_boundMovieMaterial;

		private static double cPreloadTimeSec = 1.0;

		private Guid? m_lastClipId;

		private MovieMixerState m_movieMixerState = MovieMixerState.Stopped;

		private static bool IsEditMode
		{
			get
			{
				return false;
			}
		}

		private bool PlayMovie(CriManaClip clipAsset, int startFrame)
		{
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null || m_boundMovieMaterial.player.status == Player.Status.StopProcessing || m_boundMovieMaterial.player.status == Player.Status.Error)
			{
				return false;
			}
			if (IsEditMode)
			{
				if (m_boundMovieMaterial is CriManaMovieController)
				{
					CriManaMovieController criManaMovieController = m_boundMovieMaterial as CriManaMovieController;
					if (criManaMovieController.target == null)
					{
						criManaMovieController.target = criManaMovieController.gameObject.GetComponent<Renderer>();
					}
					if (criManaMovieController.target == null)
					{
						Debug.LogWarning("[CRIWARE] Missing render target on CriManaMovieController: Please add a renderer to the GameObject or specify the target manually.");
						return false;
					}
				}
				else if (m_boundMovieMaterial is CriManaMovieControllerForUI)
				{
					CriManaMovieControllerForUI criManaMovieControllerForUI = m_boundMovieMaterial as CriManaMovieControllerForUI;
					if (criManaMovieControllerForUI.target == null)
					{
						criManaMovieControllerForUI.target = criManaMovieControllerForUI.gameObject.GetComponent<Graphic>();
					}
					if (criManaMovieControllerForUI.target == null)
					{
						Debug.LogWarning("[CRIWARE] Missing render target on CriManaMovieControllerForUI: Please add a renderer to the GameObject or specify the target manually.");
						return false;
					}
				}
			}
			if (clipAsset != null)
			{
				Guid guid = clipAsset.guid;
				Guid? lastClipId = m_lastClipId;
				if (guid != lastClipId)
				{
					m_boundMovieMaterial.player.SetFile(null, clipAsset.m_moviePath);
					m_boundMovieMaterial.player.Loop(clipAsset.m_loopWithinClip);
					m_lastClipId = clipAsset.guid;
				}
				if (startFrame > 0)
				{
					m_boundMovieMaterial.player.SetSeekPosition(startFrame);
				}
				else
				{
					m_boundMovieMaterial.player.SetSeekPosition(0);
				}
			}
			m_boundMovieMaterial.player.Start();
			return true;
		}

		private bool PrepareMovie(CriManaClip clipAsset)
		{
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null || m_boundMovieMaterial.player.status != Player.Status.Stop)
			{
				return false;
			}
			m_boundMovieMaterial.player.SetFile(null, clipAsset.m_moviePath);
			m_boundMovieMaterial.player.Loop(clipAsset.m_loopWithinClip);
			m_boundMovieMaterial.player.SetSeekPosition(0);
			m_lastClipId = clipAsset.guid;
			m_boundMovieMaterial.player.Prepare();
			return true;
		}

		private bool StopMovie()
		{
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null)
			{
				return false;
			}
			m_boundMovieMaterial.player.Stop();
			m_lastClipId = null;
			return true;
		}

		private bool StopForSeekMovie()
		{
			if (m_boundMovieMaterial == null || m_boundMovieMaterial.player == null)
			{
				return false;
			}
			m_boundMovieMaterial.player.StopForSeek();
			return true;
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			if (playable.GetInputCount() <= 0 || playerData == null)
			{
				return;
			}
			double time = m_PlayableDirector.time;
			ClipState clipState = ClipState.Idle;
			TimelineClip timelineClip = null;
			CriManaClip criManaClip = null;
			foreach (TimelineClip clip in m_clips)
			{
				if (time > clip.start && time < clip.end)
				{
					if (m_PlayableDirector.state == PlayState.Playing)
					{
						clipState = ClipState.Play;
					}
					else if (IsEditMode)
					{
						clipState = ClipState.Seek;
					}
					timelineClip = clip;
					break;
				}
				if (time >= clip.start - cPreloadTimeSec && time <= clip.start)
				{
					clipState = ClipState.Prepare;
					timelineClip = clip;
				}
			}
			if (clipState != ClipState.Idle)
			{
				if (timelineClip != null)
				{
					criManaClip = timelineClip.asset as CriManaClip;
				}
				if (timelineClip == null || criManaClip == null)
				{
					Debug.LogWarning("[CRIWARE] Timeline / Mana: null clip");
					return;
				}
			}
			switch (m_movieMixerState)
			{
			case MovieMixerState.Stopped:
				switch (clipState)
				{
				case ClipState.Prepare:
					if (PrepareMovie(criManaClip))
					{
						m_movieMixerState = MovieMixerState.Preloading;
					}
					break;
				case ClipState.Play:
				case ClipState.Seek:
					if (PlayMovie(criManaClip, criManaClip.GetSeekFrame(time - timelineClip.start, criManaClip.m_loopWithinClip)))
					{
						m_movieMixerState = ((clipState == ClipState.Play) ? MovieMixerState.Playing : MovieMixerState.Seeking);
					}
					break;
				}
				break;
			case MovieMixerState.Preloading:
				if (clipState != ClipState.Prepare)
				{
					if (StopMovie())
					{
						m_movieMixerState = MovieMixerState.Stopping;
					}
				}
				else if (m_boundMovieMaterial.player.status == Player.Status.Ready || m_boundMovieMaterial.player.status == Player.Status.ReadyForRendering)
				{
					if (m_boundMovieMaterial.player.movieInfo != null)
					{
						m_movieMixerState = MovieMixerState.Ready;
					}
					else if (StopMovie())
					{
						m_movieMixerState = MovieMixerState.Stopping;
					}
				}
				break;
			case MovieMixerState.Ready:
				if (clipState == ClipState.Play || clipState == ClipState.Seek)
				{
					Guid guid = criManaClip.guid;
					Guid? lastClipId = m_lastClipId;
					if (lastClipId.HasValue && guid == lastClipId.GetValueOrDefault() && PlayMovie(null, criManaClip.GetSeekFrame(time - timelineClip.start, criManaClip.m_loopWithinClip)))
					{
						m_movieMixerState = ((clipState == ClipState.Play) ? MovieMixerState.Playing : MovieMixerState.Seeking);
					}
				}
				if (clipState != ClipState.Idle)
				{
					Guid guid = criManaClip.guid;
					Guid? lastClipId = m_lastClipId;
					if (!(guid != lastClipId))
					{
						break;
					}
				}
				if (StopMovie())
				{
					m_movieMixerState = MovieMixerState.Stopping;
				}
				break;
			case MovieMixerState.Playing:
				if (clipState == ClipState.Play)
				{
					Guid guid = criManaClip.guid;
					Guid? lastClipId = m_lastClipId;
					if (!(guid != lastClipId))
					{
						if (clipState != ClipState.Idle && !criManaClip.IsMovieInfoReady && (m_boundMovieMaterial.player.status == Player.Status.Ready || m_boundMovieMaterial.player.status == Player.Status.ReadyForRendering || m_boundMovieMaterial.player.status == Player.Status.Playing))
						{
							criManaClip.ReplaceMovieInfo(m_boundMovieMaterial.player.movieInfo);
						}
						break;
					}
				}
				if (StopMovie())
				{
					m_movieMixerState = MovieMixerState.Stopping;
				}
				break;
			case MovieMixerState.Stopping:
				if (m_boundMovieMaterial.player.status == Player.Status.Stop)
				{
					m_movieMixerState = MovieMixerState.Stopped;
				}
				break;
			case MovieMixerState.Seeking:
				if (clipState == ClipState.Seek)
				{
					Guid guid = criManaClip.guid;
					Guid? lastClipId = m_lastClipId;
					if (guid == lastClipId)
					{
						if (m_boundMovieMaterial.player.status == Player.Status.Ready || m_boundMovieMaterial.player.status == Player.Status.ReadyForRendering || m_boundMovieMaterial.player.status == Player.Status.Playing)
						{
							criManaClip.ReplaceMovieInfo(m_boundMovieMaterial.player.movieInfo);
							if (StopForSeekMovie())
							{
								m_movieMixerState = MovieMixerState.SeekStopping;
							}
						}
						break;
					}
				}
				if (clipState == ClipState.Play)
				{
					m_movieMixerState = MovieMixerState.Playing;
				}
				else if (StopMovie())
				{
					m_movieMixerState = MovieMixerState.Stopping;
				}
				break;
			case MovieMixerState.SeekStopping:
				if (clipState == ClipState.Seek)
				{
					Guid guid = criManaClip.guid;
					Guid? lastClipId = m_lastClipId;
					if (!(guid != lastClipId))
					{
						if (m_boundMovieMaterial.player.status == Player.Status.Stop)
						{
							m_movieMixerState = MovieMixerState.SeekStopped;
						}
						break;
					}
				}
				if (StopMovie())
				{
					m_movieMixerState = MovieMixerState.Stopping;
				}
				break;
			case MovieMixerState.SeekStopped:
				if (clipState == ClipState.Seek)
				{
					Guid guid = criManaClip.guid;
					Guid? lastClipId = m_lastClipId;
					if (guid == lastClipId)
					{
						if (PlayMovie(criManaClip, criManaClip.GetSeekFrame(time - timelineClip.start, criManaClip.m_loopWithinClip)))
						{
							m_movieMixerState = MovieMixerState.Seeking;
						}
						break;
					}
				}
				if (StopMovie())
				{
					m_movieMixerState = MovieMixerState.Stopping;
				}
				break;
			}
			if (IsEditMode && m_boundMovieMaterial != null && m_boundMovieMaterial.player != null)
			{
				IEnumerator enumerator2 = seekPlaybackEnumerator();
				do
				{
					m_boundMovieMaterial.PlayerManualUpdate();
				}
				while (enumerator2.MoveNext());
				if (m_boundMovieMaterial.renderMode == CriManaMovieMaterial.RenderMode.Always)
				{
					m_boundMovieMaterial.player.OnWillRenderObject(m_boundMovieMaterial);
				}
			}
		}

		private IEnumerator seekPlaybackEnumerator()
		{
			if (m_PlayableDirector.state != PlayState.Playing)
			{
				Player.Status status = m_boundMovieMaterial.player.status;
				if ((uint)(status - 1) <= 2u || status == Player.Status.StopProcessing)
				{
					yield return 0;
				}
			}
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (m_boundMovieMaterial != null && m_boundMovieMaterial.player != null)
			{
				m_boundMovieMaterial.player.Pause(false);
			}
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			if (m_boundMovieMaterial != null && m_boundMovieMaterial.player != null)
			{
				if (m_boundMovieMaterial.player.status == Player.Status.Playing)
				{
					m_boundMovieMaterial.player.Pause(true);
				}
				else if (StopMovie())
				{
					m_movieMixerState = MovieMixerState.Stopping;
				}
			}
		}

		public override void OnGraphStart(Playable playable)
		{
			base.OnGraphStart(playable);
			if (IsEditMode && m_boundMovieMaterial != null)
			{
				m_boundMovieMaterial.PlayerManualInitialize();
				m_boundMovieMaterial.PlayerManualSetup();
			}
		}

		public override void OnGraphStop(Playable playable)
		{
			base.OnGraphStop(playable);
			if (IsEditMode)
			{
				if (StopMovie())
				{
					m_movieMixerState = MovieMixerState.Stopping;
				}
				if (m_boundMovieMaterial != null)
				{
					m_boundMovieMaterial.PlayerManualFinalize();
				}
			}
		}

		public override void OnPlayableCreate(Playable playable)
		{
			base.OnPlayableCreate(playable);
			if (IsEditMode && !CriManaPlugin.IsLibraryInitialized())
			{
				CriWareInitializer criWareInitializer = UnityEngine.Object.FindObjectOfType<CriWareInitializer>();
				if (criWareInitializer != null)
				{
					CriWareInitializer.InitializeMana(criWareInitializer.manaConfig);
				}
				else
				{
					CriWareInitializer.InitializeMana(new CriManaConfig());
					Debug.Log("[CRIWARE] Timeline / Mana: Can't find CriWareInitializer component; Using default parameters in edit mode.");
				}
			}
			m_lastClipId = null;
			m_movieMixerState = MovieMixerState.Stopped;
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			base.OnPlayableDestroy(playable);
			if (!IsEditMode)
			{
				StopMovie();
			}
		}
	}
}
