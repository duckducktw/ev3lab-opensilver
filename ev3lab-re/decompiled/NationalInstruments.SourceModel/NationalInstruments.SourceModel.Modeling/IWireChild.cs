using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public interface IWireChild
{
	Wire Wire { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	DiagramPoint GetNearestBranchPoint(DiagramPoint p);
}
