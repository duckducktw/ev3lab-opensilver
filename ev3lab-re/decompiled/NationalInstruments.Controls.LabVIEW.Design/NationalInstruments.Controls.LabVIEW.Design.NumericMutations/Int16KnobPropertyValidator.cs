using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Int16Knob", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class Int16KnobPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "Int16Knob";
}
