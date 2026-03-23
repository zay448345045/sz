using CustomUI;
using Process;
using TMPro;
using UI;
using UnityEngine;

namespace Monitor.CharacterSelect
{
	public class CharacterStateObject : MonoBehaviour
	{
		private const string TypeB = "Loop_Color_B";

		[SerializeField]
		[Header("距離表示")]
		private NumImage _distanceCounter;

		[SerializeField]
		private TextMeshProUGUI _nameText;

		[SerializeField]
		[Header("得意苦手表示")]
		private MultipleImage _arrowImage;

		[SerializeField]
		private GameObject _weakPointObject;

		[SerializeField]
		private MultipleImage _weakPointImage;

		[SerializeField]
		[Header("EmotionIcon")]
		private InstantiateGenerator _emotionIconGenerator;

		[SerializeField]
		[Header("NewObject")]
		private InstantiateGenerator _newObjectGenerator;

		[SerializeField]
		private InstantiateGenerator _characterGenerator;

		[SerializeField]
		[Header("カラーリスト")]
		private ColorList _colorList;

		[SerializeField]
		[Header("ブランク表示")]
		private GameObject _blankObject;

		private CharaParts _charaParts;

		private EffIconEmotionController _effIconEmotionController;

		public void Initialize()
		{
			_effIconEmotionController = _emotionIconGenerator.Instantiate<EffIconEmotionController>();
			EffIconEmotionController effIconEmotionController = _effIconEmotionController;
			if ((object)effIconEmotionController != null)
			{
				effIconEmotionController.Initalize();
			}
			_charaParts = _characterGenerator.Instantiate<CharaParts>();
		}

		public void SetParts(Sprite face)
		{
			if (_charaParts != null)
			{
				_charaParts.SetCharacter(face);
				_charaParts.SetRebornVisable(false);
				_charaParts.PlayJoinParty();
				if (_blankObject != null)
				{
					_blankObject.SetActive(false);
				}
			}
		}

		public void SetData(string charaName, int distance, WeakPoint weakPoint, CharacterSelectProces.ArrowDirection arrow, bool infinityMap, bool reincarnated)
		{
			_nameText.text = charaName;
			if (_arrowImage != null && !_arrowImage.gameObject.activeSelf)
			{
				_arrowImage.gameObject.SetActive(true);
			}
			if (_distanceCounter != null)
			{
				_distanceCounter.gameObject.SetActive(true);
				_distanceCounter.CounterAsInt = distance;
			}
			SetArrowDirection(arrow);
			if (_weakPointObject != null && !_weakPointObject.gameObject.activeSelf)
			{
				GameObject weakPointObject = _weakPointObject;
				if ((object)weakPointObject != null)
				{
					weakPointObject.gameObject.SetActive(true);
				}
			}
			if (_blankObject != null)
			{
				_blankObject.SetActive(false);
			}
			EffIconEmotionController.AnimState animState = EffIconEmotionController.AnimState.Down;
			switch (weakPoint)
			{
			case WeakPoint.Weak:
			{
				animState = EffIconEmotionController.AnimState.Down;
				MultipleImage weakPointImage3 = _weakPointImage;
				if ((object)weakPointImage3 != null)
				{
					weakPointImage3.ChangeSprite(1);
				}
				if (_colorList != null)
				{
					Color color3 = _colorList.GetColor(1);
					_distanceCounter.SetColor(color3);
				}
				break;
			}
			case WeakPoint.Forte:
			case WeakPoint.Leader:
			{
				animState = EffIconEmotionController.AnimState.Up;
				MultipleImage weakPointImage = _weakPointImage;
				if ((object)weakPointImage != null)
				{
					weakPointImage.ChangeSprite(0);
				}
				if (_colorList != null)
				{
					Color color = _colorList.GetColor(0);
					_distanceCounter.SetColor(color);
				}
				if (infinityMap && reincarnated)
				{
					animState = EffIconEmotionController.AnimState.SuperUp;
					MultipleImage weakPointImage2 = _weakPointImage;
					if ((object)weakPointImage2 != null)
					{
						weakPointImage2.ChangeSprite(2);
					}
					if (_colorList != null)
					{
						Color color2 = _colorList.GetColor(2);
						_distanceCounter.SetColor(color2);
					}
				}
				break;
			}
			}
			EffIconEmotionController effIconEmotionController = _effIconEmotionController;
			if ((object)effIconEmotionController != null)
			{
				effIconEmotionController.PlayAnimation(animState);
			}
		}

		public void SetArrowDirection(CharacterSelectProces.ArrowDirection arrow)
		{
			MultipleImage arrowImage = _arrowImage;
			if ((object)arrowImage != null)
			{
				arrowImage.ChangeSprite((int)arrow);
			}
		}

		public void SetBlank()
		{
			if (_charaParts != null)
			{
				_charaParts.SetBlank();
			}
			if (_blankObject != null)
			{
				_blankObject.SetActive(true);
			}
			_nameText.text = "‐‐‐";
			if (_arrowImage != null)
			{
				_arrowImage.gameObject.SetActive(false);
			}
			if (_weakPointObject != null)
			{
				_weakPointObject.gameObject.SetActive(false);
			}
			if (_distanceCounter != null)
			{
				_distanceCounter.CounterAsInt = 0;
				_distanceCounter.gameObject.SetActive(false);
			}
		}
	}
}
