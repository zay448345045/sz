using System;
using System.Xml.Serialization;

namespace Manager.MaiStudio
{
	[Serializable]
	public enum MusicLockType
	{
		[XmlEnum(Name = "0")]
		Unlock = 0,
		[XmlEnum(Name = "1")]
		Lock = 1,
		[XmlEnum(Name = "2")]
		Challenge = 2,
		[XmlEnum(Name = "3")]
		Transmission = 3,
		[XmlEnum(Name = "4")]
		KaleidScope = 4,
		[XmlEnum(Name = "5")]
		NextGenTrans = 5,
		[XmlEnum(Name = "6")]
		Hide = 6
	}
}
