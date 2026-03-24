using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace AMDaemon
{
	public sealed class AimeResult
	{
		// Use this class like a struct

		public bool IsValid = true;

		public bool IsReaderDetected = true;

		public string HardVersion = "837-15396";

		public string FirmVersion = "94";

		public AimeOfflineId OfflineId = AimeOfflineId.Zero;

		public bool IsMobile = false;

		public AccessCode AccessCode = AccessCode.Invalid;

		public AimeId AimeId = AimeId.Invalid;

		public bool IsSegaIdRegistered = true;

		public string SegaIdAuthKey = "";

		public int RelatedAimeIdCount => RelatedAimeIds.Count;

		public List<AimeId> RelatedAimeIds;
	}
}
