using System.Collections.Generic;
using System.Linq;
using DB;
using Datas.DebugData;
using MAI2.Util;
using Manager.MaiStudio;
using Manager.UserDatas;
using Util;

namespace Manager
{
	public class UserDataManager : Singleton<UserDataManager>
	{
		private readonly UserData[] _userData = new UserData[4];

		public UserData GetUserData(long index)
		{
			if (index >= _userData.Length)
			{
				return null;
			}
			return _userData[index];
		}

		public void SetPartyUserData(int index, long userId, string userName)
		{
			index = 2 + index;
			if (index < _userData.Length)
			{
				_userData[index].Detail.UserID = (ulong)userId;
				_userData[index].Detail.UserName = userName;
			}
		}

		public void SetGuestContentBit(long index)
		{
			if (index < 4)
			{
				for (int i = 0; i < 33; i++)
				{
					_userData[index].Detail.ContentBit.SetFlag((ContentBitID)i, ((ContentBitID)i).IsGuestIgnore());
				}
			}
		}

		public void SetDefault(long index)
		{
			if (index >= 4)
			{
				return;
			}
			UserDetail detail = GetUserData(index).Detail;
			detail.EquipIconID = 1;
			detail.EquipTitleID = 1;
			detail.EquipPlateID = 1;
			detail.EquipPartnerID = 1;
			detail.EquipFrameID = 1;
			detail.ViewIconID = 1;
			detail.ViewTitleID = 1;
			detail.ViewPlateID = 1;
			detail.ViewFrameID = 1;
			detail.SelectMapID = 1;
			UserExtend extend = GetUserData(index).Extend;
			extend.ExtendContendBit.SetFlag(ExtendContentBitID.PhotoAgree, true);
			extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCodeRead, false);
			extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCharaSelect, false);
			extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoIconPhotoShoot, true);
			foreach (KeyValuePair<int, IconData> item in Singleton<DataManager>.Instance.GetIcons().Where(delegate(KeyValuePair<int, IconData> x)
			{
				KeyValuePair<int, IconData> keyValuePair = x;
				return keyValuePair.Value.isDefault;
			}))
			{
				GetUserData(index).AddCollections(UserData.Collection.Icon, item.Value.GetID());
			}
			foreach (KeyValuePair<int, PlateData> item2 in Singleton<DataManager>.Instance.GetPlates().Where(delegate(KeyValuePair<int, PlateData> x)
			{
				KeyValuePair<int, PlateData> keyValuePair = x;
				return keyValuePair.Value.isDefault;
			}))
			{
				GetUserData(index).AddCollections(UserData.Collection.Plate, item2.Value.GetID());
			}
			foreach (KeyValuePair<int, TitleData> item3 in Singleton<DataManager>.Instance.GetTitles().Where(delegate(KeyValuePair<int, TitleData> x)
			{
				KeyValuePair<int, TitleData> keyValuePair = x;
				return keyValuePair.Value.isDefault;
			}))
			{
				GetUserData(index).AddCollections(UserData.Collection.Title, item3.Value.GetID());
			}
			foreach (KeyValuePair<int, PartnerData> item4 in Singleton<DataManager>.Instance.GetPartners().Where(delegate(KeyValuePair<int, PartnerData> x)
			{
				KeyValuePair<int, PartnerData> keyValuePair = x;
				return keyValuePair.Value.isDefault;
			}))
			{
				GetUserData(index).AddCollections(UserData.Collection.Partner, item4.Value.GetID());
			}
			foreach (KeyValuePair<int, FrameData> item5 in Singleton<DataManager>.Instance.GetFrames().Where(delegate(KeyValuePair<int, FrameData> x)
			{
				KeyValuePair<int, FrameData> keyValuePair = x;
				return keyValuePair.Value.isDefault;
			}))
			{
				GetUserData(index).AddCollections(UserData.Collection.Frame, item5.Value.GetID());
			}
			if (GetUserData(index).UserType == UserData.UserIDType.New)
			{
				extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCodeRead, false);
				extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCharaSelect, true);
			}
		}

		public void Reformat_For_SPLASH(long index)
		{
			UserOption option = GetUserData(index).Option;
			OptionVolumeID damageSeVolume = option.DamageSeVolume.GetDefault();
			option.DamageSeVolume = damageSeVolume;
		}

		public void Reformat_For_SPLASH_PLUS(long index)
		{
			UserOption option = GetUserData(index).Option;
			OptionDisprateID dispRate = option.DispRate.GetDefault();
			option.DispRate = dispRate;
		}

		public void Reformat_For_UNIVERSE(long index)
		{
		}

		public void Reformat_For_UNIVERSE_PLUS(long index)
		{
		}

		public void Reformat_For_FESTiVAL(long index)
		{
			UserOption option = GetUserData(index).Option;
			OptionVolumeAnswerSoundID ansVolume = option.AnsVolume.GetDefault();
			option.AnsVolume = ansVolume;
			OptionBreakseID breakSe = option.BreakSe.GetDefault();
			option.BreakSe = breakSe;
			OptionSlideseID slideSe = option.SlideSe.GetDefault();
			option.SlideSe = slideSe;
			OptionTapSuccessSeID tapSe = option.TapSe.GetDefault();
			option.TapSe = tapSe;
		}

		public void Reformat_For_FESTiVAL_PLUS(long index)
		{
			UserOption option = GetUserData(index).Option;
			OptionCenterdisplayID dispCenter = option.DispCenter.GetDefault();
			option.DispCenter = dispCenter;
			OptionOutframedisplayID outFrameType = option.OutFrameType.GetDefault();
			option.OutFrameType = outFrameType;
			OptionVolumeID touchVolume = option.TouchVolume.GetDefault();
			option.TouchVolume = touchVolume;
		}

		public void Reformat_For_BUDDiES(long index)
		{
			UserOption option = GetUserData(index).Option;
			OptionNotespeedID noteSpeed = option.NoteSpeed.GetDefault();
			option.NoteSpeed = noteSpeed;
			OptionTouchspeedID touchSpeed = option.TouchSpeed.GetDefault();
			option.TouchSpeed = touchSpeed;
		}

		public void Reformat_For_BUDDiES_PLUS(long index)
		{
			GetUserData(index).Extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCodeRead, false);
		}

		public void Reformat_For_PRiSM(long index)
		{
			UserData userData = GetUserData(index);
			userData.Extend.SortCategorySetting = SortTabID.Genre;
			userData.Extend.SortMusicSetting = SortMusicID.ID;
			foreach (KeyValuePair<int, MusicData> music in Singleton<DataManager>.Instance.GetMusics())
			{
				if (music.Value.utagePlayStyle == UtagePlayStyle.DoublePlayerScore && music.Key >= 100000)
				{
					UserScore value;
					userData.ScoreDic[0].TryGetValue(music.Key, out value);
					if (value != null && value.achivement >= 2020000 && value.combo == PlayComboflagID.AllPerfect)
					{
						value.combo = PlayComboflagID.AllPerfectPlus;
					}
				}
			}
		}

		public void Reformat_For_PRiSM_PLUS(long index)
		{
			UserData userData = GetUserData(index);
			UserOption option = userData.Option;
			OptionMoviebrightnessID brightness = option.Brightness.GetDefault();
			option.Brightness = brightness;
			OptionTrackskipID trackSkip = option.TrackSkip.GetDefault();
			option.TrackSkip = trackSkip;
			OptionDispjudgeID dispJudge = option.DispJudge.GetDefault();
			option.DispJudge = dispJudge;
			foreach (KeyValuePair<int, MusicData> music in Singleton<DataManager>.Instance.GetMusics())
			{
				if (music.Value.utagePlayStyle != UtagePlayStyle.DoublePlayerScore || music.Key < 100000)
				{
					continue;
				}
				UserScore value;
				userData.ScoreDic[0].TryGetValue(music.Key, out value);
				if (value == null)
				{
					continue;
				}
				switch (value.combo)
				{
				case PlayComboflagID.AllPerfect:
					if (value.achivement >= 2020000)
					{
						value.combo = PlayComboflagID.AllPerfectPlus;
					}
					break;
				case PlayComboflagID.AllPerfectPlus:
					if (value.achivement < 2020000)
					{
						value.combo = PlayComboflagID.AllPerfect;
					}
					break;
				}
			}
		}

		public void Reformat_For_CiRCLE(long index)
		{
			UserData userData = GetUserData(index);
			MusicData music = Singleton<DataManager>.Instance.GetMusic(11879);
			if (music == null)
			{
				return;
			}
			int iD = music.GetID();
			for (int i = 0; i < 6; i++)
			{
				UserScore value;
				userData.ScoreDic[i].TryGetValue(iD, out value);
				if (value != null)
				{
					value = new UserScore(iD);
					userData.ScoreDic[i][iD] = value;
				}
			}
		}

		public UserDataManager()
		{
			for (int i = 0; i < 4; i++)
			{
				_userData[i] = new UserData();
			}
		}

		public void SetDebugUserData(long index, DebugUserData data)
		{
			if (index < _userData.Length)
			{
				_userData[index] = data.GetUserData();
				Singleton<MapMaster>.Instance.SetDebugData((int)index, data.mapList);
			}
		}

		public bool IsPlayCountEnouth(int count)
		{
			for (int i = 0; i < 2; i++)
			{
				if (!IsPlayCountEnouth(i, count))
				{
					return false;
				}
			}
			return true;
		}

		public bool IsPlayCountEnouth(int index, int count)
		{
			if (GetUserData(index).IsEntry && GetUserData(index).Detail.PlayCount < count)
			{
				return false;
			}
			return true;
		}

		public bool IsSingleUser()
		{
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				if (GetUserData(i).IsEntry)
				{
					num++;
				}
			}
			return num == 1;
		}

		public bool IsDoubleUser()
		{
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				if (GetUserData(i).IsEntry)
				{
					num++;
				}
			}
			return num == 2;
		}

		public bool IsDoubleAimeUser()
		{
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				UserData userData = GetUserData(i);
				if (userData.IsEntry && userData.UserType >= UserData.UserIDType.New && userData.UserType <= UserData.UserIDType.Exist)
				{
					num++;
				}
			}
			return num == 2;
		}

		public bool IsBuddyMissionActive()
		{
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				UserData userData = GetUserData(i);
				if (userData.IsEntry && userData.UserType >= UserData.UserIDType.Guest && userData.UserType <= UserData.UserIDType.Exist)
				{
					num++;
				}
			}
			return num >= 2;
		}

		public bool IsSkipAddFriendProcess()
		{
			for (int i = 0; i < 2; i++)
			{
				if (GetUserData(i).Detail.FriendRegistSkip == 1)
				{
					return true;
				}
			}
			return false;
		}
	}
}
