using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("IntensityGraph", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class IntensityGraphPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		List<Tuple<NameWithNamespace, TypelessXamlElement>> list = new List<Tuple<NameWithNamespace, TypelessXamlElement>>();
		elementToValidate.RenameAttribute("IntensityDataSource", "DataSource");
		foreach (NameWithNamespace key in elementToValidate.ElementPropertyValues.Keys)
		{
			if (key.Name == "IntensityGraph.HorizontalAxis" || key.Name == "IntensityGraph.VerticalAxis")
			{
				TypelessXamlElement typelessXamlElement = elementToValidate.ElementPropertyValues[key] as TypelessXamlElement;
				if (typelessXamlElement != null && typelessXamlElement.ParsedType.Name == "Axis")
				{
					TypelessXamlElement item = MutateOldAxis(typelessXamlElement, key);
					list.Add(new Tuple<NameWithNamespace, TypelessXamlElement>(key, item));
				}
			}
		}
		foreach (Tuple<NameWithNamespace, TypelessXamlElement> item2 in list)
		{
			elementToValidate.ElementPropertyValues[item2.Item1] = item2.Item2;
		}
	}

	private TypelessXamlElement MutateOldAxis(TypelessXamlElement axis, NameWithNamespace name)
	{
		TypelessXamlElement typelessXamlElement = new TypelessXamlElement();
		typelessXamlElement.ParsedType = new NameWithNamespace("DoubleAxis", "http://schemas.ni.com/controls/2009/xaml/presentation");
		NameWithNamespace nameWithNamespace = axis.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Orientation");
		NameWithNamespace nameWithNamespace2 = axis.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Label");
		NameWithNamespace nameWithNamespace3 = axis.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Location");
		NameWithNamespace nameWithNamespace4 = axis.ElementPropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Axis.MajorDivisions");
		NameWithNamespace nameWithNamespace5 = axis.ElementPropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Axis.MinorDivisions");
		NameWithNamespace nameWithNamespace6 = axis.ElementPropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Axis.MajorGridLines");
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		object obj = null;
		object obj2 = null;
		object obj3 = null;
		if (nameWithNamespace != null)
		{
			empty = axis.AttributePropertyValues[nameWithNamespace] as string;
			typelessXamlElement.AttributePropertyValues.Add(nameWithNamespace, empty);
		}
		if (nameWithNamespace2 != null)
		{
			empty2 = axis.AttributePropertyValues[nameWithNamespace2] as string;
			typelessXamlElement.AttributePropertyValues.Add(nameWithNamespace2, empty2);
		}
		if (nameWithNamespace3 != null)
		{
			empty3 = axis.AttributePropertyValues[nameWithNamespace3] as string;
			typelessXamlElement.AttributePropertyValues.Add(nameWithNamespace3, empty3);
		}
		if (nameWithNamespace4 != null)
		{
			obj = axis.ElementPropertyValues[nameWithNamespace4];
			typelessXamlElement.ElementPropertyValues.Add(nameWithNamespace4, obj);
		}
		if (nameWithNamespace5 != null)
		{
			obj2 = axis.ElementPropertyValues[nameWithNamespace5];
			typelessXamlElement.ElementPropertyValues.Add(nameWithNamespace5, obj2);
		}
		else
		{
			MarkupExtension markupExtension = new MarkupExtension();
			markupExtension.Name = "Null";
			markupExtension.NamespacePrefixes.Add("x", "http://schemas.microsoft.com/winfx/2006/xaml");
			typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("MinorDivisions", "http://schemas.ni.com/controls/2009/xaml/presentation"), markupExtension);
		}
		if (nameWithNamespace6 != null)
		{
			obj3 = axis.ElementPropertyValues[nameWithNamespace6];
			typelessXamlElement.ElementPropertyValues.Add(nameWithNamespace6, obj3);
		}
		NameWithNamespace nameWithNamespace7 = axis.ElementPropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Axis.Scale");
		TypelessXamlElement typelessXamlElement2 = null;
		if (nameWithNamespace7 != null)
		{
			typelessXamlElement2 = axis.ElementPropertyValues[nameWithNamespace7] as TypelessXamlElement;
			if (typelessXamlElement2 != null)
			{
				NameWithNamespace nameWithNamespace8 = typelessXamlElement2.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Range");
				NameWithNamespace nameWithNamespace9 = typelessXamlElement2.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "RangeAdjuster");
				string empty4 = string.Empty;
				string empty5 = string.Empty;
				if (nameWithNamespace8 != null)
				{
					empty4 = typelessXamlElement2.AttributePropertyValues[nameWithNamespace8] as string;
					typelessXamlElement.AttributePropertyValues.Add(nameWithNamespace8, empty4);
				}
				if (nameWithNamespace9 != null)
				{
					empty5 = typelessXamlElement2.AttributePropertyValues[nameWithNamespace9] as string;
					typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("Adjuster", "http://schemas.ni.com/controls/2009/xaml/presentation"), empty5);
				}
			}
		}
		return typelessXamlElement;
	}
}
