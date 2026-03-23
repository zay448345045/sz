using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using AOT;
using CriMana.Detail;
using UnityEngine;

namespace CriMana
{
	public class Player : CriDisposable
	{
		public enum Status
		{
			Stop = 0,
			Dechead = 1,
			WaitPrep = 2,
			Prep = 3,
			Ready = 4,
			Playing = 5,
			PlayEnd = 6,
			Error = 7,
			StopProcessing = 8,
			ReadyForRendering = 9
		}

		public enum SetMode
		{
			New = 0,
			Append = 1,
			AppendRepeatedly = 2
		}

		public enum MovieEventSyncMode
		{
			FrameTime = 0,
			PlayBackTime = 1
		}

		public enum AudioTrack
		{
			Off = 0,
			Auto = 1
		}

		public enum TimerType
		{
			None = 0,
			System = 1,
			Audio = 2,
			User = 3,
			Manual = 4
		}

		public delegate void CuePointCallback(ref EventPoint eventPoint);

		public delegate Shader ShaderDispatchCallback(MovieInfo movieInfo, bool additiveMode);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void CuePointCallbackFromNativeDelegate(IntPtr ptr1, IntPtr ptr2, [In] ref EventPoint eventPoint);

		public enum CriManaUnityPlayer_RenderEventAction
		{
			UPDATE = 0,
			INITIALIZE = 256,
			RENDER = 512,
			DESTROY = 768
		}

		private const int InvalidPlayerId = -1;

		private static Player updatingPlayer;

		private int playerId = -1;

		private bool isDisposed;

		private Status requiredStatus;

		private Status nativeStatus;

		private bool isNativeStartInvoked;

		private bool isNativeInitialized;

		private RendererResource rendererResource;

		private MovieInfo _movieInfo = new MovieInfo();

		private FrameInfo _frameInfo = new FrameInfo();

		private bool isMovieInfoAvailable;

		private bool isFrameInfoAvailable;

		private ShaderDispatchCallback _shaderDispatchCallback;

		private bool enableSubtitle;

		private int subtitleBufferSize;

		private uint droppedFrameCount;

		private CriAtomExPlayer _atomExPlayer;

		private CriAtomEx3dSource _atomEx3Dsource;

		private TimerType timerType = TimerType.Audio;

		private bool isStoppingForSeek;

		public CuePointCallback cuePointCallback;

		public bool additiveMode { get; set; }

		public int maxFrameDrop { get; set; }

		public bool applyTargetAlpha { get; set; }

		public bool isFrameAvailable
		{
			get
			{
				return isFrameInfoAvailable;
			}
		}

		public MovieInfo movieInfo
		{
			get
			{
				if (!isMovieInfoAvailable)
				{
					return null;
				}
				return _movieInfo;
			}
		}

		public FrameInfo frameInfo
		{
			get
			{
				if (!isFrameAvailable)
				{
					return null;
				}
				return _frameInfo;
			}
		}

		public Status status
		{
			get
			{
				if (requiredStatus == Status.Stop && nativeStatus != Status.Stop)
				{
					return Status.StopProcessing;
				}
				if (requiredStatus == Status.ReadyForRendering)
				{
					if (nativeStatus == Status.Playing)
					{
						if (rendererResource == null || !rendererResource.IsPrepared())
						{
							return Status.Prep;
						}
						return Status.ReadyForRendering;
					}
					return Status.Prep;
				}
				if (nativeStatus == Status.Ready)
				{
					if (rendererResource == null)
					{
						return Status.Prep;
					}
					return Status.Ready;
				}
				return nativeStatus;
			}
		}

		public int numberOfEntries
		{
			get
			{
				return CRIWARE70236B44(playerId);
			}
		}

		public IntPtr subtitleBuffer { get; private set; }

		public int subtitleSize { get; private set; }

		public CriAtomExPlayer atomExPlayer
		{
			get
			{
				return _atomExPlayer;
			}
		}

		public CriAtomEx3dSource atomEx3DsourceForAmbisonics
		{
			get
			{
				return _atomEx3Dsource;
			}
		}

