using System;
using System.Collections.Generic;
using System.IO;
using MaiPath = MAI2System.Path;
using VSB = Extensions.VirtualSystemButton;

namespace AMDaemon
{
	public sealed class AimeUnit
	{
		public bool CanStart => !IsBusy;

		public bool IsBusy = false;

		// private DateTime _scanDeadline;

		private bool _scanNFCDone;

		public AimeCommand BusyCommand;

		public bool HasConfirm => Confirm != AimeConfirm.None;

		public AimeConfirm Confirm = AimeConfirm.None;

		public bool HasResult = true;

		public AimeResult Result = new AimeResult();

		public bool HasError = false;

		public AimeErrorInfo ErrorInfo = null;

		public AimeLedStatus LedStatus = AimeLedStatus.None;

		public int LedColor = 0x000000; // Manually added
		private int _led_last = 0x000000;
		private long _led_timeout = 0;

		private string _devAimePath = MaiPath.rootPath + "DEVICE/aime.txt";
		private string _devFelicaPath = MaiPath.rootPath + "DEVICE/felica.txt";
		private string _devAimeIDPath = MaiPath.rootPath + "DEVICE/aimeid.txt";

		private static readonly string _pmmhex = "00f1000000014300";

		private AimeLAN _socket;

		internal AimeUnit(int index)
		{
			Result.RelatedAimeIds = new List<AimeId>(0);
			_socket = new(40121+index);
		}

		private void ScanMifare(string luid)
		{
			ScanMifareOffline(luid);
			byte[] uid = new byte[] { 1, 2, 3, 4 };
			AimeHello.Lookup2(Result.OfflineId.GetAccessCodeData().Values, uid, (uint aimeId) =>
			{
				if (~aimeId != 0)
				{
					ScanSuccess(aimeId);
				} else
				{
					Confirm = AimeConfirm.AimeDB;
				}
			}, (Exception e) =>
			{
				UDebug.WriteLine("AimeDB/Lookup2: " + e);
				ScanError(new AimeErrorInfo(AimeErrorId.DBAccessFail, AimeErrorCategory.Network));
			});
		}

		private void ScanFelica(byte[] idmpmm)
		{
			ScanFelicaOffline(idmpmm);
			AimeHello.FeliCaLookup2(Result.OfflineId.GetFeliCaIdData().Values, (byte[] luid, uint aimeId) =>
			{
				Result.AccessCode = new AccessCode(luid);
				if (~aimeId != 0)
				{
					ScanSuccess(aimeId);
				}
				else
				{
					Confirm = AimeConfirm.AimeDB;
				}
			}, (Exception e) =>
			{
				UDebug.WriteLine("AimeDB/FelicaLookup2: " + e);
				ScanError(new AimeErrorInfo(AimeErrorId.DBAccessFail, AimeErrorCategory.Network));
			});
		}

		private void RegisterLUID()
		{
			AimeHello.Register(Result.AccessCode.Values, (uint aimeId) =>
			{
				ScanSuccess(aimeId);
			}, (Exception e) =>
			{
				UDebug.WriteLine("AimeDB/Register: " + e);
				ScanError(new AimeErrorInfo(AimeErrorId.DBAccessFail, AimeErrorCategory.Network));
			});
		}

		private void ScanSuccess(uint aimeid)
		{
			Result.AimeId = new AimeId(aimeid);
			IsBusy = false;
			HasError = false;
		}

		private void ScanError(AimeErrorInfo e) {
			if (e.Category == AimeErrorCategory.Warning) {
				SetLedStatus(AimeLedStatus.Error);
			}
			ErrorInfo = e;
			HasError = true;
			IsBusy = false;
		}

		private void ScanMifareOffline(string luid)
		{
			AccessCode card = AccessCode.Make(luid);
			Result.OfflineId = AimeOfflineId.Make(card);
			Result.AccessCode = card;
		}

		private void ScanFelicaOffline(byte[] idmpmm)
		{
			FeliCaId card = new FeliCaId(idmpmm);
			Result.OfflineId = AimeOfflineId.Make(card);
		}

		public bool Start(AimeCommand command)
		{
			if (IsBusy || Aime.IsFirmUpdating)
				return false;

			BusyCommand = command;
			IsBusy = true;
			Confirm = AimeConfirm.None;
			HasError = false;
			Result.AccessCode = AccessCode.Invalid;
			Result.AimeId = AimeId.Invalid;
			Result.OfflineId = AimeOfflineId.Zero;
			//_scanDeadline = DateTime.Now.AddSeconds(10);
			NFCOpen();
			AimeHello.ResetConnection();

			return true;
		}

		private void NFCOpen() {
			_scanNFCDone = false;
			_socket.Bind();
			SetLedStatus(AimeLedStatus.Scanning);
		}

