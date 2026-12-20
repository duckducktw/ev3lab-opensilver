using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("SingleMeter", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class SingleMeterPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "SingleMeter";
}
