using System;
using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.UserDatas;
using Net.Packet.Helper;
using Net.Packet.Mai2;
using Net.VO.Mai2;

namespace Process.UserDataNet.State.UserDataDLState.Exist
{
	public class StateUserNewItemListDownload : ProcessState<UserNewItemListDLProcess>
	{
		protected Queue<Action> _actions;

		protected int _index;

		protected UserData _userData = new UserData();

		protected int _maxTrackNo;

		protected string _accessToken;

		public override void Init(params object[] args)
		{
			_index = (int)args[0];
			_userData = Singleton<UserDataManager>.Instance.GetUserData(_index);
			_maxTrackNo = Singleton<GamePlayManager>.Instance.GetScoreListCount();
			_accessToken = Singleton<OperationManager>.Instance.GetAccessToken(_index);
			if (_actions == null)
			{
				_actions = new Queue<Action>();
			}
			_actions.Enqueue(GetUserNewItemList);
			_actions.Enqueue(GotoNextState);
			_actions.Dequeue()();
		}

		private void GetUserNewItemList()
		{
			PacketHelper.StartPacket(new PacketGetUserNewItemList(_index, _userData, _maxTrackNo, _accessToken, delegate(Net.VO.Mai2.UserItem[] data)
			{
				AddNewItemList(data);
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void AddNewItemList(Net.VO.Mai2.UserItem[] userItems)
		{
			for (int i = 0; i < userItems.Length; i++)
			{
				Net.VO.Mai2.UserItem userItem = userItems[i];
				int presentId;
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID((ItemKind)userItem.itemKind, userItem.itemId, out presentId))
				{
					_userData.NewItemList.Add(new Manager.UserDatas.UserItem(presentId));
				}
			}
		}

		protected void GotoNextState()
		{
			Process.ToNextUser();
		}
	}
}
