using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriTimeline.Mana
{
	[TrackColor(0.15f, 0.5f, 1f)]
	[TrackBindingType(typeof(CriManaMovieMaterial))]
	[TrackClipType(typeof(CriManaClip))]
	public class CriManaTrack : TrackAsset
	{
		public readonly Guid guid = Guid.NewGuid();

		private static Dictionary<int, Guid> bindDict = new Dictionary<int, Guid>();

		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			ScriptPlayable<CriManaMixerBehaviour> scriptPlayable = ScriptPlayable<CriManaMixerBehaviour>.Create(graph, inputCount);
			PlayableDirector component = go.GetComponent<PlayableDirector>();
			if (component != null)
			{
				CriManaMovieMaterial criManaMovieMaterial = component.GetGenericBinding(this) as CriManaMovieMaterial;
				CriManaMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
				behaviour.m_clips = GetClips();
				behaviour.m_PlayableDirector = component;
				foreach (TimelineClip clip in behaviour.m_clips)
				{
					clip.displayName = Path.GetFileNameWithoutExtension((clip.asset as CriManaClip).m_moviePath);
				}
				if (criManaMovieMaterial != null)
				{
					int instanceID = criManaMovieMaterial.GetInstanceID();
					if (bindDict.ContainsKey(instanceID) && bindDict[instanceID] != guid)
					{
						component.SetGenericBinding(this, null);
						criManaMovieMaterial = null;
						Debug.LogWarning("[CRIWARE] Binding the same movie controller to multiple tracks is not allowed. Operation has been cancelled.");
					}
					else
					{
						if (bindDict.ContainsKey(instanceID))
						{
							try
							{
								bindDict.Remove(instanceID);
							}
							catch
							{
								Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
							}
						}
						RemoveTrackFromBindDict(this);
						try
						{
							bindDict.Add(instanceID, guid);
						}
						catch
						{
							Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
						}
					}
				}
				else
				{
					RemoveTrackFromBindDict(this);
				}
				behaviour.m_boundMovieMaterial = criManaMovieMaterial;
			}
			return scriptPlayable;
		}

		private void OnDestroy()
		{
			RemoveTrackFromBindDict(this);
		}

		private static void RemoveTrackFromBindDict(CriManaTrack trackAsset)
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, Guid> item in bindDict)
			{
				if (item.Value == trackAsset.guid)
				{
					list.Add(item.Key);
				}
			}
			foreach (int item2 in list)
			{
				try
				{
					bindDict.Remove(item2);
				}
				catch
				{
					Debug.LogError("[CRIWARE] Timeline / Mana: (Internal) Binding dictionary logic error");
				}
			}
			list.Clear();
		}
	}
}
