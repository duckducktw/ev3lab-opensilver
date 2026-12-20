using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("SingleQuarterGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class SingleQuarterGaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "SingleQuarterGauge";
}
