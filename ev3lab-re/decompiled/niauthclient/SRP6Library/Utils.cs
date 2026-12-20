using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;

namespace SRP6Library;

public class Utils
{
	private Utils()
	{
	}

	public static string ToXmlString(object value)
	{
		string text = null;
		XmlSerializer xmlSerializer = new XmlSerializer(value.GetType());
		using StringWriter stringWriter = new StringWriter();
		xmlSerializer.Serialize(stringWriter, value);
		stringWriter.Flush();
		return stringWriter.ToString();
	}

	public static object FromXmlString(string xmlString, Type type)
	{
		if (xmlString == null)
		{
			throw new ArgumentNullException("xmlString");
		}
		object result = null;
		XmlSerializer xmlSerializer = new XmlSerializer(type);
		using (StringReader textReader = new StringReader(xmlString))
		{
			result = xmlSerializer.Deserialize(textReader);
		}
		return result;
	}

	public static string[] SplitChunks(string value, int chunkSize)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (chunkSize < 1)
		{
			throw new ArgumentOutOfRangeException("chunkSize");
		}
		StringBuilder stringBuilder = new StringBuilder();
		List<string> list = new List<string>();
		foreach (char value2 in value)
		{
			stringBuilder.Append(value2);
			if (stringBuilder.Length == chunkSize)
			{
				list.Add(stringBuilder.ToString());
				stringBuilder = new StringBuilder();
			}
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(stringBuilder.ToString());
		}
		return list.ToArray();
	}

	public static string ToUtcDateTimeString(DateTime value)
	{
		return value.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
	}

	public static DateTime FromUTCDateTimeString(string value)
	{
		return DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
	}

	public static byte[] GetBytes(byte[] ba, int len)
	{
		if (ba == null)
		{
			throw new ArgumentNullException("ba");
		}
		if (len < 0)
		{
			throw new ArgumentOutOfRangeException("len must be > 0");
		}
		if (ba.Length < len)
		{
			throw new ArgumentOutOfRangeException("len must be <= ba length.");
		}
		byte[] array = new byte[len];
		Buffer.BlockCopy(ba, 0, array, 0, len);
		return array;
	}

	public static byte[] JoinArrays(byte[] b1, byte[] b2)
	{
		byte[] array = new byte[b1.Length + b2.Length];
		Buffer.BlockCopy(b1, 0, array, 0, b1.Length);
		Buffer.BlockCopy(b2, 0, array, b1.Length, b2.Length);
		return array;
	}

	public static byte[] JoinArrays(List<byte[]> byteArrays)
	{
		if (byteArrays == null)
		{
			throw new ArgumentNullException("byteArrays");
		}
		using MemoryStream memoryStream = new MemoryStream();
		foreach (byte[] byteArray in byteArrays)
		{
			if (byteArray != null)
			{
				memoryStream.Write(byteArray, 0, byteArray.Length);
			}
		}
		return memoryStream.ToArray();
	}

	public static bool ArraysEqual(byte[] ba1, byte[] ba2)
	{
		if (ba1 == null)
		{
			throw new ArgumentNullException("ba1");
		}
		if (ba2 == null)
		{
			throw new ArgumentNullException("ba2");
		}
		if (ba1.Length != ba2.Length)
		{
			return false;
		}
		for (int i = 0; i < ba1.Length; i++)
		{
			if (ba1[i] != ba2[i])
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsNullOrEmpty(string s)
	{
		if (s == null)
		{
			return true;
		}
		if (s.Length == 0)
		{
			return true;
		}
		return false;
	}

	public static byte[] HexStringToByteArray(string hex)
	{
		if (hex == null)
		{
			throw new ArgumentNullException("hex");
		}
		hex = RemoveWhiteSpaceCharacters(hex);
		if (hex.Length % 2 > 0)
		{
			throw new ArgumentOutOfRangeException("hex string must be a multiple of 2.");
		}
		int num = hex.Length / 2;
		byte[] array = new byte[num];
		int num2 = 0;
		for (int i = 0; i < hex.Length; i += 2)
		{
			string value = hex.Substring(i, 2);
			array[num2++] = Convert.ToByte(value, 16);
		}
		return array;
	}

	public static string RemoveWhiteSpaceCharacters(string value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in value)
		{
			if (!char.IsWhiteSpace(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public static string ByteArrayToHexString(byte[] array, bool upper, string prefix, string delimiter, uint rowLength)
	{
		if (array == null)
		{
			throw new Exception("array is null.");
		}
		if (array.Length == 0)
		{
			return "";
		}
		if (prefix == null)
		{
			prefix = "";
		}
		if (delimiter == null)
		{
			delimiter = "";
		}
		if (rowLength < 0)
		{
			rowLength = 0u;
		}
		string value = "\r\n";
		int count = 2;
		string text = new string(' ', count);
		bool flag = true;
		string format = (upper ? (prefix + "{0:X2}") : (prefix + "{0:x2}"));
		int capacity = array.Length * 3 + text.Length + prefix.Length * array.Length + (delimiter.Length * array.Length - 1);
		StringBuilder stringBuilder = new StringBuilder(capacity);
		StringBuilder stringBuilder2 = new StringBuilder();
		int num = array.Length;
		int num2 = (int)(rowLength * 2 + prefix.Length + delimiter.Length * rowLength - 1);
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4 = new StringBuilder();
		int num3 = 0;
		for (int i = 1; i <= num; i++)
		{
			byte b = array[i - 1];
			stringBuilder2.Append(string.Format(format, b));
			if (b < 31)
			{
				stringBuilder3.Append(".");
			}
			else
			{
				stringBuilder3.Append((char)b);
			}
			if (rowLength != 0)
			{
				if (i % rowLength == 0)
				{
					if (flag)
					{
						string value2 = $"0x{num3:X5}  ";
						stringBuilder4.Append(value2);
						num3 += i - num3;
					}
					stringBuilder4.Append((object?)stringBuilder2);
					stringBuilder4.Append(text);
					stringBuilder4.Append((object?)stringBuilder3);
					stringBuilder4.Append(value);
					stringBuilder.Append((object?)stringBuilder4);
					stringBuilder4 = new StringBuilder();
					stringBuilder3 = new StringBuilder();
					stringBuilder2 = new StringBuilder();
					continue;
				}
				if (delimiter != null && i != num)
				{
					stringBuilder2.Append(delimiter);
				}
				if (i == num)
				{
					if (flag)
					{
						string value2 = $"0x{num3:X5}  ";
						stringBuilder4.Append(value2);
					}
					if (stringBuilder2.Length < num2)
					{
						stringBuilder2.Append(new string(' ', num2 - stringBuilder2.Length));
					}
					stringBuilder4.Append((object?)stringBuilder2);
					stringBuilder4.Append(text);
					stringBuilder4.Append((object?)stringBuilder3);
					stringBuilder.Append((object?)stringBuilder4);
				}
			}
			else
			{
				if (delimiter != null && i != num)
				{
					stringBuilder2.Append(delimiter);
				}
				if (i == num)
				{
					stringBuilder2.Append(value);
					stringBuilder.Append((object?)stringBuilder2);
				}
			}
		}
		return stringBuilder.ToString();
	}

	public static byte[] RijndaelEncrypt(ICryptoTransform encryptor, byte[] data)
	{
		if (encryptor == null)
		{
			throw new ArgumentNullException("encryptor");
		}
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		using MemoryStream memoryStream = new MemoryStream();
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
		cryptoStream.Write(data, 0, data.Length);
		cryptoStream.FlushFinalBlock();
		return memoryStream.ToArray();
	}

	public static byte[] RijndaelDecrypt(ICryptoTransform decryptor, byte[] encrypted)
	{
		if (decryptor == null)
		{
			throw new ArgumentNullException("decryptor");
		}
		if (encrypted == null)
		{
			throw new ArgumentNullException("encrypted");
		}
		using MemoryStream stream = new MemoryStream(encrypted);
		using CryptoStream cryptoStream = new CryptoStream(stream, decryptor, CryptoStreamMode.Read);
		byte[] array = new byte[encrypted.Length];
		int num = cryptoStream.Read(array, 0, array.Length);
		if (num < array.Length)
		{
			byte[] array2 = new byte[num];
			Buffer.BlockCopy(array, 0, array2, 0, num);
			return array2;
		}
		return array;
	}
}
