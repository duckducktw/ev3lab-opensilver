using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt32Slider", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt32SliderPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt32Slider";
}
