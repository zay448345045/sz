using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Obsolete("Class CriAtomAcfInfo is obsolete and will be removed in the future")]
public class CriAtomAcfInfo
{
	[Serializable]
	[Obsolete("Class CriAtomAcfInfo.InfoBase is obsolete and will be removed in the future")]
	public class InfoBase
	{
		public string name = "dummyCueSheet";

		public int id;

		public string comment = "";
	}

	[Serializable]
	[Obsolete("Class CriAtomAcfInfo.AcfInfo is obsolete and will be removed in the future")]
	public class AcfInfo : InfoBase
	{
		public string acfPath = "dummyCueSheet.acf";

		public string atomGuid = "";

		public string dspBusSetting = "DspBusSetting_0";

		public List<string> aisacControlNameList = new List<string>();

		public string acfFilePath = "";

		public AcfInfo(string n, int inId, string com, string inAcfPath, string _guid, string _dspBusSetting)
		{
			name = n;
			id = inId;
			comment = com;
			acfPath = inAcfPath;
			atomGuid = _guid;
			dspBusSetting = _dspBusSetting;
		}
	}

	[Serializable]
	[Obsolete("Class CriAtomAcfInfo.AcbInfo is obsolete and will be removed in the future")]
	public class AcbInfo : InfoBase
	{
		public string acbPath = "dummyCueSheet.acb";

		public string awbPath = "dummyCueSheet_streamfiles.awb";

		public string atomGuid = "";

		public List<CueInfo> cueInfoList;

		public AcbInfo(string n, int inId, string com, string inAcbPath, string inAwbPath, string _guid)
		{
			name = n;
			id = inId;
			comment = com;
			acbPath = inAcbPath;
			awbPath = inAwbPath;
			atomGuid = _guid;
			cueInfoList = new List<CueInfo>();
		}
	}

	[Serializable]
	[Obsolete("Class CriAtomAcfInfo.CueInfo is obsolete and will be removed in the future")]
	public class CueInfo : InfoBase
	{
		public CueInfo(string n, int inId, string com)
		{
			name = n;
			id = inId;
			comment = com;
		}
	}

	public static AcfInfo acfInfo;

	[Obsolete("Class CriAtomAcfInfo is obsolete. Its methods will be unvailable in the future")]
	public static bool GetCueInfo(ref AcfInfo acfInfo, bool forceReload, string searchPath)
	{
		if (acfInfo == null || forceReload)
		{
			string[] files = Directory.GetFiles(searchPath);
			foreach (string text in files)
			{
				if (Path.GetExtension(text.Replace("\\", "/")) == ".acf")
				{
					acfInfo = new AcfInfo(Path.GetFileNameWithoutExtension(text), 0, "", Path.GetFileName(text), "", "");
					acfInfo.acfFilePath = text;
					break;
				}
			}
			if (acfInfo == null)
			{
				Debug.Log("CriAtomAcfInfo.acfInfo is null. \"" + searchPath + "\"");
			}
		}
		return acfInfo != null;
	}
}
