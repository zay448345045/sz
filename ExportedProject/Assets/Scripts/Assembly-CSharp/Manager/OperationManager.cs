using System;
using System.Collections.Generic;
using System.Globalization;
// using System.Runtime.CompilerServices;
using AMDaemon;
using AMDaemon.Allnet;
using IO;
using MAI2.Util;
using Manager.Operation;
using Net.Packet;
using Net.VO.Mai2;
using UnityEngine;

namespace Manager
{
	public class OperationManager : Singleton<OperationManager>
	{
		public enum NetStatus
		{
			Offline = 0,
			LimitedOnline = 1,
			Online = 2
		}

		public enum State
		{
			CheckAuth = 0,
			Download = 1,
			Upload = 2,
			Idle = 3
		}

		private readonly Mode<OperationManager, State> _mode;

		private readonly OperationData _downloadData;

		private readonly OperationData _operationData;

		private readonly DataUploader _dataUploader;

		private readonly DataDownloaderMai2 _dataDownloader;

		private readonly AuthData _authData;

		private readonly MaintenanceTimer _maintenanceTimer;

		private readonly SegaBootTimer _segaBootTimer;

		private readonly ClosingTimer _closingTimer;

		private CoinBlocker.Mode _coinBlockerMode;

		private bool _coinBlockerFlag;

		private bool _isUnitTest;

		public bool IsAliveAimeReader = true;

		// [CompilerGenerated]
		private readonly ShopInfomation _003CShopData_003Ek__BackingField;

		public bool AutomaticDownload
		{
			set
			{
				_dataDownloader.AutomaticDownload = value;
			}
		}

		public bool IsAuthGood { get; private set; }

		public bool IsAliveAime
		{
			get
			{
				if (IsAliveAimeReader)
				{
					return IsAliveAimeServer;
				}
				return false;
			}
		}

		public bool IsAliveAimeServer
		{
			get
			{
				return Aime.IsDBAlive;
			}
		}

		public bool IsAliveServer
		{
			get
			{
				return _dataDownloader.IsOnline;
			}
		}

		public bool WasDownloadSuccessOnce
		{
			get
			{
				return _dataDownloader.WasDownloadSuccessOnce;
			}
		}

		public NetStatus NetIconStatus
		{
			get
			{
				if (!IsAliveServer || !IsAliveAime || !WasDownloadSuccessOnce)
				{
					return NetStatus.Offline;
				}
				return NetStatus.Online;
			}
		}

		public ShopInfomation ShopData
		{
			// [CompilerGenerated]
			get
			{
				return _003CShopData_003Ek__BackingField;
			}
		}

		public OperationManager()
		{
			IsAuthGood = false;
			_mode = new Mode<OperationManager, State>(this);
			_downloadData = new OperationData();
			_operationData = new OperationData();
			_dataUploader = new DataUploader();
			_dataDownloader = new DataDownloaderMai2();
			_003CShopData_003Ek__BackingField = new ShopInfomation();
			_authData = new AuthData();
			_maintenanceTimer = new MaintenanceTimer();
			_closingTimer = new ClosingTimer();
			_segaBootTimer = new SegaBootTimer();
		}

		public void Initialize(bool isUnitTest = false)
		{
			_mode.set(State.CheckAuth);
			_isUnitTest = isUnitTest;
			if (!_isUnitTest)
			{
				_maintenanceTimer.Initialize();
				_closingTimer.Initialize();
			}
		}

		public void Terminate()
		{
			if (!_isUnitTest)
			{
				_maintenanceTimer.Terminate();
				_closingTimer.Terminate();
			}
		}

		public void Execute()
		{
			_mode.update();
			_dataUploader.Execute();
			_dataDownloader.Execute();
			if (!_isUnitTest)
			{
				_maintenanceTimer.Execute();
				_closingTimer.Execute();
				MonitorTimersState();
			}
			_segaBootTimer.Execute();
		}

