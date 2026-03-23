using System;
using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager;
using UnityEngine;

namespace Monitor.TestMode.SubSequence
{
	public class TestModePageSystemInfo2 : TestModePage
	{
		private static int _currentPage;

		public static void ClearCurrentPage()
		{
			_currentPage = 0;
		}

		public static void AddCurrentPage()
		{
			_currentPage++;
		}

		protected override void OnCreate()
		{
			Delivery delivery = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Delivery;
			int num = delivery.testModeOptionPageCount + 1;
			int num2 = _currentPage + 2;
			SetTitleText(0, TestmodeSystemInfo2ID.Title0.GetName() + string.Format("({0}/{1})", num2, num));
			SetTitleText(1, TestmodeSystemInfo2ID.Title1.GetName());
			ItemList[0].SetLabel(TestmodeSystemInfo2ID.Label00.GetName());
			ItemList[0].SetValueString(TestmodeSystemInfo2ID.Label00_1.GetName());
			List<OptionImageInfo> testModeOptionImageInfo = delivery.getTestModeOptionImageInfo(_currentPage);
			if (testModeOptionImageInfo != null)
			{
				testModeOptionImageInfo.Sort((OptionImageInfo a, OptionImageInfo b) => a.Name.CompareTo(b.Name));
				for (int num3 = 0; num3 < testModeOptionImageInfo.Count; num3++)
				{
					int num4 = num3 + 1;
					if (num4 < ItemList.Count)
					{
						OptionImageInfo optionImageInfo = testModeOptionImageInfo[num3];
						ItemList[num4].SetLabel(optionImageInfo.Name);
						ItemList[num4].SetValueString(optionImageInfo.CreationTime.ToString("yyyy/MM/dd"));
					}
				}
			}
			OpType opType = ((num2 == num) ? OpType.TestExit : OpType.TestContinue);
			ChangeOpType(opType);
			AddCurrentPage();
		}

		protected override void OnPostCreate(GameObject prefab, object arg)
		{
			NextPagePrefab = prefab;
		}

		protected override string GetLabelString(int index)
		{
			return ((TestmodeSystemInfo2ID)Enum.Parse(typeof(TestmodeSystemInfo2ID), GetLabelName(index))).GetName();
		}

		protected override string GetTitleString(int index)
		{
			return ((TestmodeSystemInfo2ID)Enum.Parse(typeof(TestmodeSystemInfo2ID), GetTitleName(index))).GetName();
		}
	}
}
