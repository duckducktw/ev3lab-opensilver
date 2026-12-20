using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("SingleGlassTank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class SingleGlassTankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "SingleGlassTank";
}
