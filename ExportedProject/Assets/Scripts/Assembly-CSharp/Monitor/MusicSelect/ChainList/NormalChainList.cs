using System;
using DB;
using Manager.UserDatas;
using Process;
using UI.DaisyChainList;
using UnityEngine;

namespace Monitor.MusicSelect.ChainList
{
	public class NormalChainList : MusicSelectDaisyChainList
	{
		private enum ChainMode
		{
			Sort = 0,
			Option = 1
		}

		[SerializeField]
		[Header("オプションプレビューオリジナル")]
		private NoteSpeedPreviewObject _originalTapNotePreviewObject;

		[SerializeField]
		private NoteSpeedPreviewObject _originalTouchPreviewObject;

		[SerializeField]
		private StarRotationPreviewObject _originalStarRotationPreviewObject;

		[SerializeField]
		private SlideSpeedPreviewObject _originalSlideSpeecPreviewObject;

		private NoteSpeedPreviewObject _tapSpeedPreview;

		private NoteSpeedPreviewObject _touchSpeedPreview;

		private StarRotationPreviewObject _starRotationPreview;

		private SlideSpeedPreviewObject _slideSpeedPreview;

		private ChainMode _mode;

		public override void Initialize()
		{
			base.Initialize();
			_tapSpeedPreview = UnityEngine.Object.Instantiate(_originalTapNotePreviewObject, _viewTransform);
			_touchSpeedPreview = UnityEngine.Object.Instantiate(_originalTouchPreviewObject, _viewTransform);
			_starRotationPreview = UnityEngine.Object.Instantiate(_originalStarRotationPreviewObject, _viewTransform);
			_slideSpeedPreview = UnityEngine.Object.Instantiate(_originalSlideSpeecPreviewObject, _viewTransform);
			_tapSpeedPreview.gameObject.SetActive(false);
			_touchSpeedPreview.gameObject.SetActive(false);
			_starRotationPreview.gameObject.SetActive(false);
			_slideSpeedPreview.gameObject.SetActive(false);
		}

		public void SetPlayerIndex(int playerIndex)
		{
			_tapSpeedPreview.Initialize(playerIndex);
			_touchSpeedPreview.Initialize(playerIndex);
			_starRotationPreview.Initialize(playerIndex);
			_slideSpeedPreview.Initialize(playerIndex);
		}

		public override void SetScrollCard(bool isVisible)
		{
		}

		public override void ViewUpdate()
		{
			base.ViewUpdate();
			SlideSpeedPreviewObject slideSpeedPreview = _slideSpeedPreview;
			if ((object)slideSpeedPreview != null)
			{
				slideSpeedPreview.AnimationUpdate();
			}
		}

		public void OptionDeploy()
		{
			base.RemoveAll();
			int num = 0;
			for (int i = 0; i < 5; i++)
			{
				num += Enum.GetValues(UserOption.OptionTypes[i]).Length - 1;
			}
			int num2 = ((11 <= num) ? 5 : 0);
			for (int j = 0; j < 11; j++)
			{
				if (j < 5 - num2)
				{
					continue;
				}
				int diffIndex = j - 5;
				OptionCategoryID category;
				string value;
				string detail;
				string valueDetails;
				string spriteKey;
				bool isLeftButtonActive;
				bool isRightButtonActive;
				string optionName = SelectProcess.GetOptionName(MonitorIndex, diffIndex, out category, out value, out detail, out valueDetails, out spriteKey, out isLeftButtonActive, out isRightButtonActive);
				int overCount;
				if (SelectProcess.IsOptionBoundary(MonitorIndex, diffIndex, out overCount))
				{
					string right = category.GetName();
					string optionCategoryName = SelectProcess.GetOptionCategoryName(MonitorIndex, overCount);
					SeparateBaseChainObject separate = GetSeparate(optionCategoryName, right);
					SetSpot(j, separate);
					continue;
				}
				OptionCardObject chain = GetChain<OptionCardObject>();
				Sprite optionValueSprite = SelectProcess.GetOptionValueSprite(spriteKey);
				chain.SetData(optionName, value, detail, valueDetails, optionValueSprite, isLeftButtonActive, isRightButtonActive);
				chain.Initialize(250f);
				if (j == 5)
				{
					chain.OnCenterIn();
				}
				else
				{
					chain.ResetChain();
				}
				SetSpot(j, chain);
			}
			base.IsListEnable = true;
			Positioning(true, true);
			_mode = ChainMode.Option;
		}

		public void SortDeploy()
		{
			base.RemoveAll();
			int end = SortRootID.End.GetEnd();
			int num = 5;
			int num2 = ((11 > end) ? (num + end) : 11);
			for (int i = num; i < num2; i++)
			{
				OptionCardObject chain = GetChain<OptionCardObject>();
				SortRootID root = (SortRootID)(i - num);
				SortData sortData = SelectProcess.GetSortData(root);
				chain.SetData(sortData.TargetName, sortData.SortTypeName, "", "", SelectProcess.GetSortValueSprite(root), false, false);
				chain.Initialize(250f);
				if (i == 5)
				{
					chain.OnCenterIn();
				}
				else
				{
					chain.ResetChain();
				}
				SetSpot(i, chain);
			}
			base.IsListEnable = true;
			Positioning(true, true);
			_mode = ChainMode.Sort;
		}

		public override void RemoveAll()
		{
			ChainObject[] spotArray = SpotArray;
			foreach (ChainObject obj in spotArray)
			{
				if ((object)obj != null)
				{
					obj.OnCenterOut();
				}
			}
			base.RemoveAll();
		}

