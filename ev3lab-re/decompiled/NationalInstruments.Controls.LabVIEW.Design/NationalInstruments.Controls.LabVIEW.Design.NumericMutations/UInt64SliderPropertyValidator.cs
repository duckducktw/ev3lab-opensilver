using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt64Slider", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt64SliderPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt64Slider";
}
