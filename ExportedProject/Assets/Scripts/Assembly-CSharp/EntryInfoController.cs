using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using UnityEngine;

public class EntryInfoController : MonoBehaviour
{
	[SerializeField]
	private GameObject circleParent;

	[SerializeField]
	private EntryCircleInfoController circleInfo;

	[SerializeField]
	private CircleChallengeController circleChallenageController;

	public void SetCircleParentActive(bool isActive)
	{
		circleParent.SetActive(isActive);
	}

	public void SetCircleInfo(int monitorIndex)
	{
		circleInfo.SetCircleInfo(monitorIndex);
	}

	public void SetCircleMemberRanking(int monitorIndex)
	{
		circleInfo.SetCircleMemberRanking(monitorIndex);
	}

	public void SetCircleChallenage(int monitorIndex)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
		int musicId = userData.userCircleChallengeData.circleCircleChallenge.musicId;
		MusicData music = Singleton<DataManager>.Instance.GetMusic(musicId);
		if (music != null)
		{
			Texture2D jacketThumbTexture2D = AssetManager.Instance().GetJacketThumbTexture2D(music.thumbnailName);
			Sprite smallJacket = Sprite.Create(jacketThumbTexture2D, new Rect(0f, 0f, jacketThumbTexture2D.width, jacketThumbTexture2D.height), new Vector2(0.5f, 0.5f));
			string str = music.name.str;
			float achievement = (float)userData.userCircleChallengeData.achievement / 10000f;
			circleChallenageController.SetVisable(true);
			circleChallenageController.SetData(smallJacket, str, achievement, 1000f);
		}
		else
		{
			circleChallenageController.SetVisable(false);
		}
	}
}
