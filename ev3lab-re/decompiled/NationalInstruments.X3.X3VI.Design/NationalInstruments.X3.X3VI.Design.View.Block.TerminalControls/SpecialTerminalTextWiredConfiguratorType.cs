using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

[ExportConfiguration(Identifier = "SpecialTextWired", CustomLeftOffset = -1.0, CustomTopOffset = 0.0, PopupPositionAroundOrigin = PopupPositionAroundOrigin.TopRight, Filter = "Special")]
public class SpecialTerminalTextWiredConfiguratorType : ConfigurationType<SpecialTerminalTextWiredConfigurator>
{
}
