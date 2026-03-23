using UnityEngine;

public class GameParticleContainer
{
	private static GameObject _touchEffect;

	private static GameObject[] _centerBackEffect = new GameObject[5];

	private static GameObject[] _tapEffect = new GameObject[5];

	private static GameObject[] _tapExEffect = new GameObject[5];

	private static GameObject _centerEffect;

	private static GameObject[] _holdEffect = new GameObject[2];

	private static GameObject[] _holdReleaseEffect = new GameObject[2];

	private static GameObject[] _breakEffect = new GameObject[5];

	private const string GameTouchDirectoryPath = "CMN_Touch/FX_CMN_Touch";

	private const string GameEffectDirectoryPath = "GAM_NotesDecides/GAM_Tap/";

	private const string TypeTapPrefix = "FX_GAM_Notes_Tap_";

	private const string TypeExTapPrefix = "FX_GAM_Notes_EXTap_";

	private const string TypeCenterPrefix = "FX_GAM_Notes_Touch_";

	private const string TypeHoldPrefix = "FX_GAM_Notes_Hold_";

	private const string TypeHoldReleasePrefix = "FX_GAM_Notes_Hold_Release_";

	private const string TypeBreakPrefix = "FX_GAM_Notes_Break_";

	private const string TypeCenterBackPrefix = "FX_GAM_Notes_Center_Back_";

	public static GameObject TouchEffect
	{
		get
		{
			return _touchEffect;
		}
	}

	public static GameObject[] CenterBackEffect
	{
		get
		{
			return _centerBackEffect;
		}
	}

	public static GameObject[] TapEffect
	{
		get
		{
			return _tapEffect;
		}
	}

	public static GameObject[] TapExEffect
	{
		get
		{
			return _tapExEffect;
		}
	}

	public static GameObject CenterEffect
	{
		get
		{
			return _centerEffect;
		}
	}

	public static GameObject[] HoldEffect
	{
		get
		{
			return _holdEffect;
		}
	}

	public static GameObject[] HoldReleaseEffect
	{
		get
		{
			return _holdReleaseEffect;
		}
	}

	public static GameObject[] BreakEffect
	{
		get
		{
			return _breakEffect;
		}
	}

	public static void Initialize()
	{
		_touchEffect = Resources.Load<GameObject>("CMN_Touch/FX_CMN_Touch");
		_centerEffect = Resources.Load<GameObject>("GAM_NotesDecides/GAM_Tap/FX_GAM_Notes_Touch_00");
		for (int i = 0; i < 5; i++)
		{
			string text = string.Format("{0:D02}", i);
			_tapEffect[i] = Resources.Load<GameObject>("GAM_NotesDecides/GAM_Tap/FX_GAM_Notes_Tap_" + text);
			_tapExEffect[i] = Resources.Load<GameObject>("GAM_NotesDecides/GAM_Tap/FX_GAM_Notes_EXTap_" + text);
			_breakEffect[i] = Resources.Load<GameObject>("GAM_NotesDecides/GAM_Tap/FX_GAM_Notes_Break_" + text);
			_centerBackEffect[i] = Resources.Load<GameObject>("GAM_NotesDecides/GAM_Tap/FX_GAM_Notes_Center_Back_" + text);
		}
		for (int j = 0; j < 2; j++)
		{
			string text2 = string.Format("{0:D02}", j);
			_holdEffect[j] = Resources.Load<GameObject>("GAM_NotesDecides/GAM_Tap/FX_GAM_Notes_Hold_" + text2);
			_holdReleaseEffect[j] = Resources.Load<GameObject>("GAM_NotesDecides/GAM_Tap/FX_GAM_Notes_Hold_Release_" + text2);
		}
	}
}
