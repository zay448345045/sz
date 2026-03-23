namespace Net.Packet
{
	public enum PacketState
	{
		Ready = 0,
		Process = 1,
		Done = 2,
		RetryWait = 3,
		Dialog = 4,
		Error = 5
	}
}
