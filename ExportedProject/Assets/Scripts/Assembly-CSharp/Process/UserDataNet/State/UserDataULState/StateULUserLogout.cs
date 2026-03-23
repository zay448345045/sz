using MAI2.Util;
using Manager;
using Net.Packet.Helper;
using Net.Packet.Mai2;

namespace Process.UserDataNet.State.UserDataULState
{
	public class StateULUserLogout : ProcessState<UserDataULProcess>
	{
		private ulong _userId;

		private int _index;

		public override void Init(params object[] args)
		{
			_index = (int)args[0];
			_userId = Singleton<UserDataManager>.Instance.GetUserData(_index).Detail.UserID;
			RequestUserLogout();
		}

		private void RequestUserLogout()
		{
			string accessToken = Singleton<OperationManager>.Instance.GetAccessToken(_index);
			PacketHelper.StartPacket(new PacketUserLogout(_userId, accessToken, delegate
			{
				Process.NextUserIndex();
				Singleton<OperationManager>.Instance.ClearAccessTokenList(_index);
			}));
		}
	}
}
