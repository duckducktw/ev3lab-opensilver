using System;
using System.IO;

namespace RSA;

internal struct PrivateKeyBlob
{
	public BlobHeader Header;

	public RSAPubKey RSAPubKey;

	public byte[] Modulus;

	public byte[] Prime1;

	public byte[] Prime2;

	public byte[] Exponent1;

	public byte[] Exponent2;

	public byte[] Coefficient;

	public byte[] PrivateExponent;

	public static PrivateKeyBlob FromBinary(BinaryReader reader)
	{
		BlobHeader header = BlobHeader.FromBinary(reader);
		return FromBinary(reader, header);
	}

	public static PrivateKeyBlob FromBinary(BinaryReader reader, BlobHeader header)
	{
		PrivateKeyBlob result = new PrivateKeyBlob
		{
			Header = header,
			RSAPubKey = RSAPubKey.FromBinary(reader)
		};
		int num = (int)(result.RSAPubKey.BitLength >> 3);
		int num2 = (int)(result.RSAPubKey.BitLength >> 4);
		result.Modulus = new byte[num];
		reader.Read(result.Modulus, 0, result.Modulus.Length);
		result.Prime1 = new byte[num2];
		reader.Read(result.Prime1, 0, result.Prime1.Length);
		result.Prime2 = new byte[num2];
		reader.Read(result.Prime2, 0, result.Prime2.Length);
		result.Exponent1 = new byte[num2];
		reader.Read(result.Exponent1, 0, result.Exponent1.Length);
		result.Exponent2 = new byte[num2];
		reader.Read(result.Exponent2, 0, result.Exponent2.Length);
		result.Coefficient = new byte[num2];
		reader.Read(result.Coefficient, 0, result.Coefficient.Length);
		result.PrivateExponent = new byte[num];
		reader.Read(result.PrivateExponent, 0, result.PrivateExponent.Length);
		return result;
	}

	public void ToBinary(BinaryWriter writer)
	{
		Header.ToBinary(writer);
		RSAPubKey.ToBinary(writer);
		writer.Write(Modulus);
		writer.Write(Prime1);
		writer.Write(Prime2);
		writer.Write(Exponent1);
		writer.Write(Exponent2);
		writer.Write(Coefficient);
		writer.Write(PrivateExponent);
	}

	public static PrivateKeyBlob FromRSAParameters(RSAParameters @params)
	{
		PrivateKeyBlob result = new PrivateKeyBlob
		{
			Header = BlobHeader.FromRSAParameters(KeyBlobType.PrivateKeyBlob),
			RSAPubKey = RSAPubKey.FromRSAParameters(@params, includePrivateParameters: true)
		};
		result.Modulus = new byte[@params.N.Length];
		for (int i = 0; i < result.Modulus.Length; i++)
		{
			result.Modulus[i] = @params.N[@params.N.Length - i - 1];
		}
		result.Prime1 = new byte[@params.P.Length];
		for (int j = 0; j < result.Prime1.Length; j++)
		{
			result.Prime1[j] = @params.P[@params.P.Length - j - 1];
		}
		result.Prime2 = new byte[@params.Q.Length];
		for (int k = 0; k < result.Prime2.Length; k++)
		{
			result.Prime2[k] = @params.Q[@params.Q.Length - k - 1];
		}
		result.Exponent1 = new byte[@params.DP.Length];
		for (int l = 0; l < result.Exponent1.Length; l++)
		{
			result.Exponent1[l] = @params.DP[@params.DP.Length - l - 1];
		}
		result.Exponent2 = new byte[@params.DQ.Length];
		for (int m = 0; m < result.Exponent2.Length; m++)
		{
			result.Exponent2[m] = @params.DQ[@params.DQ.Length - m - 1];
		}
		result.Coefficient = new byte[@params.IQ.Length];
		for (int n = 0; n < result.Coefficient.Length; n++)
		{
			result.Coefficient[n] = @params.IQ[@params.IQ.Length - n - 1];
		}
		result.PrivateExponent = new byte[@params.D.Length];
		for (int num = 0; num < result.PrivateExponent.Length; num++)
		{
			result.PrivateExponent[num] = @params.D[@params.D.Length - num - 1];
		}
		return result;
	}

	public RSAParameters ToRSAParameters()
	{
		RSAParameters rSAParameters = RSAPubKey.ToRSAParameters();
		rSAParameters.N = new byte[Modulus.Length];
		for (int i = 0; i < rSAParameters.N.Length; i++)
		{
			rSAParameters.N[i] = Modulus[Modulus.Length - i - 1];
		}
		rSAParameters.P = new byte[Prime1.Length];
		for (int j = 0; j < rSAParameters.P.Length; j++)
		{
			rSAParameters.P[j] = Prime1[Prime1.Length - j - 1];
		}
		rSAParameters.Q = new byte[Prime2.Length];
		for (int k = 0; k < rSAParameters.Q.Length; k++)
		{
			rSAParameters.Q[k] = Prime2[Prime2.Length - k - 1];
		}
		rSAParameters.DP = new byte[Exponent1.Length];
		for (int l = 0; l < rSAParameters.DP.Length; l++)
		{
			rSAParameters.DP[l] = Exponent1[Exponent1.Length - l - 1];
		}
		rSAParameters.DQ = new byte[Exponent2.Length];
		for (int m = 0; m < rSAParameters.DQ.Length; m++)
		{
			rSAParameters.DQ[m] = Exponent2[Exponent2.Length - m - 1];
		}
		rSAParameters.IQ = new byte[Coefficient.Length];
		for (int n = 0; n < rSAParameters.IQ.Length; n++)
		{
			rSAParameters.IQ[n] = Coefficient[Coefficient.Length - n - 1];
		}
		rSAParameters.D = new byte[PrivateExponent.Length];
		for (int num = 0; num < rSAParameters.D.Length; num++)
		{
			rSAParameters.D[num] = PrivateExponent[PrivateExponent.Length - num - 1];
		}
		return rSAParameters;
	}

	public override string ToString()
	{
		return $"Header:\r\n{Header}\r\nRSAPubKey:\r\n{RSAPubKey}\r\nModulus: {BitConverter.ToString(Modulus)}";
	}
}
