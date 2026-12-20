using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public class CreateFromTerminalCommandParameter : CheckableCommandParameter
{
	public bool PassToPlacement { get; set; }

	public WireableTerminal Terminal { get; set; }

	public CreateFromTerminalCommandParameter(bool passToPlacement, WireableTerminal terminal)
	{
		PassToPlacement = passToPlacement;
		Terminal = terminal;
	}
}
