using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

[ExportConfiguration(Identifier = "BooleanArray", CustomLeftOffset = 15.0, CustomTopOffset = -3.0, PopupPositionAroundOrigin = PopupPositionAroundOrigin.BottomCenter)]
public class TerminalBooleanArrayType : ConfigurationType<TerminalBooleanArray>
{
	public TerminalBooleanArrayType()
	{
		IntializerObject = false;
	}
}
