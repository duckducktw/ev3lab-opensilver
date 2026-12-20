using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Int16GlassTank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class Int16GlassTankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "Int16GlassTank";
}
