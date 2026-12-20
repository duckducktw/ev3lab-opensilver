using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("SingleKnob", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class SingleKnobPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "SingleKnob";
}
