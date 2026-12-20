using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Int32GlassTank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class Int32GlassTankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "Int32GlassTank";
}
