using UnityEngine;

public class ColorList : MonoBehaviour
{
	private static readonly Color DefaultColor = new Color(0f, 0f, 0f, 1f);

	[SerializeField]
	private Color[] colorArray;

	public Color[] GetColors()
	{
		return colorArray;
	}

	public Color GetColor(int index)
	{
		if (index < 0 || index >= colorArray.Length)
		{
			return DefaultColor;
		}
		return colorArray[index];
	}
}
