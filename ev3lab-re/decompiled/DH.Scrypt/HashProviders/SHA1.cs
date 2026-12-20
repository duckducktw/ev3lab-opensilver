using System.Security.Cryptography;

namespace HashProviders;

public sealed class SHA1 : IHashProvider
{
	byte[] IHashProvider.ComputeHash(byte[] inputData)
	{
		SHA1Managed sHA1Managed = new SHA1Managed();
		return sHA1Managed.ComputeHash(inputData);
	}
}
