using System.Security.Cryptography;

namespace HashProviders;

public sealed class HMACSHA256 : IHashProvider
{
	private byte[] m_Key;

	public HMACSHA256(byte[] privateKey)
	{
		m_Key = privateKey;
	}

	byte[] IHashProvider.ComputeHash(byte[] inputData)
	{
		System.Security.Cryptography.HMACSHA256 hMACSHA = ((m_Key != null) ? new System.Security.Cryptography.HMACSHA256(m_Key) : new System.Security.Cryptography.HMACSHA256());
		return hMACSHA.ComputeHash(inputData);
	}
}
