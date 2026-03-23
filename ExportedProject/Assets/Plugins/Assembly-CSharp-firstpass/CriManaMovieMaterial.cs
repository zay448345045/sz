using CriMana;
using UnityEngine;

[AddComponentMenu("CRIWARE/CriManaMovieMaterial")]
public class CriManaMovieMaterial : CriMonoBehaviour
{
	public enum MaxFrameDrop
	{
		Disabled = 0,
		One = 1,
		Two = 2,
		Three = 3,
		Four = 4,
		Five = 5,
		Six = 6,
		Seven = 7,
		Eight = 8,
		Nine = 9,
		Ten = 10,
		Infinite = -1
	}

	public enum RenderMode
	{
		Always = 0,
		OnVisibility = 1,
		Never = 2
	}

	public bool playOnStart;

	public RenderMode renderMode;

	[SerializeField]
	private Material _material;

	[SerializeField]
	private string _moviePath;

	[SerializeField]
	private bool _loop;

	[SerializeField]
	private MaxFrameDrop _maxFrameDrop;

	[SerializeField]
	private bool _additiveMode;

	[SerializeField]
	private bool _advancedAudio;

	[SerializeField]
	private bool _ambisonics;

	[SerializeField]
	private bool _applyTargetAlpha;

	private bool materialOwn;

	private bool isMonoBehaviourStartCalled;

	private GameObject ambisonicSource;

	private bool unpauseOnApplicationUnpause;

	private CriManaMoviePlayerHolder playerHolder;

