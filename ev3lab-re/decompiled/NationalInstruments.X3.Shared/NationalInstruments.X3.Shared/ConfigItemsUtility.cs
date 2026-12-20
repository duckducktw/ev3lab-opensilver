using System.Collections.Generic;
using System.Xml.Linq;

namespace NationalInstruments.X3.Shared;

public static class ConfigItemsUtility
{
	public static Dictionary<string, string> CreateDictionaryFromXElementKeyValuePairs(IEnumerable<XElement> elements)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (XElement element in elements)
		{
			string localName = element.Name.LocalName;
			string value = element.Value;
			if (localName != null && !dictionary.ContainsKey(localName))
			{
				dictionary[localName] = value;
			}
		}
		return dictionary;
	}

	public static string GetItemForKey(string key, Dictionary<string, string> items)
	{
		if (!items.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}
}
