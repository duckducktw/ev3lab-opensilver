using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Primitives.Naming;

public sealed class Increment
{
	public const string XPlusOne = "x+1";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "X", Justification = "TODO")]
	public const string X = "x";

	private Increment()
	{
	}
}
