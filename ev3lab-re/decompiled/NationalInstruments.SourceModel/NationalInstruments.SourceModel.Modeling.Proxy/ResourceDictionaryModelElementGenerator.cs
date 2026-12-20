using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[ExportMetadata("GeneratedType", typeof(ResourceDictionaryModelElement))]
[Export(typeof(IXamlElementGenerator))]
public class ResourceDictionaryModelElementGenerator : IXamlElementGenerator
{
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void GenerateXamlElement(XamlModelGenerator generator, XamlElement xamlElement, XamlGeneratingHints hints)
	{
		ResourceDictionaryModelElement resourceDictionaryModelElement = xamlElement as ResourceDictionaryModelElement;
		List<XamlElementPropertyInfo> list = resourceDictionaryModelElement.PropertyEnumerator(hints).ToList();
		bool flag = (hints & XamlGeneratingHints.WriteInline) != 0 && !list.Any();
		if (!flag)
		{
			generator.XmlWriter.WriteStartElement("ResourceDictionary", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
		}
		foreach (XamlElementPropertyInfo item in list)
		{
			if (item.PropertyIdentifier.Name == "Source")
			{
				DefaultXamlElementGenerator.WritePropertyAttribute(generator, resourceDictionaryModelElement, hints, item);
			}
		}
		foreach (XamlElementPropertyInfo item2 in list)
		{
			if (item2.PropertyIdentifier.Name == "MergedDictionaries")
			{
				DefaultXamlElementGenerator.WritePropertyElement(item2, resourceDictionaryModelElement, generator, hints);
			}
		}
		foreach (object key in resourceDictionaryModelElement.Keys)
		{
			object obj = resourceDictionaryModelElement[key];
			if (obj is XamlElement)
			{
				(obj as XamlElement).Key = (string)key;
				generator.GenerateXamlElement(obj as XamlElement, (hints & ~XamlGeneratingHints.WriteDescendantNamespaces) | XamlGeneratingHints.WriteKey);
			}
			else
			{
				generator.WriteObject(obj, key.ToString());
			}
		}
		if (!flag)
		{
			generator.XmlWriter.WriteEndElement();
		}
	}
}
