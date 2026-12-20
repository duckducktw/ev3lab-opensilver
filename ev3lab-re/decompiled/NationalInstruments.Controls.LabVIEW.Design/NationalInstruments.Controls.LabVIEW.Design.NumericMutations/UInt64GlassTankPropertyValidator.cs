using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt64GlassTank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt64GlassTankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt64GlassTank";
}
