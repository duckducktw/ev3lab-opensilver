using System;
using System.ComponentModel.Composition;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.X3.Model.NamedGlobalData;

[PartCreationPolicy(CreationPolicy.NonShared)]
[ExportMetadata("ParserNamespace", "http://www.ni.com/X3NamedGlobalData.xsd")]
[Export(typeof(IModelParser))]
public class NamedGlobalDataParser : XmlModelParser
{
	[Import]
	public ICompositionHost Host { get; set; }

	protected override bool OnParse()
	{
		if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName == "NamedGlobalData")
		{
			Result.RootElement = ParseNamedGlobalData();
			if (Result.RootElement != null)
			{
				return true;
			}
		}
		return false;
	}

	private NamedGlobalDataModel ParseNamedGlobalData()
	{
		NamedGlobalDataModel namedGlobalDataModel = Host.CreateInstance<NamedGlobalDataModel>();
		if (!XmlReader.IsEmptyElement)
		{
			while (XmlReader.Read())
			{
				if (XmlReader.NodeType == XmlNodeType.Whitespace)
				{
					continue;
				}
				if (XmlReader.NodeType == XmlNodeType.EndElement)
				{
					if (!(XmlReader.LocalName != "NamedGlobalData"))
					{
						break;
					}
					throw new XmlException("unexpected tag: " + XmlReader.Name + " expected: NamedGlobalData");
				}
				if (XmlReader.NodeType == XmlNodeType.Element)
				{
					if (XmlReader.LocalName == "Datum")
					{
						string attribute = XmlReader.GetAttribute("Name");
						string attribute2 = XmlReader.GetAttribute("Kind");
						if (!Enum.TryParse<NamedGlobalDatumKind>(attribute2, out var result))
						{
							throw new ModelParserException("Can't parse datum kind");
						}
						string attribute3 = XmlReader.GetAttribute("Type");
						if (!Enum.TryParse<X3Type>(attribute3, out var result2))
						{
							throw new ModelParserException("Can't parse X3Type");
						}
						string attribute4 = XmlReader.GetAttribute("Value");
						string attribute5 = XmlReader.GetAttribute("Undeletable");
						X3Serialization.TryParseBoolean(attribute5, out var result3);
						namedGlobalDataModel.AddDatum(new NamedGlobalDatum(attribute, result, result2, result3, attribute4));
						continue;
					}
					return null;
				}
				return null;
			}
		}
		return namedGlobalDataModel;
	}
}
