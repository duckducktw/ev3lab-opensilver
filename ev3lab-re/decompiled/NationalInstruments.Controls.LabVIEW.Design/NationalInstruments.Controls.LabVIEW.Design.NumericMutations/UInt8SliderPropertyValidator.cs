using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt8Slider", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt8SliderPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt8Slider";
}
