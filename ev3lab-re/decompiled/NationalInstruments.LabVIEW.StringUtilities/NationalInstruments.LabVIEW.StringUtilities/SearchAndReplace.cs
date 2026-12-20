using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.CoreRuntime;

namespace NationalInstruments.LabVIEW.StringUtilities;

public static class SearchAndReplace
{
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "9#", Justification = "Primitive API Definition")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "7#", Justification = "Primitive API Definition")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "4#", Justification = "Primitive API Definition")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "multi", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "multiLine", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "string", Justification = "PrimitiveAPIDefinition")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "multiLine", Justification = "TODO")]
	public static void Invoke(string inputString, bool replaceAll, bool ignoreCase, bool multiLine, out string resultString, string searchString, string replaceString, out int numberOfReplacements, int offset, out int offsetPastReplacement, Error errorIn)
	{
		numberOfReplacements = 0;
		if (errorIn != null && errorIn.Status)
		{
			resultString = string.Empty;
			offsetPastReplacement = 0;
			return;
		}
		offsetPastReplacement = -1;
		if (inputString == null)
		{
			inputString = string.Empty;
		}
		if (searchString == null)
		{
			searchString = string.Empty;
		}
		if (replaceString == null)
		{
			replaceString = string.Empty;
		}
		if (inputString.Length == 0 && searchString.Length > 0)
		{
			resultString = string.Empty;
			return;
		}
		resultString = inputString;
		int num = ((offset >= 0) ? offset : 0);
		if (num < inputString.Length)
		{
			StringComparison comparisonType = (ignoreCase ? StringComparison.InvariantCultureIgnoreCase : StringComparison.InvariantCulture);
			int num2 = ((searchString.Length == 0) ? 1 : 0);
			do
			{
				num = resultString.IndexOf(searchString, num, comparisonType);
				if (num < 0)
				{
					return;
				}
				resultString = resultString.Remove(num, searchString.Length);
				resultString = resultString.Insert(num, replaceString);
				numberOfReplacements++;
				offsetPastReplacement = num + replaceString.Length;
				num = offsetPastReplacement + num2;
			}
			while (num < resultString.Length && replaceAll);
		}
		if (num <= resultString.Length && searchString.Length == 0)
		{
			if (replaceAll || numberOfReplacements == 0)
			{
				resultString += replaceString;
				offsetPastReplacement = resultString.Length;
				numberOfReplacements++;
			}
			if (replaceString.Length == 0)
			{
				offsetPastReplacement++;
			}
		}
	}
}
