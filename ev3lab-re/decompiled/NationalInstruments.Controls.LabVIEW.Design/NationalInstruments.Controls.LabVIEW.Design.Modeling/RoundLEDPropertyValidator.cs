using System.Globalization;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("RoundLED", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class RoundLEDPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		InitialValidation(elementToValidate);
		elementToValidate.RemoveNamedProperty("MechanicalAction");
		if (elementToValidate.TryGetNamedAttributeStringValue("ReadOnly", out var value))
		{
			elementToValidate.RemoveNamedProperty("IsEnabled");
			if (value.ToUpper(CultureInfo.InvariantCulture) == "TRUE")
			{
				elementToValidate.RenameAttribute("ReadOnly", "IsEnabled", "False");
			}
			else
			{
				elementToValidate.RenameAttribute("ReadOnly", "IsEnabled", "True");
			}
		}
		if (elementToValidate.TryGetNamedAttributeStringValue("VisibleContent", out value))
		{
			if (value.ToUpper(CultureInfo.InvariantCulture) == "TRUE")
			{
				elementToValidate.RenameAttribute("VisibleContent", "ContentVisibility", "Visible");
			}
			else
			{
				elementToValidate.RenameAttribute("VisibleContent", "ContentVisibility", "Collapsed");
			}
		}
		elementToValidate.RenameProperty("TrueColor", "TrueBrush");
		elementToValidate.RenameProperty("FalseColor", "FalseBrush");
	}

	protected virtual void InitialValidation(TypelessXamlElement elementToValidate)
	{
	}
}
