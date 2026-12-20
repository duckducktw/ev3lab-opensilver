using System;
using System.Text;
using Exceptions;
using HashProviders;
using Utils;

namespace RSA.PaddingProviders;

public sealed class OAEP : IPaddingProvider
{
	private IHashProvider m_hashProvider;

	private int m_hLen = 20;

	private int m_mLen;

	private int m_k;

	public OAEP()
	{
		m_hashProvider = new SHA1();
	}

	internal OAEP(IHashProvider ohashProvider, int hashLength)
	{
		m_hashProvider = ohashProvider;
		m_hLen = hashLength;
	}

	public byte[] EncodeMessage(byte[] dataBytes, RSAParameters @params)
	{
		int num = 0;
		m_mLen = dataBytes.Length;
		m_k = @params.N.Length;
		if (m_mLen > GetMaxMessageLength(@params))
		{
			throw new CryptographicException("Bad Data.");
		}
		BigInteger bigInteger = new BigInteger();
		bigInteger.genRandomBits(m_hLen * 8, new Random());
		byte[] bytesRaw = bigInteger.getBytesRaw();
		for (num = 0; num <= bytesRaw.Length - 1; num++)
		{
			if (bytesRaw[num] == 0)
			{
				bytesRaw[num] = 23;
			}
		}
		byte[] t = Mathematics.OAEPMGF(bytesRaw, m_k - m_hLen - 1, m_hLen, m_hashProvider);
		int num2 = GetMaxMessageLength(@params) - m_mLen;
		byte[] array = m_hashProvider.ComputeHash(Encoding.UTF8.GetBytes(string.Empty.ToCharArray()));
		int num3 = m_hLen + num2 + 1 + m_mLen;
		byte[] array2 = new byte[num3];
		int num4 = 0;
		for (num = 0; num <= array.Length - 1; num++)
		{
			array2[num4] = array[num];
			num4++;
		}
		for (num = 0; num <= num2 - 1; num++)
		{
			array2[num4] = 0;
			num4++;
		}
		array2[num4] = 1;
		num4++;
		for (num = 0; num <= dataBytes.Length - 1; num++)
		{
			array2[num4] = dataBytes[num];
			num4++;
		}
		byte[] array3 = Mathematics.BitwiseXOR(t, array2);
		byte[] t2 = Mathematics.OAEPMGF(array3, m_hLen, m_hLen, m_hashProvider);
		byte[] array4 = Mathematics.BitwiseXOR(bytesRaw, t2);
		byte[] array5 = new byte[@params.N.Length];
		array5[0] = 0;
		array4.CopyTo(array5, 1);
		array3.CopyTo(array5, array4.Length + 1);
		return array5;
	}

	public byte[] DecodeMessage(byte[] dataBytes, RSAParameters @params)
	{
		m_k = @params.D.Length;
		if (m_k != dataBytes.Length)
		{
			throw new CryptographicException("Bad Data.");
		}
		int num = dataBytes.Length - m_hLen - 1;
		int sourceIndex = m_hLen + 1;
		byte[] array = new byte[m_hLen];
		byte[] array2 = new byte[num];
		_ = dataBytes[0];
		Array.Copy(dataBytes, 1, array, 0, m_hLen);
		Array.Copy(dataBytes, sourceIndex, array2, 0, num);
		byte[] t = Mathematics.OAEPMGF(array2, m_hLen, m_hLen, m_hashProvider);
		byte[] seed = Mathematics.BitwiseXOR(array, t);
		byte[] t2 = Mathematics.OAEPMGF(seed, m_k - m_hLen - 1, m_hLen, m_hashProvider);
		byte[] array3 = Mathematics.BitwiseXOR(array2, t2);
		if (array3[m_hLen] != 0)
		{
			throw new CryptographicException("Decryption Error.  Bad Data.");
		}
		int num2 = 0;
		for (int i = m_hLen; i <= array3.Length - 1; i++)
		{
			if (array3[i] == 1)
			{
				num2 = i + 1;
				break;
			}
		}
		int num3 = array3.Length - num2;
		byte[] array4 = new byte[num3];
		Array.Copy(array3, num2, array4, 0, num3);
		return array4;
	}

	public int GetMaxMessageLength(RSAParameters @params)
	{
		return @params.N.Length - 2 * m_hLen - 2;
	}
}
