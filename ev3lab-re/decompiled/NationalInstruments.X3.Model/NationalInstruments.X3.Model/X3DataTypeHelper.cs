using System;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.X3.Model;

public static class X3DataTypeHelper
{
	public static X3Type GetX3TypeFromDataType(IDataType dataType)
	{
		if (dataType == null)
		{
			return X3Type.X3Unknown;
		}
		if (dataType == X3SequenceWireDataType.DataType)
		{
			return X3Type.X3Sequence;
		}
		if (dataType.IsArray)
		{
			return GetX3TypeFromDataType(dataType.GetElementType()) switch
			{
				X3Type.X3Numeric => X3Type.X3NumericArray, 
				X3Type.X3Boolean => X3Type.X3BooleanArray, 
				_ => X3Type.X3Unknown, 
			};
		}
		switch (dataType.TypeCode)
		{
		case TypeCode.Boolean:
			return X3Type.X3Boolean;
		case TypeCode.SByte:
		case TypeCode.Byte:
		case TypeCode.Int16:
		case TypeCode.UInt16:
		case TypeCode.Int32:
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return X3Type.X3Numeric;
		case TypeCode.String:
			return X3Type.X3String;
		default:
			return X3Type.X3Unknown;
		}
	}

	public static IDataType GetDataTypeFromX3Type(X3Type x3Type)
	{
		return x3Type switch
		{
			X3Type.X3Numeric => BuiltinDataType.Single, 
			X3Type.X3String => BuiltinDataType.String, 
			X3Type.X3Boolean => BuiltinDataType.Boolean, 
			X3Type.X3Sequence => X3SequenceWireDataType.DataType, 
			X3Type.X3NumericArray => BuiltinDataType.SingleArray1D, 
			X3Type.X3BooleanArray => BuiltinDataType.BooleanArray1D, 
			_ => null, 
		};
	}

	public static bool IsDataTypeCompatable(IDataType sourceType, IDataType destinationType)
	{
		X3Type x3TypeFromDataType = GetX3TypeFromDataType(sourceType);
		X3Type x3TypeFromDataType2 = GetX3TypeFromDataType(destinationType);
		if (x3TypeFromDataType == X3Type.X3Unknown || x3TypeFromDataType == X3Type.X3Unknown)
		{
			return false;
		}
		switch (x3TypeFromDataType)
		{
		case X3Type.X3Unknown:
			return false;
		case X3Type.X3Numeric:
			if (x3TypeFromDataType2 != X3Type.X3Numeric && x3TypeFromDataType2 != X3Type.X3NumericArray)
			{
				return x3TypeFromDataType2 == X3Type.X3String;
			}
			return true;
		case X3Type.X3String:
			return x3TypeFromDataType2 == X3Type.X3String;
		case X3Type.X3Boolean:
			if (x3TypeFromDataType2 != X3Type.X3Boolean && x3TypeFromDataType2 != X3Type.X3Numeric && x3TypeFromDataType2 != X3Type.X3String)
			{
				return x3TypeFromDataType2 == X3Type.X3BooleanArray;
			}
			return true;
		default:
			return x3TypeFromDataType == x3TypeFromDataType2;
		}
	}
}
