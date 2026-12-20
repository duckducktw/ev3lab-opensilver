using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("SingleSlider", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class SingleSliderPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "SingleSlider";
}
