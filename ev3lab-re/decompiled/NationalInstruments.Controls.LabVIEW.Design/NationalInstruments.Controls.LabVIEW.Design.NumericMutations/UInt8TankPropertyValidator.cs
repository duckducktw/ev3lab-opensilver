using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("UInt8Tank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class UInt8TankPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "UInt8Tank";
}
