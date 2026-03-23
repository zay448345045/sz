using Monitor.MapCore;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor.Entry.Util
{
	public class BgBlur : MapBehaviour
	{
		[SerializeField]
		private Image _blurImage;

		[SerializeField]
		private float _blurIntensity = 0.2f;

		private CanvasGroup _canvasGroup;

		private int _propertyId;

		private float _currentBlurAlpha = 1f;

		private float _blurAnimationTime;

		public CanvasGroup ReferenceCanvasGroup { get; set; }

		private void Awake()
		{
			_propertyId = Shader.PropertyToID("_BlurIntensity");
			_blurImage.material = new Material(_blurImage.material);
			_canvasGroup = GetComponent<CanvasGroup>();
		}

		protected override void OnLateUpdate(float deltaTime)
		{
			if (ReferenceCanvasGroup != null)
			{
				float alpha = ReferenceCanvasGroup.alpha;
				_canvasGroup.alpha = alpha;
				_blurImage.material.SetFloat(_propertyId, _blurIntensity * alpha);
			}
		}

		private void Update()
		{
			if (_blurAnimationTime > 0f)
			{
				_currentBlurAlpha += Time.deltaTime / _blurAnimationTime;
				if (_currentBlurAlpha >= 1f)
				{
					_currentBlurAlpha = 1f;
					_blurAnimationTime = 0f;
				}
				_blurImage.material.SetFloat(_propertyId, _blurIntensity * _currentBlurAlpha);
				_canvasGroup.alpha = _currentBlurAlpha;
			}
		}

		public void StartBlurFadeIn(float duration)
		{
			_currentBlurAlpha = 0f;
			_blurImage.material.SetFloat(_propertyId, 0f);
			_canvasGroup.alpha = 0f;
			_blurAnimationTime = duration;
		}
	}
}
