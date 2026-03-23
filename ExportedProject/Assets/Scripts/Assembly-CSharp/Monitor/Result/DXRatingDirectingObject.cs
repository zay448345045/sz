using Timeline;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor.Result
{
	public class DXRatingDirectingObject : TimeControlBaseObject
	{
		[SerializeField]
		private Image _plateImage01;

		[SerializeField]
		private DXRatingCounterDisplay _counter01;

		[SerializeField]
		private DxRatingStarController _dxRatingStarController01;

		[SerializeField]
		private Image _plateImage02;

		[SerializeField]
		private SpriteCounter _counter02;

		[SerializeField]
		private DxRatingStarController _dxRatingStarController02;

		[SerializeField]
		private DxRatingStarEffectController _dxRatingStarEffectController;

		[SerializeField]
		[Header("CHN Object")]
		private GameObject _nullChnObject;

		private CanvasGroup _canvasGroup;

		private Animator _directingAnimator;

		private double _fadeInDuration;

		private int _targetRate;

		public void Initialize()
		{
			_canvasGroup = GetComponent<CanvasGroup>();
			_directingAnimator = GetComponent<Animator>();
			_counter01.Initialize(0);
			_dxRatingStarController01.Initalize();
			_dxRatingStarController02.Initalize();
			_nullChnObject.SetActive(false);
		}

		public void SetData(int prevRate, int nextRate, Sprite plate, Sprite nextPlate)
		{
			_counter01.Initialize(prevRate);
			_counter02.ChangeText(string.Format("{0,5}", nextRate));
			_targetRate = nextRate;
			_plateImage01.sprite = plate;
			_plateImage02.sprite = nextPlate;
			_dxRatingStarController01.SetStarNum(prevRate);
			bool visable = _dxRatingStarController02.SetStarNum(nextRate);
			_dxRatingStarEffectController.SetVisable(visable);
		}

		public void Play()
		{
			_counter01.Play(_targetRate);
		}

		public void SetVisible(bool isVisible)
		{
			_canvasGroup.alpha = (isVisible ? 1f : 0f);
		}

		public void ViewUpdate(float deltaTime)
		{
			_counter01.DisplayUpdate();
		}

		public override void OnClipPlay()
		{
			Play();
			base.OnClipPlay();
		}

		public override void OnClipTailEnd()
		{
			_counter01.Stop();
			base.OnClipTailEnd();
		}
	}
}
