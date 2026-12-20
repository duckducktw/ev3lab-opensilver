using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("DoubleSlider", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class DoubleSliderPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "DoubleSlider";
}
