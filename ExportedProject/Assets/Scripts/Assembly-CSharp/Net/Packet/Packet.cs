using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using Extensions.SinMod;
using MAI2.Util;
using MAI2System;
using Manager;
using UnityEngine;

namespace Net.Packet
{
	public abstract class Packet
	{
		protected WebExceptionStatus WebExceptionStatus;

		protected NetHttpClient Client;

		protected int RetryCount;

		protected float Time;

		protected string BaseUrl;

		protected string BearerResponse;

		public PacketState State { get; protected set; }

		public PacketStatus Status { get; protected set; }

		public int HttpStatus { get; protected set; } = -1;

		public WebExceptionStatus WebException
		{
			get
			{
				return WebExceptionStatus;
			}
		}

		public string ErrorString { get; protected set; } = string.Empty;

		public INetQuery Query { get; protected set; }

		public static string ToString(PacketStatus status)
		{
			switch (status)
			{
			case PacketStatus.Ok:
				return "成功";
			case PacketStatus.ErrorCreate:
				return "ソケット生成エラー";
			case PacketStatus.ErrorEcodeRequest:
				return "要求メッセージエンコードエラー";
			case PacketStatus.ErrorDecodeResponse:
				return "応答メッセージデコードエラー";
			case PacketStatus.ErrorTimeout:
				return "タイムアウト";
			case PacketStatus.ErrorConnection:
				return "接続エラー";
			case PacketStatus.ErrorInternal:
				return "内部システムエラー";
			case PacketStatus.ErrorHttpStatus:
				return "HTTPエラー";
			default:
				return string.Empty;
			}
		}

		public abstract PacketState Proc();

		protected string GetServerUrl()
		{
			return Singleton<OperationManager>.Instance.GetBaseUri();
		}

		protected bool Create(INetQuery query, string url = null)
		{
			BaseUrl = url ?? GetServerUrl();
			Query = query;
			if (Singleton<SystemConfig>.Instance.config.IsDeerNet)
			{
				string processedUrl = SignGenerator.GetProcessedUrl(new Dictionary<string, object>());
				Client = NetHttpClient.Create(BaseUrl + query.Api + processedUrl);
			}
			else
			{
				Client = NetHttpClient.Create(BaseUrl + query.Api);
			}
			Client = NetHttpClient.Create(BaseUrl + query.Api);
			RetryCount = 0;
			Time = 0f;
			if (Client != null)
			{
				if (Singleton<SystemConfig>.Instance.config.IsDumpNetPacket)
				{
					using (StreamWriter streamWriter = File.AppendText(Singleton<SystemConfig>.Instance.config.LogFileName))
					{
						streamWriter.WriteLine("req:");
						streamWriter.WriteLine(BaseUrl + query.Api);
						streamWriter.WriteLine(NetPacketUtil.GetUserAgent(Query));
						streamWriter.WriteLine(Query.GetRequest());
						streamWriter.WriteLine("");
					}
				}
				Client.TimeOutInMSec = NetConfig.TimeOutInMSec;
				State = PacketState.Ready;
				Status = PacketStatus.Ok;
				ProcImpl();
				return true;
			}
			State = PacketState.Error;
			Status = PacketStatus.ErrorCreate;
			return false;
		}

		protected bool Reset()
		{
			Client = NetHttpClient.Create(BaseUrl + Query.Api);
			Time = 0f;
			if (Client != null)
			{
				Client.TimeOutInMSec = NetConfig.TimeOutInMSec;
				State = PacketState.Ready;
				Status = PacketStatus.Ok;
				ProcImpl();
				return true;
			}
			State = PacketState.Error;
			Status = PacketStatus.ErrorCreate;
			return false;
		}

		protected PacketState ProcImpl()
		{
			PacketState state = State;
			switch (State)
			{
			case PacketState.Ready:
				try
				{
					string request = Query.GetRequest();
					if (!Client.Request(Encoding.UTF8.GetBytes(request), NetPacketUtil.GetUserAgent(Query), Query.Bearer))
					{
						ProcResult();
					}
					else
					{
						State = PacketState.Process;
					}
				}
				catch
				{
					State = PacketState.Error;
					Status = PacketStatus.ErrorEcodeRequest;
				}
				break;
			case PacketState.Process:
				switch (Client.State)
				{
				case 4:
				{
					byte[] bytes = Client.GetResponse().ToArray();
					string text = Encoding.UTF8.GetString(bytes);
					try
					{
						if (Query.SetResponse(text))
						{
							State = PacketState.Done;
							Status = PacketStatus.Ok;
							if (Singleton<SystemConfig>.Instance.config.IsDumpNetPacket)
							{
								using (StreamWriter streamWriter = File.AppendText(Singleton<SystemConfig>.Instance.config.LogFileName))
								{
									streamWriter.WriteLine("res:");
									streamWriter.WriteLine(text);
									streamWriter.WriteLine("");
								}
							}
							BearerResponse = Client.GetBearer();
						}
						else
						{
							State = PacketState.Error;
							Status = PacketStatus.ErrorDecodeResponse;
						}
					}
					catch
					{
						State = PacketState.Error;
						Status = PacketStatus.ErrorDecodeResponse;
					}
					Clear();
					break;
				}
				case 5:
					ProcResult();
					break;
				}
				break;
			case PacketState.RetryWait:
				Time += UnityEngine.Time.deltaTime;
				if (NetConfig.RetryWaitInSec <= Time)
				{
					Reset();
				}
				break;
			}
			if (state != State && (State == PacketState.Done || State == PacketState.Error))
			{
				Singleton<OperationManager>.Instance.OnPacketFinish(Status);
			}
			return State;
		}

		protected void Clear()
		{
			if (Client != null)
			{
				HttpStatus = Client.HttpStatus;
				WebExceptionStatus = Client.WebException;
				ErrorString = Client.Error;
				Client.Dispose();
				Client = null;
			}
		}

		protected void ProcResult()
		{
			Clear();
			switch (WebExceptionStatus)
			{
			case WebExceptionStatus.Success:
				if (HttpStatus == 200)
				{
					State = PacketState.Done;
					Status = PacketStatus.Ok;
				}
				else
				{
					State = PacketState.Error;
					Status = PacketStatus.ErrorHttpStatus;
				}
				return;
			case WebExceptionStatus.NameResolutionFailure:
			case WebExceptionStatus.ConnectFailure:
			case WebExceptionStatus.ReceiveFailure:
			case WebExceptionStatus.SendFailure:
				Status = PacketStatus.ErrorConnection;
				break;
			case WebExceptionStatus.PipelineFailure:
			case WebExceptionStatus.RequestCanceled:
			case WebExceptionStatus.ProtocolError:
			case WebExceptionStatus.ConnectionClosed:
			case WebExceptionStatus.TrustFailure:
			case WebExceptionStatus.SecureChannelFailure:
			case WebExceptionStatus.ServerProtocolViolation:
			case WebExceptionStatus.KeepAliveFailure:
			case WebExceptionStatus.Pending:
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.Timeout:
				Status = PacketStatus.ErrorTimeout;
				break;
			default:
				Status = PacketStatus.ErrorInternal;
				break;
			}
			if (RetryCount < NetConfig.MaxRetry)
			{
				RetryCount++;
				State = PacketState.RetryWait;
			}
			else
			{
				State = PacketState.Error;
			}
		}
	}
}
