using Monitor.Entry.Util;
using UnityEngine;

namespace Monitor.EventMovie
{
	public class EventMovieMonitor : MonitorBase
	{
		[SerializeField]
		[Header("ムービーマスク")]
		private GameObject _movieMaskObj;

		private SpriteRenderer _movieMaskSprite;

		private float _movieMaskAlpha;

		[SerializeField]
		private SpriteRenderer _movieSprite;

		[SerializeField]
		[Header("ブラー")]
		private BgBlur _blurObject;

		[SerializeField]
		private GameObject _subBlackCoverObject;

		private Animator _specialDialog;

		private Animator _pauseAnimator;

		public override void Initialize(int monIndex, bool active)
		{
			base.Initialize(monIndex, active);
			_movieMaskSprite = _movieMaskObj.GetComponent<SpriteRenderer>();
			_movieMaskSprite.color = new Color(0f, 0f, 0f, 0f);
			SetSubBlackActive(true);
			SetBlurActive(false);
		}

		public override void ViewUpdate()
		{
		}

		public void InstantiateSpecialDialog(GameObject prefab, string dialogText)
		{
			EventMovieDialog component = Object.Instantiate(prefab, Main.transform).GetComponent<EventMovieDialog>();
			if (component != null)
			{
				_specialDialog = component.GetAnimator();
				component.SetText(dialogText);
				component.gameObject.SetActive(false);
			}
		}

		public void InstantiatePauseAnimator(GameObject prefab)
		{
			GameObject gameObject = Object.Instantiate(prefab, Main.transform);
			_pauseAnimator = gameObject.GetComponent<Animator>();
			if (_pauseAnimator != null)
			{
				_pauseAnimator.gameObject.SetActive(false);
			}
		}

		public void PlaySpecialDialogAnimation(string stateName)
		{
			if (!(_specialDialog == null))
			{
				_specialDialog.gameObject.SetActive(true);
				_specialDialog.Play(stateName);
			}
		}

		public bool IsPlayingSpecialDialogAnimation(string stateName)
		{
			if (_specialDialog == null)
			{
				return false;
			}
			AnimatorStateInfo currentAnimatorStateInfo = _specialDialog.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.IsName(stateName) && currentAnimatorStateInfo.normalizedTime >= 0f)
			{
				return currentAnimatorStateInfo.normalizedTime < 1f;
			}
			return false;
		}

		public void SetPauseAnimationActive(bool isActive)
		{
			_pauseAnimator.gameObject.SetActive(isActive);
		}

		public void PlayPauseAnimation(string stateName)
		{
			if (!(_pauseAnimator == null))
			{
				_pauseAnimator.gameObject.SetActive(true);
				_pauseAnimator.Play(stateName);
			}
		}

		public bool IsPlayingPauseAnimation(string stateName)
		{
			if (_pauseAnimator == null)
			{
				return false;
			}
			AnimatorStateInfo currentAnimatorStateInfo = _pauseAnimator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.IsName(stateName) && currentAnimatorStateInfo.normalizedTime >= 0f)
			{
				return currentAnimatorStateInfo.normalizedTime < 1f;
			}
			return false;
		}

		public int GetPauseAnimationLoopTimes()
		{
			if (_pauseAnimator == null)
			{
				return -1;
			}
			return Mathf.CeilToInt(_pauseAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime);
		}

		public void SetMovieSize(uint height, uint width)
		{
			_movieSprite.size = new Vector2(width, height);
		}

		public void SetMovieMaterial(Material material)
		{
			_movieSprite.material = material;
		}

		public void SetBlurActive(bool isActive)
		{
			_blurObject.gameObject.SetActive(isActive);
		}

		public void StartBlurFadeIn(float duration)
		{
			if (!(_blurObject == null))
			{
				_blurObject.gameObject.SetActive(true);
				_blurObject.StartBlurFadeIn(duration);
			}
		}

		public void SetSubBlackActive(bool isActive)
		{
			_subBlackCoverObject.SetActive(isActive);
		}
	}
}
