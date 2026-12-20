using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt32QuarterGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt32QuarterGaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt32QuarterGauge";
}
