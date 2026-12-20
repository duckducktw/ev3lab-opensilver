using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt16GlassTank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt16GlassTankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt16GlassTank";
}
