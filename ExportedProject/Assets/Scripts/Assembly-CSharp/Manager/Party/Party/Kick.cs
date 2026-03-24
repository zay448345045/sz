using System;
// using System.Runtime.CompilerServices;
using PartyLink;

namespace Manager.Party.Party
{
	[Serializable]
	public class Kick : ICommandParam
	{
		public RecruitInfo RecruitInfo;

		// [CompilerGenerated]
		private readonly KickBy _003CKickBy_003Ek__BackingField;

		public KickBy KickBy
		{
			// [CompilerGenerated]
			get
			{
				return _003CKickBy_003Ek__BackingField;
			}
		}

		public Command getCommand()
		{
			return Command.Kick;
		}

		private Kick()
			: this(KickBy.None)
		{
		}

		public Kick(KickBy arg)
		{
			_003CKickBy_003Ek__BackingField = arg;
			RecruitInfo = new RecruitInfo();
		}

		public Kick(KickBy arg, RecruitInfo recruitInfo)
		{
			_003CKickBy_003Ek__BackingField = arg;
			RecruitInfo = new RecruitInfo(recruitInfo);
		}
	}
}
