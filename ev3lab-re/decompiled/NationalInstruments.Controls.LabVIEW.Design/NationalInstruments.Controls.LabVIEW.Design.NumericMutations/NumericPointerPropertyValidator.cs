using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

public abstract class NumericPointerPropertyValidator : IPropertyValidator
{
	protected abstract string ClassName { get; }

	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		ValidatePropertiesCore(elementToValidate);
	}

	public virtual void ValidatePropertiesCore(TypelessXamlElement elementToValidate)
	{
		string value = null;
		string value2 = null;
		string value3 = null;
		string value4 = null;
		string value5 = null;
		TypelessXamlElement value6 = new TypelessXamlElement();
		TypelessXamlElement value7 = new TypelessXamlElement();
		bool flag = ClassName.Contains("Tank") || ClassName.Contains("Slider");
		bool flag2 = TryGetNamedElementValue(elementToValidate, ClassName + ".DependentScaleDefinition", out var value8);
		if (flag2)
		{
			value8.TryGetNamedAttributeStringValue("ScaleVisibility", out value3);
			value8.TryGetNamedAttributeStringValue("Map", out value4);
			TryGetNamedElementValue(value8, "DependentNumericScaleDefinition.MajorDivisions", out value6);
			TryGetNamedElementValue(value8, "DependentNumericScaleDefinition.MinorDivisions", out value7);
			elementToValidate.RemoveNamedPropertyElement(ClassName + ".DependentScaleDefinition");
		}
		if (flag && !elementToValidate.TryGetNamedAttributeStringValue("ScaleLocation", out value5))
		{
			elementToValidate.AttributePropertyValues.Add(new NameWithNamespace("ScaleLocation", elementToValidate.ParsedType.Namespace), "Near");
		}
		if (!TryGetNamedElementValue(elementToValidate, ClassName + ".PrimaryScaleDefinition", out value8))
		{
			return;
		}
		if (value8.TryGetNamedAttributeStringValue("ScaleVisibility", out value))
		{
			value8.RenameAttribute("ScaleVisibility", "Visibility");
		}
		elementToValidate.RenameProperty("PrimaryScaleDefinition", "Scale");
		elementToValidate.RemoveNamedProperty("PrimaryScaleVisibility");
		if (flag2)
		{
			value8.ParsedType = new NameWithNamespace("PrimaryNumericScale", value8.ParsedType.Namespace);
		}
		else
		{
			value8.ParsedType = new NameWithNamespace("NumericScale", value8.ParsedType.Namespace);
		}
		if (value8.TryGetNamedAttributeStringValue("IsRangeEditable", out value2))
		{
			value8.RemoveNamedAttribute("IsRangeEditable");
			if (value2 != null)
			{
				string text = null;
				text = ((!(value2 == "true")) ? "ReadOnly" : "EditRange");
				elementToValidate.ElementPropertyValues.Add(new NameWithNamespace("InteractionMode", elementToValidate.ParsedType.Namespace), text);
			}
		}
		RenameElementProperty(value8, "NumericScaleDefinition.MajorDivisions", "NumericScale.MajorDivisions");
		RenameElementProperty(value8, "NumericScaleDefinition.MinorDivisions", "NumericScale.MinorDivisions");
		if (flag2)
		{
			TypelessXamlElement typelessXamlElement = new TypelessXamlElement();
			typelessXamlElement.ParsedType = new NameWithNamespace("DependentNumericScale", value8.ParsedType.Namespace);
			NameWithNamespace key = new NameWithNamespace("Map", value8.ParsedType.Namespace);
			NameWithNamespace key2 = new NameWithNamespace("Visibility", value8.ParsedType.Namespace);
			NameWithNamespace key3 = new NameWithNamespace("MajorDivisions", value8.ParsedType.Namespace);
			NameWithNamespace key4 = new NameWithNamespace("MinorDivisions", value8.ParsedType.Namespace);
			if (value4 != null)
			{
				typelessXamlElement.AttributePropertyValues.Add(key, value4);
			}
			if (value3 != null)
			{
				typelessXamlElement.AttributePropertyValues.Add(key2, value3);
			}
			if (value6 != null)
			{
				typelessXamlElement.ElementPropertyValues.Add(key3, value6);
			}
			if (value7 != null)
			{
				typelessXamlElement.ElementPropertyValues.Add(key4, value7);
			}
			value8.ElementPropertyValues.Add(new NameWithNamespace("niNumerics:PrimaryNumericScale.DependentScale", value8.ParsedType.Namespace), typelessXamlElement);
		}
	}

	private void RenameElementProperty(TypelessXamlElement value, string oldName, string newName)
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
