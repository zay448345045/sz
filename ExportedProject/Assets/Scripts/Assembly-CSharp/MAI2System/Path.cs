using System.Collections.Generic;
using System.IO;
using System.Runtime.Remoting.Messaging;
using MAI2.Util;
using UnityEngine;

namespace MAI2System
{
    public static class Path
    {
        private static string _dataRoot;

        private static string _streamingAssetsPath;

        private static string _amfsMount;

        private static string _appdataMount;

        private static string _optionMount;

        private static string _binPath;

        private static string _firmPath;

        private static string _logPath;

        private static string _photoPath;

        private static string _uploadPath;

        private static string _cachePath;

        private const string BinDataPath = "bin";

        private const string FirmDataPath = "firm";

        private const string LogDataPath = "Errorlog";

        private const string CaptureDataPath = "FaceIconCapture";

        private const string UploadDataPath = "UploadData";

        private const string CacheDataPath = "cache";

        public const int LogCount = 5;

        private static string _GetPathFromSegatools(string type, string def)
        {
            string ret = AMDaemon.STConfig.segatools.getValue("vfs", type, def);
            if (ret[0] != '/' && ret[0] != '\\' && ret[1] != ':')
            {
                ret = _dataRoot + ret;
            }
            if (!ret.EndsWith("/") && !ret.EndsWith("\\"))
            {
                ret += "/";
            }
            return ret;
        }

        public static string basename(string path)
        {
            int sep = path.LastIndexOf('/');
            int sep2 = path.LastIndexOf('\\');
            if (sep2 > sep)
                sep = sep2;
            if (sep < 0)
                return "/";
            return path.Substring(0, sep + 1);
        }

        private static void _InitializePaths()
        {
            // _dataRoot = basename(Application.persistentDataPath);
            _dataRoot = Application.persistentDataPath + "/";
            _streamingAssetsPath = _dataRoot + "StreamingAssets/";
            if (!Directory.Exists(_streamingAssetsPath))
            {
                _streamingAssetsPath = MAI2System.Path.streamingAssetsPath;
            }
            _amfsMount = _GetPathFromSegatools("amfs", "D:/");
            string default_appdata = "Y:/";
            if (Directory.Exists(default_appdata))
            {
                default_appdata += AMDaemon.System.GameId + "/";
            }
            else
            {
                default_appdata = Application.persistentDataPath + "/";
            }
            _appdataMount = _GetPathFromSegatools("appdata", default_appdata);
            _optionMount = _GetPathFromSegatools("option", "C:/Mount/option/");
            _binPath = _dataRoot + BinDataPath + "/";
            _firmPath = _dataRoot + FirmDataPath + "/";
            _logPath = _appdataMount + LogDataPath + "/";
            _photoPath = _appdataMount + CaptureDataPath + "/";
            _uploadPath = _appdataMount + UploadDataPath + "/";
            _cachePath = _appdataMount + CacheDataPath + "/";
        }

        public static string rootPath
        {
            get
            {
                if (string.IsNullOrEmpty(_dataRoot))
                {
                    _InitializePaths();
                }

                return _dataRoot;
            }
        }

        public static string streamingAssetsPath
        {
            get
            {
                if (string.IsNullOrEmpty(_dataRoot))
                {
                    _InitializePaths();
                }

                return _streamingAssetsPath;
            }
        }

        public static string AmfsMount
        {
            get
            {
                if (string.IsNullOrEmpty(_dataRoot))
                {
                    _InitializePaths();
                }

                return _amfsMount;
            }
        }

        public static string AppdataMount
        {
            get
            {
                if (string.IsNullOrEmpty(_dataRoot))
                {
                    _InitializePaths();
                }

                return _appdataMount;
            }
        }

        public static string OptionMount
        {
            get
            {
                if (string.IsNullOrEmpty(_dataRoot))
                {
                    _InitializePaths();
                }

                return _optionMount;
            }
        }

        public static string BinPath
        {
            get
            {
                if (string.IsNullOrEmpty(_dataRoot))
                {
                    _InitializePaths();
                }

                return _binPath;
            }
        }

        public static string FirmPath
        {
            get
            {
                if (string.IsNullOrEmpty(_dataRoot))
                {
                    _InitializePaths();
                }

                return _firmPath;
            }
        }

        public static string ErrorLogPath
        {
            get
            {
                if (string.IsNullOrEmpty(_dataRoot))
                {
                    _InitializePaths();
                }

                return _logPath;

            }
        }

        public static string PhotoPath
        {
            get
            {
                if (string.IsNullOrEmpty(_dataRoot))
                {
                    _InitializePaths();
                }

                return _photoPath;

            }
        }

        public static string UploadPath
        {
            get
            {
                if (string.IsNullOrEmpty(_dataRoot))
                {
                    _InitializePaths();
                }

                return _uploadPath;
            }
        }

        public static string CachePath
        {
            get
            {
                if (string.IsNullOrEmpty(_dataRoot))
                {
                    _InitializePaths();
                }

                return _cachePath;
            }
        }

        public static void CreateFolder()
        {
            if (!Directory.Exists(AppdataMount))
            {
                Directory.CreateDirectory(AppdataMount);
            }
            if (!Directory.Exists(CachePath))
            {
                Directory.CreateDirectory(CachePath);
            }
            if (!Directory.Exists(PhotoPath))
            {
                Directory.CreateDirectory(PhotoPath);
            }
            if (!Directory.Exists(UploadPath))
            {
                Directory.CreateDirectory(UploadPath);
            }
            if (!Directory.Exists(ErrorLogPath))
            {
                Directory.CreateDirectory(ErrorLogPath);
                return;
            }
            DeleteOldErrorFiles(ErrorLogPath, ".log", 5);
            DeleteOldErrorFiles(ErrorLogPath, ".png", 5);
        }

        public static bool DeleteOldErrorFiles(string filepath, string extendStr, int num)
        {
            List<string> errorFiles = GetErrorFiles(filepath, extendStr);
            int count = errorFiles.Count;
            count -= num;
            foreach (string item in errorFiles)
            {
                if (count <= 0)
                {
                    break;
                }
                try
                {
                    File.Delete(item);
                }
                catch
                {
                }
                count--;
            }
            return true;
        }

        public static List<string> GetErrorFiles(string filepath, string extendStr)
        {
            List<string> list = new List<string>();
            if (!Directory.Exists(filepath))
            {
                return list;
            }
            try
            {
                string[] files = Directory.GetFiles(filepath);
                foreach (string text in files)
                {
                    if (text.Contains(extendStr))
                    {
                        list.Add(text);
                    }
                }
                return list;
            }
            catch
            {
                return list;
            }
        }
    }
}
