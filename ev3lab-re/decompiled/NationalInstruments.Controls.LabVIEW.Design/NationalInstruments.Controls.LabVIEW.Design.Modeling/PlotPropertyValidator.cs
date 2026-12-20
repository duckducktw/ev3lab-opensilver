using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("Plot", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class PlotPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		MutateNameProperty(elementToValidate);
		NameWithNamespace nameWithNamespace = null;
		TypelessXamlElement typelessXamlElement = null;
		foreach (NameWithNamespace key in elementToValidate.ElementPropertyValues.Keys)
		{
			typelessXamlElement = elementToValidate.ElementPropertyValues[key] as TypelessXamlElement;
			if (key.Name == "Plot.Renderer")
			{
				if (typelessXamlElement.ParsedType.Name != "PlotRendererGroup")
				{
					nameWithNamespace = key;
				}
				else if (typelessXamlElement.ElementPropertyValues.FirstOrDefault((KeyValuePair<NameWithNamespace, object> key) => key.Key.Name == "PlotRendererGroup.PlotRenderers").Value is Collection<TypelessXamlElement> { Count: 3 } collection)
				{
					TypelessXamlElement typelessXamlElement2 = new TypelessXamlElement();
					typelessXamlElement2.ParsedType = new NameWithNamespace("BarPlotRenderer", "http://schemas.ni.com/controls/2009/xaml/presentation");
					MarkupExtension markupExtension = new MarkupExtension();
					markupExtension.Name = "Null";
					markupExtension.NamespacePrefixes.Add("x", "http://schemas.microsoft.com/winfx/2006/xaml");
					typelessXamlElement2.AttributePropertyValues.Add(new NameWithNamespace("Fill", "http://schemas.ni.com/controls/2009/xaml/presentation"), markupExtension);
					typelessXamlElement2.AttributePropertyValues.Add(new NameWithNamespace("Stroke", "http://schemas.ni.com/controls/2009/xaml/presentation"), markupExtension);
					collection.Add(typelessXamlElement2);
				}
				break;
			}
		}
		if (nameWithNamespace != null && typelessXamlElement != null)
		{
			TypelessXamlElement typelessXamlElement3 = null;
			TypelessXamlElement typelessXamlElement4 = null;
			TypelessXamlElement typelessXamlElement5 = null;
			TypelessXamlElement typelessXamlElement6 = null;
			if (typelessXamlElement.ParsedType.Name == "LinePlotRenderer")
			{
				typelessXamlElement3 = typelessXamlElement;
			}
			else if (typelessXamlElement.ParsedType.Name == "PointPlotRenderer")
			{
				typelessXamlElement4 = typelessXamlElement;
			}
			else if (typelessXamlElement.ParsedType.Name == "AreaPlotRenderer")
			{
				typelessXamlElement5 = typelessXamlElement;
			}
			else if (typelessXamlElement.ParsedType.Name == "BarPlotRenderer")
			{
				typelessXamlElement6 = typelessXamlElement;
			}
			if (typelessXamlElement3 == null)
			{
				typelessXamlElement3 = new TypelessXamlElement();
				typelessXamlElement3.ParsedType = new NameWithNamespace("LinePlotRenderer", "http://schemas.ni.com/controls/2009/xaml/presentation");
			}
			if (typelessXamlElement4 == null)
			{
				typelessXamlElement4 = new TypelessXamlElement();
				typelessXamlElement4.ParsedType = new NameWithNamespace("PointPlotRenderer", "http://schemas.ni.com/controls/2009/xaml/presentation");
			}
			if (typelessXamlElement5 == null)
			{
				typelessXamlElement5 = new TypelessXamlElement();
				typelessXamlElement5.ParsedType = new NameWithNamespace("AreaPlotRenderer", "http://schemas.ni.com/controls/2009/xaml/presentation");
			}
			if (typelessXamlElement6 == null)
			{
				typelessXamlElement6 = new TypelessXamlElement();
				MarkupExtension markupExtension2 = new MarkupExtension();
				markupExtension2.Name = "Null";
				markupExtension2.NamespacePrefixes.Add("x", "http://schemas.microsoft.com/winfx/2006/xaml");
				typelessXamlElement6.AttributePropertyValues.Add(new NameWithNamespace("Fill", "http://schemas.ni.com/controls/2009/xaml/presentation"), markupExtension2);
				typelessXamlElement6.AttributePropertyValues.Add(new NameWithNamespace("Stroke", "http://schemas.ni.com/controls/2009/xaml/presentation"), markupExtension2);
				typelessXamlElement6.ParsedType = new NameWithNamespace("BarPlotRenderer", "http://schemas.ni.com/controls/2009/xaml/presentation");
			}
			elementToValidate.ElementPropertyValues.Remove(nameWithNamespace);
			TypelessXamlElement typelessXamlElement7 = new TypelessXamlElement();
			typelessXamlElement7.ParsedType = new NameWithNamespace("PlotRendererGroup", "http://schemas.ni.com/controls/2009/xaml/presentation");
			elementToValidate.ElementPropertyValues.Add(new NameWithNamespace("Plot.Renderer", "http://schemas.ni.com/controls/2009/xaml/presentation"), typelessXamlElement7);
			Collection<TypelessXamlElement> collection2 = new Collection<TypelessXamlElement>();
			collection2.Add(typelessXamlElement5);
			collection2.Add(typelessXamlElement6);
			collection2.Add(typelessXamlElement3);
			collection2.Add(typelessXamlElement4);
			typelessXamlElement7.ElementPropertyValues.Add(new NameWithNamespace("PlotRenderers", "http://schemas.ni.com/controls/2009/xaml/presentation"), collection2);
		}
	}

	private void MutateNameProperty(TypelessXamlElement elementToValidate)
	{
		NameWithNamespace nameWithNamespace = elementToValidate.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Name");
		if (nameWithNamespace != null)
		{
			string value = elementToValidate.AttributePropertyValues[nameWithNamespace] as string;
			_ = elementToValidate.AttributePropertyValues[nameWithNamespace];
			elementToValidate.AttributePropertyValues.Remove(nameWithNamespace);
			elementToValidate.AttributePropertyValues.Add(new NameWithNamespace("Label", "http://schemas.ni.com/controls/2009/xaml/presentation"), value);
		}
	}
}
