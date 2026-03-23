using MAI2.Util;
using Manager;
using UnityEngine;

public class ModeSelectBigCardController : MonoBehaviour
{
	public enum UIType
	{
		Freedom = 0,
		Normal = 1,
		Dani = 2
	}

	[SerializeField]
	private GameObject commonObject;

	[SerializeField]
	private GameObject openFestaObject;

	public void SetUIType(UIType type, UserData userData, bool cursorNormal)
	{
		switch (type)
		{
		case UIType.Freedom:
			commonObject.SetActive(true);
			openFestaObject.SetActive(false);
			break;
		case UIType.Normal:
			commonObject.SetActive(true);
			openFestaObject.SetActive(ShowOpenFesta(userData, cursorNormal));
			break;
		case UIType.Dani:
			commonObject.SetActive(true);
			openFestaObject.SetActive(false);
			break;
		}
	}

	public void SetUIDetail(UIType type, int credit, UserData userData)
	{
	}

	private bool ShowOpenFesta(UserData userData, bool cursorNormal)
	{
		if (!Singleton<FestaManager>.Instance.IsFestaAppearance())
		{
			return false;
		}
		if (userData.IsGuest())
		{
			return false;
		}
		if (userData.IsNewUser())
		{
			return false;
		}
		return cursorNormal;
	}
}
