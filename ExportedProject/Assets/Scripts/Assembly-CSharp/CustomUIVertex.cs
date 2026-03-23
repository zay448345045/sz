using System;
using UnityEngine;

[Serializable]
public class CustomUIVertex
{
	public Vector2 UV;

	public Vector3 Position;

	public Color32 Color;

	public UIVertex Get()
	{
		return new UIVertex
		{
			position = Position,
			color = Color,
			uv0 = UV
		};
	}
}
