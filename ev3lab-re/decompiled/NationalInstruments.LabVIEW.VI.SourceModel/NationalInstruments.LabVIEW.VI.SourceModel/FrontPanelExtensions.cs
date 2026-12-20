using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class FrontPanelExtensions
{
	public static string MakeUserVisiblePropertyName(string prop)
	{
		string result = prop;
		if (Enumerable.Contains(prop, '.'))
		{
			result = prop.Split(new char[1] { '.' })[1];
		}
		return result;
	}

	public static IEnumerable<XamlElement> GetHierarchicalControlList(this XamlElement xamlElement, bool includeOwnedItems, bool sortNames)
	{
		List<XamlElement> list = new List<XamlElement>();
		if (xamlElement.IsUserVisible(includeOwnedItems))
		{
			list.Add(xamlElement);
		}
		IEnumerable<XamlElement> enumerable = xamlElement.Children.OfType<XamlElement>();
		if (sortNames)
		{
			enumerable = enumerable.OrderBy((XamlElement proxy) => proxy.GetName()).ToList();
		}
		foreach (XamlElement item in enumerable)
		{
			list.AddRange(item.GetHierarchicalControlList(includeOwnedItems, sortNames));
		}
		return list;
	}

	public static bool IsUserVisible(this XamlElement xamlElement, bool includeOwnedItems)
	{
		if (xamlElement is FrontPanel)
		{
			return true;
		}
		IBuddyElement buddyElement = xamlElement as IBuddyElement;
		if (!string.IsNullOrEmpty(xamlElement.Name.ToString()))
		{
			if (!includeOwnedItems && buddyElement != null)
			{
				return buddyElement.GetOwnerElement() == null;
			}
			return true;
		}
		return false;
	}

	public static string IndentedControlName(this XamlElement control)
	{
		string text = string.Empty;
		if (control != null)
		{
			text = QualifiedName.ToStringOrDefault(control.Name);
			Element element = control;
			while (!(element is FrontPanel) && element != null)
			{
				if ((element as XamlElement).IsUserVisible(includeOwnedItems: true))
				{
					text = "    " + text;
				}
				element = element.Parent;
			}
		}
		return text;
	}
}
