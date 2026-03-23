namespace Manager
{
	public class AuthData
	{
		private string _authData;

		private string[] _accessTokenList;

		public AuthData()
		{
			_authData = "";
			_accessTokenList = new string[2];
		}

		public void SetAuthData(string authData)
		{
			_authData = authData;
		}

		public string GetAuthData()
		{
			return _authData;
		}

		public void SetAccessToken(int monitorIndex, string accessToken)
		{
			_accessTokenList[monitorIndex] = accessToken;
		}

		public void ClearAccessTokenList(int monitorIndex)
		{
			_accessTokenList[monitorIndex] = "";
		}

		public string GetAccessToken(int monitorIndex)
		{
			return _accessTokenList[monitorIndex];
		}
	}
}
