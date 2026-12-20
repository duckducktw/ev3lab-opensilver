using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base;

public class ConfiguredValueUtilities
{
	private const NumberStyles ParsingNumberStyles = NumberStyles.Any;

	public const char UserValueArrayBegin = '[';

	public const char UserValueArrayEnd = ']';

	public const char UserValueArraySeparator = ';';

	public static string CreateUserValueArrayStringFromUserValueElements(IEnumerable<string> userValueElements)
	{
		return '[' + string.Join(';'.ToString(), userValueElements) + ']';
	}

	public static double DoubleParse(string userValueString)
	{
		if (!TryParseUserValueString(userValueString, BuiltinDataType.Double, out var value))
		{
			throw new FormatException("userValueString can't be parsed: " + userValueString);
		}
		return (double)value;
	}

	public static int IntParse(string userValueString)
	{
		if (!TryParseUserValueString(userValueString, BuiltinDataType.Int32, out var value))
		{
			throw new FormatException("userValueString can't be parsed: " + userValueString);
		}
		return (int)value;
	}

	public static bool TryParseUserValueString(string userValueString, IDataType dataType, out object value)
	{
		if (dataType == null || userValueString == null)
		{
			value = null;
			return false;
		}
		if (Helpers.IsMac && X3Localizer.Culture.Name == "sv")
		{
			userValueString = userValueString.Replace('-', '−');
		}
		if (dataType.Equals(BuiltinDataType.Single))
		{
			if (float.TryParse(userValueString, NumberStyles.Any, X3Localizer.CultureForNumericTypes, out var result))
			{
				value = result;
				return true;
			}
		}
		else if (dataType.Equals(BuiltinDataType.Double))
		{
			if (double.TryParse(userValueString, NumberStyles.Any, X3Localizer.CultureForNumericTypes, out var result2))
			{
				value = result2;
				return true;
			}
		}
		else if (dataType.Equals(BuiltinDataType.SByte))
		{
			if (sbyte.TryParse(userValueString, NumberStyles.Any, X3Localizer.CultureForNumericTypes, out var result3))
			{
				value = result3;
				return true;
			}
		}
		else if (dataType.Equals(BuiltinDataType.Byte))
		{
			if (byte.TryParse(userValueString, NumberStyles.Any, X3Localizer.CultureForNumericTypes, out var result4))
			{
				value = result4;
				return true;
			}
		}
		else if (dataType.Equals(BuiltinDataType.Int32))
		{
			if (int.TryParse(userValueString, NumberStyles.Any, X3Localizer.CultureForNumericTypes, out var result5))
			{
				value = result5;
				return true;
			}
		}
		else if (dataType.Equals(BuiltinDataType.UInt32))
		{
			if (uint.TryParse(userValueString, NumberStyles.Any, X3Localizer.CultureForNumericTypes, out var result6))
			{
				value = result6;
				return true;
			}
		}
		else if (dataType.Equals(BuiltinDataType.Int16))
		{
			if (short.TryParse(userValueString, NumberStyles.Any, X3Localizer.CultureForNumericTypes, out var result7))
			{
				value = result7;
				return true;
			}
		}
		else if (dataType.Equals(BuiltinDataType.UInt16))
		{
			if (ushort.TryParse(userValueString, NumberStyles.Any, X3Localizer.CultureForNumericTypes, out var result8))
			{
				value = result8;
				return true;
			}
		}
		else if (dataType.Equals(BuiltinDataType.Boolean))
		{
			if (bool.TryParse(userValueString, out var result9))
			{
				value = result9;
				return true;
			}
			if (userValueString.Length == 1)
			{
				if (userValueString[0] == '0')
				{
					value = false;
					return true;
				}
				if (userValueString[0] == '1')
				{
					value = true;
					return true;
				}
			}
		}
		else
		{
			if (dataType.Equals(BuiltinDataType.String))
			{
				value = userValueString;
				return true;
			}
			if (dataType.IsArray && userValueString != null)
			{
				userValueString = userValueString.Trim();
				if (userValueString.Length >= 2 && userValueString[0] == '[' && userValueString[userValueString.Length - 1] == ']')
				{
					userValueString = userValueString.Substring(1, userValueString.Length - 2);
					IEnumerable<string> enumerable = ((!string.IsNullOrEmpty(userValueString)) ? userValueString.Split(new char[1] { ';' }) : Enumerable.Empty<string>());
					List<object> list = new List<object>();
					bool flag = true;
					foreach (string item in enumerable)
					{
						if (TryParseUserValueString(item, dataType.GetElementType(), out var value2))
						{
							list.Add(value2);
							continue;
						}
						flag = false;
						break;
					}
					if (flag)
					{
						Array array = Array.CreateInstance(dataType.GetElementType().CompiledType, list.Count);
						list.ToArray().CopyTo(array, 0);
						value = array;
						return true;
					}
				}
			}
		}
		value = null;
		return false;
	}

