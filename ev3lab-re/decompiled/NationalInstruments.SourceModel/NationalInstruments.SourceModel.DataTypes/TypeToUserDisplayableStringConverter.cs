using System;
using System.Collections.Generic;

namespace NationalInstruments.SourceModel.DataTypes;

public static class TypeToUserDisplayableStringConverter
{
	private static readonly Dictionary<Type, Dictionary<TypeStringFormat, string>> _map = GenerateStaticMap();

	private static readonly Dictionary<Type, string> _typeMenuOrderDictionary = GenerateTypeMenuOrderMap();

	private static Dictionary<Type, Dictionary<TypeStringFormat, string>> GenerateStaticMap()
	{
		Dictionary<Type, Dictionary<TypeStringFormat, string>> dictionary = new Dictionary<Type, Dictionary<TypeStringFormat, string>>();
		Dictionary<TypeStringFormat, string> dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "Double Precision Float";
		dictionary2[TypeStringFormat.Short] = "Double";
		dictionary2[TypeStringFormat.Compact] = "Double";
		dictionary2[TypeStringFormat.Minimal] = "DBL";
		dictionary[typeof(double)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "Single Precision Float";
		dictionary2[TypeStringFormat.Short] = "Single";
		dictionary2[TypeStringFormat.Compact] = "Single";
		dictionary2[TypeStringFormat.Minimal] = "SGL";
		dictionary[typeof(float)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "High Precision Decimal";
		dictionary2[TypeStringFormat.Short] = "Decimal";
		dictionary2[TypeStringFormat.Compact] = "Decimal";
		dictionary2[TypeStringFormat.Minimal] = "DEC";
		dictionary[typeof(decimal)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "Signed 8-bit Integer";
		dictionary2[TypeStringFormat.Short] = "Signed 8-bit";
		dictionary2[TypeStringFormat.Compact] = "Int8";
		dictionary2[TypeStringFormat.Minimal] = "I8";
		dictionary[typeof(sbyte)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "Signed 16-bit Integer";
		dictionary2[TypeStringFormat.Short] = "Signed 16-bit";
		dictionary2[TypeStringFormat.Compact] = "Int16";
		dictionary2[TypeStringFormat.Minimal] = "I16";
		dictionary[typeof(short)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "Signed 32-bit Integer";
		dictionary2[TypeStringFormat.Short] = "Signed 32-bit";
		dictionary2[TypeStringFormat.Compact] = "Int32";
		dictionary2[TypeStringFormat.Minimal] = "I32";
		dictionary[typeof(int)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "Signed 64-bit Integer";
		dictionary2[TypeStringFormat.Short] = "Signed 64-bit";
		dictionary2[TypeStringFormat.Compact] = "Int64";
		dictionary2[TypeStringFormat.Minimal] = "I64";
		dictionary[typeof(long)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "Unsigned 8-bit Integer";
		dictionary2[TypeStringFormat.Short] = "Unsigned 8-bit";
		dictionary2[TypeStringFormat.Compact] = "UInt8";
		dictionary2[TypeStringFormat.Minimal] = "U8";
		dictionary[typeof(byte)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "Unsigned 16-bit Integer";
		dictionary2[TypeStringFormat.Short] = "Unsigned 16-bit";
		dictionary2[TypeStringFormat.Compact] = "UInt16";
		dictionary2[TypeStringFormat.Minimal] = "U16";
		dictionary[typeof(ushort)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "Unsigned 32-bit Integer";
		dictionary2[TypeStringFormat.Short] = "Unsigned 32-bit";
		dictionary2[TypeStringFormat.Compact] = "UInt32";
		dictionary2[TypeStringFormat.Minimal] = "U32";
		dictionary[typeof(uint)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "Unsigned 64-bit Integer";
		dictionary2[TypeStringFormat.Short] = "Unsigned 64-bit";
		dictionary2[TypeStringFormat.Compact] = "UInt64";
		dictionary2[TypeStringFormat.Minimal] = "U64";
		dictionary[typeof(ulong)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "String";
		dictionary2[TypeStringFormat.Short] = "String";
		dictionary2[TypeStringFormat.Compact] = "String";
		dictionary2[TypeStringFormat.Minimal] = "STR";
		dictionary[typeof(string)] = dictionary2;
		dictionary2 = new Dictionary<TypeStringFormat, string>();
		dictionary2[TypeStringFormat.Long] = "Boolean";
		dictionary2[TypeStringFormat.Short] = "Boolean";
		dictionary2[TypeStringFormat.Compact] = "Bool";
		dictionary2[TypeStringFormat.Minimal] = "T/F";
		dictionary[typeof(bool)] = dictionary2;
		return dictionary;
	}

	public static string ToDisplayString(Type type, TypeStringFormat format)
	{
		if ((object)type == null)
		{
			return string.Empty;
		}
		Type key = (type.IsArray ? type.GetElementType() : type);
		if (_map.TryGetValue(key, out var value) && value.TryGetValue(format, out var value2))
		{
			if (type.IsArray)
			{
				int arrayRank = type.GetArrayRank();
				string text = new string(',', arrayRank - 1);
				return value2 + "[" + text + "]";
			}
			return value2;
		}
		return type.ToString();
	}

	private static Dictionary<Type, string> GenerateTypeMenuOrderMap()
	{
		Dictionary<Type, string> dictionary = new Dictionary<Type, string>();
		dictionary[typeof(double)] = "00";
		dictionary[typeof(float)] = "10";
		dictionary[typeof(decimal)] = "20";
		dictionary[typeof(long)] = "30";
		dictionary[typeof(int)] = "40";
		dictionary[typeof(short)] = "50";
		dictionary[typeof(sbyte)] = "60";
		dictionary[typeof(ulong)] = "70";
		dictionary[typeof(uint)] = "80";
		dictionary[typeof(ushort)] = "90";
		dictionary[typeof(byte)] = "99";
		return dictionary;
	}

	public static string TypeMenuOrder(Type type)
	{
		if ((object)type == null)
		{
			return string.Empty;
		}
		Type key = (type.IsArray ? type.GetElementType() : type);
		if (_typeMenuOrderDictionary.TryGetValue(key, out var value))
		{
			if (type.IsArray)
			{
				return "2" + value;
			}
			return "0" + value;
		}
		if (type.IsArray)
		{
			return "300" + type.ToString();
		}
		return "100" + type.ToString();
	}
}
