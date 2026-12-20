using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

[ExportPropertyValidator("Tank", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class OldTankPropertyValidator : OldPointerPropertyValidator
{
	protected override string NewClassName => "Tank";

	protected override RelativeAlignment PrimaryMajorBaselineAlignment => RelativeAlignment.Far;

	protected override Size PrimaryMajorSize
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			return new Size(1.0, 5.0);
		}
	}

	protected override RelativeAlignment PrimaryMinorBaselineAlignment => RelativeAlignment.Far;

	protected override Visibility PrimaryMinorVisibility => (Visibility)0;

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
		OldNumericsPropertyValidator.ConvertDisplayToVisibility(elementToValidate, "DisplayBubbles", "BubbleVisibility");
		NameWithNamespace nameWithNamespace = elementToValidate.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace nwns) => nwns.Name == "Depth");
		if (nameWithNamespace != null)
		{
			object obj = elementToValidate.AttributePropertyValues[nameWithNamespace];
			if (obj is MarkupExtension)
			{
				elementToValidate.RenameAttribute("Depth", "Value");
			}
			else
			{
				elementToValidate.RenameAttribute("Depth", "Value", "0.0");
			}
		}
	}
}
