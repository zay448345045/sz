using DB;

namespace Manager.UserDatas
{
	internal static class OptionCategoryIDExcenstion
	{
		public static int GetCategoryMax(this OptionCategoryID category)
		{
			switch (category)
			{
			case OptionCategoryID.SpeedSetting:
				return 3;
			case OptionCategoryID.DesignSetting:
				return 5;
			case OptionCategoryID.GameSetting:
				return 7;
			case OptionCategoryID.JudgeSetting:
				return 9;
			case OptionCategoryID.SoundSetting:
				return 14;
			default:
				return 0;
			}
		}
	}
}
