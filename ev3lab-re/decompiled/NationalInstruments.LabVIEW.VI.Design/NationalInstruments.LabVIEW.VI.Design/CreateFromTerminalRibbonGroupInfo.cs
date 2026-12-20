using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public class CreateFromTerminalRibbonGroupInfo
{
	public WireableTerminal InputTerminal { get; set; }

	public WireableTerminal OutputTerminal { get; set; }

	public CreateFromTerminalRibbonGroupInfo(WireableTerminal input, WireableTerminal output)
	{
		InputTerminal = input;
		OutputTerminal = output;
	}
}
