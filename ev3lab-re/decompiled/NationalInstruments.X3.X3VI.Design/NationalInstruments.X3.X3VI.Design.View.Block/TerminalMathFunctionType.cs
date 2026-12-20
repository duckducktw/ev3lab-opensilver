using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

[ExportConfiguration(Identifier = "TerminalMathFunction", Filter = "Special", CustomLeftOffset = 2.0, CustomTopOffset = 0.0, PopupPositionAroundOrigin = PopupPositionAroundOrigin.TopRight)]
public class TerminalMathFunctionType : ConfigurationType<TerminalMathFunction>
{
}
