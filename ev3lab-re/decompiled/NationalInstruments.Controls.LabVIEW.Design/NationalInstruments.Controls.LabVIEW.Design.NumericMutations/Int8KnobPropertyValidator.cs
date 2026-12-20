using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Int8Knob", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class Int8KnobPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "Int8Knob";
}
