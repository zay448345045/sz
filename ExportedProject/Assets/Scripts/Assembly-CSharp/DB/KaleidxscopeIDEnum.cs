namespace DB
{
	public static class KaleidxscopeIDEnum
	{
		private static readonly KaleidxscopeTableRecord[] records = new KaleidxscopeTableRecord[18]
		{
			new KaleidxscopeTableRecord(0, "ConfirmChallenge", "{0}に挑戦しますか？\n\n\n\n\n現在のライフ：{1}"),
			new KaleidxscopeTableRecord(1, "MainRuleText", "GREAT以下を出すとLIFEが減るよ！"),
			new KaleidxscopeTableRecord(2, "NowRuleText", "現在の解禁ルール"),
			new KaleidxscopeTableRecord(3, "GameOverText", "でゲーム終了！"),
			new KaleidxscopeTableRecord(4, "NowLifeText", "現在のライフ"),
			new KaleidxscopeTableRecord(5, "DiscoverGate", "新たな扉を発見しました。\n扉の鍵を探してみましょう。"),
			new KaleidxscopeTableRecord(6, "DiscoverKey", "{0}を発見しました"),
			new KaleidxscopeTableRecord(7, "UnlockChallenge", "{0}に\n挑戦可能になりました"),
			new KaleidxscopeTableRecord(8, "GetKey", "{0}を獲得しました"),
			new KaleidxscopeTableRecord(9, "CanChallengeInfo", "現在挑戦可能な扉はここまでです"),
			new KaleidxscopeTableRecord(10, "LoseEventBaseText", "システムに異常を確認しました\nこれ以上の進行は7sRefの存続に\n著しい影響を及ぼす可能性があります\n\n\n"),
			new KaleidxscopeTableRecord(11, "LoseEventChallengeText", "\n\n\n\n\n本当に挑戦しますか？"),
			new KaleidxscopeTableRecord(12, "ConfirmChallengeHopeGate", "{0}に挑戦しますか？"),
			new KaleidxscopeTableRecord(13, "ClearHopeGate", "カードメイカーに新たな鍵が出現しました"),
			new KaleidxscopeTableRecord(14, "OpenKALEIDXSCOPE", "システムを再起動しました\nKALEIDXSCOPEに\n再挑戦可能になりました"),
			new KaleidxscopeTableRecord(15, "ChallengeKALEIDXSCOPE", "最後の挑戦を始めますか？\n\n※この挑戦は1曲のみのプレイとなります"),
			new KaleidxscopeTableRecord(16, "MasterKey", "マスターキー"),
			new KaleidxscopeTableRecord(17, "DiscoverCenterTower", "プリズムタワーを発見しました！")
		};

		public static bool IsActive(this KaleidxscopeID self)
		{
			if (self >= KaleidxscopeID.ConfirmChallenge && self < KaleidxscopeID.End)
			{
				return self != KaleidxscopeID.ConfirmChallenge;
			}
			return false;
		}

		public static bool IsValid(this KaleidxscopeID self)
		{
			if (self >= KaleidxscopeID.ConfirmChallenge)
			{
				return self < KaleidxscopeID.End;
			}
			return false;
		}

		public static void Clamp(this KaleidxscopeID self)
		{
			if (self < KaleidxscopeID.ConfirmChallenge)
			{
				self = KaleidxscopeID.ConfirmChallenge;
			}
			else if ((int)self >= GetEnd())
			{
				self = (KaleidxscopeID)GetEnd();
			}
		}

		public static int GetEnd(this KaleidxscopeID self)
		{
			return GetEnd();
		}

		public static KaleidxscopeID FindID(string enumName)
		{
			for (KaleidxscopeID kaleidxscopeID = KaleidxscopeID.ConfirmChallenge; kaleidxscopeID < KaleidxscopeID.End; kaleidxscopeID++)
			{
				if (kaleidxscopeID.GetEnumName() == enumName)
				{
					return kaleidxscopeID;
				}
			}
			return KaleidxscopeID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this KaleidxscopeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this KaleidxscopeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this KaleidxscopeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
