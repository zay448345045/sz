using System;

[Serializable]
public class CriWareDecrypterConfig
{
	public string key = "";

	public string authenticationFile = "";

	public bool enableAtomDecryption = true;

	public bool enableManaDecryption = true;
}
