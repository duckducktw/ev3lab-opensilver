using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Xml;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[Export(typeof(INameMappingProvider))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class VINameMappingProvider : INameMappingProvider
{
	private static string _resourcePath;

	private static List<NameMappingRule> _rules;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<NameMappingRule> OrderedRules => _rules;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static VINameMappingProvider()
	{
		_resourcePath = "NationalInstruments.LabVIEW.VI.SourceModel.Resources.NameMappingRules.xml";
		LoadNameMappingRules();
	}

	private static void LoadNameMappingRules()
	{
		_rules = new List<NameMappingRule>();
		Stream manifestResourceStream = typeof(VINameMappingProvider).Assembly.GetManifestResourceStream(_resourcePath);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.IgnoreWhitespace = true;
		XmlReaderSettings settings = xmlReaderSettings;
		XmlReader xmlReader = XmlReader.Create(manifestResourceStream, settings);
		xmlReader.Read();
		xmlReader.Read();
		xmlReader.Read();
		while (xmlReader.NodeType != XmlNodeType.EndElement)
		{
			if (xmlReader.IsStartElement("Rule"))
			{
				string attribute = xmlReader.GetAttribute("OldName");
				string attribute2 = xmlReader.GetAttribute("NewName");
				string attribute3 = xmlReader.GetAttribute("OldNs");
				string attribute4 = xmlReader.GetAttribute("NewNs");
				NameMappingRule nameMappingRule = new NameMappingRule();
				nameMappingRule.OldName = attribute;
				nameMappingRule.OldXmlns = attribute3;
				nameMappingRule.NewName = attribute2;
				nameMappingRule.NewXmlns = attribute4;
				NameMappingRule item = nameMappingRule;
				_rules.Add(item);
			}
			xmlReader.Read();
		}
	}
}