		public void OnPacketFinish(PacketStatus status)
		{
			if (status == PacketStatus.ErrorDecodeResponse || status == PacketStatus.Ok)
			{
				DataDownloaderMai2 dataDownloader = _dataDownloader;
				if (dataDownloader != null)
				{
					dataDownloader.NotifyOnline();
				}
			}
			else
			{
				DataDownloaderMai2 dataDownloader2 = _dataDownloader;
				if (dataDownloader2 != null)
				{
					dataDownloader2.NotifyOffline();
				}
			}
		}

		public void StartTest()
		{
			if (IsAuthGood)
			{
				DataDownloaderMai2 dataDownloader = _dataDownloader;
				if (dataDownloader != null)
				{
					dataDownloader.Start(true);
				}
			}
		}

		public void UpdateGamePeriod()
		{
			if (_downloadData.IsUpdate)
			{
				_operationData.GameSetting = _downloadData.GameSetting;
				_operationData.GameRankings = _downloadData.GameRankings;
				_operationData.GameEvents = _downloadData.GameEvents;
				_operationData.GameTournamentInfos = _downloadData.GameTournamentInfos;
				_operationData.GameCharges = _downloadData.GameCharges;
				_operationData.GameNgMusicIds = _downloadData.GameNgMusicIds;
				_operationData.GameNgMusicDatas = _downloadData.GameNgMusicDatas;
				_operationData.GameWeeklyData = _downloadData.GameWeeklyData;
				_operationData.GameKaleidxScopes = _downloadData.GameKaleidxScopes;
				_operationData.GameFestaResponseResult = _downloadData.GameFestaResponseResult;
				_operationData.PlaceCircleResponseResult = _downloadData.PlaceCircleResponseResult;
				_operationData.GameNationalDataDictionary = _downloadData.GameNationalDataDictionary;
				_downloadData.IsUpdate = false;
			}
		}

		public void DownloadMusicScore()
		{
			if (IsAuthGood)
			{
				_dataDownloader.DownloadMusicScore();
			}
		}

		private void CheckAuth_Proc()
		{
			if (Core.IsReady && Auth.IsGood)
			{
				IsAuthGood = true;
				_operationData.ServerUri = Auth.GameServerUri;
				ShopData.ShopName = Auth.LocationName;
				ShopData.ShopNickName = string.Join("", Auth.LocationNicknames);
				ShopData.RegionCode = Auth.RegionCode;
				ShopData.LocationId = Auth.LocationId;
				ShopData.CountryCode = Auth.CountryCode;
				_mode.set((!_isUnitTest) ? State.Download : State.Idle);
			}
		}

		private void Download_Init()
		{
			_dataDownloader.Start(false);
		}

		private void Download_Proc()
		{
			if (CheckUpdateDownloadData())
			{
				_mode.set(State.Upload);
			}
		}

		private void Upload_Init()
		{
			if (!_dataUploader.Start())
			{
				_mode.set(State.Idle);
			}
		}

		private void Upload_Proc()
		{
			if (_dataUploader.IsFinished)
			{
				_mode.set(State.Idle);
			}
		}

		private void Idle_Proc()
		{
			CheckUpdateDownloadData();
		}

		private bool CheckUpdateDownloadData()
		{
			if (!_dataDownloader.OperationData.IsUpdate)
			{
				return false;
			}
			_dataDownloader.OperationData.IsUpdate = false;
			_downloadData.IsDumpUpload = _dataDownloader.OperationData.IsDumpUpload;
			_downloadData.IsAou = _dataDownloader.OperationData.IsAou;
			_downloadData.GameSetting = _dataDownloader.OperationData.GameSetting;
			_downloadData.GameRankings = _dataDownloader.OperationData.GameRankings;
			_downloadData.GameEvents = _dataDownloader.OperationData.GameEvents;
			_downloadData.GameTournamentInfos = _dataDownloader.OperationData.GameTournamentInfos;
			_downloadData.GameCharges = _dataDownloader.OperationData.GameCharges;
			_downloadData.GameNgMusicIds = _dataDownloader.OperationData.GameNgMusicIds;
			_downloadData.GameNgMusicDatas = _dataDownloader.OperationData.GameNgMusicDatas;
			_downloadData.GameWeeklyData = _dataDownloader.OperationData.GameWeeklyData;
			_downloadData.GameKaleidxScopes = _dataDownloader.OperationData.GameKaleidxScopes;
			_downloadData.GameFestaResponseResult = _dataDownloader.OperationData.GameFestaResponseResult;
			_downloadData.PlaceCircleResponseResult = _dataDownloader.OperationData.PlaceCircleResponseResult;
			_downloadData.GameNationalDataDictionary = _dataDownloader.OperationData.GameNationalDataDictionary;
			_downloadData.IsUpdate = true;
			try
			{
				_maintenanceTimer.SetMaintenanceTime(DateTime.Parse(_downloadData.GameSetting.rebootStartTime), DateTime.Parse(_downloadData.GameSetting.rebootEndTime));
			}
			catch
			{
				return false;
			}
			_operationData.IsDumpUpload = _downloadData.IsDumpUpload;
			_operationData.IsAou = _downloadData.IsAou;
			_operationData.RebootInterval = _downloadData.GameSetting.rebootInterval;
			_segaBootTimer.SetRebootInterval(_operationData.RebootInterval);
			return true;
		}

