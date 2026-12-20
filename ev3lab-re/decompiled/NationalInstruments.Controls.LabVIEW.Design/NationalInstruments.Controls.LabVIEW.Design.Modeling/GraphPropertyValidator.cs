using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("Graph", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class GraphPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		List<Tuple<string, string, string, string, object, object, object>> list = new List<Tuple<string, string, string, string, object, object, object>>();
		List<Tuple<string, string, string, string>> list2 = new List<Tuple<string, string, string, string>>();
		foreach (NameWithNamespace key in elementToValidate.ElementPropertyValues.Keys)
		{
			if (key.Name == "Graph.Resources")
			{
				if (!(elementToValidate.ElementPropertyValues[key] is IList<TypelessXamlElement> source))
				{
					continue;
				}
				IEnumerable<TypelessXamlElement> enumerable = source.Where((TypelessXamlElement sub) => sub.ParsedType.Name == "LinearDoubleScale" || sub.ParsedType.Name == "LogarithmicDoubleScale");
				foreach (TypelessXamlElement item12 in enumerable)
				{
					NameWithNamespace nameWithNamespace = item12.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Key");
					NameWithNamespace nameWithNamespace2 = item12.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Range");
					NameWithNamespace nameWithNamespace3 = item12.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "RangeAdjuster");
					string item = string.Empty;
					string item2 = string.Empty;
					string item3 = string.Empty;
					if (nameWithNamespace != null)
					{
						item = item12.AttributePropertyValues[nameWithNamespace] as string;
					}
					if (nameWithNamespace2 != null)
					{
						item2 = item12.AttributePropertyValues[nameWithNamespace2] as string;
					}
					if (nameWithNamespace3 != null)
					{
						item3 = item12.AttributePropertyValues[nameWithNamespace3] as string;
					}
					string item4 = ((item12.ParsedType.Name == "LinearDoubleScale") ? "Linear" : "LogarithmBase10");
					list2.Add(new Tuple<string, string, string, string>(item, item2, item3, item4));
				}
			}
			else
			{
				if (!(key.Name == "Graph.Axes") || !(elementToValidate.ElementPropertyValues[key] is IList<TypelessXamlElement> source2))
				{
					continue;
				}
				IEnumerable<TypelessXamlElement> enumerable2 = source2.Where((TypelessXamlElement sub) => sub.ParsedType.Name == "Axis");
				foreach (TypelessXamlElement item13 in enumerable2)
				{
					NameWithNamespace nameWithNamespace4 = item13.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Scale");
					NameWithNamespace nameWithNamespace5 = item13.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Label");
					NameWithNamespace nameWithNamespace6 = item13.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Location");
					NameWithNamespace nameWithNamespace7 = item13.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Orientation");
					NameWithNamespace nameWithNamespace8 = item13.ElementPropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Axis.MajorDivisions");
					NameWithNamespace nameWithNamespace9 = item13.ElementPropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Axis.MinorDivisions");
					NameWithNamespace nameWithNamespace10 = item13.ElementPropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "Axis.MajorGridLines");
					string item5 = string.Empty;
					string item6 = string.Empty;
					string item7 = string.Empty;
					string item8 = string.Empty;
					object item9 = null;
					object item10 = null;
					object item11 = null;
					if (nameWithNamespace4 != null)
					{
						item5 = item13.AttributePropertyValues[nameWithNamespace4] as string;
					}
					if (nameWithNamespace5 != null)
					{
						item6 = item13.AttributePropertyValues[nameWithNamespace5] as string;
					}
					if (nameWithNamespace7 != null)
					{
						item7 = item13.AttributePropertyValues[nameWithNamespace7] as string;
					}
					if (nameWithNamespace6 != null)
					{
						item8 = item13.AttributePropertyValues[nameWithNamespace6] as string;
					}
					if (nameWithNamespace8 != null)
					{
						item9 = item13.ElementPropertyValues[nameWithNamespace8];
					}
					if (nameWithNamespace9 != null)
					{
						item10 = item13.ElementPropertyValues[nameWithNamespace9];
					}
					if (nameWithNamespace10 != null)
					{
						item11 = item13.ElementPropertyValues[nameWithNamespace10];
					}
					list.Add(new Tuple<string, string, string, string, object, object, object>(item5, item6, item7, item8, item9, item10, item11));
				}
			}
		}
		foreach (NameWithNamespace key2 in elementToValidate.ElementPropertyValues.Keys)
		{
			if (key2.Name == "Graph.Resources")
			{
				IList<TypelessXamlElement> elements = elementToValidate.ElementPropertyValues[key2] as IList<TypelessXamlElement>;
				List<TypelessXamlElement> source3 = elements.ToList();
				IEnumerable<TypelessXamlElement> items = source3.Where((TypelessXamlElement sub) => sub.ParsedType.Name == "LinearDoubleScale" || sub.ParsedType.Name == "LogarithmicDoubleScale");
				items.ForEach((TypelessXamlElement sub) =>
				{
					elements.Remove(sub);
				});
				for (int num = 0; num < list2.Count; num++)
				{
					Tuple<string, string, string, string> tuple = list2[num];
					Tuple<string, string, string, string, object, object, object> tuple2 = list[num];
					TypelessXamlElement typelessXamlElement = new TypelessXamlElement();
					typelessXamlElement.ParsedType = new NameWithNamespace("DoubleAxis", "http://schemas.ni.com/controls/2009/xaml/presentation");
					typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("Key", "http://schemas.microsoft.com/winfx/2006/xaml"), tuple.Item1);
					if (!string.IsNullOrEmpty(tuple.Item2))
					{
						typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("Range", "http://schemas.ni.com/controls/2009/xaml/presentation"), tuple.Item2);
					}
					if (!string.IsNullOrEmpty(tuple.Item3))
					{
						typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("Adjuster", "http://schemas.ni.com/controls/2009/xaml/presentation"), tuple.Item3);
					}
					if (!string.IsNullOrEmpty(tuple.Item4))
					{
						typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("ScaleKind", "http://schemas.ni.com/controls/2009/xaml/presentation"), tuple.Item4);
					}
					if (!string.IsNullOrEmpty(tuple2.Item2))
					{
						typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("Label", "http://schemas.ni.com/controls/2009/xaml/presentation"), tuple2.Item2);
					}
					if (!string.IsNullOrEmpty(tuple2.Item3))
					{
						typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("Orientation", "http://schemas.ni.com/controls/2009/xaml/presentation"), tuple2.Item3);
					}
					if (!string.IsNullOrEmpty(tuple2.Item4))
					{
						typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("Location", "http://schemas.ni.com/controls/2009/xaml/presentation"), tuple2.Item4);
					}
					if (tuple2.Item5 != null)
					{
						typelessXamlElement.ElementPropertyValues.Add(new NameWithNamespace("MajorDivisions", "http://schemas.ni.com/controls/2009/xaml/presentation"), tuple2.Item5);
					}
					if (tuple2.Item6 != null)
					{
						typelessXamlElement.ElementPropertyValues.Add(new NameWithNamespace("MinorDivisions", "http://schemas.ni.com/controls/2009/xaml/presentation"), tuple2.Item6);
					}
					else
					{
						MarkupExtension markupExtension = new MarkupExtension();
						markupExtension.Name = "Null";
						markupExtension.NamespacePrefixes.Add("x", "http://schemas.microsoft.com/winfx/2006/xaml");
						typelessXamlElement.AttributePropertyValues.Add(new NameWithNamespace("MinorDivisions", "http://schemas.ni.com/controls/2009/xaml/presentation"), markupExtension);
					}
					if (tuple2.Item7 != null)
					{
						typelessXamlElement.ElementPropertyValues.Add(new NameWithNamespace("MajorGridLines", "http://schemas.ni.com/controls/2009/xaml/presentation"), tuple2.Item7);
					}
					elements.Add(typelessXamlElement);
				}
			}
			else if (key2.Name == "Graph.Axes")
			{
				IList<TypelessXamlElement> elements2 = elementToValidate.ElementPropertyValues[key2] as IList<TypelessXamlElement>;
				List<TypelessXamlElement> source4 = elements2.ToList();
				IEnumerable<TypelessXamlElement> items2 = source4.Where((TypelessXamlElement sub) => sub.ParsedType.Name == "Axis");
				items2.ForEach((TypelessXamlElement sub) =>
				{
					elements2.Remove(sub);
				});
				for (int num2 = 0; num2 < list2.Count; num2++)
				{
					Tuple<string, string, string, string> tuple3 = list2[num2];
					TypelessXamlElement typelessXamlElement2 = new TypelessXamlElement();
					typelessXamlElement2.ParsedType = new NameWithNamespace("StaticResource", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
					typelessXamlElement2.AttributePropertyValues.Add(new NameWithNamespace("ResourceKey", "http://schemas.ni.com/controls/2009/xaml/presentation"), tuple3.Item1);
					elements2.Add(typelessXamlElement2);
				}
			}
		}
	}
}
