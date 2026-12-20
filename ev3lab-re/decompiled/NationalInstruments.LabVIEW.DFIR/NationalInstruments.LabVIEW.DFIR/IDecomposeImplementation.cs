using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

public interface IDecomposeImplementation
{
	bool SynchronizeAtNodeBoundaries { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Associator", Justification = "TODO")]
	void Decompose(Diagram diagram, PluginNodeTerminalAssociator terminalAssociator);
}
