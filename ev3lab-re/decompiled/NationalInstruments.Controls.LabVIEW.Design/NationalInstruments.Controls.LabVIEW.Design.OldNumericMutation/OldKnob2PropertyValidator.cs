using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

[ExportPropertyValidator("Knob2", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class OldKnob2PropertyValidator : OldKnobPropertyValidator
{
	protected override string NewClassName => "Knob";
}
