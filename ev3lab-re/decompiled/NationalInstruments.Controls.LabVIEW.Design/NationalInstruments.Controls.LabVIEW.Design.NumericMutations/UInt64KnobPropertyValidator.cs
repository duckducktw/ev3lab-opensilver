using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt64Knob", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt64KnobPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt64Knob";
}
