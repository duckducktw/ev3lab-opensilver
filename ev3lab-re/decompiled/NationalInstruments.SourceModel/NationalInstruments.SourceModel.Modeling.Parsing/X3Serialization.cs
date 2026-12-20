using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public static class X3Serialization
{
	private const NumberStyles ParsingNumberStyles = NumberStyles.Any;

	private const char ArrayBegin = '[';

	private const char ArrayEnd = ']';

	private const char ArraySeparator = ',';

	private static readonly CultureInfo _parsingCultureInfo = CultureInfo.InvariantCulture;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static bool ParseBoolean(string s)
	{
		return bool.Parse(s);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static bool TryParseBoolean(string s, out bool result)
	{
		return bool.TryParse(s, out result);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static float ParseSingle(string s)
	{
		return float.Parse(s, NumberStyles.Any, _parsingCultureInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static bool TryParseSingle(string s, out float result)
	{
		return float.TryParse(s, NumberStyles.Any, _parsingCultureInfo, out result);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static double ParseDouble(string s)
	{
		return double.Parse(s, NumberStyles.Any, _parsingCultureInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static bool TryParseDouble(string s, out double result)
	{
		return double.TryParse(s, NumberStyles.Any, _parsingCultureInfo, out result);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static int ParseInt32(string s)
	{
		return int.Parse(s, NumberStyles.Any, _parsingCultureInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static bool TryParseInt32(string s, out int result)
	{
		return int.TryParse(s, NumberStyles.Any, _parsingCultureInfo, out result);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static uint ParseUInt32(string s)
	{
		return uint.Parse(s, NumberStyles.Any, _parsingCultureInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static bool TryParseUInt32(string s, out uint result)
	{
		return uint.TryParse(s, NumberStyles.Any, _parsingCultureInfo, out result);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static short ParseInt16(string s)
	{
		return short.Parse(s, NumberStyles.Any, _parsingCultureInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static bool TryParseInt16(string s, out short result)
	{
		return short.TryParse(s, NumberStyles.Any, _parsingCultureInfo, out result);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static ushort ParseUInt16(string s)
	{
		return ushort.Parse(s, NumberStyles.Any, _parsingCultureInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static bool TryParseUInt16(string s, out ushort result)
	{
		return ushort.TryParse(s, NumberStyles.Any, _parsingCultureInfo, out result);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static byte ParseByte(string s)
	{
		return byte.Parse(s, NumberStyles.Any, _parsingCultureInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static bool TryParseByte(string s, out byte result)
	{
		return byte.TryParse(s, NumberStyles.Any, _parsingCultureInfo, out result);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static sbyte ParseSByte(string s)
	{
		return sbyte.Parse(s, NumberStyles.Any, _parsingCultureInfo);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static bool TryParseSByte(string s, out sbyte result)
	{
		return sbyte.TryParse(s, NumberStyles.Any, _parsingCultureInfo, out result);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static string ParseString(string s)
	{
		return s;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static bool TryParseString(string s, out string result)
	{
		result = s;
		return true;
	}

	private static bool TryParseArray(string s, IDataType elementDataType, out Array value)
	{
		IEnumerable<string> arrayEntries = GetArrayEntries(s);
		if (arrayEntries != null)
		{
			List<object> list = new List<object>();
			bool flag = true;
			foreach (string item in arrayEntries)
			{
				if (TryParse(item, elementDataType, out var result))
				{
					list.Add(result);
					continue;
				}
				flag = false;
				break;
			}
			if (flag)
			{
				Array array = Array.CreateInstance(elementDataType.CompiledType, list.Count);
				list.ToArray().CopyTo(array, 0);
				value = array;
				return true;
			}
		}
		value = null;
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	[SuppressMessage("Microsoft.Design", "CA1007:UseGenericsWhereAppropriate", Justification = "Leave me alone")]
	public static bool TryParse(string s, IDataType dataType, out object result)
	{
		result = null;
		if (dataType == BuiltinDataType.Boolean)
		{
			bool flag = TryParseBoolean(s, out var result2);
			if (flag)
			{
				result = result2;
			}
			return flag;
		}
		if (dataType == BuiltinDataType.Int32)
		{
			bool flag2 = TryParseInt32(s, out var result3);
			if (flag2)
			{
				result = result3;
			}
			return flag2;
		}
		if (dataType == BuiltinDataType.UInt32)
		{
			bool flag3 = TryParseUInt32(s, out var result4);
			if (flag3)
			{
				result = result4;
			}
			return flag3;
		}
		if (dataType == BuiltinDataType.Int16)
		{
			bool flag4 = TryParseInt16(s, out var result5);
			if (flag4)
			{
				result = result5;
			}
			return flag4;
		}
		if (dataType == BuiltinDataType.UInt16)
		{
			bool flag5 = TryParseUInt16(s, out var result6);
			if (flag5)
			{
				result = result6;
			}
			return flag5;
		}
		if (dataType == BuiltinDataType.Single)
		{
			bool flag6 = TryParseSingle(s, out var result7);
			if (flag6)
			{
				result = result7;
			}
			return flag6;
		}
		if (dataType == BuiltinDataType.Double)
		{
			bool flag7 = TryParseDouble(s, out var result8);
			if (flag7)
			{
				result = result8;
			}
			return flag7;
		}
		if (dataType == BuiltinDataType.Byte)
		{
			bool flag8 = TryParseByte(s, out var result9);
			if (flag8)
			{
				result = result9;
			}
			return flag8;
		}
		if (dataType == BuiltinDataType.SByte)
		{
			bool flag9 = TryParseSByte(s, out var result10);
			if (flag9)
			{
				result = result10;
			}
			return flag9;
		}
		if (dataType == BuiltinDataType.String)
		{
			bool flag10 = TryParseString(s, out var result11);
			if (flag10)
			{
				result = result11;
			}
			return flag10;
		}
		if (dataType.HasElementType)
		{
			bool flag11 = TryParseArray(s, dataType.GetElementType(), out var value);
			if (flag11)
			{
				result = value;
			}
			return flag11;
		}
		throw new ArgumentException("Unsupported dataType: " + ((dataType != null) ? dataType.ToString() : "null"));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static object NullSafeParse(string s, IDataType dataType)
	{
		if (s == null)
		{
			return null;
		}
		return Parse(s, dataType);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static object Parse(string s, IDataType dataType)
	{
		if (TryParse(s, dataType, out var result))
		{
			return result;
		}
		throw new InvalidParseException("TryParse failed");
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "o", Justification = "Leave me alone")]
	public static string NullSafeSerialize(object o)
	{
		if (o == null)
		{
			return null;
		}
		return Serialize(o);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "o", Justification = "Leave me alone")]
	public static string Serialize(object o)
	{
		IDataType dataType = o.GetDataType();
		if (dataType == BuiltinDataType.String)
		{
			return (string)o;
		}
		if (dataType == BuiltinDataType.Int32)
		{
			return ((int)o).ToString(_parsingCultureInfo);
		}
		if (dataType == BuiltinDataType.UInt32)
		{
			return ((uint)o).ToString(_parsingCultureInfo);
		}
		if (dataType == BuiltinDataType.Int16)
		{
			return ((short)o).ToString(_parsingCultureInfo);
		}
		if (dataType == BuiltinDataType.UInt16)
		{
			return ((ushort)o).ToString(_parsingCultureInfo);
		}
		if (dataType == BuiltinDataType.Single)
		{
			return ((float)o).ToString(_parsingCultureInfo);
		}
		if (dataType == BuiltinDataType.Double)
		{
			return ((double)o).ToString(_parsingCultureInfo);
		}
		if (dataType == BuiltinDataType.Boolean)
		{
			return ((bool)o).ToString(_parsingCultureInfo);
		}
		if (dataType == BuiltinDataType.Byte)
		{
			return ((byte)o).ToString(_parsingCultureInfo);
		}
		if (dataType == BuiltinDataType.SByte)
		{
			return ((sbyte)o).ToString(_parsingCultureInfo);
		}
		if (dataType.IsArray)
		{
			IEnumerable<object> source = ((Array)o).Cast<object>();
			IEnumerable<string> userValueElements = source.Select((object t) => Serialize(t));
			return CreateSerializedArrayStringFromSerializedElements(userValueElements);
		}
		throw new ArgumentException("Unsupported dataType: " + ((dataType != null) ? dataType.ToString() : "null"));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s", Justification = "Leave me alone")]
	public static IEnumerable<string> GetArrayEntries(string s)
	{
		if (s != null)
		{
			s = s.Trim();
			if (s.Length >= 2 && s[0] == '[' && s[s.Length - 1] == ']')
			{
				if (s.Length == 2)
				{
					return Enumerable.Empty<string>();
				}
				return s.Substring(1, s.Length - 2).Split(new char[1] { ',' });
			}
		}
		return null;
	}

	public static string CreateSerializedArrayStringFromSerializedElements(IEnumerable<string> userValueElements)
	{
		return '[' + string.Join(','.ToString(), userValueElements) + ']';
	}
}
