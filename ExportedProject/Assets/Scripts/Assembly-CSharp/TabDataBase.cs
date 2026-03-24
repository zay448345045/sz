// using System.Runtime.CompilerServices;
using UnityEngine;

public class TabDataBase
{
	// [CompilerGenerated]
	private readonly Color _003CBaseColor_003Ek__BackingField;

	// [CompilerGenerated]
	private readonly Sprite _003CTitleSprite_003Ek__BackingField;

	// [CompilerGenerated]
	private readonly string _003CTitle_003Ek__BackingField;

	// [CompilerGenerated]
	private readonly string _003CSubTitle_003Ek__BackingField;

	public Color BaseColor
	{
		// [CompilerGenerated]
		get
		{
			return _003CBaseColor_003Ek__BackingField;
		}
	}

	public Sprite TitleSprite
	{
		// [CompilerGenerated]
		get
		{
			return _003CTitleSprite_003Ek__BackingField;
		}
	}

	public string Title
	{
		// [CompilerGenerated]
		get
		{
			return _003CTitle_003Ek__BackingField;
		}
	}

	public string SubTitle
	{
		// [CompilerGenerated]
		get
		{
			return _003CSubTitle_003Ek__BackingField;
		}
	}

	public TabDataBase()
	{
	}

	public TabDataBase(Color baseColor, Sprite sprite, string title, string subTitle = "")
	{
		_003CBaseColor_003Ek__BackingField = baseColor;
		_003CTitleSprite_003Ek__BackingField = sprite;
		_003CTitle_003Ek__BackingField = title;
		_003CSubTitle_003Ek__BackingField = subTitle;
	}
}
