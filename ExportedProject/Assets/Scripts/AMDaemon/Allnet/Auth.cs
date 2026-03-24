using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Cache;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace AMDaemon.Allnet
{
	public static class Auth
	{

		private class AuthHttpClient
		{
			public const int DefaultTimeout = 60000;

			public const int BufferSize = 1024;

			public const string ContentTypeJson = "application/json";

			public const string ContentEncodingDeflate = "deflate";

			public const int StateInit = 0;

			public const int StateReady = 1;

			public const int StateRequest = 2;

			public const int StateProcess = 3;

			public const int StateDone = 4;

			public const int StateError = 5;

			protected HttpWebRequest _request;

			protected HttpWebResponse _response;

			protected WaitHandle _waitHandle;

			protected RegisteredWaitHandle _timeoutWaitHandle;

			protected readonly RequestCachePolicy _cachePolicy = new RequestCachePolicy(RequestCacheLevel.NoCacheNoStore);

			protected Stream _responseStream;

			protected readonly byte[] _buffer = new byte[1024];

			protected readonly MemoryStream _temporaryStream = new MemoryStream(1024);

			protected readonly MemoryStream _memoryStream = new MemoryStream(1024);

			protected int _state;

			protected byte[] _bytes;

			private static byte[][] hostBytes = null;
		
			private const char splitChar = ':';

			private static byte[] thumbBytes = new byte[20];

			public int TimeOutInMSec { get; set; } = 60000;

			public WebExceptionStatus WebException { get; protected set; }

			public string Error { get; protected set; } = string.Empty;

			Action<byte[]> cbThen;
			Action<WebExceptionStatus, string> cbError;

			public int State
			{
				get
				{
					lock (this)
					{
						return _state;
					}
				}
				set
				{
					lock (this)
					{
						_state = value;
					}
				}
			}

			public int HttpStatus { get; protected set; } = -1;

		
			public MemoryStream GetResponse()
			{
				return _memoryStream;
			}

			public static AuthHttpClient Create(string url, Action<byte[]> then, Action<WebExceptionStatus,string> error)
			{
				AuthHttpClient netHttpClient = new AuthHttpClient();
				try
				{
					if (hostBytes == null)
					{
						string[] array = Auth.GameServerHost.Split(':');
						hostBytes = new byte[array.Length][];
						for (int i = 0; i < array.Length; i++)
						{
							hostBytes[i] = Encoding.ASCII.GetBytes(array[i]);
						}
					}
					netHttpClient._request = WebRequest.Create(url) as HttpWebRequest;
					netHttpClient._request.CachePolicy = netHttpClient._cachePolicy;
					netHttpClient.State = 1;
					netHttpClient.cbThen = then;
					netHttpClient.cbError = error;
					return netHttpClient;
				}
				catch (Exception)
				{
					return null;
				}
			}

			public void Dispose()
			{
				ReleaseTimeoutWaitHandle();
				DestroyRequest();
				DestroyReponse();
				_temporaryStream.Close();
				_temporaryStream.Dispose();
				_memoryStream.Close();
				_memoryStream.Dispose();
			}

			public bool RequestV1(byte[] bytes)
			{
				_request.Method = "POST";
				_request.ContentType = "application/x-www-form-urlencoded";
				_request.UserAgent = "Windows/ver.3.0";
				_request.Headers.Add("Pragma", "DFI");

				ResetStatus();
				try
				{
					if (bytes != null && bytes.Length != 0)
					{
						_request.Headers.Add(HttpRequestHeader.ContentEncoding, "deflate");
						WriteToRequest(bytes);
						State = 2;
						return true;
					}
					_request.ContentLength = 0L;
					return Request();
				}
				catch (WebException ex)
				{
					SetError(ex.Status, ex.Message, 5, ex.Response as HttpWebResponse);
					return false;
				}
				catch (Exception ex2)
				{
					SetError(WebExceptionStatus.UnknownError, ex2.Message, 5, null);
					return false;
				}
			}

			public bool Request()
			{
				try
				{
					_memoryStream.SetLength(0L);
					ReleaseTimeoutWaitHandle();
					IAsyncResult asyncResult = _request.BeginGetResponse(ResponseCallback, this);
					_waitHandle = asyncResult.AsyncWaitHandle;
					_timeoutWaitHandle = ThreadPool.RegisterWaitForSingleObject(_waitHandle, TimeoutCallback, this, TimeOutInMSec, executeOnlyOnce: true);
					State = 3;
					return true;
				}
				catch (WebException ex)
				{
					SetError(ex.Status, ex.Message, 5, ex.Response as HttpWebResponse);
					return false;
				}
				catch (Exception ex2)
				{
					SetError(WebExceptionStatus.UnknownError, ex2.Message, 5, null);
					return false;
				}
			}

			private void DestroyRequest()
			{
				if (_request != null)
				{
					_request.Abort();
					_request = null;
				}
				_bytes = null;
			}

			private void DestroyReponse()
			{
				if (_responseStream != null)
				{
					_responseStream.Close();
					_responseStream.Dispose();
					_responseStream = null;
				}
				if (_response != null)
				{
					HttpStatus = (int)_response.StatusCode;
					_response.Close();
					_response = null;
				}
			}

			private void ResetStatus()
			{
				WebException = WebExceptionStatus.Success;
				HttpStatus = -1;
				Error = string.Empty;
			}

			private void ReleaseTimeoutWaitHandle()
			{
				if (_timeoutWaitHandle != null)
				{
					if (_waitHandle != null)
					{
						_timeoutWaitHandle.Unregister(_waitHandle);
					}
					_timeoutWaitHandle = null;
				}
				if (_waitHandle != null)
				{
					_waitHandle.Close();
					_waitHandle = null;
				}
			}

			private static void TimeoutCallback(object state, bool timedout)
			{
				if (timedout)
				{
					AuthHttpClient netHttpClient = state as AuthHttpClient;
					if (netHttpClient._request == null)
					{
						netHttpClient.SetError(WebExceptionStatus.UnknownError, string.Empty, 5, null);
					}
					else
					{
						netHttpClient.SetError(WebExceptionStatus.Timeout, string.Empty, 5, null);
					}
				}
			}

			private void SetError(WebExceptionStatus status, string error, int state, HttpWebResponse response)
			{
				WebException = status;
				Error = error;
				ReleaseTimeoutWaitHandle();
				DestroyReponse();
				if (response != null)
				{
					HttpStatus = (int)response.StatusCode;
				}
				State = state;
				if (cbError != null) {
					cbError(status, error);
				}
			}

			private void SetSuccess(int state)
			{
				WebException = WebExceptionStatus.Success;
				Error = string.Empty;
				DestroyReponse();
				State = state;
				if (cbThen != null) {
					cbThen(GetResponse().ToArray());
				}
			}

			private static void RequestCallback(IAsyncResult asynchronousResult)
			{
				AuthHttpClient netHttpClient = asynchronousResult.AsyncState as AuthHttpClient;
				Stream stream = null;
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					stream = netHttpClient._request.EndGetRequestStream(asynchronousResult);
					netHttpClient._temporaryStream.SetLength(0L);
					using (DeflateStream deflateStream = new DeflateStream(netHttpClient._temporaryStream, CompressionMode.Compress, leaveOpen: true))
					{
						deflateStream.Write(netHttpClient._bytes, 0, netHttpClient._bytes.Length);
						deflateStream.Close();
					}
					uint num = Adler32(netHttpClient._bytes);
					memoryStream.WriteByte(120);
					memoryStream.WriteByte(156);
					netHttpClient._temporaryStream.Position = 0L;
					while (true)
					{
						int num2 = netHttpClient._temporaryStream.Read(netHttpClient._buffer, 0, 1024);
						if (num2 <= 0)
						{
							break;
						}
						memoryStream.Write(netHttpClient._buffer, 0, num2);
					}
					memoryStream.WriteByte((byte)((num >> 24) & 0xFFu));
					memoryStream.WriteByte((byte)((num >> 16) & 0xFFu));
					memoryStream.WriteByte((byte)((num >> 8) & 0xFFu));
					memoryStream.WriteByte((byte)(num & 0xFFu));
					string b64 = Convert.ToBase64String(memoryStream.ToArray());

					stream.Write(Encoding.UTF8.GetBytes(b64), 0, b64.Length);
					netHttpClient.Request();
					return;
				}
				catch (WebException ex)
				{
					netHttpClient.SetError(ex.Status, ex.Message, 5, ex.Response as HttpWebResponse);
				}
				catch (Exception ex2)
				{
					netHttpClient.SetError(WebExceptionStatus.UnknownError, ex2.Message, 5, null);
				}
				finally
				{
					netHttpClient._bytes = null;
					stream?.Close();
				}
			}

			private static void ResponseCallback(IAsyncResult asynchronousResult)
			{
				AuthHttpClient netHttpClient = asynchronousResult.AsyncState as AuthHttpClient;
				try
				{
					HttpWebRequest request = netHttpClient._request;
					netHttpClient._response = request.EndGetResponse(asynchronousResult) as HttpWebResponse;
					netHttpClient._responseStream = netHttpClient._response.GetResponseStream();
					netHttpClient._memoryStream.SetLength(0L);
					netHttpClient._responseStream.BeginRead(netHttpClient._buffer, 0, 1024, ReadCallback, netHttpClient);
				}
				catch (WebException ex)
				{
					netHttpClient.SetError(ex.Status, ex.Message, 5, ex.Response as HttpWebResponse);
				}
				catch (Exception ex2)
				{
					netHttpClient.SetError(WebExceptionStatus.UnknownError, ex2.Message, 5, null);
				}
			}

			private static void ReadCallback(IAsyncResult asynchronousResult)
			{
				AuthHttpClient netHttpClient = asynchronousResult.AsyncState as AuthHttpClient;
				try
				{
					Stream responseStream = netHttpClient._responseStream;
					int nread = responseStream.EndRead(asynchronousResult);
					if (nread > 0)
					{
						netHttpClient._memoryStream.Write(netHttpClient._buffer, 0, nread);

						responseStream.BeginRead(netHttpClient._buffer, 0, 1024, ReadCallback, netHttpClient);
					}
					else if (asynchronousResult.IsCompleted)
					{
						netHttpClient._memoryStream.Seek(0L, SeekOrigin.Begin);
						netHttpClient.SetSuccess(4);
					}
				}
				catch (WebException ex)
				{
					netHttpClient.SetError(ex.Status, ex.Message, 5, ex.Response as HttpWebResponse);
				}
				catch (FormatException ex) {
					netHttpClient.SetError(WebExceptionStatus.ReceiveFailure, ex.Message, 5, null);
				}
				catch (Exception ex2)
				{
					netHttpClient.SetError(WebExceptionStatus.UnknownError, ex2.Message, 5, null);
				}
			}

			private void WriteToRequest(byte[] bytes)
			{
				try
				{
					_bytes = bytes;
					_request.BeginGetRequestStream(RequestCallback, this);
				}
				catch
				{
					_bytes = null;
					throw;
				}
			}

			private static uint Adler32(byte[] data)
			{
				uint num = 1u;
				uint num2 = 0u;
				int num3 = data.Length;
				for (int i = 0; i < num3; i++)
				{
					num = (num + data[i]) % 65521u;
					num2 = (num2 + num) % 65521u;
				}
				return (num2 << 16) + num;
			}
		}


		public static readonly int MaxLocationNameLength = 127;

		public static readonly int LocationNicknamePartCount = 2;

		public static readonly int MaxLocationNicknamePartLength = 127;

		public static readonly int RegionNamePartCount = 4;

		public static readonly int MaxRegionNamePartLength = 127;

		public static bool IsAvailable => STConfig.am.allnet_auth.enable;

		public static bool IsGood = false;

		public static bool IsPending = false;

		public static DateTime AuthTime = DateTime.Now;

		public static bool IsDevelop = false;

		public static LineType LineType = LineType.Broadband;

		public static string GameServerUri = STConfig.segatools.getValue("dns", "default", "localhost") + "/";

		public static string GameServerHost = STConfig.segatools.getValue("dns", "default", "localhost");

		public static uint LocationId = 1234;

		public static string LocationName = "Dummy Arcade";

		public static List<string> LocationNicknames { get; private set; }

		public static int RegionCode = 63;

		public static List<string> RegionNames { get; private set; }

		public static string CountryCode = "JPN";

		public static string AuthData = "";

		private static AuthHttpClient _req = null;
		private static Action<bool> _reqcb;

		static Auth()
		{
			LocationNicknames = new List<string>(2) { "Dummy", "Arcade" };
			RegionNames = new List<string>(4) { "Dummy", "", "", "" };
		}

		public static void DoAuthv1(Action<bool> cb) {
			_req?.Dispose();
			string host = STConfig.segatools.getValue("dns", "default", null);
			if (host == null) {
				cb(false);
			}
			var url = $"http://{host}/sys/servlet/PowerOn";
			_req = AuthHttpClient.Create(url, CBAuthv1Response, CBError);
			if (_req == null) {
				cb(false);
			}

			string reqdata = $"game_id={System.GameId}&" +
				$"ver={AppImage.CurrentVersion.ToString(true)}&" +
				$"serial={System.KeychipId.ShortValue}&" +
				$"ip={Network.Property.Address}&firm_ver=50000&boot_ver=0000&" +
				$"encode=UTF-8&format_ver=3&hops=2&token={new Random().Next()}";

			IsGood = false;
			IsPending = true;
			_reqcb = cb;
			_req.RequestV1(Encoding.UTF8.GetBytes(reqdata));
		}

		private static void CBAuthv1Response(byte[] rawrsp) {
			string rsp = Encoding.UTF8.GetString(rawrsp);

			IsGood = false;
			AuthTime = DateTime.Now;
			foreach (string field in rsp.Split('&')) {
				var comps = field.Split(new char[]{'='}, 2);
				if (comps.Length != 2)
					continue;
				string key = comps[0], val = comps[1];
				switch(key) {
					case "stat":
						int code;
						if (int.TryParse(val, out code)) {
							IsGood = code > 0;
						}
						break;
					case "uri":
						GameServerUri = val;
						break;
					case "host":
						GameServerHost = val;
						break;
					case "place_id":
						uint.TryParse(val, out LocationId);
						break;
					case "name":
						LocationName = val;
						break;
					case "nickname":
						var nickparts = val.Split(new char[]{'\n'}, LocationNicknamePartCount);
						int i = 0;
						for (; i < nickparts.Length; i++) {
							LocationNicknames[i] = nickparts[i].Trim();
						}
						for (; i < LocationNicknamePartCount; i++) {
							LocationNicknames[i] = "";
						}
						break;
					case "region0":
						int.TryParse(val, out RegionCode);
						break;
					case "region_name0":
					case "region_name1":
					case "region_name2":
					case "region_name3":
						int idx = key[11] - '0';
						RegionNames[idx] = val;
						break;
					case "country":
						CountryCode = val;
						break;
					case "allnet_id":
					case "client_timezone":
					case "utc_time":
					case "setting":
					case "res_ver":
					case "token":
						// NOP
						break;
					default:
						// Ignore
						break;
				}
			}

			// Set results
			IsPending = false;
			if (_reqcb != null) {
				_reqcb(IsGood);
				_reqcb = null;
			}
			_req.Dispose();
			_req = null;
		}

		private static void CBError(WebExceptionStatus status, string error) {
			IsGood = false;
			IsPending = false;
			if (_reqcb != null) {
				_reqcb(false);
				_reqcb = null;
			}
			_req.Dispose();
			_req = null;
		}

		private static byte[] hex2bin(string hex) {
			return Enumerable.Range(0, hex.Length)
				.Where(x => x % 2 == 0)
				.Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
				.ToArray();
		}

	}
}
