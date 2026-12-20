using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

[ExportConfiguration(Identifier = "SliderVertical")]
public class TerminalSliderVerticalType : ConfigurationType<TerminalSliderVertical>
{
	public TerminalSliderVerticalType()
	{
		IntializerObject = false;
	}
}
