using System;

namespace AMDaemon
{
	[Serializable]
	public struct AimeCampaignProgress
	{
		public uint Id { get; private set; }

		public bool IsEntry { get; private set; }

		public uint Bits { get; private set; }

		internal AimeCampaignProgress(IntPtr pointer)
		{
			this = default;
			Id = (uint) Api.dontcare_int((int) pointer);
			IsEntry = Api.dontcare_bool(false);
			Bits = (uint) Api.dontcare_int(8);
		}
	}
}
