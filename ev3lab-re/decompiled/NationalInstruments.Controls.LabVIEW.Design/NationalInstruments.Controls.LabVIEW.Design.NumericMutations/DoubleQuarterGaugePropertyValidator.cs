using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("DoubleQuarterGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class DoubleQuarterGaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "DoubleQuarterGauge";
}
