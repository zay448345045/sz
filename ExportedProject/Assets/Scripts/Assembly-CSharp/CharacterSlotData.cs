using Manager.MaiStudio;
using UnityEngine;

public class CharacterSlotData
{
	private const string CharaRootPath = "Common/Sprites/CharacterColor/";

	private Sprite _base;

	private Sprite _frame;

	private Sprite _leaderFrame;

	private Sprite _smallAwakeStar;

	private Sprite _awakeStarBase;

	private Sprite _awakeStarFrame;

	private Color24 _color;

	private Color24 _subColor;

	public Sprite Base
	{
		get
		{
			return _base;
		}
	}

	public Sprite Frame
	{
		get
		{
			return _frame;
		}
	}

	public Sprite LeaderFrame
	{
		get
		{
			return _leaderFrame;
		}
	}

	public Sprite SmallAwakeStar
	{
		get
		{
			return _smallAwakeStar;
		}
	}

	public Sprite AwakeStarBase
	{
		get
		{
			return _awakeStarBase;
		}
	}

	public Sprite AwakeStarFrame
	{
		get
		{
			return _awakeStarFrame;
		}
	}

	public Color24 Color
	{
		get
		{
			return _color;
		}
	}

	public Color24 SubColor
	{
		get
		{
			return _subColor;
		}
	}

	public CharacterSlotData(int colorKey, Color24 color, Color24 subColor)
	{
		Load(colorKey);
		_color = color;
		_subColor = subColor;
	}

	private void Load(int colorKey)
	{
		if (_base == null)
		{
			_base = AssetManager.Instance().GetMapBgSprite(colorKey, "UI_Chara_RBase");
			_frame = AssetManager.Instance().GetMapBgSprite(colorKey, "UI_Chara_RFrame");
			_leaderFrame = AssetManager.Instance().GetMapBgSprite(colorKey, "UI_Chara_LFrame");
			_smallAwakeStar = AssetManager.Instance().GetMapBgSprite(colorKey, "UI_Chara_Star_S");
			_awakeStarBase = AssetManager.Instance().GetMapBgSprite(colorKey, "UI_Chara_Star");
			_awakeStarFrame = Resources.Load<Sprite>("Common/Sprites/Map/StarGauge/UI_CMN_Chara_Star_Big_Gauge01");
		}
	}
}
