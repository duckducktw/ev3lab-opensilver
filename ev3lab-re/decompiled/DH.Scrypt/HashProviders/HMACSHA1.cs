using System.Security.Cryptography;

namespace HashProviders;

public sealed class HMACSHA1 : IHashProvider
{
	private byte[] m_Key;

	public HMACSHA1(byte[] privateKey)
	{
		m_Key = privateKey;
	}

	byte[] IHashProvider.ComputeHash(byte[] inputData)
	{
		System.Security.Cryptography.HMACSHA1 hMACSHA = ((m_Key != null) ? new System.Security.Cryptography.HMACSHA1(m_Key) : new System.Security.Cryptography.HMACSHA1());
		return hMACSHA.ComputeHash(inputData);
	}
}
