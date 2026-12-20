using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

[ExportConfiguration(Identifier = "SliderVerticalInverted")]
public class TerminalSliderVerticalInvertedType : ConfigurationType<TerminalSliderVertical>
{
	public TerminalSliderVerticalInvertedType()
	{
		IntializerObject = true;
	}
}