		public CriManaMoviePlayerHolder playerHolder { get; set; }

		public Player()
		{
			if (!CriManaPlugin.IsLibraryInitialized())
			{
				throw new Exception("CriManaPlugin is not initialized.");
			}
			playerId = CRIWAREA26BB8B2();
			additiveMode = false;
			maxFrameDrop = 0;
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Mana);
		}

		public Player(bool advanced_audio_mode, bool ambisonics_mode)
		{
			if (!CriManaPlugin.IsLibraryInitialized())
			{
				throw new Exception("CriManaPlugin is not initialized.");
			}
			if (advanced_audio_mode)
			{
				playerId = CRIWARE24719E0F();
				_atomExPlayer = new CriAtomExPlayer(CRIWARE2647B0E8(playerId));
				if (ambisonics_mode)
				{
					_atomEx3Dsource = new CriAtomEx3dSource();
					_atomExPlayer.Set3dSource(_atomEx3Dsource);
					_atomExPlayer.Set3dListener(CriAtomListener.sharedNativeListener);
					_atomExPlayer.SetPanType(CriAtomEx.PanType.Pos3d);
					_atomExPlayer.UpdateAll();
				}
			}
			else
			{
				playerId = CRIWAREA26BB8B2();
			}
			additiveMode = false;
			maxFrameDrop = 0;
			CriDisposableObjectManager.Register(this, CriDisposableObjectManager.ModuleType.Mana);
		}

		~Player()
		{
			Dispose(false);
		}

		public override void Dispose()
		{
			Dispose(true);
			GC.SuppressFinalize(this);
		}

		public void CreateRendererResource(int width, int height, bool alpha)
		{
			MovieInfo movieInfo = new MovieInfo();
			movieInfo.hasAlpha = alpha;
			movieInfo.width = (uint)width;
			movieInfo.height = (uint)height;
			movieInfo.dispWidth = (uint)width;
			movieInfo.dispHeight = (uint)height;
			movieInfo.codecType = CodecType.SofdecPrime;
			movieInfo.alphaCodecType = CodecType.SofdecPrime;
			Shader userShader = ((_shaderDispatchCallback == null) ? null : _shaderDispatchCallback(this.movieInfo, additiveMode));
			if (rendererResource != null && !rendererResource.IsSuitable(playerId, movieInfo, additiveMode, userShader))
			{
				rendererResource.Dispose();
				rendererResource = null;
			}
			if (rendererResource == null)
			{
				rendererResource = RendererResourceFactory.DispatchAndCreate(playerId, movieInfo, additiveMode, userShader);
			}
		}

		public void DisposeRendererResource()
		{
			if (rendererResource != null)
			{
				rendererResource.Dispose();
				rendererResource = null;
			}
		}

		public void Prepare()
		{
			if (nativeStatus == Status.Stop || nativeStatus == Status.PlayEnd)
			{
				PrepareNativePlayer();
				UpdateNativePlayer();
				requiredStatus = Status.Ready;
			}
		}

		public void PrepareForRendering()
		{
			if (requiredStatus == Status.Ready)
			{
				Pause(true);
				requiredStatus = Status.ReadyForRendering;
			}
			else if (nativeStatus == Status.Stop || nativeStatus == Status.PlayEnd)
			{
				Start();
				Pause(true);
				requiredStatus = Status.ReadyForRendering;
			}
		}

		public void Start()
		{
			if (nativeStatus == Status.Stop || nativeStatus == Status.PlayEnd)
			{
				PrepareNativePlayer();
				UpdateNativePlayer();
			}
			else if (requiredStatus == Status.ReadyForRendering)
			{
				Pause(false);
				UpdateNativePlayer();
			}
			if (rendererResource != null)
			{
				rendererResource.OnPlayerStart();
			}
			requiredStatus = Status.Playing;
			isStoppingForSeek = false;
		}

