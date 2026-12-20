using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt8QuarterGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt8QuarterGaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt8QuarterGauge";
}
