using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

public static class BinaryReaderExtensions
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Vbw", Justification = "TODO")]
	public static uint ReadVbwUInt32(this BinaryReader stream)
	{
		uint num = 0u;
		byte b = stream.ReadByte();
		if ((b & 0x80) == 0)
		{
			return b;
		}
		return b switch
		{
			128 => stream.ReadByte(), 
			129 => stream.ReadUInt16(), 
			130 => stream.ReadUInt32(), 
			_ => throw new IOException("Invalid numeric encoding."), 
		};
	}

	public static byte ReadType(this BinaryReader stream)
	{
		return stream.ReadByte();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "n", Justification = "TODO")]
	public static uint ReadNByteUInt(this BinaryReader stream, ArgInlinedDataSize n)
	{
		return n switch
		{
			ArgInlinedDataSize.OneByte => stream.ReadByte(), 
			ArgInlinedDataSize.TwoBytes => stream.ReadUInt16(), 
			ArgInlinedDataSize.FourBytes => stream.ReadUInt32(), 
			_ => 0u, 
		};
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "n", Justification = "TODO")]
	public static int ReadNByteInt(this BinaryReader stream, ArgInlinedDataSize n)
	{
		return n switch
		{
			ArgInlinedDataSize.OneByte => stream.ReadSByte(), 
			ArgInlinedDataSize.TwoBytes => stream.ReadInt16(), 
			ArgInlinedDataSize.FourBytes => stream.ReadInt32(), 
			_ => 0, 
		};
	}

	public static VmbArg ReadArg(this BinaryReader stream, ArgType expectedType)
	{
		ArgEncoding argEncoding = (ArgEncoding)stream.ReadByte();
		ArgEncoding argEncoding2 = argEncoding & ArgEncoding.TypeEnumMask;
		int num = (int)(argEncoding & ArgEncoding.MicroValueMask);
		if (argEncoding2 == ArgEncoding.InlineData)
		{
			switch (expectedType)
			{
			case ArgType.FloatingPoint64:
				if (3 != (byte)num)
				{
					throw new IOException("Invalid Float64 arg encoding");
				}
				return new VmbArg(stream.ReadDouble());
			case ArgType.FloatingPoint32:
				if (2 != (byte)num)
				{
					throw new IOException("Invalid Float32 arg encoding");
				}
				return new VmbArg(stream.ReadSingle());
			}
		}
		long value = (((argEncoding & ArgEncoding.MultibyteMask) == 0) ? num : stream.ReadNByteInt((ArgInlinedDataSize)num));
		return argEncoding2 switch
		{
			ArgEncoding.InlineData => new VmbArg(value, expectedType), 
			ArgEncoding.LocalRef => new VmbArg(value, ArgType.LocalOffset), 
			ArgEncoding.GlobalRef => new VmbArg(value, ArgType.GlobalOffset), 
			_ => throw new IOException("Invalid arg encoding"), 
		};
	}
}
