using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Int32Tank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class Int32TankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "Int32Tank";
}
