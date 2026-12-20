using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("SingleTank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class SingleTankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "SingleTank";
}