		public void Stop()
		{
			isStoppingForSeek = false;
			if (playerId != -1)
			{
				CRIWARE9E8B8158(playerId);
				UpdateNativePlayer();
			}
			DisableInfos();
			requiredStatus = Status.Stop;
		}

		public void StopForSeek()
		{
			if (rendererResource != null && !rendererResource.OnPlayerStopForSeek())
			{
				Debug.LogWarning("[CRIWARE] StopForSeek is not supported on this platform/codec.");
				Stop();
				return;
			}
			if (playerId != -1)
			{
				isStoppingForSeek = true;
				CRIWARE9E8B8158(playerId);
				UpdateNativePlayer();
			}
			requiredStatus = Status.Stop;
		}

		public void Pause(bool sw)
		{
			CRIWARE4909F06A(playerId, sw ? 1 : 0);
			if (rendererResource != null)
			{
				rendererResource.OnPlayerPause(sw);
			}
		}

		public bool IsPaused()
		{
			return CRIWARE8B4A3952(playerId);
		}

		public bool SetFile(CriFsBinder binder, string moviePath, SetMode setMode = SetMode.New)
		{
			IntPtr binder2 = ((binder == null) ? IntPtr.Zero : binder.nativeHandle);
			if (binder == null && CriWare.IsStreamingAssetsPath(moviePath))
			{
				moviePath = Path.Combine(CriWare.streamingAssetsPath, moviePath);
			}
			if (setMode == SetMode.New)
			{
				CRIWAREDA7020AB(playerId, binder2, moviePath);
				return true;
			}
			return CRIWAREB83D23AD(playerId, binder2, moviePath, setMode == SetMode.AppendRepeatedly);
		}

		public bool SetData(byte[] data, long datasize, SetMode setMode = SetMode.New)
		{
			if (setMode == SetMode.New)
			{
				CRIWAREE313321C(playerId, data, datasize);
				return true;
			}
			return CRIWARE21520488(playerId, data, datasize, setMode == SetMode.AppendRepeatedly);
		}

		public bool SetContentId(CriFsBinder binder, int contentId, SetMode setMode = SetMode.New)
		{
			if (binder == null)
			{
				Debug.LogError("[CRIWARE] CriFsBinder is null");
				return false;
			}
			if (setMode == SetMode.New)
			{
				CRIWARE63277F6F(playerId, binder.nativeHandle, contentId);
				return true;
			}
			return CRIWAREE0B9EFC2(playerId, binder.nativeHandle, contentId, setMode == SetMode.AppendRepeatedly);
		}

		public bool SetFileRange(string filePath, ulong offset, long range, SetMode setMode = SetMode.New)
		{
			if (setMode == SetMode.New)
			{
				CRIWARECB0E14E2(playerId, filePath, offset, range);
				return true;
			}
			return CRIWARE5BAB5E33(playerId, filePath, offset, range, setMode == SetMode.AppendRepeatedly);
		}

		public void Loop(bool sw)
		{
			CRIWAREB0E53BA9(playerId, sw ? 1 : 0);
		}

		public void SetMasterTimerType(TimerType timerType)
		{
			this.timerType = timerType;
			criManaUnityPlayer_SetMasterTimerType(playerId, timerType);
		}

		public void SetSeekPosition(int frameNumber)
		{
			CRIWARE5AEC2F15(playerId, frameNumber);
		}

		public void SetMovieEventSyncMode(MovieEventSyncMode mode)
		{
			CRIWARE5FA753A4(playerId, mode);
		}

		public void SetSpeed(float speed)
		{
			CRIWARED1F899CC(playerId, speed);
		}

		public void SetMaxPictureDataSize(uint maxDataSize)
		{
			CRIWARED5BA6462(playerId, maxDataSize);
		}

		public void SetBufferingTime(float sec)
		{
			CRIWARE90471FC2(playerId, sec);
		}

		public void SetMinBufferSize(int min_buffer_size)
		{
			CRIWAREA6F66CFB(playerId, min_buffer_size);
		}

		public void SetAudioTrack(int track)
		{
			CRIWARED336541F(playerId, track);
		}

