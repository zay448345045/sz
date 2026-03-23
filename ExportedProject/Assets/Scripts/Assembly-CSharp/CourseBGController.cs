using UnityEngine;

public class CourseBGController : MonoBehaviour
{
	public enum BGAnim
	{
		Dani_Loop = 0,
		Dani_Track_Loop = 1,
		Idle = 2,
		SinDani_In = 3,
		SinDani_Loop = 4,
		SinDani_Track_Loop = 5
	}

	[SerializeField]
	private Animator _anim;

	public void SetAnim(BGAnim anim)
	{
		string text = "";
		switch (anim)
		{
		case BGAnim.Dani_Loop:
			text = "Dani_Loop";
			break;
		case BGAnim.Dani_Track_Loop:
			text = "Dani_Track_Loop";
			break;
		case BGAnim.Idle:
			text = "Idle";
			break;
		case BGAnim.SinDani_In:
			text = "ShinDani_In";
			break;
		case BGAnim.SinDani_Loop:
			text = "ShinDani_Loop";
			break;
		case BGAnim.SinDani_Track_Loop:
			text = "ShinDani_Track_Loop";
			break;
		}
		if (text != "" && _anim != null)
		{
			_anim.Play(text);
		}
	}
}
