using System.Globalization;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("NIButton", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class NIButtonPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		NameWithNamespace key = new NameWithNamespace("WasPressed", "http://schemas.ni.com/controls/2009/xaml/presentation");
		NameWithNamespace key2 = new NameWithNamespace("Value", "http://schemas.ni.com/controls/2009/xaml/presentation");
		if (elementToValidate.AttributePropertyValues.ContainsKey(key) && elementToValidate.AttributePropertyValues.ContainsKey(key2))
		{
			elementToValidate.RemoveNamedAttribute("WasPressed");
		}
		else
		{
			elementToValidate.RenameAttribute("WasPressed", "Value");
		}
		if (elementToValidate.TryGetNamedAttributeStringValue("ReadOnly", out var value))
		{
			if (value.ToUpper(CultureInfo.InvariantCulture) == "TRUE")
			{
				elementToValidate.RenameAttribute("ReadOnly", "IsReadOnly", "True");
			}
			else
			{
				elementToValidate.RenameAttribute("ReadOnly", "IsReadOnly", "False");
			}
		}
	}
}
