public static class CriAtomExLatencyEstimator
{
	public enum Status
	{
		Stop = 0,
		Processing = 1,
		Done = 2,
		Error = 3
	}

	public struct EstimatorInfo
	{
		public Status status;

		public uint estimated_latency;
	}

	public static void InitializeModule()
	{
	}

	public static void FinalizeModule()
	{
	}

	public static EstimatorInfo GetCurrentInfo()
	{
		return new EstimatorInfo
		{
			status = Status.Stop,
			estimated_latency = 0u
		};
	}
}