		public void ValueChange(string value, string valueDetails, Sprite sprite)
		{
			OptionCardObject optionCardObject = SpotArray[5] as OptionCardObject;
			if (optionCardObject != null)
			{
				optionCardObject.SetValue(value, valueDetails, sprite);
			}
		}

		public void ValueChange(string targetName, string value, string valueDetails, string detailName)
		{
			OptionCardObject optionCardObject = SpotArray[5] as OptionCardObject;
			if (optionCardObject != null)
			{
				optionCardObject.SetData(targetName, value, detailName, valueDetails, null, false, false);
			}
		}

		public void SetSpeed(OptionCategoryID category, int optionIndex, float speed)
		{
			_tapSpeedPreview.gameObject.SetActive(false);
			_touchSpeedPreview.gameObject.SetActive(false);
			_starRotationPreview.gameObject.SetActive(false);
			_slideSpeedPreview.gameObject.SetActive(false);
			if (!(speed >= 0f))
			{
				return;
			}
			switch (category)
			{
			case OptionCategoryID.SpeedSetting:
				switch (optionIndex)
				{
				case 0:
					SetPreview(_tapSpeedPreview);
					_tapSpeedPreview.SetSpeed(speed);
					_starRotationPreview.SetSpeed(speed);
					break;
				case 1:
					SetPreview(_touchSpeedPreview);
					_touchSpeedPreview.SetSpeed(speed);
					break;
				case 2:
					SetPreview(_slideSpeedPreview);
					_slideSpeedPreview.SetSpeed(speed);
					break;
				}
				break;
			case OptionCategoryID.GameSetting:
				if (optionIndex == 2)
				{
					SetPreview(_starRotationPreview);
					_starRotationPreview.SetSpeedRateAnimation();
					_starRotationPreview.SetRotateSpeed(speed);
					_slideSpeedPreview.SetRotateSpeed(speed);
				}
				break;
			}
		}

		public void Hide()
		{
			NoteSpeedPreviewObject tapSpeedPreview = _tapSpeedPreview;
			if ((object)tapSpeedPreview != null)
			{
				tapSpeedPreview.gameObject.SetActive(false);
			}
			NoteSpeedPreviewObject touchSpeedPreview = _touchSpeedPreview;
			if ((object)touchSpeedPreview != null)
			{
				touchSpeedPreview.gameObject.SetActive(false);
			}
			StarRotationPreviewObject starRotationPreview = _starRotationPreview;
			if ((object)starRotationPreview != null)
			{
				starRotationPreview.gameObject.SetActive(false);
			}
			SlideSpeedPreviewObject slideSpeedPreview = _slideSpeedPreview;
			if ((object)slideSpeedPreview != null)
			{
				slideSpeedPreview.gameObject.SetActive(false);
			}
		}

		public void SetSlideSpeedOptionValue(int value)
		{
			_slideSpeedPreview.SetOptionValue(value);
		}

		protected override void Next(int targetIndex, Direction direction)
		{
			int index = ((direction != Direction.Right) ? 10 : 0);
			if (_mode == ChainMode.Option)
			{
				OptionCategoryID category;
				string value;
				string detail;
				string valueDetails;
				string spriteKey;
				bool isLeftButtonActive;
				bool isRightButtonActive;
				string optionName = SelectProcess.GetOptionName(MonitorIndex, targetIndex, out category, out value, out detail, out valueDetails, out spriteKey, out isLeftButtonActive, out isRightButtonActive);
				int overCount;
				ChainObject chainObject;
				if (SelectProcess.IsOptionBoundary(MonitorIndex, targetIndex, out overCount))
				{
					string right = category.GetName();
					string optionCategoryName = SelectProcess.GetOptionCategoryName(MonitorIndex, overCount);
					chainObject = GetSeparate(optionCategoryName, right);
				}
				else
				{
					OptionCardObject chain = GetChain<OptionCardObject>();
					chain.SetData(optionSprite: SelectProcess.GetOptionValueSprite(spriteKey), title: optionName, value: value, details: detail, valueDetails: valueDetails, isLeftButtonActive: isLeftButtonActive, isRightButtonActive: isRightButtonActive);
					chainObject = chain;
				}
				chainObject.ResetChain();
				SetSpot(index, chainObject);
			}
			else
			{
				ChainMode mode = _mode;
			}
		}

		private void SetPreview(NoteSpeedPreviewObject previewObject)
		{
			((OptionCardObject)SpotArray[5]).SetPreviewPrefab(previewObject.gameObject);
			previewObject.gameObject.SetActive(true);
			previewObject.AnimationReset();
		}

		public void PressedPreview(OptionCategoryID category, int optionIndex)
		{
			if (category == OptionCategoryID.SpeedSetting && optionIndex != 0 && optionIndex == 1)
			{
				_touchSpeedPreview.Pressed();
			}
		}

		public void Preseedbutton(Direction direction, bool isLongTouch, bool toOut)
		{
			OptionCardObject optionCardObject = (OptionCardObject)SpotArray[5];
			if (optionCardObject != null)
			{
				optionCardObject.PressedButton(direction, isLongTouch, toOut);
			}
		}

		public void SetVisibleButton(bool isVisible, Direction direction)
		{
			OptionCardObject optionCardObject = (OptionCardObject)SpotArray[5];
			if (optionCardObject != null)
			{
				optionCardObject.SetVisibleButton(isVisible, direction);
			}
		}
	}
}
