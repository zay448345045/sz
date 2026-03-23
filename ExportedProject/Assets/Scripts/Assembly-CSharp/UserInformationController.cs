using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Process;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UserInformationController : MonoBehaviour
{
	[SerializeField]
	protected RawImage userIconImage;

	[SerializeField]
	protected RawImage namePlate;

	[SerializeField]
	protected Mask namePlateMask;

	[SerializeField]
	protected RawImage frameImage;

	[SerializeField]
	protected bool _isKiraFrame;

	[SerializeField]
	[Header("キラフレーム")]
	protected KiraFrameImage _kiraFrameImage;

	[SerializeField]
	protected TextMeshProUGUI userNameText;

	[SerializeField]
	[Header("レーティング表示土台")]
	protected Image rateingBase;

	[SerializeField]
	protected SpriteCounter rateingText;

	[SerializeField]
	protected DxRatingStarController dxRatingStarController;

	[SerializeField]
	protected Image titleBaseImage;

	[SerializeField]
	protected CustomTextScroll titleText;

	[SerializeField]
	[Header("パス")]
	protected Image _passBase;

	[SerializeField]
	protected Image passImage;

	[SerializeField]
	[Header("段位バッチ")]
	protected GameObject udemaeBadgeObj;

	[SerializeField]
	protected Image _udemaeImage;

	[SerializeField]
	[Header("ランクバッチ")]
	protected GameObject rankBadgeObj;

	[SerializeField]
	protected Image rankImage;

	[SerializeField]
	protected Image readerIcon;

	[SerializeField]
	protected Image contributionImage;

	[SerializeField]
	[Header("シーズンランキング関連")]
	protected Animator[] FriendBattleFrame;

	[SerializeField]
	protected GameObject[] FriendBattleBase;

	[SerializeField]
	protected TextMeshProUGUI[] FriendBattleNum1;

	[SerializeField]
	protected TextMeshProUGUI[] FriendBattleNum2;

	[SerializeField]
	[Header("サークル")]
	protected GameObject circleParent;

	[SerializeField]
	protected CircleRankController circleRank;

	[SerializeField]
	protected CircleEffectController circleEffect;

	private RectTransform _rectTransform;

	private Material _material;

	private bool isDxRatingStarControllerInitalized;

	public RectTransform RectTransform
	{
		get
		{
			return _rectTransform ?? (_rectTransform = GetComponent<RectTransform>());
		}
	}

	public void SetUserData(MessageUserInformationData data)
	{
		_isKiraFrame = false;
		SetUserIcon(data.Icon);
		userNameText.text = data.Name;
		SetUserRating(data.Rateing);
		SetTitle(data.Title, data.TitleBg);
		SetNamePlate(data.Plate);
		SetFrame(data.Frame, data.IsKiraFrame, data.KiraFrame, data.KiraFrameMask, data.KiraFramePattern);
		SetUdemae(data.ClassID);
		SetRank(data.DaniID);
		SetFriendBonusEffect(data.SeasonRankingRank, data.SeasonRankingNo);
		if (data.IsSubMonitor)
		{
			SetPass(data.Pass, data.BaseColor, data.PassMaterial);
		}
		SetDispRate(data.DispRate);
		if (null != namePlateMask)
		{
			namePlateMask.enabled = !data.IsSubMonitor;
		}
	}

	public void SetUserDataParts(int playerIndex, AssetManager manager, UserDetail data, UserOption option)
	{
		Texture2D iconTexture2D = manager.GetIconTexture2D(playerIndex, data.ViewIconID);
		Texture2D plateTexture2D = manager.GetPlateTexture2D(data.ViewPlateID);
		Texture2D frameTexture2D = manager.GetFrameTexture2D(data.ViewFrameID);
		bool flag = false;
		Texture2D texture2D = null;
		Texture2D texture2D2 = null;
		Texture2D texture2D3 = null;
		FrameData frame = Singleton<DataManager>.Instance.GetFrame(data.ViewFrameID);
		if (frame != null && frame.isEffect)
		{
			flag = true;
			texture2D = manager.GetFrameTexture2D(data.ViewFrameID);
			texture2D2 = manager.GetFrameMaskTexture2D(data.ViewFrameID);
			texture2D3 = manager.GetFramePatternTexture2D(data.ViewFrameID);
		}
		else
		{
			flag = false;
			texture2D = null;
			texture2D2 = null;
			texture2D3 = null;
		}
		TitleData title = Singleton<DataManager>.Instance.GetTitle(data.ViewTitleID);
		object obj;
		if (title == null)
		{
			obj = null;
		}
		else
		{
			StringID stringID = title.name;
			obj = ((stringID != null) ? stringID.str : null);
		}
		if (obj == null)
		{
			obj = "";
		}
		string title2 = (string)obj;
		Sprite titleBg = Resources.Load<Sprite>("Process/Common/Sprites/UpperMonitor/UI_CMN_Shougou_" + ((title != null) ? title.rareType : TrophyRareType.Normal));
		Sprite pass = Resources.Load<Sprite>("Process/Common/Sprites/UpperMonitor/UI_CMN_DXPass_Platinum");
		UdemaeID classRank = (UdemaeID)data.ClassRank;
		uint courseRank = data.CourseRank;
		SetUserData(iconTexture2D, plateTexture2D, data.UserName, data.Rating, title2, classRank, courseRank, titleBg, pass, option.DispRate, frameTexture2D, flag, texture2D, texture2D2, texture2D3);
	}

	private void SetUserData(Texture2D userIcon, Texture2D plate, string userName, uint rateing, string title, UdemaeID classID, uint daniID, Sprite titleBg, Sprite pass, OptionDisprateID dispRate, Texture2D frame, bool isKira, Texture2D kira_source_tex, Texture2D kira_mask_tex, Texture2D kira_pattern_tex)
	{
		SetUserIcon(userIcon);
		userNameText.text = userName;
		SetUserRating(rateing);
		SetTitle(title, titleBg);
		SetNamePlate(plate);
		SetFrame(frame, isKira, kira_source_tex, kira_mask_tex, kira_pattern_tex);
		SetDispRate(dispRate);
		SetPass(pass);
		SetUdemae(classID);
		SetRank(daniID);
	}

	public void ResetInformation()
	{
		SetUserIcon(null);
		userNameText.text = "";
		SetUserRating(0u);
		titleText.SetData("");
	}

	public void SetDispRate(OptionDisprateID dispRate)
	{
		switch (dispRate)
		{
		case OptionDisprateID.AllDisp:
		{
			Image image2 = rateingBase;
			if ((object)image2 != null)
			{
				image2.gameObject.SetActive(true);
			}
			if (null != udemaeBadgeObj)
			{
				udemaeBadgeObj.SetActive(true);
			}
			if (null != rankBadgeObj)
			{
				rankBadgeObj.SetActive(true);
			}
			break;
		}
		case OptionDisprateID.DispRateDan:
		{
			Image image4 = rateingBase;
			if ((object)image4 != null)
			{
				image4.gameObject.SetActive(true);
			}
			if (null != udemaeBadgeObj)
			{
				udemaeBadgeObj.SetActive(true);
			}
			if (null != rankBadgeObj)
			{
				rankBadgeObj.SetActive(false);
			}
			break;
		}
		case OptionDisprateID.DispRateClass:
		{
			Image image5 = rateingBase;
			if ((object)image5 != null)
			{
				image5.gameObject.SetActive(true);
			}
			if (null != udemaeBadgeObj)
			{
				udemaeBadgeObj.SetActive(false);
			}
			if (null != rankBadgeObj)
			{
				rankBadgeObj.SetActive(true);
			}
			break;
		}
		case OptionDisprateID.DispDanClass:
		{
			Image image3 = rateingBase;
			if ((object)image3 != null)
			{
				image3.gameObject.SetActive(false);
			}
			if (null != udemaeBadgeObj)
			{
				udemaeBadgeObj.SetActive(true);
			}
			if (null != rankBadgeObj)
			{
				rankBadgeObj.SetActive(true);
			}
			break;
		}
		case OptionDisprateID.DispRate:
		{
			Image image8 = rateingBase;
			if ((object)image8 != null)
			{
				image8.gameObject.SetActive(true);
			}
			if (null != udemaeBadgeObj)
			{
				udemaeBadgeObj.SetActive(false);
			}
			if (null != rankBadgeObj)
			{
				rankBadgeObj.SetActive(false);
			}
			break;
		}
		case OptionDisprateID.DispDan:
		{
			Image image6 = rateingBase;
			if ((object)image6 != null)
			{
				image6.gameObject.SetActive(false);
			}
			if (null != udemaeBadgeObj)
			{
				udemaeBadgeObj.SetActive(true);
			}
			if (null != rankBadgeObj)
			{
				rankBadgeObj.SetActive(false);
			}
			break;
		}
		case OptionDisprateID.DispClass:
		{
			Image image7 = rateingBase;
			if ((object)image7 != null)
			{
				image7.gameObject.SetActive(false);
			}
			if (null != udemaeBadgeObj)
			{
				udemaeBadgeObj.SetActive(false);
			}
			if (null != rankBadgeObj)
			{
				rankBadgeObj.SetActive(true);
			}
			break;
		}
		case OptionDisprateID.Hide:
		{
			Image image = rateingBase;
			if ((object)image != null)
			{
				image.gameObject.SetActive(false);
			}
			if (null != udemaeBadgeObj)
			{
				udemaeBadgeObj.SetActive(false);
			}
			if (null != rankBadgeObj)
			{
				rankBadgeObj.SetActive(false);
			}
			break;
		}
		}
	}

	public void SetClassicMode(bool isActive)
	{
		rateingText.gameObject.SetActive(!isActive);
		dxRatingStarController.gameObject.SetActive(!isActive);
	}

	public void SetUserIcon(Texture2D texture)
	{
		if (userIconImage != null)
		{
			userIconImage.texture = texture;
		}
	}

	public void SetNamePlate(Texture2D texture)
	{
		if (namePlate != null)
		{
			namePlate.texture = texture;
		}
	}

	public void SetFrame(Texture2D texture, bool isKira, Texture2D kira_source_tex, Texture2D kira_mask_tex, Texture2D kira_pattern_tex)
	{
		bool flag = false;
		_isKiraFrame = isKira;
		if (_isKiraFrame)
		{
			if (_kiraFrameImage != null)
			{
				if (kira_source_tex == null || kira_mask_tex == null)
				{
					_kiraFrameImage.gameObject.SetActive(false);
					flag = true;
				}
				else
				{
					Material material = Resources.Load<Material>("Common/Materials/UI_Frame/FX_Frame");
					if (material != null)
					{
						if (_material != null)
						{
							Object.DestroyImmediate(_material);
							_material = null;
						}
						_material = new Material(material);
						if (_material != null)
						{
							_kiraFrameImage.gameObject.GetComponent<Image>().material = _material;
						}
						_kiraFrameImage.gameObject.SetActive(true);
						_kiraFrameImage.SetSourceImage(kira_source_tex);
						_kiraFrameImage.SetSubTexImage(kira_mask_tex);
						_kiraFrameImage.SetPatternTexImage(kira_pattern_tex);
					}
				}
			}
			if (!(frameImage != null))
			{
				return;
			}
			frameImage.gameObject.SetActive(false);
			if (flag)
			{
				if (texture == null)
				{
					frameImage.gameObject.SetActive(false);
					return;
				}
				frameImage.gameObject.SetActive(true);
				frameImage.texture = texture;
			}
			return;
		}
		if (_kiraFrameImage != null)
		{
			_kiraFrameImage.gameObject.SetActive(false);
		}
		if (frameImage != null)
		{
			if (texture == null)
			{
				frameImage.gameObject.SetActive(false);
				return;
			}
			frameImage.gameObject.SetActive(true);
			frameImage.texture = texture;
		}
	}

	public void SetKiraFrame(Texture2D mainTex, Texture2D subTex)
	{
	}

	public void SetVisibleKiraFrame(bool isVisisble)
	{
		KiraFrameImage kiraFrameImage = _kiraFrameImage;
		if ((object)kiraFrameImage != null)
		{
			kiraFrameImage.gameObject.SetActive(isVisisble);
		}
	}

	public void SetTitle(string title, Sprite titleBg)
	{
		if (titleText != null)
		{
			titleText.SetData(title);
			titleText.ResetPosition();
		}
		if (titleBaseImage != null)
		{
			titleBaseImage.sprite = titleBg;
		}
	}

	public void SetUserRating(uint rate)
	{
		if (rateingText != null)
		{
			if (!isDxRatingStarControllerInitalized)
			{
				dxRatingStarController.Initalize();
				isDxRatingStarControllerInitalized = true;
			}
			rateingText.ChangeText(rate.ToString().PadLeft(5));
			rateingBase.sprite = Resources.Load<Sprite>("Common/Sprites/DXRating/UI_CMN_DXRating_S_" + ResultProcess.GetRatePlate(rate));
			dxRatingStarController.SetStarNum((int)rate);
		}
	}

	public void SetUdemae(UdemaeID classID)
	{
		if (rankImage != null)
		{
			rankImage.sprite = Resources.Load<Sprite>(string.Format("Common/Sprites/Class/UI_CMN_Class_S_{0:00}", classID.GetEnumValue()));
		}
	}

	public void SetRank(uint danibaseId)
	{
		if (_udemaeImage != null)
		{
			_udemaeImage.sprite = Resources.Load<Sprite>("Process/Course/Sprites/DaniPlate/UI_DNM_DaniPlate_" + danibaseId.ToString("00"));
		}
	}

	public void SetPass(Sprite sp)
	{
	}

	public void SetPass(Sprite pass, Color baseColor, Material material)
	{
		bool flag = pass == null;
	}

	public void SetActiveFriendBonusEffect(bool isActive)
	{
		for (int i = 0; i < FriendBattleFrame.Length; i++)
		{
			FriendBattleFrame[i].gameObject.SetActive(isActive);
			FriendBattleBase[i].gameObject.SetActive(isActive);
		}
	}

	public void SetFriendBonusEffect(int rank, int seasonNo)
	{
		int[] array = new int[3] { 1, 10, 100 };
		if (rank > 0 && seasonNo > 0)
		{
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (rank > array[i])
				{
					num++;
				}
			}
			for (int j = 0; j < FriendBattleFrame.Length; j++)
			{
				if (j == num)
				{
					FriendBattleFrame[j].gameObject.SetActive(true);
					FriendBattleBase[j].gameObject.SetActive(true);
					FriendBattleFrame[j].Play("In");
					if (seasonNo < 10)
					{
						FriendBattleNum1[j].gameObject.SetActive(true);
						FriendBattleNum1[j].text = seasonNo.ToString();
						FriendBattleNum2[j].gameObject.SetActive(false);
					}
					else if (seasonNo < 100)
					{
						FriendBattleNum2[j].gameObject.SetActive(true);
						FriendBattleNum2[j].text = seasonNo.ToString();
						FriendBattleNum1[j].gameObject.SetActive(false);
					}
					else
					{
						FriendBattleNum1[j].gameObject.SetActive(false);
						FriendBattleNum2[j].gameObject.SetActive(false);
					}
				}
				else
				{
					FriendBattleFrame[j].gameObject.SetActive(false);
					FriendBattleBase[j].gameObject.SetActive(false);
				}
			}
		}
		else
		{
			for (int k = 0; k < FriendBattleFrame.Length; k++)
			{
				FriendBattleFrame[k].gameObject.SetActive(false);
				FriendBattleBase[k].gameObject.SetActive(false);
			}
		}
	}

	public void UpdateTextScroll()
	{
		if (titleText != null)
		{
			titleText.ViewUpdate();
		}
	}

	public void PlayFriendBattleFrameAnimation()
	{
		for (int i = 0; i < FriendBattleFrame.Length; i++)
		{
			FriendBattleFrame[i].enabled = true;
			FriendBattleFrame[i].Play("In");
		}
	}

	public void StopFriendBattleFrameAnimation()
	{
		for (int i = 0; i < FriendBattleFrame.Length; i++)
		{
			FriendBattleFrame[i].enabled = false;
		}
	}

	public void SetCircleParentActive(bool isActive)
	{
		circleParent.SetActive(isActive);
	}

	public void SetCircleInformation(string circleName, CircleClassID circleClass)
	{
		circleRank.SetCircleName(circleName);
		circleRank.SetCircleClassColor(circleClass);
		circleEffect.SetCircleClass(circleClass);
		circleEffect.SetAnimationActive(true);
	}

	public void PlayCircleEffectAnimation()
	{
		circleEffect.SetAnimationActive(true);
	}

	public void StopCircleEffectAnimation()
	{
		circleEffect.SetAnimationActive(false);
	}
}
