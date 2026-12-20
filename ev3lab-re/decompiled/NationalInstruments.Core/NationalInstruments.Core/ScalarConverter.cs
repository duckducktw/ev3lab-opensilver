using System;
using System.Collections.Generic;
using System.Globalization;

namespace NationalInstruments.Core;

public class ScalarConverter
{
	private delegate object DataTypeDelegate(string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode);

	private delegate bool TryParsePrototype<T>(string s, NumberStyles style, IFormatProvider provider, out T result);

	private static Dictionary<Type, DataTypeDelegate> _actions;

	static ScalarConverter()
	{
		_actions = new Dictionary<Type, DataTypeDelegate>();
		_actions.Add(typeof(float), HandleSingle);
		_actions.Add(typeof(double), HandleDouble);
		_actions.Add(typeof(byte), (string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode) => ParseType<byte>(text, GetNumericStyleForInteger(tokenizerMode), cultureInfo, byte.TryParse));
		_actions.Add(typeof(sbyte), (string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode) => ParseType<sbyte>(text, GetNumericStyleForInteger(tokenizerMode), cultureInfo, sbyte.TryParse));
		_actions.Add(typeof(short), (string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode) => ParseType<short>(text, GetNumericStyleForInteger(tokenizerMode), cultureInfo, short.TryParse));
		_actions.Add(typeof(ushort), (string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode) => ParseType<ushort>(text, GetNumericStyleForInteger(tokenizerMode), cultureInfo, ushort.TryParse));
		_actions.Add(typeof(int), (string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode) => ParseType<int>(text, GetNumericStyleForInteger(tokenizerMode), cultureInfo, int.TryParse));
		_actions.Add(typeof(uint), (string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode) => ParseType<uint>(text, GetNumericStyleForInteger(tokenizerMode), cultureInfo, uint.TryParse));
		_actions.Add(typeof(long), (string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode) => ParseType<long>(text, GetNumericStyleForInteger(tokenizerMode), cultureInfo, long.TryParse));
		_actions.Add(typeof(ulong), (string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode) => ParseType<ulong>(text, GetNumericStyleForInteger(tokenizerMode), cultureInfo, ulong.TryParse));
		_actions.Add(typeof(bool), (string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode) => (!bool.TryParse(text, out var result)) ? null : ((object)result));
	}

	private static object HandleSingle(string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode)
	{
		if (string.Equals(text.ToLower(cultureInfo), "inf"))
		{
			return float.PositiveInfinity;
		}
		if (string.Equals(text.ToLower(cultureInfo), "-inf"))
		{
			return float.NegativeInfinity;
		}
		if (string.Equals(text.ToLower(cultureInfo), "nan"))
		{
			return float.NaN;
		}
		return ParseType<float>(text, NumberStyles.Float, cultureInfo, float.TryParse);
	}

	private static object HandleDouble(string text, CultureInfo cultureInfo, InlineConverterModes tokenizerMode)
	{
		if (string.Equals(text.ToLower(cultureInfo), "inf"))
		{
			return double.PositiveInfinity;
		}
		if (string.Equals(text.ToLower(cultureInfo), "-inf"))
		{
			return double.NegativeInfinity;
		}
		if (string.Equals(text.ToLower(cultureInfo), "nan"))
		{
			return double.NaN;
		}
		return ParseType<double>(text, NumberStyles.Float, cultureInfo, double.TryParse);
	}

	private static bool TestFlag(InlineConverterModes field, InlineConverterModes flagToTest)
	{
		return (field & flagToTest) == flagToTest;
	}

	private static NumberStyles GetNumericStyleForInteger(InlineConverterModes tokenizerMode)
	{
		if (TestFlag(tokenizerMode, InlineConverterModes.AllowHex) && TestFlag(tokenizerMode, InlineConverterModes.AllowFloatingPointForIntegers))
		{
			throw new ArgumentException("Can't AllowHex and AllowScientificNotationForIntegers at the same time");
		}
		if (TestFlag(tokenizerMode, InlineConverterModes.AllowFloatingPointForIntegers))
		{
			return NumberStyles.Number | NumberStyles.AllowExponent;
		}
		if (TestFlag(tokenizerMode, InlineConverterModes.AllowHex))
		{
			return NumberStyles.HexNumber;
		}
		return NumberStyles.Integer | NumberStyles.AllowTrailingSign;
	}

	public object ConvertData(string text, CultureInfo cultureInfo, Type expectedDataType, InlineConverterModes tokenizerMode)
	{
		if (_actions.ContainsKey(expectedDataType))
		{
			return _actions[expectedDataType](text, cultureInfo, tokenizerMode);
		}
		return null;
	}

	private static object ParseType<T>(string text, NumberStyles style, CultureInfo cultureInfo, TryParsePrototype<T> del)
	{
		if (!del(text, style, cultureInfo, out var result))
		{
			return null;
		}
		return result;
	}
}
