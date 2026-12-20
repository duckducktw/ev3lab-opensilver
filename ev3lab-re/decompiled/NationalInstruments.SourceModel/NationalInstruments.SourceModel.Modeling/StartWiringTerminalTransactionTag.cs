using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class StartWiringTerminalTransactionTag : ITag
{
	public string TagName => "Start_Wiring_Terminal";

	public WireTerminal Terminal { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public StartWiringTerminalTransactionTag(WireTerminal t)
	{
		Terminal = t;
	}
}
