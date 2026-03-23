using System.Collections.Generic;
using DB;
using Manager;
using Monitor;
using Monitor.Common;
using UnityEngine;

namespace Process
{
	public class CommonProcess : ProcessBase
	{
		public enum MovieType
		{
			Kaleidx_01 = 0,
			Kaleidx_02 = 1,
			Kaleidx_03 = 2,
			Kaleidx_04 = 3,
			Max = 4
		}

		public enum CommonSequence
		{
			Wait = 0,
			Logo = 1,
			Title = 2,
			FadeOut = 3,
			Release = 4
		}

		public const ushort MessageID_Reset = 20000;

		public const ushort MessageID_Music_SetActive = 20001;

		public const ushort MessageID_Music_SetData = 20002;

		public const ushort MessageID_Music_SetGameData = 20003;

		public const ushort MessageID_User_SetActive = 20010;

		public const ushort MessageID_User_SetData = 20011;

		public const ushort MessageID_User_SetTeamData = 20012;

		public const ushort MessageID_Chara_SetActive = 20020;

		public const ushort MessageID_Chara_SetSlot = 20021;

		public const ushort MessageID_Chara_SetTeamSlot = 20022;

		public const ushort MessageID_Chara_ResetSlot = 20023;

		public const ushort MessageID_Track_SetActive = 20030;

		public const ushort MessageID_Track_SetTrackNum = 20031;

		public const ushort MessageID_GameMode_Set = 20050;

		public const ushort MessageID_CreditMain = 30000;

		public const ushort MessageID_CreditSub = 30001;

		public const ushort MessageID_ReplaceUserIcon = 30002;

		public const ushort MessageID_ReplaceUserTitle = 30003;

		public const ushort MessageID_ReplaceUserNamePlate = 30004;

		public const ushort MessageID_ReplacePass = 30005;

		public const ushort MessageID_ReplaceRateDisp = 30006;

		public const ushort MessageID_ReplaceRating = 30007;

		public const ushort MessageID_ReplaceAppeal = 30008;

		public const ushort MessageID_ReplaceUserFrame = 30009;

		public const ushort MessageID_ReplaceRank = 30010;

		public const ushort MessageID_UserSetSeasonRanking = 30011;

		public const ushort MessageID_SetActiveFriendBonusEffect = 30012;

		public const ushort MessageID_User_SetCircleInformation = 30013;

		public const ushort MessageID_RequestOperationInformation = 40000;

		public const ushort MessageID_RequestOperationInformationFlags = 40001;

		public const ushort MessageID_ActivateMaintenanceInformationFlags = 45001;

		public const ushort MessageID_KillMaintenanceInformationFlags = 45002;

		public const ushort MessageID_RequestMainBackIn = 50000;

		public const ushort MessageID_RequestMainBackOut = 50001;

		public const ushort MessageID_RequestMainBackSkyChange = 50002;

		public const ushort MessageID_BackgroundTypeSet = 50003;

		public const ushort MessageID_BackgroundDisp = 50004;

		public const ushort MessageID_BackgroundMainDisp = 50005;

		public const ushort MessageID_SetSubBGAnimStart = 50015;

		public const ushort MessageID_SetSubBGAnimStop = 50016;

		public const ushort MessageID_SetFestaBackground = 50017;

		public const ushort MessageID_EntryInfoIn = 60000;

		public const ushort MessageID_EntryInfoOut = 60001;

		public const ushort MessageID_ChangeBPM = 61000;

		public const int BPM_None = 60;

		public const int BPM_Entry = 137;

		public const int BPM_Result = 142;

		public const int BPM_Collection = 106;

		public const int BPM_Random = 141;

		public const int BPM_Dani = 138;

		private CommonSequence state;

		private GameObject _leftInstance;

		private GameObject _rightInstance;

		private CommonMonitor[] _monitors;

		private MovieController kaleidxScopeBgMovie;

		private List<MovieType> waitToPlayList = new List<MovieType>();

		private Dictionary<MovieType, int> movieTypeToIndexDic = new Dictionary<MovieType, int>();

