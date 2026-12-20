using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

[ExportValueDisplay(Identifier = "Port", Filter = "Special")]
public class BlockPortIndicatorType : ValueDisplayType<BlockPortIndicator>
{
}
