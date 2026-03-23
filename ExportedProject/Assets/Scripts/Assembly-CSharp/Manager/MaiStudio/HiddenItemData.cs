using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class HiddenItemData : AccessorBase
	{
		public StringID name { get; private set; }

		public bool disable { get; private set; }

		public StringID openEventId { get; private set; }

		public RewardItemType itemType { get; private set; }

		public StringID itemId { get; private set; }

		public int num { get; private set; }

		public HiddenItemConditionID conditionId { get; private set; }

		public string conditionValue { get; private set; }

		public HiddenItemActionID successActionId { get; private set; }

		public string fileName { get; private set; }

		public string popupText { get; private set; }

		public int priority { get; private set; }

		public string dataName { get; private set; }

		public HiddenItemData()
		{
			name = new StringID();
			disable = false;
			openEventId = new StringID();
			itemType = RewardItemType.Partner;
			itemId = new StringID();
			num = 0;
			conditionId = HiddenItemConditionID.NoRelease;
			conditionValue = "";
			successActionId = HiddenItemActionID.None;
			fileName = "";
			popupText = "";
			priority = 0;
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.HiddenItemData sz)
		{
			name = (StringID)sz.name;
			disable = sz.disable;
			openEventId = (StringID)sz.openEventId;
			itemType = sz.itemType;
			itemId = (StringID)sz.itemId;
			num = sz.num;
			conditionId = sz.conditionId;
			conditionValue = sz.conditionValue;
			successActionId = sz.successActionId;
			fileName = sz.fileName;
			popupText = sz.popupText;
			priority = sz.priority;
			dataName = sz.dataName;
		}

		public int GetID()
		{
			return name.id;
		}

		public void SetPriority(int pri)
		{
			priority = pri;
		}

		public bool IsDisable()
		{
			return disable;
		}
	}
}
