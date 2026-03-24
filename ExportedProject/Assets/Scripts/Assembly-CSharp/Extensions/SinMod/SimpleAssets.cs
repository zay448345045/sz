using System;
using System.Collections.Generic;
using System.IO;
using AMDaemon;
using MAI2.Util;
using Manager;
using UnityEngine;

namespace Extensions.SinMod
{
	public class SimpleAssets
	{
		public List<string> dirs = new List<string>();

		private readonly Dictionary<string, Texture> textureMap = new Dictionary<string, Texture>();

		public T TryLoadAssetFromCached<T>(string assetPath) where T : UnityEngine.Object
		{
			Texture value;
			if (textureMap.TryGetValue(assetPath, out value))
			{
				return value as T;
			}
			return null;
		}

		private T GetAssetsFromImage<T>(string path, string suffix) where T : UnityEngine.Object
		{
			byte[] data = File.ReadAllBytes(path + suffix);
			Texture2D texture2D = new Texture2D(2, 2);
			texture2D.LoadImage(data);
			T result = texture2D as T;
			if (!texture2D.LoadImage(data))
			{
				return null;
			}
			return result;
		}

		public T LoadAsset<T>(string assetPath, string name) where T : UnityEngine.Object
		{
			if (dirs.Count == 0)
			{
				Singleton<DataManager>.Instance.GetDirs(MAI2System.Path.streamingAssetsPath, AppImage.OptionMountRootPath, ref dirs);
			}
			try
			{
				T result;
				if ((result = TryLoadAssetFromCached<T>(assetPath)) != null)
				{
					return result;
				}
				T val = null;
				foreach (string dir in dirs)
				{
					string text = dir + "/AssetBundleImages/" + assetPath;
					Path.GetExtension(assetPath).ToLower();
					if (File.Exists(text + ".jpg"))
					{
						val = GetAssetsFromImage<T>(text, ".jpg");
						break;
					}
					if (File.Exists(text + ".png"))
					{
						val = GetAssetsFromImage<T>(text, ".png");
						break;
					}
					if (File.Exists(text + ".ab"))
					{
						val = AssetBundle.LoadFromFile(text + ".ab").LoadAsset<T>(name);
						if (val == null)
						{
							val = null;
						}
						break;
					}
				}
				Texture2D texture2D = val as Texture2D;
				textureMap[assetPath] = texture2D;
				if (typeof(T) == typeof(Sprite) && val != null)
				{
					return Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f)) as T;
				}
				return val;
			}
			catch (Exception)
			{
				return null;
			}
		}

		public Sprite LoadExternalSprite(string fileName)
		{
			if (dirs.Count == 0)
			{
				Singleton<DataManager>.Instance.GetDirs(MAI2System.Path.streamingAssetsPath, AppImage.OptionMountRootPath, ref dirs);
			}
			Texture2D texture2D;
			if ((texture2D = TryLoadAssetFromCached<Texture2D>(fileName)) != null)
			{
				return Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f));
			}
			foreach (string dir in dirs)
			{
				string text = dir + "/Common/Sprites/Tab/Title/" + fileName;
				if (File.Exists(text + ".jpg"))
				{
					text += ".jpg";
				}
				else
				{
					if (!File.Exists(text + ".png"))
					{
						continue;
					}
					text += ".png";
				}
				byte[] data = File.ReadAllBytes(text);
				Texture2D texture2D2 = new Texture2D(2, 2);
				texture2D2.LoadImage(data);
				Sprite sprite = Sprite.Create(texture2D2, new Rect(0f, 0f, texture2D2.width, texture2D2.height), new Vector2(0.5f, 0.5f));
				if (sprite != null)
				{
					textureMap[fileName] = texture2D2;
					return sprite;
				}
			}
			return null;
		}
	}
}
