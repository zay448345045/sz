using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace CriTimeline.Atom
{
	public class CriAtomTimelinePreviewer : IDisposable
	{
		private struct PlayerSource
		{
			public readonly CriAtomExPlayer player;

			public readonly CriAtomEx3dSource source3d;

			public PlayerSource(CriAtomEx3dListener listener)
			{
				player = new CriAtomExPlayer();
				source3d = new CriAtomEx3dSource();
				source3d.SetPosition(0f, 0f, 0f);
				source3d.Update();
				player.Set3dSource(source3d);
				player.Set3dListener(listener);
				player.UpdateAll();
			}
		}

		private static CriAtomTimelinePreviewer instance;

		private CriAtom atom;

		private string lastAcfFile = "";

		private Dictionary<string, CriAtomExAcb> acbTable;

		private Dictionary<Guid, PlayerSource> playerTable;

		private CriAtomEx3dListener listener3d;

		public static CriAtomTimelinePreviewer Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new CriAtomTimelinePreviewer();
				}
				return instance;
			}
		}

		public static bool IsInitialized
		{
			get
			{
				if (instance == null)
				{
					return false;
				}
				return true;
			}
		}

		public static void InstanceDispose()
		{
			if (instance != null)
			{
				instance.Dispose();
				instance = null;
			}
		}

		public CriAtomTimelinePreviewer()
		{
			acbTable = new Dictionary<string, CriAtomExAcb>();
			playerTable = new Dictionary<Guid, PlayerSource>();
			if (listener3d == null)
			{
				listener3d = new CriAtomEx3dListener();
				listener3d.SetPosition(0f, 0f, 0f);
				listener3d.Update();
			}
		}

		public CriAtomExPlayer GetPlayer(Guid trackId)
		{
			if (playerTable.ContainsKey(trackId))
			{
				return playerTable[trackId].player;
			}
			PlayerSource value = new PlayerSource(listener3d);
			try
			{
				playerTable.Add(trackId, value);
			}
			catch (Exception ex)
			{
				Debug.LogError("[CRIWARE] Timeline Previewer: Failed adding preview player (" + ex.Message + ")");
			}
			return value.player;
		}

		public void SetCue(Guid trackId, CriAtomExAcb acb, string cueName)
		{
			if (acb != null && !string.IsNullOrEmpty(cueName))
			{
				GetPlayer(trackId).SetCue(acb, cueName);
			}
			else
			{
				Debug.LogWarning("[CRIWARE] Timeline Previewer: insufficient ACB or cue name");
			}
		}

		public CriAtomExAcb GetAcb(string cueSheetName)
		{
			if (string.IsNullOrEmpty(cueSheetName))
			{
				Debug.LogWarning("[CRIWARE] Timeline Previewer: cuesheet name is vacant");
				return null;
			}
			atom = (CriAtom)UnityEngine.Object.FindObjectOfType(typeof(CriAtom));
			if (atom == null)
			{
				Debug.LogWarning("[CRIWARE] Timeline Previewer: CriAtom not set in the scene");
				return null;
			}
			if (lastAcfFile != atom.acfFile)
			{
				CriAtomEx.UnregisterAcf();
				CriAtomEx.RegisterAcf(null, Path.Combine(CriWare.streamingAssetsPath, atom.acfFile));
				lastAcfFile = atom.acfFile;
			}
			if (acbTable.ContainsKey(cueSheetName))
			{
				return acbTable[cueSheetName];
			}
			CriAtomExAcb criAtomExAcb = null;
			CriAtomCueSheet[] cueSheets = atom.cueSheets;
			foreach (CriAtomCueSheet criAtomCueSheet in cueSheets)
			{
				if (!(criAtomCueSheet.name == cueSheetName))
				{
					continue;
				}
				string acbPath = (string.IsNullOrEmpty(criAtomCueSheet.acbFile) ? null : Path.Combine(CriWare.streamingAssetsPath, criAtomCueSheet.acbFile));
				string awbPath = (string.IsNullOrEmpty(criAtomCueSheet.awbFile) ? null : Path.Combine(CriWare.streamingAssetsPath, criAtomCueSheet.awbFile));
				criAtomExAcb = CriAtomExAcb.LoadAcbFile(null, acbPath, awbPath);
				if (criAtomExAcb != null)
				{
					try
					{
						acbTable.Add(cueSheetName, criAtomExAcb);
					}
					catch (Exception ex)
					{
						if (ex is ArgumentException)
						{
							Debug.LogWarning("[CRIWARE] Timeline Previewer: ACB already existing.");
						}
						else
						{
							Debug.LogWarning("[CRIWARE] Timeline Previewer: ACB Dictionary exception: " + ex.Message);
						}
					}
				}
				else
				{
					Debug.LogWarning("[CRIWARE] Timeline Previewer: Failed loading ACB/AWB file.");
				}
			}
			return criAtomExAcb;
		}

		public CriAtomExPlayback Play(Guid trackId)
		{
			return GetPlayer(trackId).Start();
		}

		public void StopTrack(Guid trackId, bool stopWithoutRelease = true)
		{
			if (stopWithoutRelease)
			{
				GetPlayer(trackId).StopWithoutReleaseTime();
			}
			else
			{
				GetPlayer(trackId).Stop();
			}
		}

		public void StopAllTracks(bool stopWithoutRelease = true)
		{
			foreach (KeyValuePair<Guid, PlayerSource> item in playerTable)
			{
				if (stopWithoutRelease)
				{
					item.Value.player.StopWithoutReleaseTime();
				}
				else
				{
					item.Value.player.Stop();
				}
			}
		}

		public void SetStartTime(Guid trackId, long startTimeMs)
		{
			GetPlayer(trackId).SetStartTime(startTimeMs);
		}

		public void SetVolume(Guid trackId, float volume)
		{
			GetPlayer(trackId).SetVolume(volume);
		}

		public void SetPitch(Guid trackId, float pitch)
		{
			GetPlayer(trackId).SetPitch(pitch);
		}

		public void SetAISAC(Guid trackId, string controlName, float value)
		{
			GetPlayer(trackId).SetAisacControl(controlName, value);
		}

		public void PlayerUpdateParameter(Guid trackId, CriAtomExPlayback atomExPlayback)
		{
			GetPlayer(trackId).Update(atomExPlayback);
		}

		~CriAtomTimelinePreviewer()
		{
			Dispose(false);
		}

		public void Dispose()
		{
			Dispose(true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			foreach (PlayerSource value in playerTable.Values)
			{
				if (value.player != null)
				{
					value.player.Stop();
					value.player.Set3dListener(null);
					value.player.Set3dSource(null);
					value.player.Dispose();
				}
				if (value.source3d != null)
				{
					value.source3d.Dispose();
				}
			}
			playerTable.Clear();
			foreach (CriAtomExAcb value2 in acbTable.Values)
			{
				value2.Dispose();
			}
			acbTable.Clear();
			if (listener3d != null)
			{
				listener3d.Dispose();
				listener3d = null;
			}
		}
	}
}
