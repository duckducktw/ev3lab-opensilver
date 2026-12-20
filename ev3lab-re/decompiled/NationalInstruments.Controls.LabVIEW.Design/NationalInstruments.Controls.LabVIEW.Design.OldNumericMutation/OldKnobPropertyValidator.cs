using System.Windows;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

[ExportPropertyValidator("Knob", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class OldKnobPropertyValidator : OldRadialPropertyValidator
{
	protected override string NewClassName => "Knob";

	protected override double DefaultMinAngle => 150.0;

	protected override double DefaultMaxAngle => 390.0;

	protected override RelativeAlignment PrimaryMajorBaselineAlignment => RelativeAlignment.Far;

	protected override Size PrimaryMajorSize
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return new Size(1.25, 12.0);
		}
	}

	protected override RelativeAlignment PrimaryMinorBaselineAlignment => RelativeAlignment.Far;

	protected override Visibility PrimaryMinorVisibility => (Visibility)1;

	protected override Size PrimaryMinorSize
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return new Size(1.25, 6.0);
		}
	}
}
