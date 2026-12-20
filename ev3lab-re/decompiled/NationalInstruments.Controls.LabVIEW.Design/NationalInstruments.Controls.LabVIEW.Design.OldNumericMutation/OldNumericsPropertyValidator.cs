using System;
using System.Globalization;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

public abstract class OldNumericsPropertyValidator : IPropertyValidator
{
	protected bool SupportsInfinity { get; set; }

	protected string OldRepresentation { get; private set; }

	protected virtual string OldDefaultRepresentation => "Double";

	protected string NewTypeName { get; private set; }

	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		OldRepresentation = GetOldRepresentation(elementToValidate);
		NewTypeName = OldRepresentationToNewTypeName(OldRepresentation);
		RenameClass(elementToValidate);
		ValidatePropertiesCore(elementToValidate);
	}

	public virtual void ValidatePropertiesCore(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RenameAttribute("Increment", "Interval");
		string andRemoveAttribute = GetAndRemoveAttribute(elementToValidate, "ReadOnly", "False");
		if (andRemoveAttribute.Equals("True", StringComparison.OrdinalIgnoreCase))
		{
			NameWithNamespace key = new NameWithNamespace("InteractionMode", elementToValidate.ParsedType.Namespace);
			elementToValidate.AttributePropertyValues[key] = "ReadOnly";
		}
	}

	private static string GetListSeparator(CultureInfo culture)
	{
		if (culture == null)
		{
			culture = CultureInfo.InvariantCulture;
		}
		return culture.TextInfo.ListSeparator ?? ",";
	}

	protected abstract void RenameClass(TypelessXamlElement elementToValidate);

	protected static string GetAndRemoveAttribute(TypelessXamlElement elementToValidate, string propertyName, string defaultValue)
	{
		if (!elementToValidate.TryGetNamedAttributeStringValue(propertyName, out var value))
		{
			return defaultValue;
		}
		elementToValidate.RemoveNamedProperty(propertyName);
		return value;
	}

	private string GetOldRepresentation(TypelessXamlElement elementToValidate)
	{
		return GetAndRemoveAttribute(elementToValidate, "Representation", OldDefaultRepresentation);
	}

	protected static bool IsIntegerRepresentation(string oldRepresentation)
	{
		if (!oldRepresentation.Equals("I64", StringComparison.OrdinalIgnoreCase) && !oldRepresentation.Equals("I32", StringComparison.OrdinalIgnoreCase) && !oldRepresentation.Equals("I16", StringComparison.OrdinalIgnoreCase) && !oldRepresentation.Equals("I8", StringComparison.OrdinalIgnoreCase) && !oldRepresentation.Equals("U64", StringComparison.OrdinalIgnoreCase) && !oldRepresentation.Equals("U32", StringComparison.OrdinalIgnoreCase) && !oldRepresentation.Equals("U16", StringComparison.OrdinalIgnoreCase))
		{
			return oldRepresentation.Equals("U8", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private string OldRepresentationToNewTypeName(string oldRepresentation)
	{
		if (oldRepresentation.Equals("Double", StringComparison.OrdinalIgnoreCase) || oldRepresentation.Equals("Single", StringComparison.OrdinalIgnoreCase))
		{
			return oldRepresentation;
		}
		if (oldRepresentation.Equals("I64", StringComparison.OrdinalIgnoreCase))
		{
			return "Int64";
		}
		if (oldRepresentation.Equals("I32", StringComparison.OrdinalIgnoreCase))
		{
			return "Int32";
		}
		if (oldRepresentation.Equals("I16", StringComparison.OrdinalIgnoreCase))
		{
			return "Int16";
		}
		if (oldRepresentation.Equals("I8", StringComparison.OrdinalIgnoreCase))
		{
			return "Int8";
		}
		if (oldRepresentation.Equals("U64", StringComparison.OrdinalIgnoreCase))
		{
			return "UInt64";
		}
		if (oldRepresentation.Equals("U32", StringComparison.OrdinalIgnoreCase))
		{
			return "UInt32";
		}
		if (oldRepresentation.Equals("U16", StringComparison.OrdinalIgnoreCase))
		{
			return "UInt16";
		}
		if (oldRepresentation.Equals("U8", StringComparison.OrdinalIgnoreCase))
		{
			return "UInt8";
		}
		return "Double";
	}

	protected static void ConvertDisplayToVisibility(TypelessXamlElement elementToValidate, string oldPropertyName, string newPropertyName)
	{
		if (elementToValidate.TryGetNamedAttributeStringValue(oldPropertyName, out var value))
		{
			elementToValidate.RenameAttribute(oldPropertyName, newPropertyName, value.Equals("False", StringComparison.OrdinalIgnoreCase) ? "Collapsed" : "Visible");
		}
	}
}
