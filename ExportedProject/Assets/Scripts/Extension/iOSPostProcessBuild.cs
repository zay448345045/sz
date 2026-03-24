#if UNITY_IOS && UNITY_EDITOR

using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using System.IO;

public class XcodePostProcessor
{
    [PostProcessBuild]
    public static void OnPostprocessBuild(BuildTarget buildTarget, string path)
    {
        if (buildTarget == BuildTarget.iOS)
            BuildForiOS(path);
    }

    private static void BuildForiOS(string path)
    {
        string plistPath = path + "/Info.plist";
        PlistDocument plist = new PlistDocument();
        plist.ReadFromString(File.ReadAllText(plistPath));

        PlistElementDict rootDict = plist.root;
        rootDict.SetBoolean("UIFileSharingEnabled", true);
        rootDict.SetBoolean("LSSupportsGameMode", true);
        rootDict.SetBoolean("LSSupportsOpeningDocumentsInPlace", true);
        rootDict.SetBoolean("UISupportsDocumentBrowser", true);
        rootDict.SetBoolean("UIAppSupportsHDR", true);
        rootDict.SetBoolean("ITSAppUsesNonExemptEncryption", false);
        
        plist.WriteToFile(plistPath);
    }
}

#endif