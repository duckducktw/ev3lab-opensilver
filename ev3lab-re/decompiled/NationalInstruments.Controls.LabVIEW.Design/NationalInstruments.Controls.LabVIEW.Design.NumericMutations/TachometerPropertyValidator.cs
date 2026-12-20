using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Tachometer", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class TachometerPropertyValidator : VehicleNumericPointerPropertyValidator
{
	protected override string ClassName => "Tachometer";

	protected override bool IsSpeedometer => false;
}
