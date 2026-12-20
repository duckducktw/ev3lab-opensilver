using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Int8QuarterGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class Int8QuarterGaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "Int8QuarterGauge";
}
