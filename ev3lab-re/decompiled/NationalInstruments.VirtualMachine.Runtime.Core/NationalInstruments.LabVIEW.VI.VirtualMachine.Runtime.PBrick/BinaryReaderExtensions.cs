using System.IO;
using System.Text;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public static class BinaryReaderExtensions
{
	private static string ReadStringBytes(this BinaryReader stream)
	{
		byte[] array = new byte[2000];
		int count = 0;
		byte b;
		do
		{
			b = stream.ReadByte();
			array[count++] = b;
		}
		while (b != 0);
		return Encoding.UTF8.GetString(array, 0, count);
	}

	private static int ReadIntValueBytes(this BinaryReader stream, LeadByte leadByte)
	{
		if ((leadByte & LeadByte.LongFormatFlag) != 0)
		{
			return (leadByte & LeadByte.BytesToFollowMask) switch
			{
				LeadByte.OneByteFollows => stream.ReadByte(), 
				LeadByte.TwoBytesFollow => stream.ReadInt16(), 
				LeadByte.BytesToFollowMask => stream.ReadInt32(), 
				_ => throw new IOException("bad byte count encoding"), 
			};
		}
		return (int)(leadByte & LeadByte.ShortValueMask);
	}

	public static PolyArgument ReadArg(this BinaryReader stream, ArgType expectedType)
	{
		LeadByte leadByte = (LeadByte)stream.ReadByte();
		PolyArgument polyArgument = new PolyArgument();
		if ((leadByte & LeadByte.VariableFlag) != 0)
		{
			if ((leadByte & LeadByte.GlobalVariableFlag) != 0)
			{
				polyArgument.ArgType = ArgType.GlobalOffset;
			}
			else
			{
				polyArgument.ArgType = ArgType.LocalOffset;
			}
			polyArgument.IntValue = stream.ReadIntValueBytes(leadByte);
		}
		else if ((leadByte & LeadByte.LongFormatFlag) != 0)
		{
			if ((leadByte & LeadByte.BytesToFollowMask) == 0)
			{
				polyArgument.ArgType = ArgType.String;
				polyArgument.StringValue = stream.ReadStringBytes();
				polyArgument.StringValue = polyArgument.StringValue.Replace('\0', '*');
			}
			else if (expectedType == ArgType.FloatingPoint)
			{
				polyArgument.SingleValue = stream.ReadSingle();
				polyArgument.ArgType = expectedType;
			}
			else
			{
				polyArgument.IntValue = stream.ReadIntValueBytes(leadByte);
				polyArgument.ArgType = expectedType;
			}
		}
		else
		{
			polyArgument.ArgType = expectedType;
			if ((leadByte & LeadByte.GlobalVariableFlag) != 0)
			{
				polyArgument.IntValue = (int)((leadByte & LeadByte.ShortValueMask) | LeadByte.ShortValueNegativeBitsMask);
			}
			else
			{
				polyArgument.IntValue = (int)(leadByte & LeadByte.ShortValueMask);
			}
		}
		return polyArgument;
	}
}
