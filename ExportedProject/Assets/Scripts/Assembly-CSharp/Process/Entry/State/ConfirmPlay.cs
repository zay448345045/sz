using System.Linq;
using DB;
using MAI2.Util;
using MAI2System;
using Mai2.Voice_000001;
using Manager;
using Monitor.Entry;
using Monitor.Entry.Parts;
using Monitor.TakeOver;
using Net;
using Net.Packet.Helper;
using Net.Packet.Mai2;
using Net.VO.Mai2;

namespace Process.Entry.State
{
	public class ConfirmPlay : StateEntry
	{
		public enum InitType
		{
			Normal = 0,
			Resume = 1
		}

		private enum ProcMode
		{
			Setup = 0,
			GetUserPreview = 1,
			Suspend = 2,
			PreSelectInit = 3,
			PreSelectIn = 4,
			PreSelectInWait = 5,
			PreSelectOut = 6,
			PreSelectOutWait = 7,
			SelectIn = 8,
			SelectInWait = 9,
			Select = 10,
			SelectClose = 11,
			SelectCloseWait = 12,
			Agree01Open = 13,
			Agree01OpenWait = 14,
			Agree01 = 15,
			Error = 16,
			WaitResponse = 17
		}

		private readonly ProcEnum<ProcMode> _mode;

		private uint _aimeId;

		private string _accessCode;

		private string _offlineId;

		private string _authKey = "";

		private bool _isInherit;

		private UserPreviewResponseVO _previewVO;

		private const long ThresholdSecMultipleLogins = 900L;

		private int _buttonAnimWait = 10;

		private int _agreeStartWait = 60;

		private int _warningInfoWait = 600;

		private int _timer;

		private bool _isConvert;

		private bool _isWarningOrBAN;

		private bool _isWarning;

		private bool _isBAN;

		private bool _isEventModeInvalid;

		private bool _isVersionTooHigh;

		private bool _isConfirmNewUser;

		private EntryMonitor _responseMonitor;

		public ConfirmPlay()
		{
			_mode = new ProcEnum<ProcMode>(base.ResetResponse);
		}

		public override void Init(params object[] args)
		{
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.EnableRead(false);
			switch ((InitType)args[0])
			{
			case InitType.Normal:
				_aimeId = (uint)args[1];
				_accessCode = (string)args[2];
				_offlineId = (string)args[3];
				_authKey = (string)args[4];
				_mode.Mode = ProcMode.Setup;
				break;
			case InitType.Resume:
				OpenMonitorScreens(ScreenType.ConfirmExistingAime, null, null, "", false);
				_mode.Mode = ProcMode.SelectIn;
				break;
			}
			InitDispPartnerWait();
			_buttonAnimWait = 10;
			_timer = 0;
			_isConvert = false;
			_isWarningOrBAN = false;
			_isWarning = false;
			_isBAN = false;
			_isEventModeInvalid = false;
			_isVersionTooHigh = false;
			_isConfirmNewUser = false;
			_responseMonitor = null;
		}

