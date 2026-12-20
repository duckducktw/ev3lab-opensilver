using System;
using System.Collections;
using System.Globalization;
using System.Text;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public static class InlineWriter
{
	public static string ToEncodedText(object dataToEncode)
	{
		return ToEncodedText(dataToEncode, alwaysAppendType: false);
	}

	public static string ToEncodedTextWithoutTypeInEmptyArrays(object dataToEncode)
	{
		return ToEncodedTextCore(dataToEncode, alwaysAppendType: false, includeTypeInEmptyArrays: false);
	}

	public static string ToEncodedText(object dataToEncode, bool alwaysAppendType)
	{
		return ToEncodedTextCore(dataToEncode, alwaysAppendType, includeTypeInEmptyArrays: true);
	}

	private static string ToEncodedTextCore(object dataToEncode, bool alwaysAppendType, bool includeTypeInEmptyArrays)
	{
		if (dataToEncode == null)
		{
			throw new ArgumentNullException("dataToEncode", "Cannot encode null");
		}
		Type type = dataToEncode.GetType();
		switch (Type.GetTypeCode(type))
		{
		case TypeCode.DBNull:
		case TypeCode.Boolean:
		case TypeCode.Char:
		case TypeCode.SByte:
		case TypeCode.Byte:
		case TypeCode.Int16:
		case TypeCode.UInt16:
		case TypeCode.Int32:
		case TypeCode.UInt32:
		case TypeCode.Int64:
		case TypeCode.UInt64:
		case TypeCode.Decimal:
		case TypeCode.DateTime:
			return ConditionallyAppendType(dataToEncode.ToString(), type.Name, alwaysAppendType);
		case TypeCode.Single:
			return ConditionallyAppendType(((float)dataToEncode).ToString("R", CultureInfo.InvariantCulture), type.Name, alwaysAppendType);
		case TypeCode.Double:
			return ConditionallyAppendType(((double)dataToEncode).ToString("R", CultureInfo.InvariantCulture), type.Name, alwaysAppendType);
		case TypeCode.String:
			return ConditionallyAppendType(EscapeStringLiteral(dataToEncode as string), type.Name, alwaysAppendType);
		case TypeCode.Object:
			if (type.IsArray)
			{
				return ConditionallyAppendType(ArrayToEncodedText(dataToEncode as Array, includeTypeInEmptyArrays), type.Name, alwaysAppendType);
			}
			throw new ArgumentException("Encountered an object that we don't know how to encode", "dataToEncode");
		case TypeCode.Empty:
			throw new ArgumentException("Can't encode a void type", "dataToEncode");
		default:
			throw new ArgumentException("Can't encode object: unknown type", "dataToEncode");
		}
	}

	public static string EscapeStringLiteral(string text)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('"');
		foreach (char c in text)
		{
			switch (c)
			{
			case '"':
				stringBuilder.Append("\\\"");
				break;
			case '\\':
				stringBuilder.Append("\\\\");
				break;
			case '\0':
				stringBuilder.Append("\\0");
				break;
			case '\a':
				stringBuilder.Append("\\a");
				break;
			case '\b':
				stringBuilder.Append("\\b");
				break;
			case '\f':
				stringBuilder.Append("\\f");
				break;
			case '\n':
				stringBuilder.Append("\\n");
				break;
			case '\r':
				stringBuilder.Append("\\r");
				break;
			case '\t':
				stringBuilder.Append("\\t");
				break;
			case '\v':
				stringBuilder.Append("\\v");
				break;
			default:
				stringBuilder.Append(c);
				break;
			}
		}
		stringBuilder.Append('"');
		return stringBuilder.ToString();
	}

	public static string ToEncodedType(IDataType dataType)
	{
		if (dataType == BuiltinDataType.Void)
		{
			return "Void";
		}
		switch (dataType.TypeCode)
		{
		case TypeCode.Boolean:
			return "Boolean";
		case TypeCode.Byte:
			return "Byte";
		case TypeCode.Char:
			return "Char";
		case TypeCode.DBNull:
			return "DBNull";
		case TypeCode.DateTime:
			return "DateTime";
		case TypeCode.Decimal:
			return "Decimal";
		case TypeCode.Double:
			return "Double";
		case TypeCode.Empty:
			return "Void";
		case TypeCode.Int16:
			return "Int16";
		case TypeCode.Int32:
			return "Int32";
		case TypeCode.Int64:
			return "Int64";
		case TypeCode.Object:
			if (dataType.IsArray)
			{
				return ToEncodedType(dataType.GetElementType()) + "[" + new string(',', dataType.GetArrayRank() - 1) + "]";
			}
			if (dataType.IsGenericType)
			{
				throw new NotSupportedException("we don't inline generic type definitions");
			}
			if (dataType.IsGenericTypeDefinition)
			{
				throw new NotSupportedException("we don't inline generic type definitions");
			}
			if (dataType.IsEnum)
			{
				throw new NotSupportedException("we don't support enums yet");
			}
			return ((IQualifiedObject)dataType).Name.ToEncodedString();
		case TypeCode.SByte:
			return "SByte";
		case TypeCode.Single:
			return "Single";
		case TypeCode.String:
			return "String";
		case TypeCode.UInt16:
			return "UInt16";
		case TypeCode.UInt32:
			return "UInt32";
		case TypeCode.UInt64:
			return "UInt64";
		default:
			return "void";
		}
	}

	private static string ArrayToEncodedText(Array array, bool includeTypeInEmptyArrays)
	{
		if (!array.GetType().IsArray || array.Rank < 1)
		{
			throw new ArgumentException("Array cannot have a Rank of less than 1.", "array");
		}
		if (array.Length == 0)
		{
			if (includeTypeInEmptyArrays)
			{
				return array.GetType().Name.ToString();
			}
			return "[]";
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (array.Rank > 1)
		{
			stringBuilder.Append("#(" + array.GetLength(0));
			for (int i = 1; i < array.Rank; i++)
			{
				stringBuilder.Append("," + array.GetLength(i));
			}
			stringBuilder.Append(")");
		}
		int[] array2 = new int[array.Rank];
		for (int j = 0; j < array.Rank; j++)
		{
			array2[j] = array.GetLength(j);
		}
		IEnumerator enumerator = array.GetEnumerator();
		enumerator.MoveNext();
		int k = 0;
		try
		{
			while (k >= 0 && array2[k] > 0)
			{
				for (; k < array.Rank - 1; k++)
				{
					if (array2[k] == array.GetLength(k))
					{
						stringBuilder.Append("[");
					}
					array2[k]--;
				}
				stringBuilder.Append("[");
				while (array2[k] > 0)
				{
					stringBuilder.Append(ToEncodedText(enumerator.Current));
					enumerator.MoveNext();
					array2[k]--;
					if (array2[k] > 0)
					{
						stringBuilder.Append(",");
					}
				}
				stringBuilder.Append("]");
				array2[k] = array.GetLength(k);
				k--;
				while (k >= 0 && array2[k] == 0)
				{
					stringBuilder.Append("]");
					array2[k] = array.GetLength(k);
					k--;
				}
				if (k >= 0 && array2[k] > 0)
				{
					stringBuilder.Append(",");
				}
			}
		}
		catch (InvalidOperationException innerException)
		{
			throw new InvalidOperationException("The array count didn't match the dimensions of the array.", innerException);
		}
		return stringBuilder.ToString();
	}

	private static string ConditionallyAppendType(string data, string typeName, bool append)
	{
		if (append)
		{
			return data + " : " + typeName;
		}
		return data;
	}
}
