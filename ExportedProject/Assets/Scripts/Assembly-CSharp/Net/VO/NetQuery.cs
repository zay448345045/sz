// using System.Runtime.CompilerServices;

namespace Net.VO
{
	public class NetQuery<T0, T1> : INetQuery where T0 : VOSerializer, new() where T1 : VOSerializer, new()
	{
		// [CompilerGenerated]
		private readonly string _003CApi_003Ek__BackingField;

		// [CompilerGenerated]
		private readonly ulong _003CUserId_003Ek__BackingField;

		// [CompilerGenerated]
		private readonly string _003CBearer_003Ek__BackingField;

		// [CompilerGenerated]
		private readonly T0 _003CRequest_003Ek__BackingField;

		// [CompilerGenerated]
		private readonly T1 _003CResponse_003Ek__BackingField;

		public string Api
		{
			// [CompilerGenerated]
			get
			{
				return _003CApi_003Ek__BackingField;
			}
		}

		public ulong UserId
		{
			// [CompilerGenerated]
			get
			{
				return _003CUserId_003Ek__BackingField;
			}
		}

		public string Bearer
		{
			// [CompilerGenerated]
			get
			{
				return _003CBearer_003Ek__BackingField;
			}
		}

		public T0 Request
		{
			// [CompilerGenerated]
			get
			{
				return _003CRequest_003Ek__BackingField;
			}
		}

		public T1 Response
		{
			// [CompilerGenerated]
			get
			{
				return _003CResponse_003Ek__BackingField;
			}
		}

		public NetQuery(string api, ulong userId = 0uL, string bearer = null)
		{
			_003CApi_003Ek__BackingField = api;
			_003CUserId_003Ek__BackingField = userId;
			_003CBearer_003Ek__BackingField = bearer;
			_003CRequest_003Ek__BackingField = new T0();
			_003CResponse_003Ek__BackingField = new T1();
		}

		public string GetRequest()
		{
			return Request.Serialize();
		}

		public bool SetResponse(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return false;
			}
			Response.Deserialize(str);
			return true;
		}
	}
}
