using System;
using System.IO;
using MAI2System;
using UnityEngine;

namespace AMDaemon
{
	public static class STConfig
	{
		private static IniFile _segatools = null;
		private static Config _am = null;
		private static bool _avail;

		public static IniFile segatools {
			get {
				if (_segatools == null) {
					_segatools = new IniFile(MAI2System.Path.rootPath + "segatools.ini");
				}
				return _segatools;
			}
		}


		public static Config am {
			get {
                if (_am == null) {
                    try
                    {
                        var configjson = File.ReadAllText(MAI2System.Path.rootPath + "am_config.json");
                        _am = JsonUtility.FromJson<Config>(configjson);
                        if (_am == null)
                        {
                            throw new Exception("JSON parse failed");
                        }
                    } catch (Exception e) {
                        UDebug.WriteLine("Failed to load am_config.json: " + e.Message);
                        UDebug.WriteLine(e.StackTrace);
                        // Application.Quit();
                    }
				}
				return _am;
			}
		}
	}
}
