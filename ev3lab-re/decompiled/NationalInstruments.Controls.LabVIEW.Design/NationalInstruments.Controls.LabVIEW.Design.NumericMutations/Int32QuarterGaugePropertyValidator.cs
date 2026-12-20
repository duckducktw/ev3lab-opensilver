using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Int32QuarterGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class Int32QuarterGaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "Int32QuarterGauge";
}
