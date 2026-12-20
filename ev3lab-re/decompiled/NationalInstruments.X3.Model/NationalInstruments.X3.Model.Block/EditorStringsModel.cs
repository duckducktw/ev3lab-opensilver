using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.Model.Block;

[PartMetadata("ForRootCatalog", null)]
[Export]
public class EditorStringsModel
{
	[Import]
	public IClient Client { get; set; }

	private XDocument XDocument { get; set; }

	public EditorStringsModel()
	{
		XDocument = new XDocument(new XElement("EditorStrings"));
	}

	public void Add(string filePath)
	{
		string absPath = Client != null ? Client.AbsolutizePath(filePath) : filePath;
		if (OperatingSystem.IsBrowser() && absPath != null)
		{
			absPath = absPath.Replace('\\', '/');
		}
		if (File.Exists(absPath))
		{
			using (Stream stream = Client.OpenRead(absPath))
			{
				XDocument xDocument = XDocument.Load(stream);
				XDocument.Root.Add(xDocument.Root.Elements());
			}
		}
	}

	private IEnumerable<XElement> GetPolyGroup(string moduleName, string polyGroupName)
	{
		return from t in (from t in XDocument.Element("EditorStrings").Elements("PolyGroups")
				where t.Attribute("ModuleName").Value == moduleName
				select t).Elements("PolyGroup")
			where t.Attribute("Name").Value == polyGroupName
			select t;
	}

	private IEnumerable<XElement> GetBlock(string moduleName, string polyGroupName, string blockMode)
	{
		return from t in GetPolyGroup(moduleName, polyGroupName).Descendants("Block")
			where t.Attribute("Mode").Value == blockMode
			select t;
	}

	private IEnumerable<XElement> GetParameter(string moduleName, string polyGroupName, string parameterName)
	{
		return from t in GetPolyGroup(moduleName, polyGroupName).Elements("Parameter")
			where t.Attribute("Name").Value == parameterName
			select t;
	}

