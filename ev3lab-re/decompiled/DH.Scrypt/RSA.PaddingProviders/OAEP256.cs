using HashProviders;

namespace RSA.PaddingProviders;

public sealed class OAEP256 : IPaddingProvider
{
	private OAEP m_OAEP;

	public OAEP256()
	{
		m_OAEP = new OAEP(new SHA256(), 32);
	}

	public byte[] EncodeMessage(byte[] dataBytes, RSAParameters @params)
	{
		return m_OAEP.EncodeMessage(dataBytes, @params);
	}

	public byte[] DecodeMessage(byte[] dataBytes, RSAParameters @params)
	{
		return m_OAEP.DecodeMessage(dataBytes, @params);
	}

	public int GetMaxMessageLength(RSAParameters @params)
	{
		return m_OAEP.GetMaxMessageLength(@params);
	}
}
