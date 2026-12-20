using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Primitives.Naming;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SubString", Justification = "TODO")]
public sealed class ReplaceSubString
{
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SubString", Justification = "TODO")]
	public const string ReplacedSubString = "replaced substring";

	public const string ResultString = "result string";

	public const string Length = "length (len. of substring)";

	public const string Offset = "offset (0)";

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "SubString", Justification = "TODO")]
	public const string SubString = "substring (\"\")";

	public const string String = "string";

	private ReplaceSubString()
	{
	}
}
