using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt32Gauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt32GaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt32Gauge";
}
