using System;
using MAI2.Util;
using MAI2System;
using Manager;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CustomGraphic))]
public class MeshButton : Button, ICanvasRaycastFilter
{
	private bool isMouseButton;

	private Vector2[] vertexArray;

	private InputManager.TouchPanelArea touchArea;

	private Action<InputManager.TouchPanelArea> onTouchEvent;

	private Action<InputManager.TouchPanelArea> onTouchDownEvent;

	public InputManager.TouchPanelArea GetTouchPanelArea
	{
		get
		{
			return touchArea;
		}
	}

	protected override void Awake()
	{
		touchArea = (InputManager.TouchPanelArea)Enum.Parse(typeof(InputManager.TouchPanelArea), base.name);
		if (Singleton<SystemConfig>.Instance.config.isTouchAreaZoom)
		{
			RectTransform component = GetComponent<RectTransform>();
			Vector3 localScale = component.localScale;
			if (base.name.StartsWith("B"))
			{
				localScale.x = ((localScale.x < 0f) ? (-1.15f) : 1.15f);
				localScale.y = 1.5f;
			}
			else if (base.name.StartsWith("C"))
			{
				localScale.x = ((localScale.x < 0f) ? (-1.25f) : 1.25f);
				localScale.y = 1.25f;
			}
			component.localScale = new Vector3(localScale.x, localScale.y, localScale.z);
		}
		CustomGraphic customGraphic = base.targetGraphic as CustomGraphic;
		vertexArray = new Vector2[customGraphic.vertex.Count];
		for (int i = 0; i < customGraphic.vertex.Count; i++)
		{
			vertexArray[i] = RectTransformUtility.WorldToScreenPoint(Camera.main, new Vector2(base.transform.position.x + customGraphic.vertex[i].x, base.transform.position.y + customGraphic.vertex[i].y));
		}
	}

	private void Update()
	{
		isMouseButton = DebugInput.GetMouseButton(0);
	}

	public void SetTouchCallback(Action<InputManager.TouchPanelArea> OnTouchDown, Action<InputManager.TouchPanelArea> OnTouch)
	{
		onTouchEvent = OnTouch;
		onTouchDownEvent = OnTouchDown;
	}

	public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		bool flag = IsPointInPolygon(vertexArray, sp);
		if (flag && DebugInput.GetMouseButtonDown(0))
		{
			onTouchDownEvent(touchArea);
			base.onClick.Invoke();
		}
		else if (flag && isMouseButton)
		{
			onTouchEvent(touchArea);
			base.onClick.Invoke();
		}
		if (flag)
		{
			return isMouseButton;
		}
		return false;
	}

	public bool IsPointInPolygon(Vector2 point)
	{
		return IsPointInPolygon(vertexArray, point);
	}

	private bool IsPointInPolygon(Vector2[] polygon, Vector2 point)
	{
		if (Singleton<SystemConfig>.Instance.config.DisplayType != 0)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(GetComponent<RectTransform>(), point, Camera.main);
		}
		int num = polygon.Length;
		bool flag = false;
		float x = point.x;
		float y = point.y;
		Vector2 vector = polygon[num - 1];
		float x2 = vector.x;
		float y2 = vector.y;
		for (int i = 0; i < polygon.Length; i++)
		{
			float num2 = x2;
			float num3 = y2;
			Vector2 vector2 = polygon[i];
			x2 = vector2.x;
			y2 = vector2.y;
			flag ^= ((y2 > y) ^ (num3 > y)) && x - x2 < (y - y2) * (num2 - x2) / (num3 - y2);
		}
		return flag;
	}
}
