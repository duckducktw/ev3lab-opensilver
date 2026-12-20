using System;
using System.IO;

namespace RSA;

internal struct PublicKeyBlob
{
	public BlobHeader Header;

	public RSAPubKey RSAPubKey;

	public byte[] Modulus;

	public static PublicKeyBlob FromBinary(BinaryReader reader)
	{
		BlobHeader header = BlobHeader.FromBinary(reader);
		return FromBinary(reader, header);
	}

	public static PublicKeyBlob FromBinary(BinaryReader reader, BlobHeader header)
	{
		PublicKeyBlob result = new PublicKeyBlob
		{
			Header = header,
			RSAPubKey = RSAPubKey.FromBinary(reader)
		};
		int num = (int)(result.RSAPubKey.BitLength >> 3);
		result.Modulus = new byte[num];
		reader.Read(result.Modulus, 0, result.Modulus.Length);
		return result;
	}

	public void ToBinary(BinaryWriter writer)
	{
		Header.ToBinary(writer);
		RSAPubKey.ToBinary(writer);
		writer.Write(Modulus);
	}

	public static PublicKeyBlob FromRSAParameters(RSAParameters @params)
	{
		PublicKeyBlob result = new PublicKeyBlob
		{
			Header = BlobHeader.FromRSAParameters(KeyBlobType.PublicKeyBlob),
			RSAPubKey = RSAPubKey.FromRSAParameters(@params, includePrivateParameters: false),
			Modulus = new byte[@params.N.Length]
		};
		for (int i = 0; i < result.Modulus.Length; i++)
		{
			result.Modulus[i] = @params.N[@params.N.Length - i - 1];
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
		return rSAParameters;
	}

	public override string ToString()
	{
		return $"Header:\r\n{Header}\r\nRSAPubKey:\r\n{RSAPubKey}\r\nModulus: {BitConverter.ToString(Modulus)}";
	}
}
