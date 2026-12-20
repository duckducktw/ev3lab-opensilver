using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("SingleGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class SingleGaugePropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "SingleGauge";
}
