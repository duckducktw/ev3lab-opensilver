using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public static class BinaryWriterExtensions
{
	public static void WriteIntArgument(this BinaryWriter stream, int argument, ArgType argumentType, bool isHandle, int parameterLength)
	{
		byte b = argumentType switch
		{
			ArgType.GlobalOffset => (byte)96, 
			ArgType.LocalOffset => (byte)64, 
			_ => (byte)0, 
		};
		if (isHandle)
		{
			b |= 0x10;
			if (parameterLength == 1)
			{
				parameterLength = 2;
			}
		}
		switch (parameterLength)
		{
		case 1:
			stream.Write((byte)(b | ((byte)argument & 0x3F)));
			break;
		case 2:
			stream.Write((byte)(b | 0x81));
			stream.Write((byte)argument);
			break;
		case 3:
			stream.Write((byte)(b | 0x82));
			stream.Write((short)argument);
			break;
		case 5:
			stream.Write((byte)(b | 0x83));
			stream.Write(argument);
			break;
		default:
			throw new IOException("Invalid numeric value.");
		}
	}

	public static void WriteIntArgument(this BinaryWriter stream, int argument, ArgType argumentType)
	{
		stream.WriteIntArgument(argument, argumentType, isHandle: false);
	}

	public static void WriteIntArgument(this BinaryWriter stream, int argument, ArgType argumentType, bool isHandle)
	{
		stream.WriteIntArgument(argument, argumentType, isHandle, ArgSize(argument));
	}

	public static void WriteOpCode(this BinaryWriter stream, PBrickOpCode opCode)
	{
		if (opCode <= PBrickOpCode.opFAIL)
		{
			stream.Write((byte)opCode);
			return;
		}
		byte[] bytes = BitConverter.GetBytes((ushort)opCode);
		stream.Write(bytes[1]);
		stream.Write(bytes[0]);
	}

	public static void WriteStringArgument(this BinaryWriter writer, string value)
	{
		writer.Write((byte)128);
		byte[] bytes = Latin1Encoder.GetBytes(value);
		writer.Write(bytes);
	}

	public static void WriteFloatArgument(this BinaryWriter stream, float value)
	{
		stream.Write((byte)131);
		stream.Write(value);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	public static int ArgSize(int value)
	{
		if (value >= -32 && value <= 31)
		{
			return 1;
		}
		if (value >= -128 && value <= 127)
		{
			return 2;
		}
		if (value >= -32768 && value <= 32767)
		{
			return 3;
		}
		return 5;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	public static int ArgSize(float value)
	{
		return 5;
	}
}
