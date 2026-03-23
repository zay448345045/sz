using TMPro;
using UnityEngine;

namespace Monitor.DesignDebugView
{
	public class DesignDebugViewMonitor : MonitorBase
	{
		[SerializeField]
		private DebugDesignImageInfoSimple[] _mainView;

		[SerializeField]
		private DebugDesignImageInfoSimple[] _subView;

		[SerializeField]
		private DebugDesignImageInfoWithS[] _multiView;

		[SerializeField]
		private DebugDesignButtonSimple[] _changeButton;

		[SerializeField]
		private TextMeshProUGUI _nowCount;

		[SerializeField]
		private TextMeshProUGUI _totalCount;

		public override void Initialize(int monIndex, bool active)
		{
			base.Initialize(monIndex, active);
			DebugDesignImageInfoSimple[] mainView = _mainView;
			foreach (DebugDesignImageInfoSimple obj in mainView)
			{
				if ((object)obj != null)
				{
					obj.gameObject.SetActive(false);
				}
			}
			if (_mainView.Length != 0)
			{
				DebugDesignImageInfoSimple obj2 = _mainView[0];
				if ((object)obj2 != null)
				{
					obj2.gameObject.SetActive(true);
				}
			}
			mainView = _subView;
			foreach (DebugDesignImageInfoSimple obj3 in mainView)
			{
				if ((object)obj3 != null)
				{
					obj3.gameObject.SetActive(false);
				}
			}
			if (_subView.Length != 0)
			{
				DebugDesignImageInfoSimple obj4 = _subView[0];
				if ((object)obj4 != null)
				{
					obj4.gameObject.SetActive(true);
				}
			}
			DebugDesignImageInfoWithS[] multiView = _multiView;
			foreach (DebugDesignImageInfoWithS obj5 in multiView)
			{
				if ((object)obj5 != null)
				{
					obj5.gameObject.SetActive(false);
				}
			}
			if (_multiView.Length != 0)
			{
				DebugDesignImageInfoWithS obj6 = _multiView[0];
				if ((object)obj6 != null)
				{
					obj6.gameObject.SetActive(true);
				}
			}
			int num = 0;
			DebugDesignButtonSimple[] changeButton = _changeButton;
			foreach (DebugDesignButtonSimple obj7 in changeButton)
			{
				if ((object)obj7 != null)
				{
					obj7.SetListenerIndex(num);
				}
				num++;
			}
		}

		public override void ViewUpdate()
		{
		}

		public void SetData(int categoryIndex, Texture2D tex, string fileName, string fileSize, string imageSize)
		{
			if (categoryIndex < _mainView.Length)
			{
				DebugDesignImageInfoSimple obj = _mainView[categoryIndex];
				if ((object)obj != null)
				{
					obj.SetData(tex, fileName, fileSize, imageSize);
				}
			}
			if (categoryIndex < _multiView.Length)
			{
				DebugDesignImageInfoWithS obj2 = _multiView[categoryIndex];
				if ((object)obj2 != null)
				{
					obj2.SetData(tex, fileName, fileSize, imageSize);
				}
			}
		}

		public void SetDataSub(int categoryIndex, Texture2D tex, string fileName, string fileSize, string imageSize)
		{
			if (categoryIndex < _subView.Length)
			{
				DebugDesignImageInfoSimple obj = _subView[categoryIndex];
				if ((object)obj != null)
				{
					obj.SetData(tex, fileName, fileSize, imageSize);
				}
			}
			if (categoryIndex < _multiView.Length)
			{
				DebugDesignImageInfoWithS obj2 = _multiView[categoryIndex];
				if ((object)obj2 != null)
				{
					obj2.SetDataSub(tex, fileName, fileSize, imageSize);
				}
			}
		}

		public void SetView(int index)
		{
			DebugDesignImageInfoSimple obj = _mainView[index];
			if ((object)obj != null)
			{
				obj.gameObject.SetActive(true);
			}
			DebugDesignImageInfoSimple obj2 = _subView[index];
			if ((object)obj2 != null)
			{
				obj2.gameObject.SetActive(true);
			}
			DebugDesignImageInfoWithS obj3 = _multiView[index];
			if ((object)obj3 != null)
			{
				obj3.gameObject.SetActive(true);
			}
		}

		public void SetHide(int index)
		{
			DebugDesignImageInfoSimple obj = _mainView[index];
			if ((object)obj != null)
			{
				obj.gameObject.SetActive(false);
			}
			DebugDesignImageInfoSimple obj2 = _subView[index];
			if ((object)obj2 != null)
			{
				obj2.gameObject.SetActive(false);
			}
			DebugDesignImageInfoWithS obj3 = _multiView[index];
			if ((object)obj3 != null)
			{
				obj3.gameObject.SetActive(false);
			}
		}

		public void SetCount(int nowCount, int totalCount)
		{
			_nowCount.SetText(nowCount.ToString());
			_totalCount.SetText(totalCount.ToString());
		}

		public int GetChangeButton()
		{
			int result = -1;
			DebugDesignButtonSimple[] changeButton = _changeButton;
			for (int i = 0; i < changeButton.Length; i++)
			{
				int pushIndex = changeButton[i].getPushIndex();
				if (pushIndex != -1)
				{
					result = pushIndex;
				}
			}
			return result;
		}

		public void SetButtonColor(int noChangeIndex)
		{
			DebugDesignButtonSimple[] changeButton = _changeButton;
			for (int i = 0; i < changeButton.Length; i++)
			{
				changeButton[i].SetNormalColor(noChangeIndex);
			}
		}
	}
}
