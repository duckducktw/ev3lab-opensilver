namespace RSA.SignatureProviders;

public interface ISignatureProvider
{
	byte[] EncodeSignature(byte[] dataBytes, RSAParameters @params);

	bool VerifySignature(byte[] dataBytes, byte[] signedDataBytes, RSAParameters @params);
}
