using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugDesignImageInfoSimple : MonoBehaviour
{
	private RawImage _image;

	private TextMeshProUGUI _fileNameText;

	private TextMeshProUGUI _imageSizeText;

	private TextMeshProUGUI _fileSizeText;

	private void Awake()
	{
		Transform obj = base.transform.Find("Sprite/RawImage");
		_image = (((object)obj != null) ? obj.GetComponent<RawImage>() : null);
		Transform obj2 = base.transform.Find("DataInfo/File Name");
		_fileNameText = (((object)obj2 != null) ? obj2.GetComponent<TextMeshProUGUI>() : null);
		Transform obj3 = base.transform.Find("DataInfo/Pict Size");
		_imageSizeText = (((object)obj3 != null) ? obj3.GetComponent<TextMeshProUGUI>() : null);
		Transform obj4 = base.transform.Find("DataInfo/Volume Of Data");
		_fileSizeText = (((object)obj4 != null) ? obj4.GetComponent<TextMeshProUGUI>() : null);
	}

	public void SetData(Texture2D tex, string fileName, string fileSize, string imageSize)
	{
		if (tex != null)
		{
			if (_image != null)
			{
				_image.gameObject.SetActive(true);
				_image.texture = tex;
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
			if (_image != null)
			{
				_image.gameObject.SetActive(false);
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
}
