using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Int64QuarterGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class Int64QuarterGaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "Int64QuarterGauge";
}
