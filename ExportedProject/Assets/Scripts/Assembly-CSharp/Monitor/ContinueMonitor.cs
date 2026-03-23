using IO;
using MAI2.Util;
using Manager;
using UnityEngine;
using UnityEngine.Playables;

namespace Monitor
{
	public class ContinueMonitor : MonitorBase
	{
		public enum EntryStatus
		{
			None = 0,
			Continue = 1,
			NotContinue = 2,
			End = 3
		}

		[SerializeField]
		private ContinueButtonController _buttonController;

		[SerializeField]
		[Header("再生タイムライン(カウントダウン)")]
		private PlayableAsset _selectPlayable;

		[SerializeField]
		private GameObject _selectObjectRoot;

		[SerializeField]
		[Header("再生タイムライン（コンティニュー）")]
		private PlayableAsset _continuePlayable;

		[SerializeField]
		private GameObject _continueObjectRoot;

		[SerializeField]
		[Header("default anim")]
		private GameObject _animLime;

		[SerializeField]
		private GameObject _animLemon;

		[SerializeField]
		private GameObject _animDerakkuma;

		private PlayableDirector _director;

		private EntryStatus _entryStatus;

		public bool IsSelected()
		{
			if (!Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).IsActiveUser)
			{
				return true;
			}
			return _entryStatus != EntryStatus.None;
		}

		public void SetAnimatorScript(GameObject obj, bool flag)
		{
			if (obj != null && (bool)obj.GetComponent<Animator>())
			{
				obj.GetComponent<Animator>().enabled = flag;
			}
		}

		public void DisableAnimatorScript(GameObject obj)
		{
			SetAnimatorScript(obj, false);
		}

		public void EnableAnimatorScript(GameObject obj)
		{
			SetAnimatorScript(obj, true);
		}

		public override void Initialize(int monIndex, bool isActive)
		{
			base.Initialize(monIndex, isActive);
			if (IsActive())
			{
				MechaManager.LedIf[monIndex].ButtonLedReset();
			}
			if (!isActive)
			{
				Main.gameObject.SetActive(false);
				Sub.gameObject.SetActive(false);
				return;
			}
			_buttonController.Initialize(monitorIndex);
			_buttonController.SetVisible(true, 3, 4);
			DisableAnimatorScript(_animLime);
			DisableAnimatorScript(_animLemon);
			DisableAnimatorScript(_animDerakkuma);
			_director = Main.GetComponent<PlayableDirector>();
			_director.playableAsset = _selectPlayable;
			_selectObjectRoot.SetActive(true);
			_continueObjectRoot.SetActive(false);
			_director.Play();
			_director.Pause();
			_director.time = 0.0;
		}

		public override void ViewUpdate()
		{
		}

		public void WaitStart()
		{
			EnableAnimatorScript(_animLime);
			EnableAnimatorScript(_animLemon);
			EnableAnimatorScript(_animDerakkuma);
			_director.time = 0.0;
			_director.Play();
		}

		public void SelectContinue()
		{
			_entryStatus = EntryStatus.Continue;
			_buttonController.SetAnimationActive(3);
			_buttonController.SetVisible(false, 3, 4);
		}

		public void SelectNotContinue()
		{
			_entryStatus = EntryStatus.NotContinue;
			_buttonController.SetAnimationActive(4);
			_buttonController.SetVisible(false, 3, 4);
		}

		public void PlayContinue()
		{
			_selectObjectRoot.SetActive(false);
			_continueObjectRoot.SetActive(true);
			_director.Stop();
			_director.playableAsset = _continuePlayable;
			_director.Play();
		}

		public void PlayNotContinue()
		{
		}
	}
}
