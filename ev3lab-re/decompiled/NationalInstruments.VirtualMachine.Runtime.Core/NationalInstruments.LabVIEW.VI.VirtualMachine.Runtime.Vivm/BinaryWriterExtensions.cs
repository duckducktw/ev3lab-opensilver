using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.Vivm;

public static class BinaryWriterExtensions
{
	public static void WriteOpCode(this BinaryWriter stream, OpCode opCode)
	{
		stream.Write((byte)opCode);
	}

	public static void WriteInstruction(this BinaryWriter stream, OpCode opCode, VmbArg argument1, VmbArg argument2)
	{
		stream.Write((byte)opCode);
		stream.WriteArg(argument1);
		stream.WriteArg(argument2);
	}

	public static void WriteInstruction(this BinaryWriter stream, OpCode opCode, VmbArg argument1, VmbArg argument2, VmbArg argument3)
	{
		stream.Write((byte)opCode);
		stream.WriteArg(argument1);
		stream.WriteArg(argument2);
		stream.WriteArg(argument3);
	}

	public static void WriteType(this BinaryWriter stream, TypePrim typePrim)
	{
		stream.Write((byte)typePrim);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Vbw", Justification = "TODO")]
	public static void WriteVbwUInt(this BinaryWriter stream, int value)
	{
		if (value < 0)
		{
			throw new IOException("Invalid numeric value.");
		}
		if (value <= 127)
		{
			stream.Write((byte)value);
		}
		else if (value <= 255)
		{
			stream.Write((byte)128);
			stream.Write((byte)value);
		}
		else if (value <= 65535)
		{
			stream.Write((byte)129);
			stream.Write((ushort)value);
		}
		else
		{
			stream.Write((byte)130);
			stream.Write(value);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Vbw", Justification = "TODO")]
	public static int GetVbwUInt32Size(int size)
	{
		if (size < 0)
		{
			throw new InvalidOperationException("Invalid numeric value");
		}
		if (size <= 127)
		{
			return 1;
		}
		if (size <= 255)
		{
			return 2;
		}
		if (size <= 65535)
		{
			return 3;
		}
		return 5;
	}

	public static void WriteConstArgBytes(this BinaryWriter stream, byte[] constValue)
	{
		stream.Write((byte)133);
		stream.WriteVbwUInt(constValue.Length);
		stream.Write(constValue);
	}

	public static void WriteConstArgBytes(this BinaryWriter stream, float constValue)
	{
		stream.Write((byte)130);
		stream.Write(constValue);
	}

	public static void WriteConstArgBytes(this BinaryWriter stream, uint constValue)
	{
		stream.WriteConstArgBytes((int)constValue);
	}

	public static void WriteConstArgBytes(this BinaryWriter stream, string value)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		stream.WriteConstArgBytes(bytes);
	}

	public static void WriteConstArgBytes(this BinaryWriter stream, double value)
	{
		stream.Write((byte)131);
		stream.Write(value);
	}

	public static void WriteConstArgBytes(this BinaryWriter stream, int value)
	{
		stream.WriteArg(new VmbArg(value, ArgType.Integer));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "ccode", Justification = "TODO")]
	public static void WriteArg(this BinaryWriter stream, ConditionCode ccode)
	{
		stream.WriteConstArgBytes((int)ccode);
	}

	public static void WriteArg(this BinaryWriter stream, VmbArg argument)
	{
		ArgType argType;
		ArgEncoding argEncoding;
		switch (argument.ArgType)
		{
		case ArgType.FloatingPoint32:
		case ArgType.FloatingPoint64:
			argEncoding = ArgEncoding.InlineData;
			argType = argument.ArgType;
			break;
		case ArgType.Integer:
		case ArgType.ProgramOffset:
		case ArgType.ConditionCode:
			argEncoding = ArgEncoding.InlineData;
			argType = ArgType.Integer;
			break;
		case ArgType.LocalOffset:
			argEncoding = ArgEncoding.LocalRef;
			argType = ArgType.Integer;
			break;
		case ArgType.GlobalOffset:
			argEncoding = ArgEncoding.GlobalRef;
			argType = ArgType.Integer;
			break;
		default:
			throw new InvalidOperationException("Bad argument encoding");
		}
		switch (argType)
		{
		case ArgType.Integer:
		{
			int integerValue = argument.IntegerValue;
			if ((long)integerValue <= 31L)
			{
				stream.Write((byte)((uint)argEncoding | (uint)(byte)integerValue));
				break;
			}
			argEncoding |= ArgEncoding.MultibyteMask;
			if (integerValue <= 255)
			{
				stream.Write((byte)argEncoding);
				stream.Write((byte)integerValue);
			}
			else if (integerValue <= 65535)
			{
				stream.Write((byte)(argEncoding | (ArgEncoding)1));
				stream.Write((ushort)integerValue);
			}
			else
			{
				stream.Write((byte)(argEncoding | (ArgEncoding)2));
				stream.Write((uint)integerValue);
			}
			break;
		}
		case ArgType.FloatingPoint32:
			stream.WriteConstArgBytes(argument.Float32Value);
			break;
		case ArgType.FloatingPoint64:
			stream.WriteConstArgBytes(argument.Float64Value);
			break;
		}
	}
}
