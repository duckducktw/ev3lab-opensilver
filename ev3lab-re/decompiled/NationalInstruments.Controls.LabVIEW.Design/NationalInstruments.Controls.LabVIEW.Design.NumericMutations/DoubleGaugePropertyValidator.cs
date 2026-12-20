using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("DoubleGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class DoubleGaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "DoubleGauge";
}
