using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public static class InlineScalarLiteralConverterExtensions
{
	public static object Convert(this InlineScalarLiteral literal, CultureInfo cultureInfo, IDataType expectedDataType)
	{
		return literal.Convert(cultureInfo, expectedDataType, InlineConverterModes.None);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tokenizer", Justification = "TODO")]
	public static object Convert(this InlineScalarLiteral literal, CultureInfo cultureInfo, IDataType expectedDataType, InlineConverterModes tokenizerMode)
	{
		try
		{
			if (literal.Flags == InlineScalarHints.Double)
			{
				if (expectedDataType == null)
				{
					return double.Parse(literal.Text, cultureInfo);
				}
				return ParseNumericForSpecificType(literal, NumberStyles.Number | NumberStyles.AllowExponent, cultureInfo, expectedDataType);
			}
			if (literal.Flags == InlineScalarHints.Single)
			{
				if (expectedDataType == null)
				{
					return float.Parse(literal.Text, cultureInfo);
				}
				return ParseNumericForSpecificType(literal, NumberStyles.Number | NumberStyles.AllowExponent, cultureInfo, expectedDataType);
			}
			if (literal.Flags == InlineScalarHints.Hex)
			{
				if ((tokenizerMode & InlineConverterModes.AllowHex) == InlineConverterModes.AllowHex)
				{
					return ParseNumericForSpecificType(literal, NumberStyles.Number | NumberStyles.AllowExponent | NumberStyles.AllowHexSpecifier, cultureInfo, expectedDataType);
				}
				throw new InlineConverterException("Convert - Hex found without hex allowed.");
			}
			if (literal.Flags == InlineScalarHints.Long)
			{
				if (expectedDataType == null)
				{
					return long.Parse(literal.Text, cultureInfo);
				}
				return ParseNumericForSpecificType(literal, NumberStyles.Number | NumberStyles.AllowExponent, cultureInfo, expectedDataType);
			}
			if (literal.Flags == InlineScalarHints.True)
			{
				return true;
			}
			if (literal.Flags == InlineScalarHints.False)
			{
				return false;
			}
			if (literal.Flags == InlineScalarHints.String)
			{
				return literal.Text;
			}
		}
		catch (OverflowException)
		{
			throw new InlineConverterException("InlineScalarLiteralConverterExtensions:Convert {under/over}flow");
		}
		if (expectedDataType == null)
		{
			if (int.TryParse(literal.Text, NumberStyles.Number | NumberStyles.AllowExponent, cultureInfo, out var result))
			{
				return result;
			}
			if (long.TryParse(literal.Text, NumberStyles.Number | NumberStyles.AllowExponent, cultureInfo, out var result2))
			{
				return result2;
			}
			if (uint.TryParse(literal.Text, NumberStyles.Number | NumberStyles.AllowExponent, cultureInfo, out var result3))
			{
				return result3;
			}
			if (ulong.TryParse(literal.Text, NumberStyles.Number | NumberStyles.AllowExponent, cultureInfo, out var result4))
			{
				return result4;
			}
			throw new InlineConverterException("InlineScalarLiteralConverterExtensions:ParseInteger {under/over}flow");
		}
		return ParseNumericForSpecificType(literal, NumberStyles.Number | NumberStyles.AllowExponent, cultureInfo, expectedDataType);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "numericStyle", Justification = "TODO")]
	private static object ParseNumericForSpecificType(InlineScalarLiteral literal, NumberStyles numericStyle, CultureInfo cultureInfo, IDataType expectedDataType)
	{
		bool isArray = expectedDataType.IsArray;
		ScalarConverter scalarConverter = new ScalarConverter();
		object obj = scalarConverter.ConvertData(literal.Text, cultureInfo, isArray ? expectedDataType.GetElementType().CompiledType : expectedDataType?.CompiledType, InlineConverterModes.InterpretNumericIdentifiers);
		if (obj == null)
		{
			throw new InlineConverterException("ScalarConverter failed to parse.");
		}
		if (isArray)
		{
			Array array = Array.CreateInstance(expectedDataType.GetElementType().CompiledType, 1);
			array.SetValue(obj, 0);
			return array;
		}
		return obj;
	}
}
