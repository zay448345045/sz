using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugDesignImageInfoWithS : MonoBehaviour
{
	private RawImage _mainImage;

	private TextMeshProUGUI _fileNameText;

	private TextMeshProUGUI _imageSizeText;

	private TextMeshProUGUI _fileSizeText;

	private RawImage _subImage;

	private TextMeshProUGUI _fileNameTextSub;

	private TextMeshProUGUI _imageSizeTextSub;

	private TextMeshProUGUI _fileSizeTextSub;

	private void Awake()
	{
		Transform obj = base.transform.Find("Sprite_Normal/RawImage");
		_mainImage = (((object)obj != null) ? obj.GetComponent<RawImage>() : null);
		Transform obj2 = base.transform.Find("DataInfo_Normal/File Name");
		_fileNameText = (((object)obj2 != null) ? obj2.GetComponent<TextMeshProUGUI>() : null);
		Transform obj3 = base.transform.Find("DataInfo_Normal/Pict Size");
		_imageSizeText = (((object)obj3 != null) ? obj3.GetComponent<TextMeshProUGUI>() : null);
		Transform obj4 = base.transform.Find("DataInfo_Normal/Volume Of Data");
		_fileSizeText = (((object)obj4 != null) ? obj4.GetComponent<TextMeshProUGUI>() : null);
		Transform obj5 = base.transform.Find("Sprite_S/RawImage_S");
		_subImage = (((object)obj5 != null) ? obj5.GetComponent<RawImage>() : null);
		Transform obj6 = base.transform.Find("DataInfo_S/File Name");
		_fileNameTextSub = (((object)obj6 != null) ? obj6.GetComponent<TextMeshProUGUI>() : null);
		Transform obj7 = base.transform.Find("DataInfo_S/Pict Size");
		_imageSizeTextSub = (((object)obj7 != null) ? obj7.GetComponent<TextMeshProUGUI>() : null);
		Transform obj8 = base.transform.Find("DataInfo_S/Volume Of Data");
		_fileSizeTextSub = (((object)obj8 != null) ? obj8.GetComponent<TextMeshProUGUI>() : null);
	}

	public void SetData(Texture2D tex, string fileName, string fileSize, string imageSize)
	{
		if (tex != null)
		{
			if (_mainImage != null)
			{
				RawImage mainImage = _mainImage;
				if ((object)mainImage != null)
				{
					mainImage.gameObject.SetActive(true);
				}
				_mainImage.texture = tex;
			}
			TextMeshProUGUI fileNameText = _fileNameText;
			if ((object)fileNameText != null)
			{
				fileNameText.SetText(fileName);
			}
			TextMeshProUGUI imageSizeText = _imageSizeText;
			if ((object)imageSizeText != null)
			{
				imageSizeText.SetText(imageSize);
			}
			TextMeshProUGUI fileSizeText = _fileSizeText;
			if ((object)fileSizeText != null)
			{
				fileSizeText.SetText(fileSize);
			}
		}
		else
		{
			if (_mainImage != null)
			{
				_mainImage.gameObject.SetActive(false);
			}
			TextMeshProUGUI fileNameText2 = _fileNameText;
			if ((object)fileNameText2 != null)
			{
				fileNameText2.SetText("");
			}
			TextMeshProUGUI imageSizeText2 = _imageSizeText;
			if ((object)imageSizeText2 != null)
			{
				imageSizeText2.SetText("");
			}
			TextMeshProUGUI fileSizeText2 = _fileSizeText;
			if ((object)fileSizeText2 != null)
			{
				fileSizeText2.SetText("");
			}
		}
	}

	public void SetDataSub(Texture2D tex, string fileName, string fileSize, string imageSize)
	{
		if (tex != null)
		{
			if (_subImage != null)
			{
				_subImage.gameObject.SetActive(true);
				_subImage.texture = tex;
			}
			TextMeshProUGUI fileNameTextSub = _fileNameTextSub;
			if ((object)fileNameTextSub != null)
			{
				fileNameTextSub.SetText(fileName);
			}
			TextMeshProUGUI imageSizeTextSub = _imageSizeTextSub;
			if ((object)imageSizeTextSub != null)
			{
				imageSizeTextSub.SetText(imageSize);
			}
			TextMeshProUGUI fileSizeTextSub = _fileSizeTextSub;
			if ((object)fileSizeTextSub != null)
			{
				fileSizeTextSub.SetText(fileSize);
			}
		}
		else
		{
			if (_subImage != null)
			{
				_subImage.gameObject.SetActive(false);
			}
			TextMeshProUGUI fileNameTextSub2 = _fileNameTextSub;
			if ((object)fileNameTextSub2 != null)
			{
				fileNameTextSub2.SetText("");
			}
			TextMeshProUGUI imageSizeTextSub2 = _imageSizeTextSub;
			if ((object)imageSizeTextSub2 != null)
			{
				imageSizeTextSub2.SetText("");
			}
			TextMeshProUGUI fileSizeTextSub2 = _fileSizeTextSub;
			if ((object)fileSizeTextSub2 != null)
			{
				fileSizeTextSub2.SetText("");
			}
		}
	}
}
