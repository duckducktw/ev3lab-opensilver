using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using NationalInstruments.LabVIEW.CoreRuntime;

namespace NationalInstruments.LabVIEW.StringUtilities;

public static class ScanFromString
{
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "6#", Justification = "Primitive API Definition")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "8#", Justification = "Primitive API Definition")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "PrimitiveAPIDefinition")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "5#", Justification = "Primitive API Definition")]
	public static void Invoke(string input, string format, int initialScanLocation, object[] defaultValues, out string remainingString, out int offsetPastScan, out object[] outputs, Error errorIn, out RuntimeErrorCode errorOut)
	{
		remainingString = input;
		offsetPastScan = 0;
		outputs = defaultValues;
		errorOut = RuntimeErrorCode.NoError;
		if (errorIn != null && errorIn.Status)
		{
			return;
		}
		if (input == null || initialScanLocation < 0)
		{
			errorOut = RuntimeErrorCode.ArgumentError;
			return;
		}
		if (initialScanLocation >= input.Length)
		{
			errorOut = RuntimeErrorCode.ArgumentError;
			offsetPastScan = input.Length;
			remainingString = string.Empty;
			return;
		}
		if (string.IsNullOrEmpty(format))
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < defaultValues.Length; i++)
			{
				stringBuilder.Append('{').Append(i).Append('}');
			}
			format = stringBuilder.ToString();
		}
		string input2 = input;
		offsetPastScan = initialScanLocation;
		int formatStringIndex = 0;
		int outputIndex = -1;
		while (formatStringIndex < format.Length)
		{
			if (offsetPastScan > 0)
			{
				input2 = input.Substring(offsetPastScan);
			}
			string pattern = FormatStringToRegex(format, ref formatStringIndex, defaultValues, ref outputIndex, out var numberStyle);
			Match match = Regex.Match(input2, pattern);
			if (match.Success)
			{
				if (match.Groups.Count > 1)
				{
					string value = match.Groups[1].Value;
					Type type = ((defaultValues[outputIndex] == null) ? typeof(string) : defaultValues[outputIndex].GetType());
					if ((object)type == typeof(string))
					{
						outputs[outputIndex] = value;
					}
					else if ((object)type == typeof(bool))
					{
						if (value.Equals(bool.TrueString, StringComparison.CurrentCultureIgnoreCase) || value.Equals("t", StringComparison.OrdinalIgnoreCase) || value.Equals("y", StringComparison.OrdinalIgnoreCase) || value.Equals("yes", StringComparison.OrdinalIgnoreCase) || value.Equals("on", StringComparison.OrdinalIgnoreCase) || value.Equals("true", StringComparison.OrdinalIgnoreCase))
						{
							outputs[outputIndex] = true;
						}
						else if (value.Equals(bool.FalseString, StringComparison.CurrentCultureIgnoreCase) || value.Equals("f", StringComparison.OrdinalIgnoreCase) || value.Equals("n", StringComparison.OrdinalIgnoreCase) || value.Equals("no", StringComparison.OrdinalIgnoreCase) || value.Equals("off", StringComparison.OrdinalIgnoreCase) || value.Equals("false", StringComparison.OrdinalIgnoreCase))
						{
							outputs[outputIndex] = false;
						}
						else
						{
							errorOut = RuntimeErrorCode.FormatScanError;
						}
					}
					else if (type.IsPrimitive)
					{
						object[] array = new object[4]
						{
							value,
							numberStyle,
							NumberFormatInfo.CurrentInfo,
							outputs[outputIndex]
						};
						MethodInfo method = type.GetMethod("TryParse", new Type[4]
						{
							typeof(string),
							typeof(NumberStyles),
							typeof(IFormatProvider),
							type.MakeByRefType()
						});
						if ((bool)method.Invoke(null, array))
						{
							outputs[outputIndex] = array[3];
						}
						else if ((object)type == typeof(float) || (object)type == typeof(double))
						{
							bool flag = (object)type == typeof(double);
							if (value.EndsWith("inf", StringComparison.OrdinalIgnoreCase) || value.EndsWith("infinity", StringComparison.OrdinalIgnoreCase))
							{
								if (value.StartsWith("-", StringComparison.Ordinal))
								{
									outputs[outputIndex] = (flag ? ((object)double.NegativeInfinity) : ((object)float.NegativeInfinity));
								}
								else
								{
									outputs[outputIndex] = (flag ? ((object)double.PositiveInfinity) : ((object)float.PositiveInfinity));
								}
							}
							else if (value.Equals("nan", StringComparison.OrdinalIgnoreCase))
							{
								outputs[outputIndex] = (flag ? ((object)double.NaN) : ((object)float.NaN));
							}
							else
							{
								errorOut = RuntimeErrorCode.FormatScanError;
							}
						}
						else
						{
							errorOut = RuntimeErrorCode.FormatScanError;
						}
					}
					if (errorOut != RuntimeErrorCode.NoError)
					{
						break;
					}
				}
				offsetPastScan += match.Length;
				continue;
			}
			errorOut = RuntimeErrorCode.FormatScanError;
			break;
		}
		remainingString = input.Substring(offsetPastScan);
	}

	internal static bool CharacterNeedsEscaped(char c)
	{
		if (c != '.' && c != '$' && c != '^' && c != '{' && c != '[' && c != '(' && c != '|' && c != ')' && c != '*' && c != '+')
		{
			return c == '?';
		}
		return true;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private static string FormatStringToRegex(string formatString, ref int formatStringIndex, object[] outputTypes, ref int outputIndex, out NumberStyles numberStyle)
	{
		StringBuilder stringBuilder = new StringBuilder("^");
		numberStyle = NumberStyles.None;
		for (; formatStringIndex < formatString.Length; formatStringIndex++)
		{
			char c = formatString[formatStringIndex];
			if (char.IsWhiteSpace(c))
			{
				stringBuilder.Append("(?>\\s*)");
				while (formatStringIndex + 1 < formatString.Length && char.IsWhiteSpace(formatString[formatStringIndex + 1]))
				{
					formatStringIndex++;
				}
				continue;
			}
			switch (c)
			{
			case '{':
				break;
			case '}':
				if (formatStringIndex + 1 < formatString.Length && formatString[formatStringIndex + 1] == '}')
				{
					formatStringIndex++;
				}
				stringBuilder.Append("\\}");
				continue;
			default:
				if (CharacterNeedsEscaped(c))
				{
					stringBuilder.Append('\\').Append(c);
				}
				else
				{
					stringBuilder.Append(c);
				}
				continue;
			}
			formatStringIndex++;
			if (formatStringIndex >= formatString.Length)
			{
				continue;
			}
			c = formatString[formatStringIndex];
			if (c == '{')
			{
				stringBuilder.Append("\\{");
				continue;
			}
			stringBuilder.Append("(?>\\s*)");
			stringBuilder.Append("((?>");
			if (char.IsDigit(c))
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				while (c != ':' && c != '}')
				{
					stringBuilder2.Append(c);
					formatStringIndex++;
					if (formatStringIndex >= formatString.Length)
					{
						break;
					}
					c = formatString[formatStringIndex];
				}
				outputIndex = int.Parse(stringBuilder2.ToString(), CultureInfo.InvariantCulture);
			}
			else
			{
				outputIndex++;
			}
			Type type = ((outputTypes[outputIndex] == null) ? typeof(string) : outputTypes[outputIndex].GetType());
			if (c == ':')
			{
				formatStringIndex++;
				if (formatStringIndex >= formatString.Length)
				{
					break;
				}
				c = formatString[formatStringIndex];
			}
			if ((object)type == typeof(string) || (object)type == typeof(bool))
			{
				stringBuilder.Append("\\S+");
			}
			else if (type.IsPrimitive)
			{
				char c2 = c;
				if (c2 == '}')
				{
					c2 = (((object)type != typeof(float) && (object)type != typeof(double)) ? 'd' : 'f');
				}
				numberStyle = GetNumberRegex(c2, stringBuilder);
			}
			while (c != '}' && formatStringIndex + 1 < formatString.Length)
			{
				formatStringIndex++;
				c = formatString[formatStringIndex];
			}
			formatStringIndex++;
			stringBuilder.Append("))");
			break;
		}
		return stringBuilder.ToString();
	}

	private static NumberStyles GetNumberRegex(char format, StringBuilder regex)
	{
		NumberStyles result = NumberStyles.Any;
		char c = char.ToLower(format, CultureInfo.InvariantCulture);
		bool flag = c == 'e' || c == 'f' || c == 'g' || c == 'r';
		if (flag)
		{
			regex.Append("(?:");
		}
		regex.Append("[\\-+]?[0-9");
		switch (c)
		{
		case 'x':
			regex.Append("a-fA-F");
			result = NumberStyles.HexNumber;
			break;
		case 'n':
			regex.Append(NumberFormatInfo.CurrentInfo.NumberGroupSeparator);
			regex.Append(NumberFormatInfo.CurrentInfo.NumberDecimalSeparator);
			result = NumberStyles.Number;
			break;
		case 'c':
			regex.Append(NumberFormatInfo.CurrentInfo.CurrencySymbol);
			regex.Append(NumberFormatInfo.CurrentInfo.CurrencyGroupSeparator);
			regex.Append(NumberFormatInfo.CurrentInfo.CurrencyDecimalSeparator);
			result = NumberStyles.Currency;
			break;
		case 'd':
			result = NumberStyles.Integer;
			break;
		default:
			if (flag)
			{
				regex.Append(NumberFormatInfo.CurrentInfo.NumberDecimalSeparator);
				result = NumberStyles.Float;
			}
			break;
		}
		regex.Append("]+");
		if (flag)
		{
			regex.Append("(?:[eE][\\-+]?[0-9]+)?");
			regex.Append(")");
			regex.Append("|(?i:").Append(NumberFormatInfo.CurrentInfo.NaNSymbol).Append(")");
			regex.Append("|(?i:").Append(NumberFormatInfo.CurrentInfo.NegativeInfinitySymbol).Append(")");
			regex.Append("|(?i:").Append(NumberFormatInfo.CurrentInfo.PositiveInfinitySymbol).Append(")");
			regex.Append("|(?i:[\\-+]?inf(?:inity)?)");
			regex.Append("|(?i:nan)");
		}
		return result;
	}
}
