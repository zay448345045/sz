using System;
using UnityEngine;

namespace SplitFlapDisplay
{
	[Serializable]
	public class DisplayElement
	{
		[SerializeField]
		private Sprite _sprite;

		[SerializeField]
		private string _text;

		public Sprite GetSprite
		{
			get
			{
				return _sprite;
			}
		}

		public string GetText
		{
			get
			{
				return _text;
			}
		}
	}
}
