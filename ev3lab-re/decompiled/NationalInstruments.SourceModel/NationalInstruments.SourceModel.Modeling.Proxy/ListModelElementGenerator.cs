using System.ComponentModel.Composition;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

[Export(typeof(IXamlElementGenerator))]
[ExportMetadata("GeneratedType", typeof(ListModelElement))]
public class ListModelElementGenerator : IXamlElementGenerator
{
	public void GenerateXamlElement(XamlModelGenerator generator, XamlElement xamlElement, XamlGeneratingHints hints)
	{
		bool flag = (hints & XamlGeneratingHints.WriteInline) != 0;
		ListModelElement listModelElement = xamlElement as ListModelElement;
		foreach (XamlElement item in listModelElement)
		{
			generator.GenerateXamlElement(item, hints & ~XamlGeneratingHints.WriteDescendantNamespaces);
		}
	}
}
