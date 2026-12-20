using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

[ExportValueDisplay(Identifier = "Port")]
public class BlockPortIndicatorTypeWired : ValueDisplayType<TerminalWired>
{
}
