using MAI2System;
using Manager;
using TMPro;
using Timeline;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class KOP_ResultTrackData : MonoBehaviour
{
	[SerializeField]
	private GameObject _resultDataObject;

	[SerializeField]
	private GameObject _trackDataObject;

	[SerializeField]
	[Header("楽曲情報")]
	private TextMeshProUGUI _musicName;

	[SerializeField]
	private RawImage _jacketImage;

	[SerializeField]
	private MultipleImage _gameTypeImage;

	[SerializeField]
	private MultipleImage[] _trackNoImages;

	[SerializeField]
	[Header("難易度")]
	private MultipleImage _difficultyImage;

	[SerializeField]
	private SpriteCounter _singleLevel;

	[SerializeField]
	private SpriteCounter _doubleLevel;

	[SerializeField]
	private Image _levelTextImage;

	[SerializeField]
	[Header("達成率")]
	private AchievementCounterObject _achievementCounter;

	[SerializeField]
	[Header("でらっくすスコア")]
	private TextMeshProUGUI _deluxeScoreText;

	[SerializeField]
	[Header("ロング")]
	private GameObject _longMusicObject;

	public void SetDisplay(bool isResultOpen)
	{
		_resultDataObject.SetActive(isResultOpen);
		_trackDataObject.SetActive(!isResultOpen);
	}

	public void SetMusicData(int trackNumber, string musicName, ConstParameter.ScoreKind kind, Texture2D jacket, bool longMusic)
	{
		_trackNoImages[0].ChangeSprite(trackNumber);
		_musicName.text = musicName;
		_jacketImage.texture = jacket;
		_gameTypeImage.ChangeSprite((int)kind);
		if (_longMusicObject != null)
		{
			_longMusicObject.SetActive(longMusic);
		}
	}

	public void SetAchievementData(uint achievement)
	{
		_achievementCounter.SetAchievement(0u, achievement);
		_achievementCounter.OnClipTailEnd();
	}

	public void SetDeluxeScore(int score)
	{
		_deluxeScoreText.SetText(score.ToString());
	}

	public void SetDifficultyLevel(int level, MusicLevelID levelId, int difficulty)
	{
		_difficultyImage.ChangeSprite(difficulty);
		Sprite[] musicLevelSprites = CommonPrefab.GetMusicLevelSprites(difficulty);
		_singleLevel.SetSpriteSheet(musicLevelSprites);
		_doubleLevel.SetSpriteSheet(musicLevelSprites);
		_levelTextImage.sprite = musicLevelSprites[14];
		if (level > 9)
		{
			_singleLevel.gameObject.SetActive(false);
			_doubleLevel.gameObject.SetActive(true);
			_doubleLevel.ChangeText(levelId.GetLevelNum().PadRight(3));
		}
		else
		{
			_singleLevel.gameObject.SetActive(true);
			_doubleLevel.gameObject.SetActive(false);
			_singleLevel.ChangeText(levelId.GetLevelNum().PadRight(2));
		}
	}
}
