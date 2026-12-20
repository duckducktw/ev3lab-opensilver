using System;
using System.IO;
using Exceptions;

namespace RSA;

internal struct RSAPubKey
{
	public uint Magic;

	public uint BitLength;

	public uint PublicExponent;

	public static RSAPubKey FromBinary(BinaryReader reader)
	{
		RSAPubKey result = new RSAPubKey
		{
			Magic = reader.ReadUInt32(),
			BitLength = reader.ReadUInt32(),
			PublicExponent = reader.ReadUInt32()
		};
		if (result.Magic != 826364754 && result.Magic != 843141970)
		{
			throw new CryptographicException($"Invalid magic number [0x{result.Magic:X4}] in RSAPubKey");
		}
		if (result.BitLength % 8 != 0)
		{
			throw new CryptographicException($"Invalid # of bits in modulus [{result.BitLength}] in RSAPubKey");
		}
		return result;
	}

	public void ToBinary(BinaryWriter writer)
	{
		writer.Write(Magic);
		writer.Write(BitLength);
		writer.Write(PublicExponent);
	}

	public static RSAPubKey FromRSAParameters(RSAParameters @params, bool includePrivateParameters)
	{
		RSAPubKey result = new RSAPubKey
		{
			Magic = (includePrivateParameters ? 843141970u : 826364754u),
			BitLength = (uint)(@params.N.Length << 3)
		};
		byte[] array = new byte[4] { 0, 0, 0, 0 };
		for (int i = 0; i < @params.E.Length; i++)
		{
			array[i] = @params.E[@params.E.Length - i - 1];
		}
		result.PublicExponent = BitConverter.ToUInt32(array, 0);
		return result;
	}

	public RSAParameters ToRSAParameters()
	{
		byte[] bytes = BitConverter.GetBytes(PublicExponent);
		RSAParameters rSAParameters = new RSAParameters();
		rSAParameters.E = new byte[(bytes[3] == 0) ? 3 : 4];
		RSAParameters rSAParameters2 = rSAParameters;
		for (int i = 0; i < rSAParameters2.E.Length; i++)
		{
			rSAParameters2.E[i] = bytes[rSAParameters2.E.Length - i - 1];
		}
		return rSAParameters2;
	}

	public override string ToString()
	{
		return $"BitLength: {BitLength} | PublicExponent: {PublicExponent:X4}";
	}
}
