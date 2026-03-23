using System.Collections.Generic;
using UnityEngine;

public class DxRatingStarEffectController : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> visableControlObjList = new List<GameObject>();

	public void SetVisable(bool visable)
	{
		foreach (GameObject visableControlObj in visableControlObjList)
		{
			visableControlObj.SetActive(visable);
		}
	}
}
