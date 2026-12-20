using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt64QuarterGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt64QuarterGaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt64QuarterGauge";
}
