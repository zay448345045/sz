using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class HiddenItemData : SerializeBase, ISerialize
	{
		public StringID name;

		public bool disable;

		public StringID openEventId;

		public RewardItemType itemType;

		public StringID itemId;

		public int num;

		public HiddenItemConditionID conditionId;

		public string conditionValue;

		public HiddenItemActionID successActionId;

		public string fileName;

		public string popupText;

		public int priority;

		public string dataName;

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

		public static explicit operator Manager.MaiStudio.HiddenItemData(HiddenItemData sz)
		{
			Manager.MaiStudio.HiddenItemData hiddenItemData = new Manager.MaiStudio.HiddenItemData();
			hiddenItemData.Init(sz);
			return hiddenItemData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			openEventId.AddPath(parentPath);
			itemId.AddPath(parentPath);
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
