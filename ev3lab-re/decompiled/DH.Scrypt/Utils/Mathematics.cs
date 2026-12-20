using System;
using System.Collections;
using HashProviders;

namespace Utils;

internal static class Mathematics
{
	internal static byte[] BitwiseXOR(byte[] t1, byte[] t2)
	{
		if (t1.Length != t2.Length)
		{
			throw new ArgumentException("Input arrays must have the same length");
		}
		byte[] array = new byte[t1.Length];
		byte b = 0;
		for (int i = 0; i <= t1.Length - 1; i++)
		{
			b = BitwiseXOR(t1[i], t2[i]);
			array[i] = b;
		}
		return array;
	}

	internal static byte BitwiseXOR(byte t1, byte t2)
	{
		BitArray bitArray = null;
		BitArray bitArray2 = null;
		BitArray bitArray3 = null;
		byte[] array = new byte[1];
		byte[] array2 = new byte[1];
		array[0] = t1;
		array2[0] = t2;
		bitArray = new BitArray(array);
		bitArray2 = new BitArray(array2);
		bitArray3 = bitArray.Xor(bitArray2);
		byte[] array3 = new byte[8];
		bitArray3.CopyTo(array3, 0);
		return array3[0];
	}

	internal static byte[] I2OSP(int x, int size)
	{
		byte[] bytes = BitConverter.GetBytes(x);
		byte[] array = new byte[size];
		Buffer.BlockCopy(bytes, 0, array, array.Length - bytes.Length, bytes.Length);
		Array.Reverse((Array)array);
		return array;
	}

	internal static byte[] OAEPMGF(byte[] seed, int maskLen, int hashLength, IHashProvider hashProvider)
	{
		byte[] array = new byte[maskLen];
		int num = (int)Math.Floor((double)(maskLen / hashLength)) + 1;
		byte[] array2 = new byte[num * hashLength];
		byte[] array3 = new byte[4];
		byte[] array4 = null;
		byte[] array5 = new byte[hashLength];
		byte[] array6 = new byte[seed.Length + 4];
		seed.CopyTo(array6, 0);
		for (int i = 0; i <= num - 1; i++)
		{
			array4 = I2OSP(i, 4);
			array4.CopyTo(array3, 0);
			array3.CopyTo(array6, seed.Length);
			array5 = hashProvider.ComputeHash(array6);
			array5.CopyTo(array2, i * hashLength);
		}
		Array.Copy(array2, array, maskLen);
		return array;
	}
}