		public void SetAudioTrack(AudioTrack track)
		{
			switch (track)
			{
			case AudioTrack.Off:
				CRIWARED336541F(playerId, -1);
				break;
			case AudioTrack.Auto:
				CRIWARED336541F(playerId, 100);
				break;
			}
		}

		public void SetSubAudioTrack(int track)
		{
			CRIWARE90CD2D75(playerId, track);
		}

		public void SetSubAudioTrack(AudioTrack track)
		{
			switch (track)
			{
			case AudioTrack.Off:
				CRIWARE90CD2D75(playerId, -1);
				break;
			case AudioTrack.Auto:
				CRIWARE90CD2D75(playerId, 100);
				break;
			}
		}

		public void SetExtraAudioTrack(int track)
		{
			CRIWAREF7A5FA03(playerId, track);
		}

		public void SetExtraAudioTrack(AudioTrack track)
		{
			switch (track)
			{
			case AudioTrack.Off:
				CRIWAREF7A5FA03(playerId, -1);
				break;
			case AudioTrack.Auto:
				CRIWAREF7A5FA03(playerId, 100);
				break;
			}
		}

		public void SetVolume(float volume)
		{
			CRIWARE096C6782(playerId, volume);
		}

		public void SetSubAudioVolume(float volume)
		{
			CRIWARE9652D27A(playerId, volume);
		}

		public void SetExtraAudioVolume(float volume)
		{
			CRIWARE9D9FC302(playerId, volume);
		}

		public void SetBusSendLevel(string bus_name, float level)
		{
			CRIWARE64C0F341(playerId, bus_name, level);
		}

		public void SetSubAudioBusSendLevel(string bus_name, float volume)
		{
			CRIWARE64013CA1(playerId, bus_name, volume);
		}

		public void SetExtraAudioBusSendLevel(string bus_name, float volume)
		{
			CRIWAREBCACA7C0(playerId, bus_name, volume);
		}

		public void SetSubtitleChannel(int channel)
		{
			enableSubtitle = channel != -1;
			if (enableSubtitle)
			{
				if (isMovieInfoAvailable)
				{
					AllocateSubtitleBuffer((int)movieInfo.maxSubtitleSize);
				}
			}
			else
			{
				DeallocateSubtitleBuffer();
			}
			CRIWAREDF48E484(playerId, channel);
		}

		public void SetShaderDispatchCallback(ShaderDispatchCallback shaderDispatchCallback)
		{
			_shaderDispatchCallback = shaderDispatchCallback;
		}

		public long GetTime()
		{
			return CRIWAREB3D5B710(playerId);
		}

		public int GetDisplayedFrameNo()
		{
			return CRIWARE9BD23668(playerId);
		}

		public void SetAsrRackId(int asrRackId)
		{
			CRIWARE8E5602ED(playerId, asrRackId);
		}

		public void UpdateWithUserTime(ulong timeCount, ulong timeUnit)
		{
			if (timerType != TimerType.User)
			{
				Debug.LogError("[CRIWARE] Timer type is invalid.");
			}
			criManaUnityPlayer_SetUserTime(playerId, timeCount, timeUnit);
			InternalUpdate();
		}

		public void SetManualTimerUnit(ulong timeUnitN, ulong timeUnitD)
		{
			if (timerType != TimerType.Manual)
			{
				Debug.LogError("[CRIWARE] Timer type is invalid.");
			}
			criManaUnityPlayer_SetManualTimerUnit(playerId, timeUnitN, timeUnitD);
		}

		public void UpdateWithManualTimeAdvanced()
		{
			if (timerType != TimerType.Manual)
			{
				Debug.LogError("[CRIWARE] Timer type is invalid.");
			}
			criManaUnityPlayer_AdvanceManualTimer(playerId);
			InternalUpdate();
		}

		public void Update()
		{
			if (timerType != TimerType.User && timerType != TimerType.Manual)
			{
				InternalUpdate();
			}
		}

