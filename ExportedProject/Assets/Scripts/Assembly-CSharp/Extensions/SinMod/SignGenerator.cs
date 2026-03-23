using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using AMDaemon;

namespace Extensions.SinMod
{
	public class SignGenerator
	{
		internal static string ExtractRequestParams(string body, IDictionary<string, object> paramsDict, IDictionary<string, string> uriTemplateVars = null)
		{
			string text = null;
			if (paramsDict != null && paramsDict.Count > 0)
			{
				text = UrlEncode(paramsDict.OrderBy((KeyValuePair<string, object> kvp) => kvp.Key).ToDictionary((KeyValuePair<string, object> kvp) => kvp.Key, (KeyValuePair<string, object> kvp) => kvp.Value), true);
			}
			string text2 = null;
			if (uriTemplateVars != null && uriTemplateVars.Count > 0)
			{
				IOrderedEnumerable<KeyValuePair<string, string>> source = uriTemplateVars.OrderBy((KeyValuePair<string, string> kvp) => kvp.Key);
				text2 = string.Join(",", source.Select((KeyValuePair<string, string> kvp) => kvp.Value));
			}
			IEnumerable<string> values = new string[3] { body, text, text2 }.Where((string p) => !string.IsNullOrEmpty(p));
			return string.Join("#", values);
		}

		internal static string GenerateSignature(string data, string key)
		{
			byte[] keyBytes = Convert.FromBase64String(key);
			byte[] buffer = EncryptAesEcb(Encoding.UTF8.GetBytes(data), keyBytes);
			using (SHA256 sHA = SHA256.Create())
			{
				return Convert.ToBase64String(sHA.ComputeHash(buffer));
			}
		}

		private static byte[] EncryptAesEcb(byte[] dataBytes, byte[] keyBytes)
		{
			using (AesManaged aesManaged = new AesManaged())
			{
				aesManaged.Mode = CipherMode.ECB;
				aesManaged.Padding = PaddingMode.PKCS7;
				aesManaged.Key = keyBytes;
				using (ICryptoTransform cryptoTransform = aesManaged.CreateEncryptor())
				{
					return cryptoTransform.TransformFinalBlock(dataBytes, 0, dataBytes.Length);
				}
			}
		}

		internal static string UrlEncode(IDictionary<string, object> query, bool doseq = false)
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, object> item in query)
			{
				string text = WebUtility.UrlEncode(item.Key);
				if (item.Value is IEnumerable<object> && doseq)
				{
					foreach (object item2 in (IEnumerable<object>)item.Value)
					{
						list.Add(text + "=" + WebUtility.UrlEncode(Convert.ToString(item2)));
					}
				}
				else
				{
					list.Add(text + "=" + WebUtility.UrlEncode(Convert.ToString(item.Value)));
				}
			}
			return string.Join("&", list);
		}

		public static string GetProcessedUrl(IDictionary<string, object> query, bool doseq = false)
		{
			query["callerID"] = AMDaemon.System.KeychipId.ShortValue;
			query["ts"] = ((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds();
			return "?" + UrlEncode(query, doseq);
		}

		public static Dictionary<string, object> GetQueryParameters(Uri uri)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string text = uri.Query;
			if (string.IsNullOrEmpty(text))
			{
				return dictionary;
			}
			if (text.StartsWith("?"))
			{
				text = text.Substring(1);
			}
			string[] array = text.Split('&');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('=');
				if (array2.Length == 2)
				{
					string key = array2[0];
					string value = array2[1];
					dictionary[key] = value;
				}
			}
			return dictionary;
		}
	}
}
