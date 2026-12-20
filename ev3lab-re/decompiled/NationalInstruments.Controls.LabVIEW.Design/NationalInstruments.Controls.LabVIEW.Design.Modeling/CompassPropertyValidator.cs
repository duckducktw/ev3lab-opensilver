using System.Globalization;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("Compass", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class CompassPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RemoveNamedProperty("Maximum");
		elementToValidate.RemoveNamedProperty("Minimum");
		elementToValidate.RemoveNamedProperty("MaximumAngle");
		elementToValidate.RemoveNamedProperty("MinimumAngle");
		elementToValidate.RemoveNamedProperty("NumberOfTicks");
		elementToValidate.RemoveNamedProperty("Representation");
		elementToValidate.RemoveNamedProperty("AnimationOnly");
		elementToValidate.RemoveNamedProperty("DisplayScale");
		if (elementToValidate.TryGetNamedAttributeStringValue("ReadOnly", out var value))
		{
			string newValue = ((value.ToUpper(CultureInfo.InvariantCulture) == "FALSE") ? "ArrowKeys,ScrollWheel,SnapPointer,DragPointer" : "ReadOnly");
			elementToValidate.RenameAttribute("ReadOnly", "InteractionMode", newValue);
		}
		if (elementToValidate.TryGetNamedAttributeStringValue("DisplayBackCourse", out var value2))
		{
			string newValue = ((value2.ToUpper(CultureInfo.InvariantCulture) == "FALSE") ? "Visible" : "Collapsed");
			elementToValidate.RenameAttribute("DisplayBackCourse", newValue);
		}
		if (elementToValidate.TryGetNamedAttributeStringValue("DisplayDigits", out var value3))
		{
			string newValue = ((value3.ToUpper(CultureInfo.InvariantCulture) == "FALSE") ? "Visible" : "Collapsed");
			elementToValidate.RenameAttribute("DisplayDigits", "NumericHeadingVisibility", newValue);
		}
	}
}
