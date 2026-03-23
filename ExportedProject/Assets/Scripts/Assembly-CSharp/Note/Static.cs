namespace Note
{
	internal static class Static
	{
		public static JudgeTimingParam[] judgeTimingParam = new JudgeTimingParam[9]
		{
			new JudgeTimingParam(0, false, Judge.Begin, Timing.Just),
			new JudgeTimingParam(3, true, Judge.Begin, Timing.Begin),
			new JudgeTimingParam(5, true, Judge.Good, Timing.Begin),
			new JudgeTimingParam(7, true, Judge.Great, Timing.Begin),
			new JudgeTimingParam(8, true, Judge.Perfect, Timing.Just),
			new JudgeTimingParam(6, true, Judge.Great, Timing.Late),
			new JudgeTimingParam(4, true, Judge.Good, Timing.Late),
			new JudgeTimingParam(2, true, Judge.Begin, Timing.Late),
			new JudgeTimingParam(1, true, Judge.Begin, Timing.Late)
		};

		public static int judgeTimingParamNum
		{
			get
			{
				return judgeTimingParam.Length;
			}
		}
	}
}
