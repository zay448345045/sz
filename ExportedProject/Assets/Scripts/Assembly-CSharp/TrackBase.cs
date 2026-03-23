using Manager;
using UnityEngine;
using UnityEngine.UI;

public class TrackBase : MonoBehaviour
{
	[SerializeField]
	private SpriteCounter[] _trackDecimal;

	[SerializeField]
	private SpriteCounter[] _trackNumeric;

	[SerializeField]
	private Image _trackSlash;

	public void SetTrack(uint nextTrack)
	{
		SpriteCounter[] trackDecimal = _trackDecimal;
		for (int i = 0; i < trackDecimal.Length; i++)
		{
			trackDecimal[i].gameObject.SetActive(true);
		}
		trackDecimal = _trackNumeric;
		for (int j = 0; j < trackDecimal.Length; j++)
		{
			trackDecimal[j].gameObject.SetActive(true);
		}
		_trackSlash.gameObject.SetActive(true);
		if (GameManager.IsFreedomMode)
		{
			if (nextTrack >= 10)
			{
				_trackDecimal[0].ChangeText((nextTrack / 10).ToString());
				_trackDecimal[1].ChangeText((nextTrack % 10).ToString());
			}
			else
			{
				_trackDecimal[0].ChangeText(nextTrack.ToString());
				_trackDecimal[1].gameObject.SetActive(false);
			}
			trackDecimal = _trackNumeric;
			for (int k = 0; k < trackDecimal.Length; k++)
			{
				trackDecimal[k].gameObject.SetActive(false);
			}
			_trackSlash.gameObject.SetActive(false);
			return;
		}
		if (nextTrack >= 10)
		{
			_trackDecimal[0].ChangeText((nextTrack / 10).ToString());
			_trackDecimal[1].ChangeText((nextTrack % 10).ToString());
		}
		else
		{
			_trackDecimal[0].ChangeText(nextTrack.ToString());
			_trackDecimal[1].gameObject.SetActive(false);
		}
		uint maxTrackCount = GameManager.GetMaxTrackCount();
		if (maxTrackCount >= 10)
		{
			_trackNumeric[0].ChangeText((maxTrackCount / 10).ToString());
			_trackNumeric[1].ChangeText((maxTrackCount % 10).ToString());
		}
		else
		{
			_trackNumeric[0].ChangeText(maxTrackCount.ToString());
			_trackNumeric[1].gameObject.SetActive(false);
		}
	}
}
