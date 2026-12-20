using System;
using System.Security.Cryptography;

namespace NationalInstruments.GuidedHelpFramework.Model;

public static class CryptoHelper
{
	private static SHA256Managed _sha256Managed = new SHA256Managed();

	public static byte[] CreateSHA256Key(byte[] data)
	{
		return _sha256Managed.ComputeHash(data);
	}

	public static string CreateSHA256KeyString(byte[] data)
	{
		return BitConverter.ToString(CreateSHA256Key(data));
	}
}
