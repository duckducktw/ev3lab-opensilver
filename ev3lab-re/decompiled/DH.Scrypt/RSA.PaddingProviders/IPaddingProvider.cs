namespace RSA.PaddingProviders;

public interface IPaddingProvider
{
	byte[] EncodeMessage(byte[] dataBytes, RSAParameters @params);

	byte[] DecodeMessage(byte[] dataBytes, RSAParameters @params);

	int GetMaxMessageLength(RSAParameters @params);
}
