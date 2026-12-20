using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class SelectedWireSplitInfo
{
	public string SplitWireId { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public string WireableId { get; private set; }

	public string TerminalId { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	public SelectedWireSplitInfo(string splitWireId, string wireableId, string terminalId)
	{
		SplitWireId = splitWireId;
		WireableId = wireableId;
		TerminalId = terminalId;
	}
}