	public static string GetUserValueString(object value)
	{
		if (value == null)
		{
			return null;
		}
		if (value == WiredValue.Singleton)
		{
			return "Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF";
		}
		IDataType dataType = value.GetDataType();
		if (dataType.Equals(BuiltinDataType.Boolean))
		{
			if ((bool)value)
			{
				return GeneralEditor.BooleanTrue;
			}
			return GeneralEditor.BooleanFalse;
		}
		if (dataType.Equals(BuiltinDataType.String))
		{
			return (string)value;
		}
		if (dataType.IsArray)
		{
			IEnumerable<object> source = ((Array)value).Cast<object>();
			IEnumerable<string> userValueElements = source.Select((object t) =>
			{
				if (!(t is bool))
				{
					return GetUserValueString(t);
				}
				return (!(bool)t) ? "0" : "1";
			});
			return CreateUserValueArrayStringFromUserValueElements(userValueElements);
		}
		string text = null;
		if (dataType.Equals(BuiltinDataType.Single))
		{
			text = ((float)value).ToString(X3Localizer.CultureForNumericTypes);
		}
		else if (dataType.Equals(BuiltinDataType.Int32))
		{
			text = ((int)value).ToString(X3Localizer.CultureForNumericTypes);
		}
		else if (dataType.Equals(BuiltinDataType.Double))
		{
			text = ((double)value).ToString(X3Localizer.CultureForNumericTypes);
		}
		else if (dataType.Equals(BuiltinDataType.SByte))
		{
			text = ((sbyte)value).ToString(X3Localizer.CultureForNumericTypes);
		}
		else if (dataType.Equals(BuiltinDataType.Byte))
		{
			text = ((byte)value).ToString(X3Localizer.CultureForNumericTypes);
		}
		else if (dataType.Equals(BuiltinDataType.UInt32))
		{
			text = ((uint)value).ToString(X3Localizer.CultureForNumericTypes);
		}
		else if (dataType.Equals(BuiltinDataType.UInt16))
		{
			text = ((ushort)value).ToString(X3Localizer.CultureForNumericTypes);
		}
		else
		{
			if (!dataType.Equals(BuiltinDataType.Int16))
			{
				throw new ArgumentException("Unsupported type in GetUserValueString");
			}
			text = ((short)value).ToString(X3Localizer.CultureForNumericTypes);
		}
		if (Helpers.IsMac && X3Localizer.Culture.Name == "sv")
		{
			text = text.Replace('−', '-');
		}
		return text;
	}

	public static string GetFormattedNumericUserValueString(string format, params object[] args)
	{
		string text = string.Format(X3Localizer.CultureForNumericTypes, format, args);
		if (Helpers.IsMac && X3Localizer.Culture.Name == "sv")
		{
			text = text.Replace('−', '-');
		}
		return text;
	}

	public static string TryGetUserValueStringFromSerializedValueString(string serializedValueString, IDataType dataType)
	{
		if (X3Serialization.TryParse(serializedValueString, dataType, out var result))
		{
			return GetUserValueString(result);
		}
		return null;
	}

	public static string GetSerializedValueStringFromUserValueString(string userValueString, IDataType dataType)
	{
		if (TryParseUserValueString(userValueString, dataType, out var value))
		{
			return X3Serialization.NullSafeSerialize(value);
		}
		return null;
	}
}