		public override void Exec(float deltaTime)
		{
			if (_timer > 0)
			{
				_timer--;
			}
			switch (_mode.Mode)
			{
			case ProcMode.Setup:
				if (Monitors.All((EntryMonitor m) => m.IsStarting))
				{
					Process.IsTimeCounting(true);
					_mode.Mode = ProcMode.GetUserPreview;
				}
				break;
			case ProcMode.GetUserPreview:
				_isConvert = false;
				Process.IsTimeCounting(false);
				PacketHelper.StartPacket(new PacketGetUserPreview(UserID.ToUserID(_aimeId), _authKey, delegate(ulong id, UserPreviewResponseVO vo)
				{
					Process.IsTimeCounting(true);
					if (vo.isLogin)
					{
						OpenMonitorScreens(ScreenType.ErrorAime, 256);
						_mode.Mode = ProcMode.Error;
					}
					else if (!vo.IsNewUser())
					{
						if (IsValidVersion(vo))
						{
							if (GameManager.IsEventMode && IsMajorVersionUp(vo, true))
							{
								SetSelectSkinParam(vo, false);
								switch (GetWarningState())
								{
								case 0:
									_isWarningOrBAN = false;
									_isWarning = false;
									_isBAN = false;
									break;
								case 1:
									_isWarningOrBAN = true;
									_isWarning = true;
									_isBAN = false;
									break;
								case 2:
									_isWarningOrBAN = true;
									_isWarning = false;
									_isBAN = true;
									break;
								default:
									_isWarningOrBAN = false;
									_isWarning = false;
									_isBAN = false;
									break;
								}
								if (!_isWarningOrBAN && !_isWarning && !_isBAN)
								{
									OpenMonitorScreens(ScreenType.WindowGeneral, WindowMessageID.EntryErrorAimeEventInherit);
									_mode.Mode = ProcMode.Error;
								}
								else
								{
									_isEventModeInvalid = true;
									_mode.Mode = ProcMode.PreSelectInit;
								}
							}
							else if (IsMajorVersionUp(vo, true))
							{
								_isConvert = true;
								SetSelectSkinParam(vo, false);
								_mode.Mode = ProcMode.PreSelectInit;
							}
							else
							{
								_isConvert = false;
								SetSelectSkinParam(vo, false);
								_mode.Mode = ProcMode.PreSelectInit;
							}
						}
						else
						{
							SetSelectSkinParam(vo, false);
							switch (GetWarningState())
							{
							case 0:
								_isWarningOrBAN = false;
								_isWarning = false;
								_isBAN = false;
								break;
							case 1:
								_isWarningOrBAN = true;
								_isWarning = true;
								_isBAN = false;
								break;
							case 2:
								_isWarningOrBAN = true;
								_isWarning = false;
								_isBAN = true;
								break;
							default:
								_isWarningOrBAN = false;
								_isWarning = false;
								_isBAN = false;
								break;
							}
							if (!_isWarningOrBAN && !_isWarning && !_isBAN)
							{
								OpenMonitorScreens(ScreenType.WindowGeneral, WindowMessageID.EntryErrorAimeVersion);
								_mode.Mode = ProcMode.Error;
							}
							else
							{
								_isVersionTooHigh = true;
								_mode.Mode = ProcMode.PreSelectInit;
							}
						}
					}
					else if (!GameManager.IsEventMode)
					{
						if (!vo.IsInheritUser())
						{
							Context.SetState(StateType.ConfirmNewUser, id, _accessCode, _offlineId, null);
							PlayVoice(Cue.VO_000006);
						}
						else
						{
							SetSelectSkin(new UserPreviewResponseVO
							{
								userId = vo.userId,
								userName = vo.userName,
								iconId = 1
							}, true);
							_mode.Mode = ProcMode.SelectIn;
							PlayVoice(Cue.VO_000171);
						}
					}
					else
					{
						OpenMonitorScreens(ScreenType.WindowGeneral, WindowMessageID.EntryErrorAimeEventNew);
						_mode.Mode = ProcMode.Error;
					}
				}, delegate
				{
					Process.IsTimeCounting(true);
					OpenMonitorScreens(ScreenType.WindowGeneral, WindowMessageID.NetworkError, true);
					_mode.Mode = ProcMode.Error;
				}));
				_mode.Mode = ProcMode.Suspend;
				break;
			case ProcMode.PreSelectInit:
				switch (GetWarningState())
				{
				case 0:
					_isWarningOrBAN = false;
					_isWarning = false;
					_isBAN = false;
					break;
				case 1:
					_isWarningOrBAN = true;
					_isWarning = true;
					_isBAN = false;
					break;
				case 2:
					_isWarningOrBAN = true;
					_isWarning = false;
					_isBAN = true;
					break;
				default:
					_isWarningOrBAN = false;
					_isWarning = false;
					_isBAN = false;
					break;
				}
				if (_isWarningOrBAN)
				{
					LinkConfirmEntryButton(true);
					SetActiveConfirmEntryButton(false);
					SetActiveInfoWindow(false);
					_mode.Mode = ProcMode.PreSelectIn;
					break;
				}
				SetSelectSkin();
				if (_isConvert)
				{
					PlayVoice(Cue.VO_000171);
				}
				else
				{
					PlayVoice(Cue.VO_000012);
				}
				_mode.Mode = ProcMode.SelectIn;
				break;
			case ProcMode.PreSelectIn:
				if (_isBAN)
				{
					OpenWindowWarningAimeState02();
					SetVisibleTimer(false);
				}
				else if (_isWarning)
				{
					OpenWindowWarningAimeState01();
					SetVisibleTimer(false);
				}
				_timer = _warningInfoWait;
				_mode.Mode = ProcMode.PreSelectInWait;
				break;
			case ProcMode.PreSelectInWait:
				if (_timer == 0)
				{
					CloseWindow();
					_timer = _buttonAnimWait;
					_mode.Mode = ProcMode.PreSelectOut;
				}
				break;
			case ProcMode.PreSelectOut:
				if (_timer == 0)
				{
					UnlinkConfirmEntryButton();
					_mode.Mode = ProcMode.PreSelectOutWait;
				}
				break;
			case ProcMode.PreSelectOutWait:
				if (_timer != 0)
				{
					break;
				}
				if (_isBAN || _isEventModeInvalid || _isVersionTooHigh)
				{
					if (_isBAN)
					{
						Context.SetState(StateType.ConfirmEntry, true);
						LinkConfirmEntryButton();
						StartConfirmEntryResponse();
						SetActiveConfirmEntryButton();
						UnlinkConfirmEntryButton();
					}
					else if (_isEventModeInvalid)
					{
						SetActiveInfoWindow(true);
						OpenMonitorScreens(ScreenType.WindowGeneral, WindowMessageID.EntryErrorAimeEventInherit);
						_mode.Mode = ProcMode.Error;
						SetVisibleTimer(true);
					}
					else if (_isVersionTooHigh)
					{
						SetActiveInfoWindow(true);
						OpenMonitorScreens(ScreenType.WindowGeneral, WindowMessageID.EntryErrorAimeVersion);
						_mode.Mode = ProcMode.Error;
						SetVisibleTimer(true);
					}
				}
				else
				{
					UnlinkConfirmEntryButton();
					SetSelectSkin();
					if (_isConvert)
					{
						PlayVoice(Cue.VO_000171);
					}
					else if (!_isEventModeInvalid)
					{
						PlayVoice(Cue.VO_000012);
					}
					_mode.Mode = ProcMode.SelectIn;
				}
				if (!_isWarning)
				{
					SetActiveInfoWindow(true);
				}
				SetVisibleTimer(true);
				break;
			case ProcMode.SelectIn:
				_timer = _buttonAnimWait;
				_mode.Mode = ProcMode.SelectInWait;
				break;
			case ProcMode.SelectInWait:
				if (_timer == 0 && IsLinkConfirmPlayButton(true, _isConfirmNewUser))
				{
					StartYesNoResponse();
					_mode.Mode = ProcMode.Select;
				}
				break;
			case ProcMode.Select:
				switch (InputResponse())
				{
				case EntryMonitor.Response.Yes:
					if (_isConvert)
					{
						if (_responseMonitor == null)
						{
							_responseMonitor = MainSatellite();
						}
						LinkConfirmPlayButton(true, _isConfirmNewUser);
						CloseWindow();
						_mode.Mode = ProcMode.SelectClose;
						if (_responseMonitor != null)
						{
							PartnerSatellite(_responseMonitor).OpenScreen(ScreenType.DisplayPleaseWait);
							SetDispPartnerWait(PartnerSatellite(_responseMonitor).MonitorIndex, true);
						}
						break;
					}
					SubProcesses.Add(new TryEntry(MainSatellite(), SubSatellite(), false, _isInherit ? UserData.UserIDType.InheritFromFiNALE : UserData.UserIDType.Exist, delegate(EntryMonitor m)
					{
						m.DecideEntry();
						m.OpenScreen(ScreenType.WaitPartner);
						Context.SetState(StateType.ConfirmEntry, true);
					}, delegate
					{
						Context.SetState(StateType.ConfirmEntry, true);
					}, delegate(EntryMonitor _, bool f)
					{
						Process.IsTimeCounting(!f);
					}));
					_mode.Mode = ProcMode.Suspend;
					break;
				case EntryMonitor.Response.No:
					Context.SetState(StateType.ConfirmEntry, true);
					break;
				case EntryMonitor.Response.AccessCode:
				{
					EntryMonitor entryMonitor = MainSatellite();
					if ((object)entryMonitor != null)
					{
						entryMonitor.OpenScreen(ScreenType.DisplayAccessCodeQR);
					}
					EntryMonitor entryMonitor2 = SubSatellite();
					if ((object)entryMonitor2 != null)
					{
						entryMonitor2.OpenScreen(ScreenType.DisplayPleaseWait);
					}
					_mode.Mode = ProcMode.WaitResponse;
					break;
				}
				}
				break;
			case ProcMode.SelectClose:
				SetActiveYesNoButton(false, _isConfirmNewUser);
				SetActiveAccessCodeButton(false, _isConfirmNewUser);
				LockAccessCodeButton();
				_timer = _buttonAnimWait;
				_mode.Mode = ProcMode.SelectCloseWait;
				break;
			case ProcMode.SelectCloseWait:
				HideOperationInfo();
				if (_timer == 0 && IsLinkConfirmPlayButton(false, _isConfirmNewUser))
				{
					SetActiveScreen(false);
					UnlinkAccessCodeButton(false);
					OpenWindowAgreePlayRules();
					_timer = _agreeStartWait;
					_mode.Mode = ProcMode.Agree01Open;
				}
				break;
			case ProcMode.Agree01Open:
				HideOperationInfo();
				if (_timer == 0)
				{
					LockYesNoButton();
					SetActiveYesNoButton(true, _isConfirmNewUser);
					ChangeYesButtonSprite(ButtonControllerBase.GetFlatButtonParam(ButtonControllerBase.FlatButtonType.Agree).Image);
					ChangeNoButtonSprite(ButtonControllerBase.GetFlatButtonParam(ButtonControllerBase.FlatButtonType.Disagree).Image);
					_timer = _buttonAnimWait;
					_mode.Mode = ProcMode.Agree01OpenWait;
				}
				break;
			case ProcMode.Agree01OpenWait:
				HideOperationInfo();
				if (_timer == 0 && IsLinkConfirmPlayButton(true, _isConfirmNewUser))
				{
					StartYesNoResponse();
					_mode.Mode = ProcMode.Agree01;
				}
				break;
			case ProcMode.Agree01:
				HideOperationInfo();
				switch (InputResponse())
				{
				case EntryMonitor.Response.Yes:
					SetActiveScreen(true);
					UnlinkYesNoButton();
					SubProcesses.Add(new TryEntry(MainSatellite(), SubSatellite(), false, _isInherit ? UserData.UserIDType.InheritFromFiNALE : UserData.UserIDType.Exist, delegate(EntryMonitor m)
					{
						m.DecideEntry();
						m.OpenScreen(ScreenType.WaitPartner);
						Context.SetState(StateType.ConfirmEntry, true);
					}, delegate
					{
						Context.SetState(StateType.ConfirmEntry, true);
					}, delegate(EntryMonitor _, bool f)
					{
						Process.IsTimeCounting(!f);
					}));
					_mode.Mode = ProcMode.Suspend;
					break;
				case EntryMonitor.Response.No:
					SetActiveScreen(true);
					UnlinkYesNoButton();
					Context.SetState(StateType.ConfirmEntry, true);
					break;
				}
				break;
			case ProcMode.WaitResponse:
				if (InputResponse() != EntryMonitor.Response.None)
				{
					SetSelectSkin();
					_mode.Mode = ProcMode.SelectIn;
				}
				break;
			case ProcMode.Error:
				if (InputResponse() != EntryMonitor.Response.None)
				{
					Context.SetState(StateType.ConfirmEntry, true);
				}
				break;
			}
			base.Exec(deltaTime);
		}

