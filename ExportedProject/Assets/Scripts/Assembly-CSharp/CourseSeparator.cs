using UnityEngine;

public class CourseSeparator : MonoBehaviour
{
	[SerializeField]
	private GameObject _daniRight;

	[SerializeField]
	private GameObject _daniLeft;

	[SerializeField]
	private GameObject _sinDaniRight;

	[SerializeField]
	private GameObject _sinDaniLeft;

	[SerializeField]
	private GameObject _randomRight;

	[SerializeField]
	private GameObject _randomLeft;

	public void SetShow(int mode, bool isRight)
	{
		switch (mode)
		{
		case 1:
			_sinDaniRight.SetActive(false);
			_sinDaniLeft.SetActive(false);
			_randomRight.SetActive(false);
			_randomLeft.SetActive(false);
			if (isRight)
			{
				_daniRight.SetActive(true);
				_daniLeft.SetActive(false);
			}
			else
			{
				_daniRight.SetActive(false);
				_daniLeft.SetActive(true);
			}
			break;
		case 2:
			_daniRight.SetActive(false);
			_daniLeft.SetActive(false);
			_randomRight.SetActive(false);
			_randomLeft.SetActive(false);
			if (isRight)
			{
				_sinDaniRight.SetActive(true);
				_sinDaniLeft.SetActive(false);
			}
			else
			{
				_sinDaniRight.SetActive(false);
				_sinDaniLeft.SetActive(true);
			}
			break;
		case 3:
			_daniRight.SetActive(false);
			_daniLeft.SetActive(false);
			_sinDaniRight.SetActive(false);
			_sinDaniLeft.SetActive(false);
			if (isRight)
			{
				_randomRight.SetActive(true);
				_randomLeft.SetActive(false);
			}
			else
			{
				_randomRight.SetActive(false);
				_randomLeft.SetActive(true);
			}
			break;
		}
	}
}
