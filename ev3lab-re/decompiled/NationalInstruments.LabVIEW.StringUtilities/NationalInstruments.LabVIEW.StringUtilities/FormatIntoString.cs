using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using NationalInstruments.LabVIEW.CoreRuntime;

namespace NationalInstruments.LabVIEW.StringUtilities;

public static class FormatIntoString
{
	[SuppressMessage("Microsoft.Naming", "CA1720:IdentifiersShouldNotContainTypeNames", MessageId = "string", Justification = "The formatString IS a string.  Calling it just format can get confusing.")]
	public static RuntimeErrorCode VerifyFormatStringCardinality(string formatString, int numberOfInputs)
	{
		RuntimeErrorCode result = RuntimeErrorCode.NoError;
		MatchCollection matchCollection = Regex.Matches(formatString, "(?<!\\{)\\{(?!\\{)(([^}]|\\\\\\})*)\\}");
		foreach (Match item in matchCollection)
		{
			Match match2 = Regex.Match(item.Value.Substring(1), "^[0-9]+");
			if (match2.Success)
			{
				if (!int.TryParse(match2.Value, out var result2) || result2 + 1 > numberOfInputs)
				{
					result = RuntimeErrorCode.FormatTooManySpecifiers;
					break;
				}
				continue;
			}
			result = RuntimeErrorCode.FormatInvalidSpecifier;
			break;
		}
		return result;
	}
}
