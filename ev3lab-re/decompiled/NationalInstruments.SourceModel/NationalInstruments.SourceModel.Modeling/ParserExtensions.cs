using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal static class ParserExtensions
{
	public static string SubstringUntil(this string str, int startIndex, Func<char, bool> toSearch, out int endIndex)
	{
		int i = startIndex;
		for (int length = str.Length; i < length && !toSearch(str[i]); i++)
		{
		}
		string result = str.Substring(startIndex, i - startIndex);
		endIndex = i;
		return result;
	}

	public static string SubstringWhile(this string str, int startIndex, Func<char, bool> toSearch, out int endIndex)
	{
		int i = startIndex;
		for (int length = str.Length; i < length && toSearch(str[i]); i++)
		{
		}
		string result = str.Substring(startIndex, i - startIndex);
		endIndex = i;
		return result;
	}
}