		private void MonitorTimersState()
		{
			if (MechaManager.CoinBlocker != null)
			{
				MechaManager.CoinBlocker.mode = _coinBlockerMode;
				MechaManager.CoinBlocker.isBlockedInTestMode = _coinBlockerFlag;
			}
		}

		public string GetBaseUri()
		{
			return _operationData.ServerUri;
		}

		public bool IsBusy()
		{
			DataDownloaderMai2 dataDownloader = _dataDownloader;
			if (dataDownloader == null)
			{
				return false;
			}
			return dataDownloader.IsBusy;
		}

		public int GetRebootInterval()
		{
			return _operationData.RebootInterval;
		}

		public string GetAuthData()
		{
			return _authData.GetAuthData();
		}

		public void SetAccessToken(int monitorIndex, string accessToken)
		{
			_authData.SetAccessToken(monitorIndex, accessToken);
		}

		public void ClearAccessTokenList(int monitorIndex)
		{
			_authData.ClearAccessTokenList(monitorIndex);
		}

		public string GetAccessToken(int monitorIndex)
		{
			return _authData.GetAccessToken(monitorIndex);
		}

		public GameRanking[] GetMusicRankingList()
		{
			return _operationData.GameRankings;
		}

		public GameEvent[] GetEventDataList()
		{
			return _operationData.GameEvents;
		}

		public GameTournamentInfo[] GetGameTournamentInfoDataList()
		{
			return _operationData.GameTournamentInfos;
		}

		public GameCharge[] GetGameChargeDataList()
		{
			return _operationData.GameCharges;
		}

