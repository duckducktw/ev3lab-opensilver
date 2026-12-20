namespace RSA.PaddingProviders;

public sealed class NoPadding : IPaddingProvider
{
	byte[] IPaddingProvider.EncodeMessage(byte[] dataBytes, RSAParameters @params)
	{
		return dataBytes;
	}

	byte[] IPaddingProvider.DecodeMessage(byte[] dataBytes, RSAParameters @params)
	{
		return dataBytes;
	}

	public int GetMaxMessageLength(RSAParameters @params)
	{
		return int.MaxValue;
	}
}
