using UI;
using UnityEngine;

public class TreasurePinObject : MonoBehaviour
{
	public enum PinType
	{
		Start = 0,
		Normal = 1,
		Goal = 2
	}

	[SerializeField]
	private MultipleImage _frameImage;

	[SerializeField]
	private MultipleImage _treasureImage;

	[SerializeField]
	private GameObject _goalObject;

	[SerializeField]
	private GameObject _startObject;

	[SerializeField]
	private CanvasGroup _group;

	private RectTransform _rectTransform;

	public CanvasGroup CanvasGroup
	{
		get
		{
			return _group;
		}
	}

	public void SetData(PinType pinType, int frameType, int trueasureType)
	{
		_group.alpha = 1f;
		_frameImage.ChangeSprite(frameType);
		_treasureImage.ChangeSprite(trueasureType);
		_goalObject.SetActive(false);
		_startObject.SetActive(false);
		switch (pinType)
		{
		case PinType.Goal:
			_goalObject.SetActive(true);
			break;
		case PinType.Start:
			_startObject.SetActive(true);
			break;
		}
	}

	public void SetPosition(int x)
	{
		if (_rectTransform == null)
		{
			_rectTransform = GetComponent<RectTransform>();
		}
		_rectTransform.anchoredPosition = new Vector2(x, _rectTransform.anchoredPosition.y);
	}

	public void SetPinType(PinType type)
	{
		_goalObject.SetActive(false);
		_startObject.SetActive(false);
		switch (type)
		{
		case PinType.Goal:
			_goalObject.SetActive(true);
			break;
		case PinType.Start:
			_startObject.SetActive(true);
			break;
		}
	}
}
