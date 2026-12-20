using System.Globalization;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("Odometer", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class OdometerPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RemoveNamedProperty("DigitOrientation");
		elementToValidate.RemoveNamedProperty("NumericBase");
		elementToValidate.RemoveNamedProperty("RadixBase");
		elementToValidate.RenameAttribute("FractionDigits", "FractionDigitCount");
		elementToValidate.RenameAttribute("IntegerDigits", "IntegerDigitCount");
		if (elementToValidate.TryGetNamedAttributeStringValue("ReadOnly", out var value))
		{
			if (value.ToUpper(CultureInfo.InvariantCulture) == "TRUE")
			{
				elementToValidate.RenameAttribute("ReadOnly", "InteractionMode", "ReadOnly");
			}
			else
			{
				elementToValidate.RemoveNamedProperty("ReadOnly");
			}
		}
	}
}
