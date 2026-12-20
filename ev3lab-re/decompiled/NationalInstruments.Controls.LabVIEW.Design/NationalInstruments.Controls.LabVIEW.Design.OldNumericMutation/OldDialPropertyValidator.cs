using System.Windows;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

[ExportPropertyValidator("Dial", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class OldDialPropertyValidator : OldRadialPropertyValidator
{
	protected override string NewClassName => "Gauge";

	protected override double DefaultMinAngle => 120.0;

	protected override double DefaultMaxAngle => 420.0;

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

	public override void ValidatePropertiesCore(TypelessXamlElement elementToValidate)
	{
		base.ValidatePropertiesCore(elementToValidate);
		elementToValidate.RemoveNamedProperty("DisplaySecondScale");
		elementToValidate.RemoveNamedProperty("DisplayWarningArc");
		elementToValidate.RemoveNamedProperty("Maximum2");
		elementToValidate.RemoveNamedProperty("Minimum2");
		elementToValidate.RenameAttribute("NeedleBrush", "PointerBrush");
		elementToValidate.RemoveNamedProperty("ScaleLabelBrush");
		elementToValidate.RemoveNamedProperty("WarningArcBrush");
		elementToValidate.RemoveNamedProperty("WarningArcMaximumValue");
		elementToValidate.RemoveNamedProperty("WarningArcMinimumValue");
	}
}
