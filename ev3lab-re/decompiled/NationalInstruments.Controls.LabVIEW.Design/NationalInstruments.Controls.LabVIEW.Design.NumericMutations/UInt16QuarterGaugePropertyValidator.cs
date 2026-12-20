using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt16QuarterGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt16QuarterGaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt16QuarterGauge";
}
