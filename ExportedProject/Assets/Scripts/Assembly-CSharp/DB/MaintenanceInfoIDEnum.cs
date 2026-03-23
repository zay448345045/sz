namespace DB
{
	public static class MaintenanceInfoIDEnum
	{
		private static readonly MaintenanceInfoTableRecord[] records = new MaintenanceInfoTableRecord[7]
		{
			new MaintenanceInfoTableRecord(0, "ShowNotice", "あと{0}分でプレイ受付を終了します\nPlay-Start Time Ends in {0} Minutes"),
			new MaintenanceInfoTableRecord(1, "ShowEndReception", "本日のプレイ受付は終了しました\nPlayable Time has Ended, Today"),
			new MaintenanceInfoTableRecord(2, "MaintenanceReboot", "メンテナンスのため\n再起動を行います"),
			new MaintenanceInfoTableRecord(3, "DataReboot", "データ更新のため\n再起動を行います"),
			new MaintenanceInfoTableRecord(4, "Reporting", "ネットワーク処理を行っています\nしばらくお待ちください"),
			new MaintenanceInfoTableRecord(5, "RefreshReboot", "システム安定化のため再起動を行います"),
			new MaintenanceInfoTableRecord(6, "RefreshNotice", "{0}分後に、システム安定化のため再起動を行います")
		};

		public static bool IsActive(this MaintenanceInfoID self)
		{
			if (self >= MaintenanceInfoID.ShowNotice && self < MaintenanceInfoID.End)
			{
				return self != MaintenanceInfoID.ShowNotice;
			}
			return false;
		}

		public static bool IsValid(this MaintenanceInfoID self)
		{
			if (self >= MaintenanceInfoID.ShowNotice)
			{
				return self < MaintenanceInfoID.End;
			}
			return false;
		}

		public static void Clamp(this MaintenanceInfoID self)
		{
			if (self < MaintenanceInfoID.ShowNotice)
			{
				self = MaintenanceInfoID.ShowNotice;
			}
			else if ((int)self >= GetEnd())
			{
				self = (MaintenanceInfoID)GetEnd();
			}
		}

		public static int GetEnd(this MaintenanceInfoID self)
		{
			return GetEnd();
		}

		public static MaintenanceInfoID FindID(string enumName)
		{
			for (MaintenanceInfoID maintenanceInfoID = MaintenanceInfoID.ShowNotice; maintenanceInfoID < MaintenanceInfoID.End; maintenanceInfoID++)
			{
				if (maintenanceInfoID.GetEnumName() == enumName)
				{
					return maintenanceInfoID;
				}
			}
			return MaintenanceInfoID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this MaintenanceInfoID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this MaintenanceInfoID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this MaintenanceInfoID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