		public CommonProcess(ProcessDataContainer dataContainer)
			: base(dataContainer, ProcessType.CommonProcess)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/Common/CommonProcess");
			_leftInstance = CreateInstanceAndSetParent(prefs, container.LeftMonitor);
			_rightInstance = CreateInstanceAndSetParent(prefs, container.RightMonitor);
			_monitors = new CommonMonitor[2]
			{
				_leftInstance.GetComponent<CommonMonitor>(),
				_rightInstance.GetComponent<CommonMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].Initialize(i, true);
			}
		}

		public override void OnUpdate()
		{
			if (state == CommonSequence.Wait)
			{
				CommonMonitor[] monitors = _monitors;
				for (int i = 0; i < monitors.Length; i++)
				{
					monitors[i].ViewUpdate();
				}
			}
		}

		public override void OnLateUpdate()
		{
		}

		public override void OnRelease()
		{
			if (_leftInstance != null)
			{
				Object.Destroy(_leftInstance);
			}
			if (_rightInstance != null)
			{
				Object.Destroy(_rightInstance);
			}
			if (kaleidxScopeBgMovie != null)
			{
				Object.Destroy(kaleidxScopeBgMovie.gameObject);
				kaleidxScopeBgMovie = null;
			}
		}

		public override object HandleMessage(Message message)
		{
			switch (message.Id)
			{
			case 20000:
			{
				for (int num36 = 0; num36 < _monitors.Length; num36++)
				{
					_monitors[num36].ResetInfomations();
					_monitors[num36].UserInformation.gameObject.SetActive(false);
					_monitors[num36].MusicInfomation.gameObject.SetActive(false);
					_monitors[num36].CharactorInfomation.gameObject.SetActive(false);
					_monitors[num36].SetTrackCountVisible(false);
				}
				break;
			}
			case 20010:
			{
				int num34 = (int)message.Param[0];
				_monitors[num34].UserInformation.gameObject.SetActive((bool)message.Param[1]);
				break;
			}
			case 20011:
			{
				int num32 = (int)message.Param[0];
				MessageUserInformationData userData = message.Param[1] as MessageUserInformationData;
				_monitors[num32].UserInformation.SetUserData(userData);
				break;
			}
			case 20001:
			{
				int num16 = (int)message.Param[0];
				_monitors[num16].MusicInfomation.gameObject.SetActive((bool)message.Param[1]);
				_monitors[num16].MusicInfomation.SetVisibles((bool)message.Param[2]);
				break;
			}
			case 20002:
			{
				int num14 = (int)message.Param[0];
				MessageMusicData musicData = message.Param[1] as MessageMusicData;
				_monitors[num14].MusicInfomation.SetMusicData(musicData);
				break;
			}
			case 20003:
			{
				int num12 = (int)message.Param[0];
				MessageGamePlayData gameData = message.Param[1] as MessageGamePlayData;
				_monitors[num12].MusicInfomation.SetGameData(gameData);
				break;
			}
			case 20020:
			{
				int num11 = (int)message.Param[0];
				_monitors[num11].CharactorInfomation.gameObject.SetActive((bool)message.Param[1]);
				break;
			}
			case 20021:
			{
				int num10 = (int)message.Param[0];
				MessageCharactorInfomationData characterSlot = message.Param[1] as MessageCharactorInfomationData;
				_monitors[num10].SetCharacterSlot(characterSlot);
				break;
			}
			case 20022:
			{
				int num3 = (int)message.Param[0];
				MessageCharactorInfomationData teamSlotData = message.Param[1] as MessageCharactorInfomationData;
				_monitors[num3].CharactorInfomation.SetTeamSlotData(teamSlotData);
				break;
			}
			case 20023:
			{
				int num2 = (int)message.Param[0];
				_monitors[num2].ResetCharacterSlot((int)message.Param[1]);
				break;
			}
			case 20030:
			{
				int num = (int)message.Param[0];
				_monitors[num].SetTrackCountVisible((bool)message.Param[1]);
				_monitors[num].SetTrackCount(GameManager.MusicTrackNumber, GameManager.GetMaxTrackCount());
				break;
			}
			case 20031:
			{
				for (int num35 = 0; num35 < _monitors.Length; num35++)
				{
					_monitors[num35].SetTrackCount(GameManager.MusicTrackNumber, GameManager.GetMaxTrackCount());
				}
				break;
			}
			case 30000:
			{
				CommonMonitor[] monitors4 = _monitors;
				for (int num33 = 0; num33 < monitors4.Length; num33++)
				{
					monitors4[num33].SetCreditMainMonitor(true);
				}
				break;
			}
			case 30001:
			{
				CommonMonitor[] monitors3 = _monitors;
				for (int num31 = 0; num31 < monitors3.Length; num31++)
				{
					monitors3[num31].SetCreditMainMonitor(false);
				}
				break;
			}
			case 30002:
			{
				int num30 = (int)message.Param[0];
				_monitors[num30].SetUserIcon((Texture2D)message.Param[1]);
				break;
			}
			case 30003:
			{
				int num29 = (int)message.Param[0];
				_monitors[num29].SetUserTitle((string)message.Param[1], (Sprite)message.Param[2]);
				break;
			}
			case 30004:
			{
				int num28 = (int)message.Param[0];
				_monitors[num28].SetUserNamePlate((Texture2D)message.Param[1]);
				break;
			}
			case 30005:
			{
				int num27 = (int)message.Param[0];
				_monitors[num27].SetPass((Sprite)message.Param[1]);
				break;
			}
			case 30006:
			{
				int num26 = (int)message.Param[0];
				_monitors[num26].SetUserDispRate((OptionDisprateID)message.Param[1]);
				break;
			}
			case 30007:
			{
				int num25 = (int)message.Param[0];
				_monitors[num25].SetUserDispRating((uint)message.Param[1]);
				break;
			}
			case 30010:
			{
				int num24 = (int)message.Param[0];
				_monitors[num24].SetUserRank((uint)message.Param[1]);
				break;
			}
			case 30011:
			{
				int num23 = (int)message.Param[0];
				_monitors[num23].UserInformation.SetFriendBonusEffect((int)message.Param[1], (int)message.Param[2]);
				break;
			}
			case 30012:
			{
				int num22 = (int)message.Param[0];
				_monitors[num22].UserInformation.SetActiveFriendBonusEffect((bool)message.Param[1]);
				break;
			}
			case 30013:
			{
				int num21 = (int)message.Param[0];
				_monitors[num21].SetCircleInformation();
				break;
			}
			case 30008:
			{
				int num20 = (int)message.Param[0];
				_monitors[num20].RequestAppealFrame((OptionAppealID)message.Param[1]);
				break;
			}
			case 30009:
			{
				int num19 = (int)message.Param[0];
				_monitors[num19].SetUserFrame((Texture2D)message.Param[1], (bool)message.Param[2], (Texture2D)message.Param[3], (Texture2D)message.Param[4], (Texture2D)message.Param[5]);
				break;
			}
			case 40000:
			{
				int num18 = (int)message.Param[0];
				_monitors[num18].RequestOperationInformation((OperationInformationController.InformationType)message.Param[1]);
				break;
			}
			case 40001:
			{
				int num17 = (int)message.Param[0];
				_monitors[num17].RequestOperationInformation((bool)message.Param[1], (bool)message.Param[2], (bool)message.Param[3], (bool)message.Param[4], (bool)message.Param[5]);
				break;
			}
			case 45001:
			{
				bool flag = (bool)message.Param[0];
				CommonMonitor[] monitors2 = _monitors;
				for (int num15 = 0; num15 < monitors2.Length; num15++)
				{
					monitors2[num15].ActivateMaintenanceInformation(flag);
				}
				break;
			}
			case 45002:
			{
				CommonMonitor[] monitors = _monitors;
				for (int num13 = 0; num13 < monitors.Length; num13++)
				{
					monitors[num13].KillMaintenanceInformation();
				}
				break;
			}
			case 50000:
			{
				for (int n = 0; n < _monitors.Length; n++)
				{
					_monitors[n].SetMainBackGroundIn();
				}
				break;
			}
			case 50001:
			{
				for (int m = 0; m < _monitors.Length; m++)
				{
					_monitors[m].SetMainBackGroundOut();
				}
				break;
			}
			case 50002:
			{
				for (int l = 0; l < _monitors.Length; l++)
				{
					_monitors[l].SetBackGroundSky((CommonMonitor.SkyDaylight)message.Param[0]);
				}
				break;
			}
			case 50003:
			{
				int num9 = (int)message.Param[0];
				_monitors[num9].SetBackGroundMap((int)message.Param[1]);
				break;
			}
			case 50004:
			{
				int num8 = (int)message.Param[0];
				_monitors[num8].SetBackGroundDisp((bool)message.Param[1]);
				break;
			}
			case 50005:
			{
				int num7 = (int)message.Param[0];
				_monitors[num7].SetBackGroundMainDisp((bool)message.Param[1]);
				break;
			}
			case 50015:
			{
				int num6 = (int)message.Param[0];
				_monitors[num6].SetSubBGAnimStart();
				break;
			}
			case 50016:
			{
				int num5 = (int)message.Param[0];
				_monitors[num5].SetSubBGAnimStop();
				break;
			}
			case 50017:
			{
				int num4 = (int)message.Param[0];
				bool festaBGActive = (bool)message.Param[1];
				_monitors[num4].SetFestaBGActive(festaBGActive);
				break;
			}
			case 60000:
			{
				for (int k = 0; k < _monitors.Length; k++)
				{
					_monitors[k].SetEntryInfo(true);
				}
				break;
			}
			case 60001:
			{
				for (int j = 0; j < _monitors.Length; j++)
				{
					_monitors[j].SetEntryInfo(false);
				}
				break;
			}
			case 61000:
			{
				int bPM = (int)message.Param[0];
				for (int i = 0; i < _monitors.Length; i++)
				{
					_monitors[i].SetBPM(bPM);
				}
				break;
			}
			}
			return null;
		}
	}
}
