using Monitor.MapCore;
using UnityEngine;

namespace Monitor.Entry.Parts
{
	public class PromotionManager : MapBehaviour
	{
		[SerializeField]
		private Promotion[] _promotions;

		private Promotion _current;

		public void Initialize()
		{
			Promotion[] promotions = _promotions;
			foreach (Promotion obj in promotions)
			{
				if ((object)obj != null)
				{
					obj.Initialize();
				}
			}
		}

		public void Open(PromotionType type)
		{
		}

		public void Close()
		{
			Promotion current = _current;
			if ((object)current != null)
			{
				current.Close();
			}
			_current = null;
		}
	}
}
