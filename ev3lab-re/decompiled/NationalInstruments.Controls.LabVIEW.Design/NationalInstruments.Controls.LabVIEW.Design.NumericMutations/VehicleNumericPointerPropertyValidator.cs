using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

public abstract class VehicleNumericPointerPropertyValidator : IPropertyValidator
{
	protected abstract string ClassName { get; }

	protected abstract bool IsSpeedometer { get; }

	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		OldValidateProperties(elementToValidate);
		ValidatePropertiesCore(elementToValidate);
	}

	private void OldValidateProperties(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RemoveNamedProperty("ReadOnly");
		elementToValidate.RemoveNamedProperty("Minimum");
		elementToValidate.RenameAttribute("Maximum", "MaximumValue");
		elementToValidate.RenameAttribute("WarningArcMinimumValue", "WarningArcThreshold");
		elementToValidate.RemoveNamedProperty("WarningArcMaximumValue");
	}

	public virtual void ValidatePropertiesCore(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RenameAttribute("WarningRangePercentage", "WarningArcPercentage");
		string value = null;
		string value2 = null;
		string value3 = null;
		TypelessXamlElement value4 = new TypelessXamlElement();
		TypelessXamlElement value5 = new TypelessXamlElement();
		if (TryGetNamedElementValue(elementToValidate, ClassName + ".DependentScaleDefinition", out var value6))
		{
			value6.TryGetNamedAttributeStringValue("ScaleVisibility", out value2);
			value6.TryGetNamedAttributeStringValue("Map", out value3);
			TryGetNamedElementValue(value6, "DependentNumericScaleDefinition.MajorDivisions", out value4);
			TryGetNamedElementValue(value6, "DependentNumericScaleDefinition.MinorDivisions", out value5);
			elementToValidate.RemoveNamedPropertyElement(ClassName + ".DependentScaleDefinition");
		}
		if (elementToValidate.TryGetNamedAttributeStringValue("PrimaryScaleVisibility", out value))
		{
			elementToValidate.RenameAttribute("PrimaryScaleVisibility", "ScaleVisibility");
		}
		if (IsSpeedometer)
		{
			SetMinHeightAndWidth(elementToValidate);
		}
		if (TryGetNamedElementValue(elementToValidate, ClassName + ".ScaleDefinition", out value6))
		{
			elementToValidate.RenameProperty("ScaleDefinition", "Scale");
			value6.ParsedType = new NameWithNamespace("PrimaryNumericScale", value6.ParsedType.Namespace);
			value6.AttributePropertyValues.Add(new NameWithNamespace("Visibility", value6.ParsedType.Namespace), value);
			value6.RenameAttribute("Caption", "Label");
			value6.RemoveNamedAttribute("IsRangeEditable");
			RenameElementProperty(value6, "NumericScaleDefinition.MajorDivisions", "NumericScale.MajorDivisions");
			RenameElementProperty(value6, "NumericScaleDefinition.MinorDivisions", "NumericScale.MinorDivisions");
			if (IsSpeedometer)
			{
				TypelessXamlElement typelessXamlElement = new TypelessXamlElement();
				typelessXamlElement.ParsedType = new NameWithNamespace("DependentNumericScale", value6.ParsedType.Namespace);
				NameWithNamespace key = new NameWithNamespace("Map", value6.ParsedType.Namespace);
				NameWithNamespace key2 = new NameWithNamespace("LabelBrush", value6.ParsedType.Namespace);
				NameWithNamespace key3 = new NameWithNamespace("Label", value6.ParsedType.Namespace);
				typelessXamlElement.AttributePropertyValues.Add(key2, "#99FFFFFF");
				typelessXamlElement.AttributePropertyValues.Add(key3, "KPH");
				typelessXamlElement.AttributePropertyValues.Add(key, "ConstantFactor:1.609344");
				NameWithNamespace key4 = new NameWithNamespace("MajorDivisions", value6.ParsedType.Namespace);
				NameWithNamespace key5 = new NameWithNamespace("MinorDivisions", value6.ParsedType.Namespace);
				NameWithNamespace key6 = new NameWithNamespace("BaselineAlignment", value6.ParsedType.Namespace);
				NameWithNamespace key7 = new NameWithNamespace("TickSize", value6.ParsedType.Namespace);
				NameWithNamespace key8 = new NameWithNamespace("TickBrush", value6.ParsedType.Namespace);
				NameWithNamespace key9 = new NameWithNamespace("TickVisibility", value6.ParsedType.Namespace);
				value4.ParsedType = new NameWithNamespace("RangeLabeledDivisions", value6.ParsedType.Namespace);
				value5.ParsedType = new NameWithNamespace("RangeDivisions", value6.ParsedType.Namespace);
				value4.AttributePropertyValues.Add(key2, "#99FFFFFF");
				value4.AttributePropertyValues.Add(key6, "Near");
				value4.AttributePropertyValues.Add(key7, "1, 8");
				value4.AttributePropertyValues.Add(key8, "#99FFFFFF");
				typelessXamlElement.ElementPropertyValues.Add(key4, value4);
				value5.AttributePropertyValues.Add(key6, "Near");
				value5.AttributePropertyValues.Add(key9, "Collapsed");
				typelessXamlElement.ElementPropertyValues.Add(key5, value5);
				value6.ElementPropertyValues.Add(new NameWithNamespace("niNumerics:PrimaryNumericScale.DependentScale", value6.ParsedType.Namespace), typelessXamlElement);
			}
		}
	}

	private static void SetMinHeightAndWidth(TypelessXamlElement elementToValidate)
	{
		string value = "165";
		string value2 = string.Empty;
		string value3 = string.Empty;
		if (!elementToValidate.TryGetNamedAttributeStringValue("MinHeight", out value2))
		{
			elementToValidate.AttributePropertyValues.Add(new NameWithNamespace("MinHeight", elementToValidate.ParsedType.Namespace), value);
		}
		if (!elementToValidate.TryGetNamedAttributeStringValue("MinWidth", out value3))
		{
			elementToValidate.AttributePropertyValues.Add(new NameWithNamespace("MinWidth", elementToValidate.ParsedType.Namespace), value);
		}
	}

	private static void RenameElementProperty(TypelessXamlElement value, string oldName, string newName)
	{
		List<NameWithNamespace> list = value.ElementPropertyValues.Keys.Where((NameWithNamespace nwns) => nwns.Name == oldName).ToList();
		foreach (NameWithNamespace item in list)
		{
			value.ElementPropertyValues.ReplaceKey(item, new NameWithNamespace(newName, item.Namespace));
		}
	}

	protected bool TryGetNamedElementValue(TypelessXamlElement elementToValidate, string name, out TypelessXamlElement value)
	{
		value = null;
		Dictionary<NameWithNamespace, object> elementPropertyValues = elementToValidate.ElementPropertyValues;
		NameWithNamespace nameWithNamespace = elementPropertyValues.Keys.FirstOrDefault((NameWithNamespace nwns) => nwns.Name == name);
		if (nameWithNamespace != null && elementPropertyValues[nameWithNamespace] is TypelessXamlElement)
		{
			value = (TypelessXamlElement)elementPropertyValues[nameWithNamespace];
			return true;
		}
		return false;
	}
}
