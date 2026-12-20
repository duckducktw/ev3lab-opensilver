using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt32GlassTank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt32GlassTankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt32GlassTank";
}
