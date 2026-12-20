using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public enum ModelLoadingLevel
{
	PureModel,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Typeless", Justification = "TODO")]
	Typeless,
	Lazy
}
