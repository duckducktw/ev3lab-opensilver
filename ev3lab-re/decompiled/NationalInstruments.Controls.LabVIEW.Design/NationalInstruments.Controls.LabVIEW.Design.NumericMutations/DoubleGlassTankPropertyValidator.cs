using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("DoubleGlassTank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class DoubleGlassTankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "DoubleGlassTank";
}
