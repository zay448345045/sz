using System;
using System.Collections;
using UnityEngine;

[AddComponentMenu("CRIWARE/CRI Atom Source")]
public class CriAtomSource : CriMonoBehaviour
{
	public enum Status
	{
		Stop = 0,
		Prep = 1,
		Playing = 2,
		PlayEnd = 3,
		Error = 4
	}

	protected CriAtomEx3dSource source;

	private Vector3 lastPosition;

	private bool hasValidPosition;

	[SerializeField]
	private bool _playOnStart;

	[SerializeField]
	private string _cueName = "";

	[SerializeField]
	private string _cueSheet = "";

	[SerializeField]
	private bool _use3dPositioning = true;

	[SerializeField]
	private bool _loop;

	[SerializeField]
	private float _volume = 1f;

	[SerializeField]
	private float _pitch;

	[SerializeField]
	private bool _androidUseLowLatencyVoicePool;

	[SerializeField]
	private bool need_to_player_update_all = true;

	public CriAtomExPlayer player { get; protected set; }

	public bool playOnStart
	{
		get
		{
			return _playOnStart;
		}
		set
		{
			_playOnStart = value;
		}
	}

	public string cueName
	{
		get
		{
			return _cueName;
		}
		set
		{
			_cueName = value;
		}
	}

	public string cueSheet
	{
		get
		{
			return _cueSheet;
		}
		set
		{
			_cueSheet = value;
		}
	}

	public bool use3dPositioning
	{
		get
		{
			return _use3dPositioning;
		}
		set
		{
			_use3dPositioning = value;
			if (player != null)
			{
				player.Set3dSource(use3dPositioning ? source : null);
				SetNeedToPlayerUpdateAll();
			}
		}
	}

	public bool loop
	{
		get
		{
			return _loop;
		}
		set
		{
			_loop = value;
		}
	}

	public float volume
	{
		get
		{
			return _volume;
		}
		set
		{
			_volume = value;
			if (player != null)
			{
				player.SetVolume(_volume);
				SetNeedToPlayerUpdateAll();
			}
		}
	}

	public float pitch
	{
		get
		{
			return _pitch;
		}
		set
		{
			_pitch = value;
			if (player != null)
			{
				player.SetPitch(_pitch);
				SetNeedToPlayerUpdateAll();
			}
		}
	}

	public float pan3dAngle
	{
		get
		{
			if (player == null)
			{
				return 0f;
			}
			return player.GetParameterFloat32(CriAtomEx.Parameter.Pan3dAngle);
		}
		set
		{
			if (player != null)
			{
				player.SetPan3dAngle(value);
				SetNeedToPlayerUpdateAll();
			}
		}
	}

	public float pan3dDistance
	{
		get
		{
			if (player == null)
			{
				return 0f;
			}
			return player.GetParameterFloat32(CriAtomEx.Parameter.Pan3dDistance);
		}
		set
		{
			if (player != null)
			{
				player.SetPan3dInteriorDistance(value);
				SetNeedToPlayerUpdateAll();
			}
		}
	}

	public int startTime
	{
		get
		{
			if (player == null)
			{
				return 0;
			}
			return player.GetParameterSint32(CriAtomEx.Parameter.StartTime);
		}
		set
		{
			if (player != null)
			{
				player.SetStartTime(value);
				SetNeedToPlayerUpdateAll();
			}
		}
	}

	public long time
	{
		get
		{
			if (player == null)
			{
				return 0L;
			}
			return player.GetTime();
		}
	}

	public Status status
	{
		get
		{
			if (player == null)
			{
				return Status.Error;
			}
			return (Status)player.GetStatus();
		}
	}

	public bool attenuationDistanceSetting
	{
		get
		{
			if (source == null)
			{
				return false;
			}
			return source.GetAttenuationDistanceSetting();
		}
		set
		{
			if (source != null)
			{
				source.SetAttenuationDistanceSetting(value);
				source.Update();
			}
		}
	}

	public bool androidUseLowLatencyVoicePool
	{
		get
		{
			return _androidUseLowLatencyVoicePool;
		}
		set
		{
			_androidUseLowLatencyVoicePool = value;
		}
	}

	protected void SetNeedToPlayerUpdateAll()
	{
		need_to_player_update_all = true;
	}

	protected virtual void InternalInitialize()
	{
		CriAtomPlugin.InitializeLibrary();
		player = new CriAtomExPlayer();
		source = new CriAtomEx3dSource();
	}

	protected virtual void InternalFinalize()
	{
		player.Dispose();
		player = null;
		source.Dispose();
		source = null;
		CriAtomPlugin.FinalizeLibrary();
	}

	protected override void Awake()
	{
		base.Awake();
		InternalInitialize();
	}

	private void OnEnable()
	{
		hasValidPosition = false;
		SetInitialParameters();
		SetNeedToPlayerUpdateAll();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		InternalFinalize();
	}

	protected bool SetInitialSourcePosition()
	{
		Vector3 vector = (lastPosition = base.transform.position);
		if (source != null)
		{
			source.SetPosition(vector.x, vector.y, vector.z);
			source.Update();
			return true;
		}
		return false;
	}

	protected virtual void SetInitialParameters()
	{
		use3dPositioning = use3dPositioning;
		player.Set3dListener(CriAtomListener.sharedNativeListener);
		if (!SetInitialSourcePosition())
		{
			Debug.LogError("[ADX2][SetInitialParameters] source is null.", this);
		}
		player.SetVolume(_volume);
		player.SetPitch(_pitch);
	}

