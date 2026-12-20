using System.Windows;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

[ExportPropertyValidator("LVSlider", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class OldLVSliderPropertyValidator : OldPointerPropertyValidator
{
	protected override string NewClassName => "Slider";

	protected override RelativeAlignment PrimaryMajorBaselineAlignment => RelativeAlignment.Far;

	protected override Size PrimaryMajorSize
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return new Size(1.0, 6.0);
		}
	}

	protected override RelativeAlignment PrimaryMinorBaselineAlignment => RelativeAlignment.Far;

	protected override Visibility PrimaryMinorVisibility => (Visibility)1;

	protected override Size PrimaryMinorSize
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return new Size(1.0, 3.0);
		}
	}

	public override void ValidatePropertiesCore(TypelessXamlElement elementToValidate)
	{
		base.ValidatePropertiesCore(elementToValidate);
		elementToValidate.RenameAttribute("IsDirectionReversed", "IsInverted");
		elementToValidate.RemoveNamedProperty("DisplayAxis");
		elementToValidate.RemoveNamedProperty("ThumbHeight");
		elementToValidate.RemoveNamedProperty("ThumbWidth");
		elementToValidate.RemoveNamedProperty("NumberOfTicks");
	}
}
