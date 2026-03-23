namespace CriTimeline.Atom
{
	public struct CriAtomClipPlayConfig
	{
		public readonly string cueSheetName;

		public readonly string cueName;

		public readonly long startTimeMs;

		public readonly double speedRate;

		public CriAtomClipPlayConfig(string cueSheetName, string cueName, long startTimeMs, double speedRate)
		{
			this.cueSheetName = cueSheetName;
			this.cueName = cueName;
			this.startTimeMs = startTimeMs;
			this.speedRate = speedRate;
		}
	}
}
