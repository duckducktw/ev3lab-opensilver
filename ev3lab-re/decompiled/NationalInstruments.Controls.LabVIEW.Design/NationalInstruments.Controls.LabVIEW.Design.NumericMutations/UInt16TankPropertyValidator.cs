using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt16Tank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt16TankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt16Tank";
}
