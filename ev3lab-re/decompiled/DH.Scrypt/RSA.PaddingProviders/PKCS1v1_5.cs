using System;
using Exceptions;
using Utils;

namespace RSA.PaddingProviders;

public sealed class PKCS1v1_5 : IPaddingProvider
{
	public byte[] EncodeMessage(byte[] dataBytes, RSAParameters @params)
	{
		if (dataBytes.Length > GetMaxMessageLength(@params))
		{
			throw new CryptographicException("Data length is too long.  Increase your key size or consider encrypting less data.");
		}
		int num = @params.N.Length - dataBytes.Length - 3;
		BigInteger bigInteger = new BigInteger();
		bigInteger.genRandomBits(num * 8, new Random(DateTime.Now.Millisecond));
		byte[] array = null;
		array = bigInteger.getBytes();
		int num2 = array.Length;
		for (int i = 0; i <= array.Length - 1; i++)
		{
			if (array[i] == 0)
			{
				array[i] = 1;
			}
		}
		byte[] array2 = new byte[@params.N.Length];
		array2[0] = 0;
		array2[1] = 2;
		for (int j = 0; j <= array.Length - 1; j++)
		{
			num2 = j + 2;
			array2[num2] = array[j];
		}
		array2[array.Length + 2] = 0;
		int index = array.Length + 3;
		dataBytes.CopyTo(array2, index);
		return array2;
	}

	public byte[] DecodeMessage(byte[] dataBytes, RSAParameters @params)
	{
		byte[] array = new byte[@params.N.Length];
		int index = 0;
		dataBytes.CopyTo(array, index);
		if (array[0] != 0 && array[1] != 2)
		{
			throw new CryptographicException("Invalid padding.  Supplied data does not contain valid PKCS#1 v1.5 padding.  Padding could not be removed.");
		}
		int num = 0;
		int num2 = 0;
		for (int i = 2; i < array.Length; i++)
		{
			if (array[i] == 0)
			{
				num = i;
				break;
			}
		}
		num2 = array.Length - num - 2;
		byte[] array2 = new byte[num2 + 1];
		int num3 = 0;
		for (int j = num + 1; j <= array.Length - 1; j++)
		{
			array2[num3] = array[j];
			num3++;
		}
		return array2;
	}

	public int GetMaxMessageLength(RSAParameters @params)
	{
		return @params.N.Length - 11;
	}
}
