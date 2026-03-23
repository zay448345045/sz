using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Cache;
using System.Text;
using System.Threading;
using AMDaemon;
using Extensions.SinMod;
using MAI2.Util;
using MAI2System;

namespace Net
{
	public class NetHttpClient
	{
		public const int DefaultTimeout = 60000;

		public const int BufferSize = 1024;

		public const string Get = "GET";

		public const string Post = "POST";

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

		protected string _bearer;

		private static byte[][] hostBytes = null;

		private static bool isTrueDll = false;

		private const char splitChar = ':';

		private static byte[] thumbBytes = new byte[20];

		public int TimeOutInMSec { get; set; } = 60000;

		public WebExceptionStatus WebException { get; protected set; }

		public string Error { get; protected set; } = string.Empty;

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

		public string GetBearer()
		{
			if (_bearer != null)
			{
				return _bearer;
			}
			return "";
		}

		public static NetHttpClient Create(string url)
		{
			NetHttpClient netHttpClient = new NetHttpClient();
			try
			{
				netHttpClient._request = WebRequest.Create(url) as HttpWebRequest;
				netHttpClient._request.CachePolicy = netHttpClient._cachePolicy;
				netHttpClient.State = 1;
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

		public bool Request(byte[] bytes, string userAgent, string bearer, string method = "POST")
		{
			if (Singleton<SystemConfig>.Instance.config.IsDeerNet)
			{
				string body = Encoding.UTF8.GetString(bytes);
				Dictionary<string, object> queryParameters = SignGenerator.GetQueryParameters(_request.RequestUri);
				string data = SignGenerator.ExtractRequestParams(body, queryParameters);
				string key = Cipher.EncryptData(AMDaemon.System.KeychipId.ShortValue, "114514&sbga@injectors&1919810", Encoding.UTF8.GetBytes("Copyright(C)Deer"));
				_request.Headers.Add("X_REQUEST_SIGNATURE", SignGenerator.GenerateSignature(data, key));
			}
			_request.Method = method;
			_request.ContentType = "application/json";
			_request.UserAgent = (string.IsNullOrEmpty(userAgent) ? string.Empty : userAgent);
			_request.Headers.Add("charset", "UTF-8");
			if (bearer != null)
			{
				_request.Headers.Add("Bearer", bearer);
			}
			ResetStatus();
			try
			{
				if (bytes != null && bytes.Length != 0)
				{
					_request.Headers.Add(HttpRequestHeader.ContentEncoding, "deflate");
					WriteToRequest(bytes);
					State = 2;
					if (Singleton<SystemConfig>.Instance.config.IsDumpNetPacket)
					{
						using (StreamWriter streamWriter = File.AppendText(Singleton<SystemConfig>.Instance.config.LogFileName))
						{
							streamWriter.WriteLine("Headers:");
							streamWriter.WriteLine(_request.Headers);
							streamWriter.WriteLine("");
						}
					}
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
				_timeoutWaitHandle = ThreadPool.RegisterWaitForSingleObject(_waitHandle, TimeoutCallback, this, TimeOutInMSec, true);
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
				NetHttpClient netHttpClient = state as NetHttpClient;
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
				_bearer = response.Headers.Get("Bearer");
				HttpStatus = (int)response.StatusCode;
			}
			State = state;
		}

		private void SetSuccess(int state)
		{
			WebException = WebExceptionStatus.Success;
			Error = string.Empty;
			_bearer = _response.Headers.Get("Bearer");
			DestroyReponse();
			State = state;
		}

		private static void RequestCallback(IAsyncResult asynchronousResult)
		{
			NetHttpClient netHttpClient = asynchronousResult.AsyncState as NetHttpClient;
			Stream stream = null;
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				stream = netHttpClient._request.EndGetRequestStream(asynchronousResult);
				netHttpClient._temporaryStream.SetLength(0L);
				using (DeflateStream deflateStream = new DeflateStream(netHttpClient._temporaryStream, CompressionMode.Compress, true))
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
				memoryStream.WriteByte((byte)((num >> 24) & 0xFF));
				memoryStream.WriteByte((byte)((num >> 16) & 0xFF));
				memoryStream.WriteByte((byte)((num >> 8) & 0xFF));
				memoryStream.WriteByte((byte)(num & 0xFF));
				byte[] array = memoryStream.ToArray();
				stream.Write(array, 0, array.Length);
				netHttpClient.Request();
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
				if (stream != null)
				{
					stream.Close();
				}
			}
		}

		private static void ResponseCallback(IAsyncResult asynchronousResult)
		{
			NetHttpClient netHttpClient = asynchronousResult.AsyncState as NetHttpClient;
			try
			{
				HttpWebRequest request = netHttpClient._request;
				netHttpClient._response = request.EndGetResponse(asynchronousResult) as HttpWebResponse;
				netHttpClient._responseStream = netHttpClient._response.GetResponseStream();
				netHttpClient._temporaryStream.SetLength(0L);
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
			NetHttpClient netHttpClient = asynchronousResult.AsyncState as NetHttpClient;
			try
			{
				Stream responseStream = netHttpClient._responseStream;
				int num = responseStream.EndRead(asynchronousResult);
				if (0 < num)
				{
					netHttpClient._temporaryStream.Write(netHttpClient._buffer, 0, num);
					responseStream.BeginRead(netHttpClient._buffer, 0, 1024, ReadCallback, netHttpClient);
				}
				else if (asynchronousResult.IsCompleted)
				{
					netHttpClient.Decompress();
					netHttpClient.SetSuccess(4);
				}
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

		private void Decompress()
		{
			_memoryStream.SetLength(0L);
			if (_temporaryStream.Length < 6)
			{
				return;
			}
			_temporaryStream.Position = 2L;
			_temporaryStream.SetLength(_temporaryStream.Length - 4);
			using (DeflateStream deflateStream = new DeflateStream(_temporaryStream, CompressionMode.Decompress, true))
			{
				while (true)
				{
					int num = deflateStream.Read(_buffer, 0, 1024);
					if (num <= 0)
					{
						break;
					}
					_memoryStream.Write(_buffer, 0, num);
				}
				deflateStream.Close();
			}
			_memoryStream.Seek(0L, SeekOrigin.Begin);
			_temporaryStream.Seek(0L, SeekOrigin.Begin);
			_temporaryStream.SetLength(0L);
		}

		private static uint Adler32(byte[] data)
		{
			uint num = 1u;
			uint num2 = 0u;
			int num3 = data.Length;
			for (int i = 0; i < num3; i++)
			{
				num = (num + data[i]) % 65521;
				num2 = (num2 + num) % 65521;
			}
			return (num2 << 16) + num;
		}
	}
}
