using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Primitives.Naming;

public sealed class Add
{
	public const string XPlusY = "x+y";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "X", Justification = "TODO")]
	public const string X = "x";

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Y", Justification = "TODO")]
	public const string Y = "y";

	private Add()
	{
	}
}