		public void OnWillRenderObject(CriManaMovieMaterial sender)
		{
			if (rendererResource != null && nativeStatus == Status.Playing)
			{
				rendererResource.UpdateTextures();
				IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.RENDER);
			}
		}

		public bool UpdateMaterial(Material material)
		{
			if (rendererResource != null && isFrameInfoAvailable)
			{
				if (rendererResource.UpdateMaterial(material))
				{
					return requiredStatus != Status.ReadyForRendering;
				}
				return false;
			}
			return false;
		}

		public void IssuePluginEvent(CriManaUnityPlayer_RenderEventAction renderEventAction)
		{
			int eventID = (int)((uint)CriManaPlugin.renderingEventOffset | (uint)renderEventAction) | playerId;
			GL.IssuePluginEvent(criWareUnity_GetRenderEventFunc(), eventID);
		}

		private void Dispose(bool disposing)
		{
			if (isDisposed)
			{
				return;
			}
			isDisposed = true;
			CriDisposableObjectManager.Unregister(this);
			int num = 0;
			if (rendererResource != null && playerId != -1)
			{
				IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.DESTROY);
				num = rendererResource.GetNumberOfFrameBeforeDestroy(playerId);
			}
			DisposeRendererResource();
			if (playerId != -1)
			{
				if (atomExPlayer != null)
				{
					_atomExPlayer.Dispose();
					_atomExPlayer = null;
				}
				if (atomEx3DsourceForAmbisonics != null)
				{
					_atomEx3Dsource.Dispose();
					_atomEx3Dsource = null;
				}
				CRIWARE2521A295(playerId);
			}
			if (playerHolder != null)
			{
				if (num > 0)
				{
					playerHolder.StartCoroutine(IssuePluginUpdatesForFrames(num, playerHolder, true));
				}
				else
				{
					UnityEngine.Object.Destroy(playerHolder.gameObject);
				}
			}
			DeallocateSubtitleBuffer();
			cuePointCallback = null;
		}

		private void InternalUpdate()
		{
			CRIWARE9289E5B2(playerId);
			if (requiredStatus == Status.Stop)
			{
				if (nativeStatus != Status.Stop)
				{
					UpdateNativePlayer();
				}
				return;
			}
			switch (nativeStatus)
			{
			case Status.Dechead:
				UpdateNativePlayer();
				if (nativeStatus != Status.WaitPrep)
				{
					break;
				}
				goto case Status.WaitPrep;
			case Status.WaitPrep:
				if (!isMovieInfoAvailable)
				{
					CRIWARE5E90CA71(playerId, _movieInfo);
					isMovieInfoAvailable = true;
					if (enableSubtitle)
					{
						AllocateSubtitleBuffer((int)movieInfo.maxSubtitleSize);
					}
					Shader userShader = ((_shaderDispatchCallback == null) ? null : _shaderDispatchCallback(movieInfo, additiveMode));
					if (rendererResource != null && !rendererResource.IsSuitable(playerId, _movieInfo, additiveMode, userShader))
					{
						rendererResource.Dispose();
						rendererResource = null;
					}
					if (rendererResource == null)
					{
						rendererResource = RendererResourceFactory.DispatchAndCreate(playerId, _movieInfo, additiveMode, userShader);
						if (rendererResource == null)
						{
							Stop();
							return;
						}
					}
					rendererResource.SetApplyTargetAlpha(applyTargetAlpha);
				}
				rendererResource.AttachToPlayer(playerId);
				if (requiredStatus != Status.Ready)
				{
					if (requiredStatus != Status.Playing && requiredStatus != Status.ReadyForRendering)
					{
						break;
					}
					CRIWARE816059CA(playerId);
					isNativeStartInvoked = true;
					if (isNativeInitialized)
					{
						IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.DESTROY);
					}
					IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.INITIALIZE);
					isNativeInitialized = true;
				}
				goto case Status.Prep;
			case Status.Prep:
				UpdateNativePlayer();
				if (nativeStatus == Status.Ready)
				{
					goto case Status.Ready;
				}
				if (nativeStatus != Status.Playing)
				{
					break;
				}
				goto case Status.Playing;
			case Status.Ready:
				if (requiredStatus != Status.Playing && requiredStatus != Status.ReadyForRendering)
				{
					break;
				}
				if (!isNativeStartInvoked)
				{
					CRIWARE816059CA(playerId);
					isNativeStartInvoked = true;
					if (isNativeInitialized)
					{
						IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.DESTROY);
					}
					IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.INITIALIZE);
					isNativeInitialized = true;
				}
				goto case Status.Playing;
			case Status.Playing:
				UpdateNativePlayer();
				if (nativeStatus == Status.Playing)
				{
					bool frameDrop = maxFrameDrop < 0 || droppedFrameCount < maxFrameDrop;
					bool flag = true;
					bool flag2 = false;
					while (flag)
					{
						flag2 = rendererResource.UpdateFrame(playerId, _frameInfo, ref frameDrop);
						if (flag2 && frameDrop && (maxFrameDrop < 0 || droppedFrameCount < maxFrameDrop))
						{
							droppedFrameCount++;
							if (maxFrameDrop > 0 && droppedFrameCount == maxFrameDrop)
							{
								frameDrop = false;
							}
						}
						else
						{
							flag = false;
							if (flag2)
							{
								droppedFrameCount = 0u;
							}
						}
					}
					isFrameInfoAvailable |= flag2;
					IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.UPDATE);
				}
				else if (nativeStatus != Status.PlayEnd)
				{
				}
				break;
			case Status.Error:
				UpdateNativePlayer();
				break;
			}
			if (nativeStatus == Status.Error)
			{
				DisableInfos();
			}
		}

		private IEnumerator IssuePluginUpdatesForFrames(int frameCount, MonoBehaviour playerHolder, bool destroy)
		{
			while (frameCount > 0)
			{
				IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.UPDATE);
				CRIWARE9289E5B2(playerId);
				frameCount--;
				yield return null;
			}
			if (destroy)
			{
				UnityEngine.Object.Destroy(playerHolder.gameObject);
			}
		}

		private void DisableInfos()
		{
			isMovieInfoAvailable = false;
			isFrameInfoAvailable = false;
			isNativeStartInvoked = false;
			subtitleSize = 0;
		}

		private void PrepareNativePlayer()
		{
			if (cuePointCallback != null)
			{
				CRIWARE08B3B694(playerId, CuePointCallbackFromNative);
			}
			CRIWARE8445DC8A(playerId);
		}

		private void UpdateNativePlayer()
		{
			updatingPlayer = this;
			uint subtitle_size = (uint)subtitleBufferSize;
			nativeStatus = (Status)CRIWAREEF57F36F(playerId, subtitleBuffer, ref subtitle_size);
			subtitleSize = (int)subtitle_size;
			updatingPlayer = null;
			if (isNativeInitialized && (nativeStatus == Status.StopProcessing || nativeStatus == Status.Stop))
			{
				isNativeInitialized = false;
				if (!isStoppingForSeek || rendererResource == null || !rendererResource.ShouldSkipDestroyOnStopForSeek())
				{
					IssuePluginEvent(CriManaUnityPlayer_RenderEventAction.DESTROY);
				}
			}
		}

		private void AllocateSubtitleBuffer(int size)
		{
			if (subtitleBufferSize < size)
			{
				DeallocateSubtitleBuffer();
				subtitleBuffer = Marshal.AllocHGlobal(size);
				subtitleBufferSize = size;
				subtitleSize = 0;
			}
			for (int i = 0; i < subtitleBufferSize; i++)
			{
				Marshal.WriteByte(subtitleBuffer, i, 0);
			}
		}

		private void DeallocateSubtitleBuffer()
		{
			if (subtitleBuffer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(subtitleBuffer);
				subtitleBuffer = IntPtr.Zero;
				subtitleBufferSize = 0;
				subtitleSize = 0;
			}
		}

		[MonoPInvokeCallback(typeof(CuePointCallbackFromNativeDelegate))]
		private static void CuePointCallbackFromNative(IntPtr ptr1, IntPtr ptr2, [In] ref EventPoint eventPoint)
		{
			if (updatingPlayer.cuePointCallback != null)
			{
				updatingPlayer.cuePointCallback(ref eventPoint);
			}
		}

		[DllImport("cri_ware_unity")]
		private static extern int CRIWAREA26BB8B2();

		[DllImport("cri_ware_unity")]
		private static extern int CRIWARE24719E0F();

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE2521A295(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWAREDA7020AB(int player_id, IntPtr binder, string path);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE63277F6F(int player_id, IntPtr binder, int content_id);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARECB0E14E2(int player_id, string path, ulong offset, long range);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWAREE313321C(int player_id, byte[] data, long datasize);

		[DllImport("cri_ware_unity")]
		private static extern bool CRIWAREB83D23AD(int player_id, IntPtr binder, string path, bool repeat);

		[DllImport("cri_ware_unity")]
		private static extern bool CRIWAREE0B9EFC2(int player_id, IntPtr binder, int content_id, bool repeat);

		[DllImport("cri_ware_unity")]
		private static extern bool CRIWARE5BAB5E33(int player_id, string path, ulong offset, long range, bool repeat);

		[DllImport("cri_ware_unity")]
		private static extern bool CRIWARE21520488(int player_id, byte[] data, long datasize, bool repeat);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE5FCB5D7D(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern int CRIWARE70236B44(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE08B3B694(int player_id, CuePointCallbackFromNativeDelegate cbfunc);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE5E90CA71(int player_id, [Out] MovieInfo movie_info);

		[DllImport("cri_ware_unity")]
		private static extern int CRIWAREEF57F36F(int player_id, IntPtr subtitle_buffer, ref uint subtitle_size);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE8445DC8A(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE816059CA(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE9E8B8158(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE5AEC2F15(int player_id, int seek_frame_no);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE5FA753A4(int player_id, MovieEventSyncMode mode);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE4909F06A(int player_id, int sw);

		[DllImport("cri_ware_unity")]
		private static extern bool CRIWARE8B4A3952(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWAREB0E53BA9(int player_id, int sw);

		[DllImport("cri_ware_unity")]
		private static extern long CRIWAREB3D5B710(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern int CRIWAREDCB9402A(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern IntPtr CRIWARE2647B0E8(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern int CRIWARE9BD23668(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARED336541F(int player_id, int track);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE096C6782(int player_id, float vol);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE90CD2D75(int player_id, int track);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE9652D27A(int player_id, float vol);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWAREF7A5FA03(int player_id, int track);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE9D9FC302(int player_id, float vol);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE64C0F341(int player_id, string bus_name, float level);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE64013CA1(int player_id, string bus_name, float level);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWAREBCACA7C0(int player_id, string bus_name, float level);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWAREDF48E484(int player_id, int channel);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARED1F899CC(int player_id, float speed);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARED5BA6462(int player_id, uint max_data_size);

		[DllImport("cri_ware_unity")]
		public static extern void CRIWARE90471FC2(int player_id, float sec);

		[DllImport("cri_ware_unity")]
		public static extern void CRIWAREA6F66CFB(int player_id, int min_buffer_size);

		[DllImport("cri_ware_unity")]
		public static extern void CRIWARE8E5602ED(int player_id, int asr_rack_id);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE9289E5B2(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern void criManaUnityPlayer_SetMasterTimerType(int player_id, TimerType timer_type);

		[DllImport("cri_ware_unity")]
		private static extern void criManaUnityPlayer_SetUserTime(int player_id, ulong user_count, ulong user_unit);

		[DllImport("cri_ware_unity")]
		private static extern void criManaUnityPlayer_SetManualTimerUnit(int player_id, ulong timer_unit_n, ulong timer_unit_d);

		[DllImport("cri_ware_unity")]
		private static extern void criManaUnityPlayer_AdvanceManualTimer(int player_id);

		[DllImport("cri_ware_unity")]
		private static extern IntPtr criWareUnity_GetRenderEventFunc();
	}
}