	protected virtual void UpdatePosition()
	{
		Vector3 position = base.transform.position;
		source.SetPosition(position.x, position.y, position.z);
		if (hasValidPosition)
		{
			Vector3 vector = (position - lastPosition) / Time.deltaTime;
			source.SetVelocity(vector.x, vector.y, vector.z);
		}
		source.Update();
		lastPosition = position;
		hasValidPosition = true;
	}

	private void Start()
	{
		PlayOnStart();
	}

	public override void CriInternalUpdate()
	{
	}

	public override void CriInternalLateUpdate()
	{
		if (use3dPositioning)
		{
			UpdatePosition();
		}
		if (need_to_player_update_all)
		{
			player.UpdateAll();
			need_to_player_update_all = false;
		}
	}

	public void OnDrawGizmos()
	{
		if (Application.isPlaying && status == Status.Playing)
		{
			Gizmos.DrawIcon(base.transform.position, "Criware/VoiceOn.png");
		}
		else
		{
			Gizmos.DrawIcon(base.transform.position, "Criware/VoiceOff.png");
		}
	}

	public CriAtomExPlayback Play()
	{
		return Play(cueName);
	}

	public CriAtomExPlayback Play(string cueName)
	{
		if (player == null)
		{
			return new CriAtomExPlayback(uint.MaxValue);
		}
		CriAtomExAcb acb = null;
		if (!string.IsNullOrEmpty(cueSheet))
		{
			acb = CriAtom.GetAcb(cueSheet);
		}
		player.SetCue(acb, cueName);
		if (!hasValidPosition)
		{
			SetInitialSourcePosition();
			hasValidPosition = true;
		}
		if (status == Status.Stop)
		{
			player.Loop(_loop);
		}
		return player.Start();
	}

	public CriAtomExPlayback Play(int cueId)
	{
		if (player == null)
		{
			return new CriAtomExPlayback(uint.MaxValue);
		}
		CriAtomExAcb acb = null;
		if (!string.IsNullOrEmpty(cueSheet))
		{
			acb = CriAtom.GetAcb(cueSheet);
		}
		player.SetCue(acb, cueId);
		if (!hasValidPosition)
		{
			SetInitialSourcePosition();
			hasValidPosition = true;
		}
		if (status == Status.Stop)
		{
			player.Loop(_loop);
		}
		return player.Start();
	}

	private void PlayOnStart()
	{
		if (playOnStart && !string.IsNullOrEmpty(cueName))
		{
			StartCoroutine(PlayAsync(cueName));
		}
	}

	private IEnumerator PlayAsync(string cueName)
	{
		CriAtomExAcb acb = null;
		while (acb == null && !string.IsNullOrEmpty(cueSheet))
		{
			acb = CriAtom.GetAcb(cueSheet);
			if (acb == null)
			{
				yield return null;
			}
		}
		player.SetCue(acb, cueName);
		if (!hasValidPosition)
		{
			SetInitialSourcePosition();
			hasValidPosition = true;
		}
		if (status == Status.Stop)
		{
			player.Loop(_loop);
		}
		player.Start();
	}

	public void Stop()
	{
		if (player != null)
		{
			player.Stop();
		}
	}

	public void Pause(bool sw)
	{
		if (player != null)
		{
			if (!sw)
			{
				player.Resume(CriAtomEx.ResumeMode.PausedPlayback);
			}
			else
			{
				player.Pause();
			}
		}
	}

	public bool IsPaused()
	{
		if (player == null)
		{
			return false;
		}
		return player.IsPaused();
	}

	public void SetBusSendLevel(string busName, float level)
	{
		if (player != null)
		{
			player.SetBusSendLevel(busName, level);
			SetNeedToPlayerUpdateAll();
		}
	}

	[Obsolete("Use CriAtomSource.SetBusSendLevel(string, float)")]
	public void SetBusSendLevel(int busId, float level)
	{
		if (player != null)
		{
			player.SetBusSendLevel(busId, level);
			SetNeedToPlayerUpdateAll();
		}
	}

	public void SetBusSendLevelOffset(string busName, float levelOffset)
	{
		if (player != null)
		{
			player.SetBusSendLevelOffset(busName, levelOffset);
			SetNeedToPlayerUpdateAll();
		}
	}

	[Obsolete("Use CriAtomSource.SetBusSendLevelOffset(string, float)")]
	public void SetBusSendLevelOffset(int busId, float levelOffset)
	{
		if (player != null)
		{
			player.SetBusSendLevelOffset(busId, levelOffset);
			SetNeedToPlayerUpdateAll();
		}
	}

	public void SetAisacControl(string controlName, float value)
	{
		if (player != null)
		{
			player.SetAisacControl(controlName, value);
			SetNeedToPlayerUpdateAll();
		}
	}

	[Obsolete("Use CriAtomSource.SetAisacControl")]
	public void SetAisac(string controlName, float value)
	{
		SetAisacControl(controlName, value);
	}

	public void SetAisacControl(uint controlId, float value)
	{
		if (player != null)
		{
			player.SetAisacControl(controlId, value);
			SetNeedToPlayerUpdateAll();
		}
	}

	[Obsolete("Use CriAtomSource.SetAisacControl")]
	public void SetAisac(uint controlId, float value)
	{
		SetAisacControl(controlId, value);
	}

	public void AttachToAnalyzer(CriAtomExOutputAnalyzer analyzer)
	{
		if (player != null)
		{
			analyzer.AttachExPlayer(player);
		}
	}

	public void DetachFromAnalyzer(CriAtomExOutputAnalyzer analyzer)
	{
		analyzer.DetachExPlayer();
	}
}