		private void NFCClose() {
			_scanNFCDone = true;
			_socket.Unbind();
		}

		public void Execute() {
			// Process LED timeout
			if (_led_timeout != 0 && _led_timeout < DateTime.Now.Ticks/10000) {
				SetLedStatus(AimeLedStatus.None);
			}

			// Poll card
			if (!IsBusy) {
				return;
			}

			_socket.TryRead();

			// Dispatch scan
			switch (BusyCommand)
			{
				case AimeCommand.Scan:
					if (_scanNFCDone)
						return;
					// Read from LAN reader
					if (_socket.luid != null) {
						NFCClose();
						ScanMifare(_socket.luid);
						_socket.luid = null;
					} else if (_socket.idmpmm != null) {
						NFCClose();
						ScanFelica(_socket.idmpmm);
						_socket.idmpmm = null;
					}
					// Read from file
					if (!VSB.KeyState[(int)VSB.ButtonType.Aime] && !DebugInput.GetKey(UnityEngine.KeyCode.Return))
                        return;
					if (File.Exists(_devAimePath))
					{
						NFCClose();
						string luid = File.ReadAllText(_devAimePath).Trim();
						ScanMifare(luid);
					}
					else if (File.Exists(_devFelicaPath))
					{
						NFCClose();
						string idm = File.ReadAllText(_devFelicaPath).Trim();
						ScanFelica(Utils.hex2bin(idm + _pmmhex));
					}
					else if (File.Exists(_devAimeIDPath))
					{
						NFCClose();
						ScanMifareOffline("0000000000000000");
						string userid = File.ReadAllText(_devAimeIDPath).Trim();
						ScanSuccess(uint.Parse(userid));
					}
					break;
				case AimeCommand.ScanOffline:
					if (_scanNFCDone)
						return;
					// Read from LAN reader
					if (_socket.luid != null) {
						NFCClose();
						ScanMifareOffline(_socket.luid);
						_socket.luid = null;
						ScanSuccess(~(uint)0);
					} else if (_socket.idmpmm != null) {
						NFCClose();
						ScanFelicaOffline(_socket.idmpmm);
						_socket.idmpmm = null;
						ScanSuccess(~(uint)0);
					}
					// Read from file
					if (!VSB.KeyState[(int)VSB.ButtonType.Aime] && !DebugInput.GetKey(UnityEngine.KeyCode.Return))
                        return;
					if (File.Exists(_devAimePath))
					{
						NFCClose();
						string luid = File.ReadAllText(_devAimePath).Trim();
						ScanMifareOffline(luid);
						ScanSuccess(~(uint)0);
					}
					else if (File.Exists(_devFelicaPath))
					{
						NFCClose();
						string idm = File.ReadAllText(_devFelicaPath).Trim();
						ScanFelicaOffline(Utils.hex2bin(idm + _pmmhex));
						ScanSuccess(~(uint)0);
					}
					else if (File.Exists(_devAimeIDPath))
					{
						NFCClose();
						ScanMifareOffline("00000000000000000000");
						ScanSuccess(~(uint)0);
					}
					break;
			}
		}

		public bool Cancel()
		{
			IsBusy = false;
			NFCClose();
			SetLedStatus(AimeLedStatus.None);
			return true;
		}

		public bool AcceptConfirm()
		{
			if (!IsBusy || HasConfirm == false)
				return false;

			Confirm = AimeConfirm.None;
			RegisterLUID();
			return true;
		}

		public bool SetLedStatus(AimeLedStatus status)
		{
			LedStatus = status;
			switch (status)
			{
				case AimeLedStatus.None:
					LedColor = 0x000000;
					_led_timeout = 0;
					break;
				case AimeLedStatus.Scanning:
					LedColor = 0xffffff;
					_led_timeout = 0;
					break;
				case AimeLedStatus.Success:
					LedColor = 0x0000ff;
					_led_timeout = DateTime.Now.Ticks / 10000 + 3000;
					break;
				case AimeLedStatus.Error:
					LedColor = 0xff0000;
					_led_timeout = DateTime.Now.Ticks / 10000 + 3000;
					break;
				case AimeLedStatus.Warning:
					LedColor = 0xffff00;
					_led_timeout = DateTime.Now.Ticks / 10000 + 3000;
					break;
			}
			SendLed();
			return true;
		}

		public bool SetLed(bool onR, bool onG, bool onB)
		{
			LedColor = 0;
			if (onR) LedColor |= 0xff0000;
			if (onG) LedColor |= 0x00ff00;
			if (onB) LedColor |= 0x0000ff;
			SendLed();
			return true;
		}

		private void SendLed() {
			if (LedColor != _led_last) {
				_led_last = LedColor;
				_socket.SendSetColor((((uint)LedColor) << 8) | 0xff);
			}
		}
	}
}
