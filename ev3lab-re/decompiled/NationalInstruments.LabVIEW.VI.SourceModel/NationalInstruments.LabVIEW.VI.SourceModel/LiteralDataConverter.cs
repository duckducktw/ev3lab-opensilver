using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class LiteralDataConverter
{
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Coerse", Justification = "TODO")]
	public static object Coerse(object data, IDataType dataType, IDataType typeToCoerseTo, CultureInfo cultureInfo)
	{
		if (dataType.TypeCode == typeToCoerseTo.TypeCode)
		{
			return data;
		}
		if (dataType.IsFloatingPoint() || typeToCoerseTo.IsFloatingPoint())
		{
			return CoerseBoxedData(data, dataType, typeToCoerseTo);
		}
		if (data is ulong)
		{
			return CoerseInteger((ulong)data, typeToCoerseTo);
		}
		if (data is long)
		{
			return CoerseInteger((long)data, typeToCoerseTo);
		}
		return CoerseInteger(Convert.ToInt64(data, cultureInfo), typeToCoerseTo);
	}

	private static object CoerseBoxedData(object data, IDataType dataType, IDataType typeToCoerseTo)
	{
		if (dataType.IsInteger() && typeToCoerseTo.IsInteger())
		{
			if (data is ulong)
			{
				return CoerseInteger((ulong)data, typeToCoerseTo);
			}
			return CoerseInteger((long)data, typeToCoerseTo);
		}
		return DataServices.ConvertData(data, typeToCoerseTo);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM005:BranchVariableMustBeInRangeOfCondition", Justification = "TODO")]
	private static object CoerseInteger(ulong data, IDataType typeToCoerseTo)
	{
		ulong largestValue = GetLargestValue(typeToCoerseTo);
		long smallestValue = GetSmallestValue(typeToCoerseTo);
		if (data >= largestValue)
		{
			return DataServices.ConvertData(largestValue, typeToCoerseTo);
		}
		if (data < 0 && (long)data <= smallestValue)
		{
			return DataServices.ConvertData(smallestValue, typeToCoerseTo);
		}
		return DataServices.ConvertData(data, typeToCoerseTo);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM005:BranchVariableMustBeInRangeOfCondition", Justification = "TODO")]
	private static object CoerseInteger(long data, IDataType typeToCoerseTo)
	{
		if (typeToCoerseTo.TypeCode != TypeCode.UInt64)
		{
			ulong largestValue = GetLargestValue(typeToCoerseTo);
			if (data >= (long)largestValue)
			{
				return DataServices.ConvertData(largestValue, typeToCoerseTo);
			}
		}
		long smallestValue = GetSmallestValue(typeToCoerseTo);
		if (data < 0 && data <= smallestValue)
		{
			return DataServices.ConvertData(smallestValue, typeToCoerseTo);
		}
		return DataServices.ConvertData(data, typeToCoerseTo);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "GetLargestIntegerValue", Justification = "TODO")]
	private static ulong GetLargestValue(IDataType type)
	{
		return type.TypeCode switch
		{
			TypeCode.Byte => 255uL, 
			TypeCode.SByte => 127uL, 
			TypeCode.Int16 => 32767uL, 
			TypeCode.UInt16 => 65535uL, 
			TypeCode.Int32 => 2147483647uL, 
			TypeCode.UInt32 => 4294967295uL, 
			TypeCode.Int64 => 9223372036854775807uL, 
			TypeCode.UInt64 => ulong.MaxValue, 
			_ => throw new InvalidOperationException("GetLargestIntegerValue - Invalid type"), 
		};
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "GetSmallestIntegerValue", Justification = "TODO")]
	private static long GetSmallestValue(IDataType type)
	{
		return type.TypeCode switch
		{
			TypeCode.Byte => 0L, 
			TypeCode.SByte => -128L, 
			TypeCode.Int16 => -32768L, 
			TypeCode.UInt16 => 0L, 
			TypeCode.Int32 => -2147483648L, 
			TypeCode.UInt32 => 0L, 
			TypeCode.Int64 => long.MinValue, 
			TypeCode.UInt64 => 0L, 
			_ => throw new InvalidOperationException("GetSmallestIntegerValue - Invalid type"), 
		};
	}
}