		public bool IsGameNgMusicId(int musicId)
		{
			for (int i = 0; i < _operationData.GameNgMusicIds.Length; i++)
			{
				if (_operationData.GameNgMusicIds[i] == musicId)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsGameNgMusicData(int musicId, DateTime dtJudgeTime)
		{
			bool result = false;
			for (int i = 0; i < _operationData.GameNgMusicDatas.Length; i++)
			{
				if (_operationData.GameNgMusicDatas[i].musicId == musicId)
				{
					DateTime result2 = DateTime.MinValue;
					if (!DateTime.TryParseExact(_operationData.GameNgMusicDatas[i].startDate, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out result2))
					{
						result = true;
						break;
					}
					if (result2 <= dtJudgeTime)
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}

		public bool IsUnderServerMaintenance()
		{
			MaintenanceTimer maintenanceTimer = _maintenanceTimer;
			if (maintenanceTimer == null)
			{
				return false;
			}
			return maintenanceTimer.IsUnderServerMaintenance();
		}

		public int GetServerMaintenanceSec()
		{
			MaintenanceTimer maintenanceTimer = _maintenanceTimer;
			if (maintenanceTimer == null)
			{
				return 86400;
			}
			return maintenanceTimer.GetServerMaintenanceSec();
		}

		public int GetAutoRebootSec()
		{
			MaintenanceTimer maintenanceTimer = _maintenanceTimer;
			if (maintenanceTimer == null)
			{
				return 86400;
			}
			return maintenanceTimer.GetAutoRebootSec();
		}

		public bool IsAutoRebootNeeded()
		{
			MaintenanceTimer maintenanceTimer = _maintenanceTimer;
			if (maintenanceTimer == null)
			{
				return false;
			}
			return maintenanceTimer.IsAutoRebootNeeded();
		}

		public bool IsSegaBootNeeded()
		{
			SegaBootTimer segaBootTimer = _segaBootTimer;
			if (segaBootTimer == null)
			{
				return false;
			}
			return segaBootTimer.IsSegaBootNeeded();
		}

		public bool IsRebootNeeded()
		{
			if (IsAutoRebootNeeded() || IsSegaBootNeeded())
			{
				return true;
			}
			if (!AMDaemon.System.IsDevelop && (NetDelivery.IsExitNeeded || LanInstall.IsExitNeeded))
			{
				return true;
			}
			return false;
		}

		public bool IsLoginDisable()
		{
			if (IsRebootNeeded() || IsClosed() || SingletonStateMachine<AmManager, AmManager.EState>.Instance.Accounting.isReporting())
			{
				return true;
			}
			return false;
		}

		public bool IsAimeLoginDisable()
		{
			if (IsLoginDisable() || !IsAuthGood || !IsAliveAime || !IsAliveServer)
			{
				return true;
			}
			return false;
		}

		public bool IsAimeOffline()
		{
			if (!IsAuthGood || !IsAliveAime || !IsAliveServer)
			{
				return true;
			}
			return false;
		}

		public int GetClosingRemainingMinutes()
		{
			return Mathf.Min(_maintenanceTimer.GetRemainingMinutes(), _closingTimer.GetRemainingMinutes());
		}

		public bool IsShowClosingRemainingMinutes()
		{
			if (!_maintenanceTimer.IsShowRemainingMinutes())
			{
				return _closingTimer.IsShowRemainingMinutes();
			}
			return true;
		}

		public bool IsClosed()
		{
			if (!_maintenanceTimer.IsClosed())
			{
				return _closingTimer.IsClosed();
			}
			return true;
		}

		public bool IsCoinAcceptable()
		{
			if (_maintenanceTimer.IsCoinAcceptable() && _closingTimer.IsCoinAcceptable())
			{
				return _segaBootTimer.IsCoinAcceptable();
			}
			return false;
		}

		public int GetSegaBootRemainingMinutes()
		{
			return _segaBootTimer.GetRemainingMinutes();
		}

		public bool IsShowSegaBootRemainingMinutes()
		{
			return _segaBootTimer.IsShowRemainingMinutes();
		}

		public void SetCoinBlockerMode(CoinBlocker.Mode mode, bool flag = false)
		{
			_coinBlockerMode = mode;
			_coinBlockerFlag = flag;
		}

		public GameWeeklyData GetGameWeeklyData()
		{
			return _operationData.GameWeeklyData;
		}

		public int GetWeeklyMissionCategory()
		{
			return _operationData.GameWeeklyData.missionCategory;
		}

		public GameKaleidxScope[] GetGameKaleidxScopes()
		{
			return _operationData.GameKaleidxScopes;
		}

		public GameFestaResponseData GetGameFesta()
		{
			return _operationData.GameFestaResponseResult;
		}

		public PlaceCircleResponseData GetPlaceCircle()
		{
			return _operationData.PlaceCircleResponseResult;
		}

		public Dictionary<int, MusicNationalData> GetGameNationalDataDictionary()
		{
			return _operationData.GameNationalDataDictionary;
		}

		public MusicNationalData GetMusicNationalData(int musicId)
		{
			Dictionary<int, MusicNationalData> gameNationalDataDictionary = GetGameNationalDataDictionary();
			MusicNationalData value;
			if (gameNationalDataDictionary != null && gameNationalDataDictionary.TryGetValue(musicId, out value))
			{
				return value;
			}
			return null;
		}

		public ClearRateData GetNationalClearRateData(int musicId, MusicDifficultyID difficultyId)
		{
			MusicNationalData musicNationalData = GetMusicNationalData(musicId);
			ClearRateData value;
			if (musicNationalData != null && musicNationalData.TryGetValue((int)difficultyId, out value))
			{
				return value;
			}
			return null;
		}
	}
}
