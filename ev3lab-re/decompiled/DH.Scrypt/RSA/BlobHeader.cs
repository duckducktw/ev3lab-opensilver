using System.IO;
using Exceptions;

namespace RSA;

internal struct BlobHeader
{
	public KeyBlobType BlobType;

	public byte Version;

	public ushort Reserved;

	public AlgorithmIdentifier KeyAlgorithm;

	public static BlobHeader FromBinary(BinaryReader reader)
	{
		BlobHeader result = new BlobHeader
		{
			BlobType = (KeyBlobType)reader.ReadByte(),
			Version = reader.ReadByte(),
			Reserved = reader.ReadUInt16(),
			KeyAlgorithm = (AlgorithmIdentifier)reader.ReadUInt32()
		};
		if (result.BlobType != KeyBlobType.PublicKeyBlob && result.BlobType != KeyBlobType.PrivateKeyBlob)
		{
			throw new CryptographicException($"Unsupported Key BLOB type [{result.BlobType}] in BlobHeader");
		}
		if (result.Version != 2)
		{
			throw new CryptographicException($"Unknown version [{result.Version}] in BlobHeader");
		}
		if (result.KeyAlgorithm != AlgorithmIdentifier.CALG_RSA_KEYX)
		{
			throw new CryptographicException($"Unsupported algorithm identifier [{(uint)result.KeyAlgorithm:X4}] in BlobHeader");
		}
		return result;
	}

	public void ToBinary(BinaryWriter writer)
	{
		writer.Write((byte)BlobType);
		writer.Write(Version);
		writer.Write(Reserved);
		writer.Write((uint)KeyAlgorithm);
	}

	public static BlobHeader FromRSAParameters(KeyBlobType blobType)
	{
		return new BlobHeader
		{
			BlobType = blobType,
			Version = 2,
			Reserved = 0,
			KeyAlgorithm = AlgorithmIdentifier.CALG_RSA_KEYX
		};
	}

	public override string ToString()
	{
		return $"BlobType: {BlobType} | Version: {Version} | KeyAlgorithm: {KeyAlgorithm}";
	}
}