		private int GetWarningState()
		{
			int result = 0;
			if (_previewVO != null)
			{
				result = _previewVO.banState;
			}
			return result;
		}

		private void SetSelectSkinParam(UserPreviewResponseVO vo, bool isInherit)
		{
			_previewVO = vo;
			_isInherit = isInherit;
		}

		private void SetSelectSkin(UserPreviewResponseVO vo, bool isInherit)
		{
			_previewVO = vo;
			_isInherit = isInherit;
			SetSelectSkin();
		}

		private void SetSelectSkin()
		{
			if (_isInherit)
			{
				OpenMonitorScreens(ScreenType.ConfirmInheritAime, _previewVO, _accessCode, _offlineId);
				return;
			}
			bool flag = Monitors.Any((EntryMonitor m) => m.IsDecide);
			OpenMonitorScreens(ScreenType.ConfirmExistingAime, _previewVO, _accessCode, _offlineId, flag);
		}

		private static bool IsValidVersion(UserPreviewResponseVO vo)
		{
			VersionNo versionNo = Singleton<SystemConfig>.Instance.config.romVersionInfo.versionNo;
			VersionNo versionNo2 = Singleton<SystemConfig>.Instance.config.dataVersionInfo.versionNo;
			VersionNo versionNo3 = default(VersionNo);
			VersionNo versionNo4 = default(VersionNo);
			versionNo3.tryParse(vo.lastRomVersion, true);
			versionNo4.tryParse(vo.lastDataVersion, true);
			uint versionCode = versionNo3.versionCode;
			uint versionCode2 = versionNo.versionCode;
			uint versionCode3 = versionNo4.versionCode;
			uint versionCode4 = versionNo2.versionCode;
			bool num = versionCode <= versionCode2;
			bool result = versionCode3 <= versionCode4;
			if (num)
			{
				return result;
			}
			return false;
		}