	public string moviePath
	{
		get
		{
			return _moviePath;
		}
		set
		{
			if (isMonoBehaviourStartCalled)
			{
				Debug.LogError("[CRIWARE] moviePath can not be changed. Use CriMana::Player::SetFile method.");
			}
			else
			{
				_moviePath = value;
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
			if (isMonoBehaviourStartCalled)
			{
				Debug.LogError("[CRIWARE] loop property can not be changed. Use CriMana::Player::Loop method.");
			}
			else
			{
				_loop = value;
			}
		}
	}

	public MaxFrameDrop maxFrameDrop
	{
		get
		{
			return _maxFrameDrop;
		}
		set
		{
			_maxFrameDrop = value;
			if (player != null)
			{
				player.maxFrameDrop = (int)_maxFrameDrop;
			}
		}
	}

	public bool advancedAudio
	{
		get
		{
			return _advancedAudio;
		}
		set
		{
			if (isMonoBehaviourStartCalled)
			{
				Debug.LogError("[CRIWARE] advancedAudio property can not be changed in running.");
				return;
			}
			if (!value)
			{
				ambisonics = false;
			}
			_advancedAudio = value;
		}
	}

	public bool ambisonics
	{
		get
		{
			return _ambisonics;
		}
		set
		{
			if (isMonoBehaviourStartCalled)
			{
				Debug.LogError("[CRIWARE] ambisonics property can not be changed in running.");
				return;
			}
			if (!_advancedAudio)
			{
				Debug.LogError("[CRIWARE] ambisonics property needs for advancedAudio property to be true.");
				return;
			}
			if (!value)
			{
				GameObject gameObject = null;
				if (base.gameObject.transform.childCount > 0)
				{
					gameObject = ((ambisonicSource != null) ? ambisonicSource : base.gameObject.transform.Find("Ambisonic Source").gameObject);
					if (gameObject != null)
					{
						Object.DestroyImmediate(gameObject);
						gameObject = null;
					}
				}
			}
			else if (ambisonicSource == null)
			{
				ambisonicSource = new GameObject();
				ambisonicSource.name = "Ambisonic Source";
				ambisonicSource.transform.parent = base.gameObject.transform;
				ambisonicSource.transform.position = base.gameObject.transform.position;
				ambisonicSource.transform.rotation = base.gameObject.transform.rotation;
				ambisonicSource.transform.localScale = base.gameObject.transform.localScale;
				ambisonicSource.AddComponent<CriManaAmbisonicSource>();
			}
			_ambisonics = value;
		}
	}

	public bool additiveMode
	{
		get
		{
			return _additiveMode;
		}
		set
		{
			if (isMonoBehaviourStartCalled)
			{
				Debug.LogError("[CRIWARE] additiveMode can not be changed. Use CriMana::Player::additiveMode method.");
			}
			else
			{
				_additiveMode = value;
			}
		}
	}

	public bool applyTargetAlpha
	{
		get
		{
			return _applyTargetAlpha;
		}
		set
		{
			if (isMonoBehaviourStartCalled)
			{
				Debug.LogError("[CRIWARE] applyTargetAlpha property can not be changed in running.");
			}
			else
			{
				_applyTargetAlpha = value;
			}
		}
	}

	public bool isMaterialAvailable { get; private set; }

	public Player player { get; private set; }

	public Material material
	{
		get
		{
			return _material;
		}
		set
		{
			if (value != _material)
			{
				if (materialOwn)
				{
					Object.Destroy(_material);
					materialOwn = false;
				}
				_material = value;
				isMaterialAvailable = false;
			}
		}
	}

	protected bool HaveRendererOwner { get; private set; }

	public void Play()
	{
		player.Start();
		CriInternalUpdate();
	}

	public void Stop()
	{
		player.Stop();
		if (isMaterialAvailable)
		{
			isMaterialAvailable = false;
			OnMaterialAvailableChanged();
		}
	}

	public void Pause(bool sw)
	{
		player.Pause(sw);
	}

	protected virtual void OnMaterialAvailableChanged()
	{
	}

	protected virtual void OnMaterialUpdated()
	{
	}

	public void PlayerManualInitialize()
	{
		player = new Player(_advancedAudio, _ambisonics);
		isMaterialAvailable = false;
		if (Application.isPlaying)
		{
			GameObject gameObject = new GameObject("CriManaMovieResources");
			playerHolder = gameObject.AddComponent<CriManaMoviePlayerHolder>();
			playerHolder.player = player;
			player.playerHolder = playerHolder;
		}
	}

	public void PlayerManualFinalize()
	{
		if (player != null)
		{
			player.Dispose();
			player = null;
			material = null;
		}
	}

	public void PlayerManualSetup()
	{
		HaveRendererOwner = GetComponent<Renderer>() != null;
		if (_material == null)
		{
			CreateMaterial();
		}
		if (!string.IsNullOrEmpty(moviePath))
		{
			player.SetFile(null, moviePath);
		}
		player.Loop(loop);
		player.additiveMode = additiveMode;
		player.maxFrameDrop = (int)maxFrameDrop;
		player.applyTargetAlpha = applyTargetAlpha;
		if (playOnStart)
		{
			player.Start();
		}
	}

	public void PlayerManualUpdate()
	{
		if (player == null)
		{
			return;
		}
		player.Update();
		bool flag;
		if (player.isFrameAvailable)
		{
			flag = player.UpdateMaterial(material);
			if (flag)
			{
				OnMaterialUpdated();
			}
		}
		else
		{
			flag = false;
		}
		if (isMaterialAvailable != flag)
		{
			isMaterialAvailable = flag;
			OnMaterialAvailableChanged();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		PlayerManualInitialize();
	}

	protected virtual void OnEnable()
	{
	}

	protected virtual void OnDisable()
	{
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		PlayerManualFinalize();
	}

	protected virtual void Start()
	{
		PlayerManualSetup();
		isMonoBehaviourStartCalled = true;
	}

	public override void CriInternalUpdate()
	{
		PlayerManualUpdate();
	}

	public virtual void RenderMovie()
	{
		player.OnWillRenderObject(this);
	}

	public override void CriInternalLateUpdate()
	{
		if (renderMode == RenderMode.Always)
		{
			player.OnWillRenderObject(this);
		}
	}

	protected virtual void OnWillRenderObject()
	{
		if (renderMode == RenderMode.OnVisibility)
		{
			player.OnWillRenderObject(this);
		}
	}

	private void OnApplicationPause(bool appPause)
	{
		ProcessApplicationPause(appPause);
	}

	private void ProcessApplicationPause(bool appPause)
	{
		if (appPause)
		{
			unpauseOnApplicationUnpause = !player.IsPaused();
			if (unpauseOnApplicationUnpause)
			{
				player.Pause(true);
			}
		}
		else
		{
			if (unpauseOnApplicationUnpause)
			{
				player.Pause(false);
			}
			unpauseOnApplicationUnpause = false;
		}
	}

	protected virtual void OnDrawGizmos()
	{
		if (player != null && player.status == Player.Status.Playing)
		{
			Gizmos.color = new Color(1f, 1f, 1f, 0.8f);
		}
		else
		{
			Gizmos.color = new Color(1f, 1f, 1f, 0.5f);
		}
		Gizmos.DrawIcon(base.transform.position, "CriWare/film.png");
		Gizmos.DrawLine(base.transform.position, new Vector3(0f, 0f, 0f));
	}

	private void CreateMaterial()
	{
		_material = new Material(Shader.Find("VertexLit"));
		_material.name = "CriMana-MovieMaterial";
		materialOwn = true;
	}
}
