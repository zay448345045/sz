using System;
using DB;
using MAI2System;
using Manager;
using Manager.UserDatas;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class TotalResultPlayer
{
	[SerializeField]
	[Header("クリアランク")]
	private MultipleImage _clearRankImage;

	[SerializeField]
	[Header("ユーザー情報")]
	private UserInformationController _userinfomation;

	[SerializeField]
	[Header("でらっくすこあ")]
	private SpriteCounter _dxScore;

	[SerializeField]
	[Header("個別達成率")]
	private TextMeshProUGUI _achivementText;

	[SerializeField]
	[Header("コンボミニ称号")]
	private MultipleImage _comboMiniImage;

	[SerializeField]
	[Header("シンクミニ称号")]
	private MultipleImage _syncMiniImage;

	[SerializeField]
	[Header("難易度")]
	private MultipleImage _difficultyMiniImage;

	[SerializeField]
	[Header("難易度レベル表示")]
	private RectTransform _levelObject;

	[SerializeField]
	private GameObject[] _levelBubbleObjects;

	[SerializeField]
	[Header("レベル")]
	private SpriteCounter _difficultySingle;

	[SerializeField]
	private SpriteCounter _difficultyDouble;

	[SerializeField]
	private GameObject _utageQuestionMarkSingleDigit;

	[SerializeField]
	private GameObject _utageQuestionMarkDoubleDigit;

	[SerializeField]
	private Image _levelTextImage;

	[SerializeField]
	[Header("キャラクター")]
	private Image _characterImage;

	[SerializeField]
	[Header("譜面型表示")]
	private MultipleImage _gameTypeImage;

	[SerializeField]
	private GameObject _utageTypeObject;

	[SerializeField]
	private TextMeshProUGUI _utageText;

	[SerializeField]
	[Header("パーフェクトチャレンジ")]
	private GameObject _perfectChallengeObject;

	[SerializeField]
	private SpriteCounter _lifeCounter;

	[SerializeField]
	private GameObject _perfectChallengeClearObject;

	public void ViewUpdate()
	{
		_userinfomation.UpdateTextScroll();
	}

	public void SetCharacer(Sprite character)
	{
		_characterImage.sprite = character;
	}

	public void SetVisibleCharacter(bool isVisible)
	{
		_characterImage.gameObject.SetActive(isVisible);
	}

	public void SetClearRank(MusicClearrankID rank)
	{
		MultipleImage clearRankImage = _clearRankImage;
		if ((object)clearRankImage != null)
		{
			clearRankImage.ChangeSprite((int)rank);
		}
	}

	public void SetMedal(PlayComboflagID comboType, PlaySyncflagID syncType)
	{
		if (comboType > PlayComboflagID.None)
		{
			_comboMiniImage.gameObject.SetActive(true);
			_comboMiniImage.ChangeSprite((int)(comboType - 1));
		}
		else
		{
			_comboMiniImage.gameObject.SetActive(false);
		}
		if (syncType > PlaySyncflagID.None)
		{
			_syncMiniImage.gameObject.SetActive(true);
			_syncMiniImage.ChangeSprite((int)(syncType - 1));
		}
		else
		{
			_syncMiniImage.gameObject.SetActive(false);
		}
	}

	public void SetUserData(int playerIndex, AssetManager manager, UserDetail data, UserOption option)
	{
		_userinfomation.SetUserDataParts(playerIndex, manager, data, option);
	}

	public void SetVisibleUserInformation(bool isVisible)
	{
		_userinfomation.gameObject.SetActive(isVisible);
	}

	public void SetDifficulty(MusicDifficultyID difficultyIndex, bool isUtage)
	{
		if (isUtage)
		{
			MultipleImage difficultyMiniImage = _difficultyMiniImage;
			if ((object)difficultyMiniImage != null)
			{
				difficultyMiniImage.ChangeSprite(10);
			}
			_levelBubbleObjects[10].SetActive(true);
			return;
		}
		MultipleImage difficultyMiniImage2 = _difficultyMiniImage;
		if ((object)difficultyMiniImage2 != null)
		{
			difficultyMiniImage2.ChangeSprite((int)difficultyIndex);
		}
		for (int i = 0; i < _levelBubbleObjects.Length; i++)
		{
			_levelBubbleObjects[i].SetActive(i == (int)difficultyIndex);
		}
	}

	public void SetDxScore(uint dxScore)
	{
		if (_dxScore != null)
		{
			_dxScore.ChangeText(string.Format("{0:00000}", dxScore));
		}
	}

	public void SetAchievement(uint score)
	{
		if (_achivementText != null)
		{
			_achivementText.text = string.Format("{0:##0.0000}%", (float)score / 10000f);
		}
	}

	public void SetLevel(int level, MusicLevelID levelID, int difficulty, bool isUtage)
	{
		Sprite[] array = CommonPrefab.GetMusicLevelSprites(difficulty);
		if (isUtage)
		{
			array = CommonPrefab.GetUtageMusicLevelSprites();
		}
		_difficultySingle.SetSpriteSheet(array);
		_difficultyDouble.SetSpriteSheet(array);
		_levelTextImage.sprite = array[14];
		if (level > 9)
		{
			_difficultySingle.gameObject.SetActive(false);
			_difficultyDouble.gameObject.SetActive(true);
			_difficultyDouble.ChangeText(levelID.GetLevelNum().PadRight(3));
		}
		else
		{
			_difficultySingle.gameObject.SetActive(true);
			_difficultyDouble.gameObject.SetActive(false);
			_difficultySingle.ChangeText(levelID.GetLevelNum().PadRight(2));
		}
		if (isUtage)
		{
			if (level > 9)
			{
				_utageQuestionMarkSingleDigit.SetActive(false);
				_utageQuestionMarkDoubleDigit.SetActive(true);
			}
			else
			{
				_utageQuestionMarkSingleDigit.SetActive(true);
				_utageQuestionMarkDoubleDigit.SetActive(false);
			}
		}
		else
		{
			_utageQuestionMarkSingleDigit.SetActive(false);
			_utageQuestionMarkDoubleDigit.SetActive(false);
		}
	}

	public void SetGameScoreType(ConstParameter.ScoreKind kind, bool isUtage, string utageText)
	{
		if (isUtage)
		{
			_gameTypeImage.gameObject.SetActive(false);
			_utageTypeObject.SetActive(true);
			_utageText.text = utageText;
		}
		else
		{
			int index = ((kind != ConstParameter.ScoreKind.Deluxe) ? 1 : 0);
			_gameTypeImage.ChangeSprite(index);
			_gameTypeImage.gameObject.SetActive(true);
			_utageTypeObject.SetActive(false);
		}
	}

	public void SetPerfectChallenge(bool isActive, int life, bool isClear)
	{
		_perfectChallengeObject.SetActive(isActive);
		_perfectChallengeClearObject.SetActive(isClear);
		_lifeCounter.rectTransform.anchoredPosition = new Vector2(0f, 0f);
		string text;
		if (life < 10)
		{
			text = string.Format(" {0} ", life);
		}
		else if (life < 100)
		{
			text = string.Format(" {0}", life);
			_lifeCounter.rectTransform.anchoredPosition = new Vector2(-5.5f, 0f);
		}
		else
		{
			text = string.Format("{0}", life);
		}
		_lifeCounter.ChangeText(text);
	}
}
