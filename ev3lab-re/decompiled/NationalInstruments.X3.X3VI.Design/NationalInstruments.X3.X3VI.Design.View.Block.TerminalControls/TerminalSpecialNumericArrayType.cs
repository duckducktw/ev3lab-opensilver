using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

[ExportConfiguration(Identifier = "NumericArray", Filter = "Special", CustomLeftOffset = 0.0, CustomTopOffset = -1.0, PopupPositionAroundOrigin = PopupPositionAroundOrigin.TopRight)]
public class TerminalSpecialNumericArrayType : ConfigurationType<TerminalNumericArray>
{
	public TerminalSpecialNumericArrayType()
	{
		IntializerObject = true;
	}
}
