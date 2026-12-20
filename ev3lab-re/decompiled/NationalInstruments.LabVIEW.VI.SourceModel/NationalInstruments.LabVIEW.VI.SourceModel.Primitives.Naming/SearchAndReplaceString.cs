using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Primitives.Naming;

public sealed class SearchAndReplaceString
{
	public const string InputString = "input string";

	public const string ReplaceAll = "replace all? (F)";

	public const string IgnoreCase = "ignore case? (F)";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MultiLine", Justification = "TODO")]
	public const string MultiLine = "multiline? (F)";

	public const string ResultString = "result string";

	public const string SearchString = "search string";

	public const string ReplaceString = "replace string (\"\")";

	public const string NumberOfReplacements = "number of replacements";

	public const string Offset = "offset (0)";

	public const string OffsetPastReplacement = "offset past replacement";

	public const string ErrorIn = "error in (no error)";

	public const string ErrorOut = "error out";

	private SearchAndReplaceString()
	{
	}
}
