using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class ShortTermElementExtensions
{
	public static IEnumerable<Element> GetLogicalAncestors(this Element element)
	{
		Element current = element;
		while (current != null)
		{
			Element parent = current.GetLogicalParent();
			yield return parent;
			current = parent;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "e", Justification = "TODO")]
	public static Element GetLogicalParent(this Element e)
	{
		if (e is XamlElement xamlElement)
		{
			return xamlElement.Parent ?? xamlElement.OwningXamlElement;
		}
		return e.Parent;
	}
}
