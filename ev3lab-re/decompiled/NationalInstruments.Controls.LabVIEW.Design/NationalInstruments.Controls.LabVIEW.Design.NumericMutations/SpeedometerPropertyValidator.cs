using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Speedometer", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class SpeedometerPropertyValidator : VehicleNumericPointerPropertyValidator
{
	protected override string ClassName => "Speedometer";

	protected override bool IsSpeedometer => true;
}
