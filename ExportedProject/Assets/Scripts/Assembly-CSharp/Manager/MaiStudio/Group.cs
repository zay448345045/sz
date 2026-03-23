using System;
using System.Xml.Serialization;

namespace Manager.MaiStudio
{
	[Serializable]
	public enum Group
	{
		[XmlEnum(Name = "0")]
		GroupA = 0,
		[XmlEnum(Name = "1")]
		GroupB = 1,
		[XmlEnum(Name = "2")]
		GroupC = 2,
		[XmlEnum(Name = "3")]
		GroupD = 3,
		[XmlEnum(Name = "4")]
		GroupE = 4,
		[XmlEnum(Name = "5")]
		GroupF = 5,
		[XmlEnum(Name = "6")]
		GroupG = 6,
		[XmlEnum(Name = "7")]
		GroupH = 7,
		[XmlEnum(Name = "8")]
		GroupI = 8,
		[XmlEnum(Name = "9")]
		GroupJ = 9,
		[XmlEnum(Name = "10")]
		GroupK = 10,
		[XmlEnum(Name = "11")]
		GroupL = 11
	}
}
