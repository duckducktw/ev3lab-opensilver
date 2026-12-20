using System.Security.Cryptography;

namespace HashProviders;

public sealed class SHA256 : IHashProvider
{
	byte[] IHashProvider.ComputeHash(byte[] inputData)
	{
		SHA256Managed sHA256Managed = new SHA256Managed();
		return sHA256Managed.ComputeHash(inputData);
	}
}
