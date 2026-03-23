using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Extensions.SinMod
{
	public class Cipher
	{
		public static string DecryptData(string textPlain, string key = null)
		{
			try
			{
				byte[] key2 = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key));
				byte[] source = Convert.FromBase64String(textPlain);
				byte[] iV = source.Take(16).ToArray();
				byte[] buffer = source.Skip(16).ToArray();
				using (Aes aes = Aes.Create())
				{
					aes.Key = key2;
					aes.IV = iV;
					aes.Mode = CipherMode.CBC;
					aes.Padding = PaddingMode.PKCS7;
					ICryptoTransform transform = aes.CreateDecryptor(aes.Key, aes.IV);
					using (MemoryStream stream = new MemoryStream(buffer))
					{
						using (CryptoStream stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Read))
						{
							using (StreamReader streamReader = new StreamReader(stream2))
							{
								return streamReader.ReadToEnd();
							}
						}
					}
				}
			}
			catch (Exception)
			{
				return "";
			}
		}

		public static string EncryptData(string textPlain, string key = null, byte[] iv = null)
		{
			try
			{
				byte[] key2 = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(key));
				using (Aes aes = Aes.Create())
				{
					aes.Key = key2;
					aes.Mode = CipherMode.CBC;
					aes.Padding = PaddingMode.PKCS7;
					if (iv == null)
					{
						aes.GenerateIV();
						iv = aes.IV;
					}
					else
					{
						aes.IV = iv;
					}
					ICryptoTransform transform = aes.CreateEncryptor(aes.Key, aes.IV);
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using (CryptoStream stream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
						{
							using (StreamWriter streamWriter = new StreamWriter(stream))
							{
								streamWriter.Write(textPlain);
							}
						}
						byte[] array = memoryStream.ToArray();
						byte[] array2 = new byte[iv.Length + array.Length];
						Array.Copy(iv, 0, array2, 0, iv.Length);
						Array.Copy(array, 0, array2, iv.Length, array.Length);
						return Convert.ToBase64String(array2);
					}
				}
			}
			catch (Exception)
			{
				return "";
			}
		}
	}
}