		private static bool IsMajorVersionUp(UserPreviewResponseVO vo, bool isCheckMajorVersion)
		{
			VersionNo versionNo = Singleton<SystemConfig>.Instance.config.romVersionInfo.versionNo;
			uint versionCode = versionNo.versionCode;
			bool result = false;
			uint num = 0u;
			VersionNo versionNo2 = default(VersionNo);
			TakeOverMajorVersion takeOverMajorVersion = new TakeOverMajorVersion();
			if (vo.lastRomVersion == null)
			{
				versionNo2.tryParse("", true);
			}
			else
			{
				versionNo2.tryParse(vo.lastRomVersion, true);
			}
			num = versionNo2.versionCode;
			if (num != 0 && num < versionCode)
			{
				TakeOverMonitor.MajorRomVersion majorRomVersion = takeOverMajorVersion.GetMajorRomVersion(num);
				TakeOverMonitor.MajorRomVersion majorRomVersion2 = takeOverMajorVersion.GetMajorRomVersion(versionCode);
				if (isCheckMajorVersion)
				{
					if (majorRomVersion < majorRomVersion2)
					{
						result = true;
					}
				}
				else if (versionNo2.versionCodeNoRelease < versionNo.versionCodeNoRelease)
				{
					result = true;
				}
			}
			return result;
		}

		public override string ToString()
		{
			return base.ToString() + string.Format(" {0}", _mode.Mode);
		}

		public override int GetProcMode()
		{
			return (int)_mode.Mode;
		}
	}
}
