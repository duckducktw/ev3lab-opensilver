using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("FuelGauge", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class FuelGaugePropertyValidator : VehicleNumericPointerPropertyValidator
{
	protected override string ClassName => "FuelGauge";

	protected override bool IsSpeedometer => false;
}
