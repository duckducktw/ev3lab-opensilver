using System;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

[ExportPropertyValidator("NumericControl", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class OldNumericControlPropertyValidator : OldNumericsPropertyValidator
{
	protected override void RenameClass(TypelessXamlElement elementToValidate)
	{
		string andRemoveAttribute = OldNumericsPropertyValidator.GetAndRemoveAttribute(elementToValidate, "DisplayRadix", "False");
		string andRemoveAttribute2 = OldNumericsPropertyValidator.GetAndRemoveAttribute(elementToValidate, "NumericFormat", "Automatic");
		bool flag = IsNonDecimalFormat(andRemoveAttribute2);
		bool flag2 = andRemoveAttribute.Equals("True", StringComparison.OrdinalIgnoreCase);
		bool flag3 = OldNumericsPropertyValidator.IsIntegerRepresentation(OldRepresentation) && (flag || flag2);
		string name = NewTypeName + (flag3 ? "RadixNumericTextBox" : "NumericTextBox");
		elementToValidate.ParsedType.Name = name;
		if (flag3)
		{
			if (flag)
			{
				NameWithNamespace key = new NameWithNamespace("RadixBase", elementToValidate.ParsedType.Namespace);
				elementToValidate.AttributePropertyValues[key] = andRemoveAttribute2;
			}
			NameWithNamespace key2 = new NameWithNamespace("RadixVisibility", elementToValidate.ParsedType.Namespace);
			elementToValidate.AttributePropertyValues[key2] = (flag2 ? "Visible" : "Collapsed");
		}
		else
		{
			SupportsInfinity = true;
		}
	}

	public override void ValidatePropertiesCore(TypelessXamlElement elementToValidate)
	{
		base.ValidatePropertiesCore(elementToValidate);
		elementToValidate.RenameAttribute("ButtonSide", "ButtonsLocation");
		elementToValidate.RemoveNamedProperty("BackgroundWhenReadOnly");
		elementToValidate.RemoveNamedProperty("Precision");
		elementToValidate.RemoveNamedProperty("SelectionLength");
		elementToValidate.RemoveNamedProperty("SelectionStart");
	}

	private static bool IsNonDecimalFormat(string oldNumericFormat)
	{
		if (!oldNumericFormat.Equals("Hexadecimal", StringComparison.OrdinalIgnoreCase) && !oldNumericFormat.Equals("Binary", StringComparison.OrdinalIgnoreCase))
		{
			return oldNumericFormat.Equals("Octal", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}
}
