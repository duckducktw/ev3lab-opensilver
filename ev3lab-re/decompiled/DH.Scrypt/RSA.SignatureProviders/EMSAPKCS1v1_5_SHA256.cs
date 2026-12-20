using Exceptions;
using HashProviders;
using Utils;

namespace RSA.SignatureProviders;

public sealed class EMSAPKCS1v1_5_SHA256 : ISignatureProvider
{
	private IHashProvider m_hashProvider;

	private int m_hLen;

	public EMSAPKCS1v1_5_SHA256()
	{
		m_hashProvider = new SHA256();
		m_hLen = 32;
	}

	public byte[] EncodeSignature(byte[] dataBytes, RSAParameters @params)
	{
		int num = @params.N.Length;
		byte[] array = m_hashProvider.ComputeHash(dataBytes);
		byte[] array2 = DigestEncoding.SHA256();
		byte[] array3 = new byte[array2.Length + m_hLen];
		array2.CopyTo(array3, 0);
		array.CopyTo(array3, array2.Length);
		array = null;
		array2 = null;
		if (num < array3.Length + 11)
		{
			throw new CryptographicException("Message too short.");
		}
		byte[] array4 = new byte[num - array3.Length - 3];
		for (int i = 0; i <= array4.Length - 1; i++)
		{
			array4[i] = byte.MaxValue;
		}
		byte[] array5 = new byte[num];
		array5[0] = 0;
		array5[1] = 1;
		array4.CopyTo(array5, 2);
		array5[array4.Length + 2] = 0;
		array3.CopyTo(array5, array4.Length + 3);
		array4 = null;
		array3 = null;
		return array5;
	}

	bool ISignatureProvider.VerifySignature(byte[] dataBytes, byte[] signedDataBytes, RSAParameters @params)
	{
		byte[] array = EncodeSignature(dataBytes, @params);
		if (array.Length != signedDataBytes.Length)
		{
			return false;
		}
		bool result = true;
		for (int i = 0; i <= array.Length - 1; i++)
		{
			if (array[i] != signedDataBytes[i])
			{
				result = false;
				break;
			}
		}
		return result;
	}
}
