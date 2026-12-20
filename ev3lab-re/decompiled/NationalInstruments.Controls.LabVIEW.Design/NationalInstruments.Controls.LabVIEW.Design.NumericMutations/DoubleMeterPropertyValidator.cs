using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("DoubleMeter", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class DoubleMeterPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "DoubleMeter";
}
