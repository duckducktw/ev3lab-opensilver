using System;
using System.Globalization;

namespace NationalInstruments.SourceModel.DataTypes;

public static class NumericDataTypeHelper
{
	public static bool IsSignedInteger(this IDataType type)
	{
		switch (type.TypeCode)
		{
		case TypeCode.SByte:
		case TypeCode.Int16:
		case TypeCode.Int32:
		case TypeCode.Int64:
			return true;
		default:
			return false;
		}
	}

	public static bool IsUnsignedInteger(this IDataType type)
	{
		switch (type.TypeCode)
		{
		case TypeCode.Byte:
		case TypeCode.UInt16:
		case TypeCode.UInt32:
		case TypeCode.UInt64:
			return true;
		default:
			return false;
		}
	}

	public static bool IsInteger(this IDataType type)
	{
		if (!type.IsSignedInteger())
		{
			return type.IsUnsignedInteger();
		}
		return true;
	}

	public static bool IsFloatingPoint(this IDataType type)
	{
		switch (type.TypeCode)
		{
		case TypeCode.Single:
		case TypeCode.Double:
			return true;
		default:
			return false;
		}
	}

	public static bool IsComplex(this IDataType type)
	{
		if (type != BuiltinDataType.ComplexDouble)
		{
			return type == BuiltinDataType.ComplexSingle;
		}
		return true;
	}

	public static bool IsNumeric(this IDataType type)
	{
		if (!type.IsInteger() && !type.IsFloatingPoint())
		{
			return type.IsComplex();
		}
		return true;
	}

	public static IDataType PromoteFloatToComplex(this IDataType type)
	{
		return type.TypeCode switch
		{
			TypeCode.Single => BuiltinDataType.ComplexSingle, 
			TypeCode.Double => BuiltinDataType.ComplexDouble, 
			_ => type, 
		};
	}

	public static IDataType DemoteComplexToFloat(this IDataType type)
	{
		if (type == BuiltinDataType.ComplexSingle)
		{
			return BuiltinDataType.Single;
		}
		if (type == BuiltinDataType.ComplexDouble)
		{
			return BuiltinDataType.Double;
		}
		return type;
	}

	public static int SizeOfNumericType(this IDataType type)
	{
		return type.TypeCode switch
		{
			TypeCode.SByte => 1, 
			TypeCode.Byte => 1, 
			TypeCode.Int16 => 2, 
			TypeCode.UInt16 => 2, 
			TypeCode.Int32 => 4, 
			TypeCode.UInt32 => 4, 
			TypeCode.Int64 => 8, 
			TypeCode.UInt64 => 8, 
			TypeCode.Single => 4, 
			TypeCode.Double => 8, 
			_ => throw new ArgumentException("Can only get the size of numeric types"), 
		};
	}

	public static object ParseNumber(this IDataType destinationType, string sourceText)
	{
		return destinationType.TypeCode switch
		{
			TypeCode.SByte => (object)sbyte.Parse(sourceText, NumberStyles.Any, CultureInfo.InvariantCulture), 
			TypeCode.Int16 => short.Parse(sourceText, NumberStyles.Any, CultureInfo.InvariantCulture), 
			TypeCode.Int32 => int.Parse(sourceText, NumberStyles.Any, CultureInfo.InvariantCulture), 
			TypeCode.Int64 => long.Parse(sourceText, NumberStyles.Any, CultureInfo.InvariantCulture), 
			TypeCode.Byte => byte.Parse(sourceText, NumberStyles.Any, CultureInfo.InvariantCulture), 
			TypeCode.UInt16 => ushort.Parse(sourceText, NumberStyles.Any, CultureInfo.InvariantCulture), 
			TypeCode.UInt32 => uint.Parse(sourceText, NumberStyles.Any, CultureInfo.InvariantCulture), 
			TypeCode.UInt64 => ulong.Parse(sourceText, NumberStyles.Any, CultureInfo.InvariantCulture), 
			TypeCode.Single => float.Parse(sourceText, NumberStyles.Any, CultureInfo.InvariantCulture), 
			TypeCode.Double => double.Parse(sourceText, NumberStyles.Any, CultureInfo.InvariantCulture), 
			_ => throw new ArgumentException(destinationType.ToString() + " is not a numeric type", "destinationType"), 
		};
	}
}
