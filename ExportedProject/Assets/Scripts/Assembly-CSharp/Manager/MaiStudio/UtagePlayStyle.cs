using System;
using System.Xml.Serialization;

namespace Manager.MaiStudio
{
	[Serializable]
	public enum UtagePlayStyle
	{
		[XmlEnum(Name = "0")]
		SinglePlayerScore = 0,
		[XmlEnum(Name = "1")]
		DoublePlayerScore = 1
	}
}
