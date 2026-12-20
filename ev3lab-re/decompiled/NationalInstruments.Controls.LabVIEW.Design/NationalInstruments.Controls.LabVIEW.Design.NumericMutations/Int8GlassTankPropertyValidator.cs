using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Int8GlassTank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class Int8GlassTankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "Int8GlassTank";
}