	public string GetDisplayNameForPolyGroup(string moduleName, string polyGroupName)
	{
		string text = null;
		XElement xElement = GetPolyGroup(moduleName, polyGroupName).FirstOrDefault();
		if (xElement != null)
		{
			XAttribute xAttribute = xElement.Attribute("DisplayName");
			if (xAttribute != null)
			{
				text = xAttribute.Value;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "MISSING DISPLAYNAME";
		}
		return text;
	}

	public string GetDisplayNamePrefixForPolyGroup(string moduleName, string polyGroupName)
	{
		string text = null;
		XElement xElement = GetPolyGroup(moduleName, polyGroupName).FirstOrDefault();
		if (xElement != null)
		{
			XAttribute xAttribute = xElement.Attribute("DisplayNamePrefix");
			if (xAttribute != null)
			{
				text = xAttribute.Value;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "MISSING DISPLAYNAMEPREFIX";
		}
		return text;
	}

	public string GetDisplayNameForParameter(string moduleName, string polyGroupName, string parameterName)
	{
		string text = null;
		XElement xElement = GetParameter(moduleName, polyGroupName, parameterName).FirstOrDefault();
		if (xElement != null)
		{
			XAttribute xAttribute = xElement.Attribute("DisplayName");
			if (xAttribute != null)
			{
				text = xAttribute.Value;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "MISSING DISPLAYNAME";
		}
		return text;
	}

	public string GetLinkingNameForParameter(string moduleName, string polyGroupName, string parameterName)
	{
		string result = null;
		XElement xElement = GetParameter(moduleName, polyGroupName, parameterName).FirstOrDefault();
		if (xElement != null)
		{
			XAttribute xAttribute = xElement.Attribute("LinkingName");
			if (xAttribute != null)
			{
				result = xAttribute.Value;
			}
		}
		return result;
	}

	public string GetDescriptionForParameter(string moduleName, string polyGroupName, string parameterName)
	{
		string text = null;
		XElement xElement = GetParameter(moduleName, polyGroupName, parameterName).FirstOrDefault();
		if (xElement != null)
		{
			XElement xElement2 = xElement.Element("Description");
			if (xElement2 != null)
			{
				text = xElement2.Value;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "MISSING DESCRIPTION";
		}
		return text;
	}

	public string GetDisplayNameForBlock(string moduleName, string polyGroupName, string blockMode)
	{
		string text = null;
		XElement xElement = GetBlock(moduleName, polyGroupName, blockMode).FirstOrDefault();
		if (xElement != null)
		{
			XAttribute xAttribute = xElement.Attribute("DisplayName");
			if (xAttribute != null)
			{
				text = xAttribute.Value;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "MISSING DISPLAYNAME";
		}
		return text;
	}

	public string GetShortDisplayNameForBlock(string moduleName, string polyGroupName, string blockMode)
	{
		string text = null;
		XElement xElement = GetBlock(moduleName, polyGroupName, blockMode).FirstOrDefault();
		if (xElement != null)
		{
			XAttribute xAttribute = xElement.Attribute("ShortDisplayName");
			if (xAttribute != null)
			{
				text = xAttribute.Value;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "MISSING SHORTDISPLAYNAME";
		}
		return text;
	}

	public string GetLinkOverrideForBlock(string moduleName, string polyGroupName, string blockMode)
	{
		string result = null;
		XElement xElement = GetBlock(moduleName, polyGroupName, blockMode).FirstOrDefault();
		if (xElement != null)
		{
			XAttribute xAttribute = xElement.Attribute("Link");
			if (xAttribute != null)
			{
				result = xAttribute.Value;
			}
		}
		return result;
	}

	public string GetDescriptionForBlock(string moduleName, string polyGroupName, string blockMode)
	{
		string text = null;
		XElement xElement = GetBlock(moduleName, polyGroupName, blockMode).FirstOrDefault();
		if (xElement != null)
		{
			XElement xElement2 = xElement.Element("Description");
			if (xElement2 != null)
			{
				text = xElement2.Value;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "MISSING DESCRIPTION";
		}
		return text;
	}

	public Dictionary<string, Tuple<string, string>> GetFlowContextHelp(BlockDefinition block)
	{
		string moduleName = block.PolyGroup.ModuleName;
		string name = block.PolyGroup.Name;
		string mode = block.Mode;
		Dictionary<string, Tuple<string, string>> dictionary = new Dictionary<string, Tuple<string, string>>();
		BlockVariant[] first = new BlockVariant[3]
		{
			BlockVariant.Wait,
			BlockVariant.LoopCondition,
			BlockVariant.CaseSelector
		};
		string[] first2 = new string[3] { "Wait", "LoopCondition", "CaseSelector" };
		string[] second = new string[3] { "Wait", "Loop", "Switch" };
		foreach (KeyValuePair<BlockVariant, KeyValuePair<string, string>> item in first.Zip(first2.Zip(second)))
		{
			BlockVariant key = item.Key;
			string key2 = item.Value.Key;
			string value = item.Value.Value;
			if (block.GetShowInBlockVariant(key))
			{
				string descriptionForBlock = GetDescriptionForBlock(moduleName, name, value + name + mode);
				string linkOverrideForBlock = GetLinkOverrideForBlock(moduleName, name, value + name + mode);
				dictionary[key2] = new Tuple<string, string>(descriptionForBlock, linkOverrideForBlock);
			}
		}
		return dictionary;
	}

	public string GetDisplayNameForCategory(string moduleName, string polyGroupName, Stack<string> categoryStack)
	{
		string text = null;
		XElement xElement = GetPolyGroup(moduleName, polyGroupName).FirstOrDefault();
		if (xElement != null)
		{
			XElement xElement2 = xElement;
			foreach (string category in categoryStack.Reverse())
			{
				IEnumerable<XElement> source = xElement2.Elements("Category");
				Func<XElement, bool> predicate = (XElement t) =>
				{
					XAttribute xAttribute2 = t.Attribute("Name");
					return xAttribute2 != null && xAttribute2.Value == category;
				};
				xElement2 = source.Where(predicate).FirstOrDefault();
				if (xElement2 == null)
				{
					break;
				}
			}
			if (xElement2 != null && xElement2 != xElement)
			{
				XAttribute xAttribute = xElement2.Attribute("DisplayName");
				if (xAttribute != null)
				{
					text = xAttribute.Value;
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "MISSING DISPLAYNAME";
		}
		return text;
	}
}
