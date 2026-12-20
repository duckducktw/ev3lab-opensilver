using System.Windows;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

[ExportPropertyValidator("Dial2", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class OldDial2PropertyValidator : OldDialPropertyValidator
{
	protected override string NewClassName => "QuarterGauge";

	protected override double DefaultMaxAngle => 360.0;

	protected override double DefaultMinAngle => 270.0;

	protected override RelativeAlignment PrimaryMajorBaselineAlignment => RelativeAlignment.Near;

	protected override Size PrimaryMajorSize
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return new Size(1.25, 12.0);
		}
	}

	protected override RelativeAlignment PrimaryMinorBaselineAlignment => RelativeAlignment.Near;

	protected override Visibility PrimaryMinorVisibility => (Visibility)0;

	protected override Size PrimaryMinorSize
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return new Size(1.25, 6.0);
		}
	}
}
